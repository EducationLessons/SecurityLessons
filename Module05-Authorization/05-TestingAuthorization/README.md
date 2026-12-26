# 5.5 Testing authorization with WebApplicationFactory

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/testing-authorization-with-webapplicationfactory/573

Seven fast tests that call the real API with different users and fail when somebody opens an endpoint by mistake.

**Module 5: Authorization, lesson 5**

## Which file is about what

| File | Topic |
|---|---|
| `TestingAuthorization.Api/Program.cs` | The API under test: a public, a user and an admin endpoint |
| `TestingAuthorization.Tests/TestUserHandler.cs` | A login for tests: a header becomes a user |
| `TestingAuthorization.Tests/ApiFactory.cs` | Starts the real API in memory with the test login |
| `TestingAuthorization.Tests/AuthorizationTests.cs` | The table of expected answers, and the list of public endpoints |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `TestingAuthorization.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `TestingAuthorization.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Run the tests from the repository root with `dotnet test --project Module05-Authorization/05-TestingAuthorization/TestingAuthorization.Tests`. The API itself also runs with Aspire. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `TestingAuthorization.Api/Program.cs` | The API under test: one public endpoint, one for every user, one for admins. |
| 2 | `TestingAuthorization.Tests/TestUserHandler.cs` | Replaces the real login in the tests: the header "X-Test-Role: admin" makes an admin. |
| 3 | `TestingAuthorization.Tests/ApiFactory.cs` | Starts the real API in memory. Only the login is different; all authorization rules are the real ones. |
| 4 | `TestingAuthorization.Tests/AuthorizationTests.cs` | One line for each combination: who, what, and the expected answer. |
| 5 | `TestingAuthorization.Tests/AuthorizationTests.cs` | A new public endpoint must be added to this list on purpose. Otherwise the test fails. |
