# TaskManagerEng

TaskManagerEng is a Windows desktop application for managing a task list stored in SQL Server. From the dashboard, you can view tasks and their categories, add new tasks, edit existing tasks, and delete tasks you no longer need.

Each task has a title, an optional description, a category, a due date, and a completion status. The database setup script adds sample tasks and the Work, Personal, and Shopping categories. Categories are selected from existing database records; the application does not currently provide a category-management screen.

## Technologies

- C# and .NET 10
- Windows Forms for the desktop interface
- SQL Server for data storage
- Microsoft.Data.SqlClient and ADO.NET for database access

## Prerequisites

- Windows and the .NET 10 SDK. Check your installation with `dotnet --version`.
- A running SQL Server instance, such as SQL Server Express, and permission to create and use a database.
- A SQL Server query tool, such as SQL Server Management Studio (SSMS).
- For the Visual Studio workflow: a Visual Studio version that supports .NET 10 with the .NET desktop development workload installed.

## Run locally

### 1. Create and populate the database

Connect your query tool to the SQL Server instance you intend to use. Open `DatabaseScript.sql` and run it in two parts:

1. Run the initial `create database ToDoDbEng;` statement (and its following `go` batch separator).
2. Select `ToDoDbEng` as the active database in your query tool, then run the remaining statements to create the tables and insert sample data.

**Important:** The script does not contain a `USE ToDoDbEng` statement. Running it all at once without switching the active database can create the tables in the wrong database. The script is intended for a fresh database and is not designed to be run repeatedly.

Ensure the account used by the application has permission to read and modify the `Categories` and `Tasks` tables.

### 2. Configure the connection

From the repository root, copy the example configuration using PowerShell:

```powershell
Copy-Item TaskManagerEng\connectionstring.example.txt TaskManagerEng\connectionstring.local.txt
```

Edit `TaskManagerEng\connectionstring.local.txt` to contain your SQL Server connection string, for example:

```text
Server=YOUR_SERVER\YOUR_INSTANCE;Database=ToDoDbEng;Trusted_Connection=true;TrustServerCertificate=true
```

Replace `YOUR_SERVER\YOUR_INSTANCE` with the server and instance you used above. Use the appropriate server name for your installation; a default instance may not need an instance name. The file must contain only the connection string, without quotes or a configuration key.

The example uses Windows authentication, so the Windows account running the application must have database access. `TrustServerCertificate=true` trusts the server certificate without validating it; use certificate settings appropriate for your environment.

The local configuration file is ignored by Git and copied next to the executable during a build when it is newer than the existing output copy. It is plain text: protect access to it if it contains credentials. Ignoring a file does not remove connection strings previously committed to Git history.

### 3. Build and start

From the repository root, run:

```powershell
dotnet run --project TaskManagerEng\TaskManagerEng.csproj
```

The first run restores the project's NuGet dependencies. Alternatively, open `TaskManagerEng.slnx` in Visual Studio, restore dependencies if prompted, and start the project. On the welcome screen, select **Login** to open the dashboard. This button opens the dashboard; it does not authenticate a user.

For a published application, create `connectionstring.local.txt` next to the executable on the target machine. The local configuration file is not included in publish output.

## Using the application

- **View:** Select **Login** on the welcome screen to load the dashboard and existing tasks.
- **Add:** Select **Add**, enter the task details, choose a category, and select **Save**.
- **Edit:** Change the fields in the dashboard grid, select the task row, and select **Edit** to save that row to the database. The **Done** checkbox controls completion status.
- **Delete:** Select a task row, select **Delete**, and confirm the prompt.

## Troubleshooting

- **Configuration file cannot be read:** Check that `TaskManagerEng\connectionstring.local.txt` exists, is readable, and has been copied next to the executable. Rebuild after creating it. The error message shows the path being read.
- **Connection string is empty or invalid:** Make sure the file contains only a valid SQL Server connection string. Replace the example server name with your own.
- **Database connection or table errors:** Check that SQL Server is running, the server and database names are correct, the account has access, and the script was run with `ToDoDbEng` selected for table creation. Check certificate and network settings if applicable.
- **Changes to configuration do not appear:** Rebuild after editing the project-level file and check the copy next to the executable. A newer output copy is not overwritten by an older project-level file.
