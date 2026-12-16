# TaskManagerEng

## Database configuration

1. Create the database and tables using `DatabaseScript.sql` on your SQL Server instance.
2. Copy `TaskManagerEng\connectionstring.example.txt` to `TaskManagerEng\connectionstring.local.txt` and replace the server and instance with your own. The file must contain only the connection string.
3. Build and run the application. The local configuration file is copied next to the executable at build time and is ignored by Git.

For a published application, create `connectionstring.local.txt` next to the executable on the target machine; the local file is not included in publish output. The example uses Windows authentication and trusts the server certificate, matching the original local setup. Adjust these settings for your environment.

The local file is plain text, so protect access to it if it contains credentials. Ignoring the file does not remove any connection strings previously committed to Git history.
