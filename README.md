# Auth App

A backend authentication and authorization API built with **ASP.NET Core Web API**, **ASP.NET Core Identity**, **JWT**, **SQL Server**, and **Entity Framework Core**.

The project focuses on implementing a real authentication workflow rather than only creating a basic login endpoint.

## Features

* User registration
* Email confirmation
* Login with JWT authentication
* JWT claims
* Protected endpoints using `[Authorize]`
* Role creation
* Role assignment
* ASP.NET Core Identity
* Password validation through Identity
* Unique email validation
* Entity Framework Core
* SQL Server
* Swagger/OpenAPI
* Email sending using SMTP/MailKit
* Docker and Docker Compose support
* Environment-based configuration for secrets

## Tech Stack

* **C#**
* **ASP.NET Core Web API**
* **ASP.NET Core Identity**
* **JWT Bearer Authentication**
* **Entity Framework Core**
* **SQL Server**
* **MailKit / SMTP**
* **Swagger / OpenAPI**
* **Docker**
* **Docker Compose**

## Architecture

The project separates responsibilities between controllers, business logic, services, and data access.

```text
Client
   │
   ▼
ASP.NET Core Web API
   │
   ├── Controllers
   │      ├── AccountController
   │      └── RoleController
   │
   ├── Business Logic
   │      ├── AccountBI
   │      └── RoleBI
   │
   ├── Services
   │      ├── AccountService
   │      ├── RoleService
   │      ├── JwtTokenService
   │      └── EmailService
   │
   ├── ASP.NET Core Identity
   │
   └── Entity Framework Core
          │
          ▼
      SQL Server
```

## Authentication Flow

### Registration

```text
Client
  │
  │ POST /api/Account/register
  ▼
Create ApplicationUser
  │
  ▼
ASP.NET Core Identity
  │
  ▼
Save User
  │
  ▼
Generate Email Confirmation Token
  │
  ▼
Send Confirmation Email
```

### Login

```text
Client
  │
  │ Email + Password
  ▼
ASP.NET Core Identity
  │
  ├── Validate user
  ├── Validate password
  └── Check email confirmation
  │
  ▼
Generate JWT
  │
  ▼
Return token
```

The JWT contains claims such as:

* User ID
* Email
* Username
* JWT ID
* Issuer
* Audience
* Expiration

A protected endpoint can retrieve claims using:

```csharp
var email = User.FindFirstValue(ClaimTypes.Email);
```

or:

```csharp
var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
```

## Authorization

Protected endpoints use:

```csharp
[Authorize]
```

For example:

```csharp
[Authorize]
[HttpPost("assign")]
public async Task<IActionResult> AssignRole(string roleName)
{
    var email = User.FindFirstValue(ClaimTypes.Email);

    var result = await _roleBI.AssignRoleAsync(email, roleName);

    if (result != null)
        return Ok("Assignment is done successfully.");

    return BadRequest("Cannot assign this role.");
}
```

`[Authorize]` requires the request to contain a valid authenticated identity.

Role-based authorization can be added with:

```csharp
[Authorize(Roles = "Admin")]
```

## ASP.NET Core Identity Configuration

The application uses:

```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireUppercase = false;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = true;
})
.AddEntityFrameworkStores<TestDbContext>()
.AddDefaultTokenProviders();
```

Important settings include:

### Unique Email

```csharp
options.User.RequireUniqueEmail = true;
```

Two users cannot register using the same email address.

### Email Confirmation

```csharp
options.SignIn.RequireConfirmedEmail = true;
```

A user must confirm their email before being allowed to sign in.

For development/testing, this can be temporarily changed to:

```csharp
options.SignIn.RequireConfirmedEmail = false;
```

## JWT Authentication

JWT Bearer authentication is configured using:

```csharp
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!)),

            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
```

The middleware pipeline contains:

```csharp
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
```

Authentication must run before authorization.

## Roles

The application uses ASP.NET Core Identity roles.

Example role operations include:

```text
POST /api/Role/Create
POST /api/Role/assign
```

The role system uses:

```csharp
IdentityRole
```

and Identity's built-in role management infrastructure.

## Email Confirmation

The application uses SMTP email configuration.

Example configuration:

```json
"EmailSettings": {
  "Host": "smtp.gmail.com",
  "Port": 465,
  "Username": "",
  "Password": "",
  "From": "",
  "DisplayName": ""
}
```

For Gmail, an **App Password** should be used instead of exposing the account's normal password.

## Database

The project uses:

* Entity Framework Core
* SQL Server
* ASP.NET Core Identity tables

Identity creates tables such as:

```text
AspNetUsers
AspNetRoles
AspNetUserRoles
AspNetUserClaims
AspNetUserLogins
AspNetUserTokens
AspNetRoleClaims
```

Database schema changes are managed using EF Core migrations.

Create a migration:

```bash
dotnet ef migrations add MigrationName
```

Apply migrations:

```bash
dotnet ef database update
```

## Docker

The application supports running the API and SQL Server using Docker Compose.

A typical setup is:

```text
┌──────────────── Docker Compose ────────────────┐
│                                                │
│   API Container          SQL Server Container  │
│        │                         │              │
│        └────── db:1433 ─────────┘              │
│                                  │             │
│                            sqlserver_data       │
│                                  │             │
│                               Volume            │
│                                                │
└────────────────────────────────────────────────┘
```

Inside Docker, the API connects to SQL Server using the service name:

```text
Server=db,1433
```

The host machine can access SQL Server through the published port:

```text
localhost,5051
```

when Docker Compose contains:

```yaml
ports:
  - "5051:1433"
```

## Environment Variables

Sensitive configuration should not be committed to Git.

Example `.env`:

```env
DB_CONNECTION_STRING=Server=db,1433;Database=TestDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;

JWT__ISSUER=MyApi
JWT__AUDIENCE=AuthApi
JWT__KEY=YOUR_SECRET_KEY
JWT__EXPIRESINMINUTES=10

EMAILSETTINGS__HOST=smtp.gmail.com
EMAILSETTINGS__PORT=465
EMAILSETTINGS__USERNAME=your-email@gmail.com
EMAILSETTINGS__PASSWORD=YOUR_APP_PASSWORD
EMAILSETTINGS__FROM=your-email@gmail.com
EMAILSETTINGS__DISPLAYNAME=My Auth App
```

Docker Compose maps these values to ASP.NET Core configuration:

```yaml
environment:
  - ConnectionStrings__DefaultConnection=${DB_CONNECTION_STRING}
  - JWT__ISSUER=${JWT__ISSUER}
  - JWT__AUDIENCE=${JWT__AUDIENCE}
  - JWT__KEY=${JWT__KEY}
  - JWT__EXPIRESINMINUTES=${JWT__EXPIRESINMINUTES}
  - EMAILSETTINGS__HOST=${EMAILSETTINGS__HOST}
  - EMAILSETTINGS__PORT=${EMAILSETTINGS__PORT}
  - EMAILSETTINGS__USERNAME=${EMAILSETTINGS__USERNAME}
  - EMAILSETTINGS__PASSWORD=${EMAILSETTINGS__PASSWORD}
  - EMAILSETTINGS__FROM=${EMAILSETTINGS__FROM}
  - EMAILSETTINGS__DISPLAYNAME=${EMAILSETTINGS__DISPLAYNAME}
```

The `.env` file should be added to `.gitignore`:

```gitignore
.env
```

An `.env.example` file can be committed with placeholder values.

## Swagger

Swagger provides an interactive API interface.

JWT authentication is configured with a Bearer security scheme, allowing protected endpoints to be tested directly from Swagger.

The request contains:

```http
Authorization: Bearer <JWT>
```

## HTTP Status Codes

The API follows common HTTP authentication/authorization behavior:

| Status                      | Meaning                                         |
| --------------------------- | ----------------------------------------------- |
| `200 OK`                    | Request succeeded                               |
| `400 Bad Request`           | Invalid request or operation                    |
| `401 Unauthorized`          | Authentication failed or JWT is missing/invalid |
| `403 Forbidden`             | User is authenticated but lacks permission      |
| `404 Not Found`             | Endpoint/resource does not exist                |
| `500 Internal Server Error` | Unexpected server-side error                    |

## Running Locally

### 1. Clone the project

```bash
git clone <your-repository-url>
cd <project-folder>
```

### 2. Configure the database

Set the SQL Server connection string in your configuration.

### 3. Apply EF Core migrations

```bash
dotnet ef database update
```

### 4. Run the API

```bash
dotnet run
```

### 5. Open Swagger

Open the Swagger URL provided by ASP.NET Core, then use the `Authorize` button to provide your JWT.

## Running with Docker Compose

Build the containers:

```bash
docker compose up -d --build
```

Check running containers:

```bash
docker ps
```

Stop the application:

```bash
docker compose down
```

The SQL Server data should be stored in a Docker volume so that removing the SQL Server container does not automatically remove the database data.

## Project Goals

This project was built to understand and implement:

* Authentication vs Authorization
* ASP.NET Core Identity
* JWT authentication
* JWT claims
* Protected endpoints
* Role-based authorization
* Email confirmation
* EF Core migrations
* SQL Server with Docker
* Environment-based configuration
* Swagger authentication
* Docker networking
* Separation between application and database containers

## Security Notes

Do not commit:

* JWT signing keys
* Database passwords
* SMTP passwords
* Gmail App Passwords
* `.env` files containing secrets

Use environment variables or a proper secret-management solution for sensitive configuration.

## Implementation Comparison

This project was implemented in two different approaches:

1. **My Implementation** — the version I designed and developed while learning ASP.NET Core authentication and authorization.
2. **AI-Assisted Implementation** — an alternative implementation generated with the help of AI for comparison and learning purposes.

The goal of the comparison was not simply to determine which code is longer, but to understand different approaches to architecture, security, maintainability, and ASP.NET Core best practices.

### Comparison

| Area | My Implementation | AI-Assisted Implementation |
|---|---|---|
| Authentication | ASP.NET Core Identity + JWT | ASP.NET Core Identity + JWT |
| Authorization | `[Authorize]` and Identity Roles | `[Authorize]`, Roles/Policies |
| JWT Claims | User ID, Email, Name, JTI | Similar claims with additional validation |
| Email Confirmation | Identity confirmation tokens + email service | Same concept with a more structured flow |
| Role Management | Controller → BI → Service | More centralized service-based approach |
| Database | EF Core + SQL Server | EF Core + SQL Server |
| API Structure | Controllers + Business Logic + Services | More abstraction-oriented architecture |
| Dependency Injection | Built-in ASP.NET Core DI | Built-in ASP.NET Core DI |
| Configuration | `appsettings.json` + environment variables | Environment-based configuration |
| Secrets | `.env` for sensitive configuration | Environment/secret-based configuration |
| Swagger | JWT Bearer authentication | JWT Bearer authentication |
| Docker | API + SQL Server containers | API + SQL Server containers |
| Error Handling | Controller-level exception handling | Centralized/global error handling |
| Validation | ASP.NET Identity validation | More explicit request validation |
| JWT Logout | Stateless JWT approach | Can support token revocation/refresh-token strategy |
| Complexity | Simple and easier to follow | More structured and production-oriented |
| Learning Value | High — implementation was built while understanding each component | High — useful for discovering alternative patterns |

### What I Learned From the Comparison

The comparison helped me understand that there is not always one "correct" implementation.

My implementation focuses on:

- Keeping the architecture understandable.
- Separating Controllers, Business Logic, and Services.
- Understanding how ASP.NET Core Identity works internally.
- Understanding how JWT authentication and claims work.
- Learning how authentication and authorization interact.
- Understanding Docker networking between the API and SQL Server.
- Managing configuration through environment variables.

The AI-assisted implementation helped identify areas where the project could be improved, particularly:

- Centralized exception handling.
- More explicit validation.
- Stronger authorization policies.
- Refresh-token and token-revocation strategies.
- More production-oriented API design.

### Final Decision

I did not replace my implementation entirely with the AI-generated version.

Instead, I used the comparison to identify improvements that provide real value while keeping the architecture understandable.

The final project therefore prioritizes:

> **Understanding the code and its trade-offs over adding abstractions simply to make the project look more sophisticated.**
