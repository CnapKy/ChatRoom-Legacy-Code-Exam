# ChatRoom Legacy Code Exam

Hristiyan Bekov, class 12a

ChatRoom is an ASP.NET Core MVC application for registering, signing in, and
exchanging messages in chat rooms. Room owners can create, edit, and delete
their rooms and manage membership. Members can open the room and post messages.

[Exam instructions](docs/05.Working-with-Legacy-Code-Exam.docx)

## Requirements

- [.NET 10 LTS SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The solution was verified with SDK **10.0.404**.
- SQL Server Express LocalDB on Windows, or a reachable SQL Server instance.
  The service tests use EF Core InMemory and run independently of SQL Server.

## Run locally

Clone the submission repository and open `ChatRoom.sln` or run these commands
from the repository directory.

```text
git clone https://github.com/CnapKy/ChatRoom-Legacy-Code-Exam.git
cd ChatRoom-Legacy-Code-Exam
dotnet --version
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

The default connection uses the Windows account and the `MSSQLLocalDB`
instance with the `ChatRoom` database. Start the instance with
`SqlLocalDB start MSSQLLocalDB` if needed. The application creates the schema
and demo data on the first launch against a new database. The connecting
account needs permission to create the database and tables for this setup.

For a different SQL Server, set the connection string before starting the app.
For example, store it in development user secrets from the solution directory.

```text
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your SQL Server connection string>" --project ChatRoom.WebApp
```

You can also configure `ConnectionStrings__DefaultConnection` in the
environment. Keep connection credentials out of Git.

Open the URL printed by the application. The supplied launch profile uses
`https://localhost:13369` and `http://localhost:13370`. Use
`dotnet dev-certs https --trust` if your development certificate is untrusted.

## Demo accounts

| Username | Password |
| --- | --- |
| guest | guest |
| guest2 | guest2 |
| maria | maria |

## Changes

- Migrated all five projects to `net10.0`. Aligned ASP.NET Core Identity,
  EF Core, SQL Server, and InMemory packages on 10.0.15 and removed unused
  scaffolding and legacy Identity dependencies.
- Updated the test stack to Microsoft.NET.Test.Sdk 18.12.0, NUnit 4.6.1,
  NUnit3TestAdapter 6.3.1, NUnit.Analyzers 4.15.0, and coverlet.collector 10.1.1.
- Moved room, home, message, and membership queries and writes into async
  services registered with dependency injection. Controllers handle validation
  and HTTP responses. The room details query loads messages and members
  separately to avoid multiplying rows.
- Added owner-only membership forms. The Add list shows users outside the
  selected room. The Remove list shows removable members and keeps the owner
  in the room. Successful changes redirect to the updated room details.
  Production error pages preserve the HTTP status of rejected requests.
- Completed the service tests with a separate seeded in-memory database for
  each test. The tests cover room operations, messaging, membership lists,
  successful changes, and rejected requests.

## Source

Original teaching material from SoftUni's Software Engineering course.
The original [ChatRoom project](https://github.com/SoftUni/ChatRoom) and the
third-party licenses in `ChatRoom.WebApp/wwwroot/lib` are retained.
