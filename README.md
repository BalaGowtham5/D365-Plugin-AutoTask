# 🤖 Auto-Follow Up Plugin (Dynamics 365)

A **Dynamics 365 C# Plugin** that automates data entry. It triggers *after* a new Account is created to automatically schedule a follow-up task for the owner.

---

### 📖 For Beginners: What does this actually do?

#### The "Personal Assistant" Analogy
Imagine you are a busy salesperson meeting a new client.
1.  **Standard System:** You shake hands, add the client to your phone, but then **forget** to write down a reminder to call them back. You lose the deal.
2.  **With This Plugin:** As soon as you add the client to your phone, a **Digital Personal Assistant** watches over your shoulder. The moment you hit "Save," the assistant automatically opens your calendar and writes: *"Call this person tomorrow for a welcome chat."*

**In this project:**
* **The Client** = An Account entity.
* **The Diary Entry** = A Task entity.
* **The Assistant** = **This Plugin Code.**

---

### 🚀 Business Scenario
**The Problem:**
Salespeople were creating new Customer Accounts but forgetting to follow up. This led to poor customer service scores during the onboarding week.

**The Solution:**
We automated the process. Now, whenever a sales rep creates a new Account, the system **automatically** generates a "Welcome Call" task due in 24 hours and assigns it to them.

---

### ⚡ Why Code? (Plugin vs. Power Automate)

You might ask: *"Couldn't we just do this with a Power Automate Flow?"*
Yes, we could. However, I chose a **C# Plugin** for three critical reasons:

1.  **🏎️ Performance & Speed:**
    * **Power Automate:** Triggers asynchronously, often taking 10-60 seconds to run. It feels "laggy" to the user.
    * **Plugin:** Executes in **milliseconds**. The task appears instantly.
2.  **📈 High Volume Handling:**
    * If we import **10,000 Accounts** at once, Power Automate would queue 10,000 separate Flow runs, potentially throttling the system or hitting API limits.
    * Plugins handle bulk operations natively and efficiently within the server pipeline.
3.  **🔐 Transactional Safety:**
    * If I wanted to make this "Synchronous" (meaning: *if the Task fails to create, cancel the Account creation too*), only a Plugin can do that. Power Automate cannot "roll back" the initial transaction.

**Verdict:** For simple, low-volume alerts, I use Power Automate. For core business data integrity and high performance, I use Plugins.

---

### ⚙️ How It Works (The Logic Flow)

When a user clicks **"Save"** on a new Account, this code executes the following logic:

1.  **💾 SAVE (Operation):** The Account is successfully saved to the database.
2.  **⚡ TRIGGER (Post-Operation):** My code wakes up *after* the save is complete.
3.  **📝 CREATE:** The code creates a new `Task` object in memory.
    * Subject: "Welcome Call: [Customer Name]"
    * Due Date: Tomorrow
    * Regarding: Links the task to the new Account.
4.  **💾 COMMIT:** The code saves this new Task to the database.

#### Key Code Snippet
This shows how I create a new record and link it to the existing one:
```csharp
// Create a new empty Task
Entity followUpTask = new Entity("task");

// Set the details
followUpTask["subject"] = "Welcome Call: " + targetAccount.Attributes["name"];
followUpTask["scheduledend"] = DateTime.Now.AddDays(1);

// Link it to the Account we just created
followUpTask["regardingobjectid"] = new EntityReference("account", targetAccount.Id);

// Save it
service.Create(followUpTask);
```

---

### 🚀 Installation & Deployment Guide

Since this repository contains the **Source Code**, you must manually compile and register the assembly using the **Plugin Registration Tool (PRT)**.

#### Step 1: Build the Code
1.  Clone this repository.
2.  Open the folder in **VS Code** or **Visual Studio**.
3.  Run the build command in the terminal:
    ```bash
    dotnet build
    ```
4.  Locate the generated DLL file at:
    `Plugin/bin/Debug/net462/Plugin.dll`

#### Step 2: Download Plugin Registration Tool (PRT)
If you don't have the PRT installed, use **PowerShell** to download it from NuGet:
```powershell
nuget install Microsoft.CrmSdk.XrmTooling.PluginRegistrationTool -OutputDirectory C:\Tools
```
*Alternatively, it is often included in the "Power Platform Tools" extension for VS Code.*

#### Step 3: Register the Assembly (The Code)
1.  Open **PluginRegistration.exe**.
2.  Click **Create New Connection** and log in to your Dynamics environment.
3.  Click **Register** -> **Register New Assembly**.
4.  **Step 1:** Select the `Plugin.dll` file you built in Step 1.
5.  **Step 2:** Ensure "Select All" is checked.
6.  **Step 3:** Choose **Sandbox** (Isolation Mode) and **Database** (Location).
7.  Click **Register Selected Plugins**.

#### Step 4: Register the Step (The Trigger)
This is the most important part. We must tell Dynamics to run this **AFTER** the save.

1.  Find your registered Assembly in the list.
2.  Right-click the plugin class (`PostOpAccountCreate`) and select **Register New Step**.
3.  Fill in the form exactly as below:
    * **Message:** `Create`
    * **Primary Entity:** `account`
    * **Event Pipeline Stage:** `PostOperation` (Crucial: Run after the Account exists)
    * **Execution Mode:** `Asynchronous` (Recommended for automation tasks so the user doesn't wait)
4.  Click **Register New Step**.

✅ **Done!** Go to Dynamics 365, create a new Account, and then check the **Timeline** or **Activities** tab. You will see the "Welcome Call" task appear automatically!

---
*Created by [Bala Gowtham Narisetty]*
