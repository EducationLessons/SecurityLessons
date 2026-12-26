# 9.5 Input validation with AddValidation, model binding pitfalls and over-posting

![cover](cover.jpg)

Article: https://dotnetacademy.dev/lesson/input-validation-in-minimal-apis-addvalidation-and-over-posting/592

Validation rules on a request type, an own rule that asks the data store, and an attacker who becomes an admin with one extra property.

**Module 9: Web Vulnerabilities & Hardening, lesson 5**

## Which file is about what

| File | Topic |
|---|---|
| `InputValidation.Api/Program.cs` | `AddValidation`, strict JSON, the endpoints, and the vulnerable one |
| `InputValidation.Api/Contracts.cs` | The request with its rules, the response, and an own asynchronous rule |
| `InputValidation.Api/UserStore.cs` | The entity `User` and the data store |
| `requests.http` | The requests of this lesson |
| `article.html` | The article of this lesson |

Setup files, not part of the topic:

| File | Purpose |
|---|---|
| `InputValidation.AppHost/AppHost.cs` | Starts the lesson with Aspire |
| `InputValidation.ServiceDefaults/Extensions.cs` | Logs, traces, metrics, health checks, service discovery, HTTP resilience |
| `aspire.config.json` | Tells `aspire start` which AppHost to run |

## Run

```bash
aspire start
```

Then send the requests in `requests.http`. Stop with `aspire stop`.

## Teaching order

The comments in the code carry the same numbers (`// 1-`, `// 2-`, ...).

| # | File | What to show |
|---|---|---|
| 1 | `InputValidation.Api/Program.cs` | One line: every minimal API endpoint now checks the attributes of its parameters. |
| 2 | `InputValidation.Api/Program.cs` | Be strict with JSON: a property that we do not know is an error, not something to ignore. |
| 3 | `InputValidation.Api/Contracts.cs` | The request has only the fields that a caller may send, and each one has its rules. |
| 4 | `InputValidation.Api/Contracts.cs` | An own rule that asks the data store. Asynchronous rules are new in .NET 11. |
| 5 | `InputValidation.Api/Program.cs` | The body is checked before this code runs. Invalid input never arrives here. |
| 6 | `InputValidation.Api/Program.cs` | Route and query values can have rules, too. |
| 7 | `InputValidation.Api/Program.cs` | The mistake: the entity is the request. The caller can also set IsAdmin (over-posting). |
