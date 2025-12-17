# BackofficeApp - Full scaffold (Avalonia 11 + EF Core)

How to run:
1. Install .NET 8 SDK.
2. Open folder `BackofficeApp` in Visual Studio / Rider / VS Code.
3. Restore packages:
   dotnet restore
4. (Optional) Install dotnet-ef tool and create migrations:
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   Note: Configure connection via the GUI on first run or set %APPDATA%\BackofficeApp\config.json
5. Run:
   dotnet run --project BackofficeApp/BackofficeApp.csproj

Notes:
- The app shows a configuration window if no config is present.
- After configuring, it shows login.
- Includes models, DbContext, services, views and viewmodels for CRUD operations.
