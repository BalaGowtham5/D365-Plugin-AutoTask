using System;
using Microsoft.Xrm.Sdk;

namespace BalaPlugins
{
    public class PostOpAccountCreate : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            // 1. Get the Context
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            IOrganizationServiceFactory factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            
            // Note: For Post-Operation, we usually run as "System" or the "User". 
            // We'll use the current user here.
            IOrganizationService service = factory.CreateOrganizationService(context.UserId);

            // 2. Validate Context
            if (context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity targetAccount)
            {
                // Ensure this is an Account
                if (targetAccount.LogicalName != "account") return;

                try
                {
                    // 3. Create the Task Entity
                    Entity followUpTask = new Entity("task");

                    // 4. Set Task Details
                    followUpTask["subject"] = "Welcome Call: " + targetAccount.Attributes["name"];
                    followUpTask["description"] = "System generated task. Please welcome the new customer.";
                    followUpTask["scheduledend"] = DateTime.Now.AddDays(1); // Due tomorrow
                    
                    // 5. Link Task to the Account (Lookup Field)
                    // "regardingobjectid" is the field name for the 'Regarding' lookup on a Task
                    followUpTask["regardingobjectid"] = new EntityReference("account", targetAccount.Id);

                    // 6. Save the Task to Database
                    service.Create(followUpTask);
                }
                catch (Exception ex)
                {
                    // In Post-Op Async, this error would show in "System Jobs", not pop up to the user.
                    throw new InvalidPluginExecutionException("Error creating task: " + ex.Message);
                }
            }
        }
    }
}