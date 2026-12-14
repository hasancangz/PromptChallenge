# PromptChallenge

**An AI-powered backend debugging challenge platform built with ASP.NET Core.**

PromptChallenge is a backend-focused learning platform where developers are challenged to identify and analyze bugs in AI-generated ASP.NET Core code scenarios.

Users select a technology category and difficulty level, receive a realistic buggy code scenario, identify potential issues, and submit their findings for AI-powered evaluation.

The goal is to simulate real-world backend debugging experiences rather than provide predefined programming exercises.

## Overview

PromptChallenge aims to improve developers' debugging, code analysis, and backend engineering skills through dynamically generated programming challenges.

Each challenge contains intentionally introduced bugs distributed across realistic backend code scenarios.

Users analyze the generated code, identify potential issues, and submit their findings. An AI-powered evaluation system then assesses their answers against the expected issues.

## Key Features

- **AI-Powered Challenge Generation:** Generate realistic buggy ASP.NET Core code scenarios using Google's Gemini API.
- **Dynamic Difficulty Levels:** Customize challenges according to selected categories and difficulty levels.
- **Bug Identification:** Analyze generated backend code and submit identified issues.
- **AI-Based Evaluation:** Evaluate submitted bug reports using AI.
- **Email Verification:** Pending registration workflow with email confirmation.
- **JWT Authentication:** Secure authentication using ASP.NET Core Identity and JWT.
- **Refresh Token Management:** Separate refresh token and session management.
- **Cookie-Based Authentication:** Manage authentication-related information through HTTP cookies.
- **Session Management:** Maintain independent authentication sessions.
- **Rate Limiting:** Protect API endpoints against excessive requests.
- **Automated Testing:** Unit and integration testing for critical application components.

## Architecture

PromptChallenge follows a layered architecture that separates domain entities, persistence operations, business logic, and API responsibilities.

### Solution Structure

| Project | Responsibility |
|---|---|
| Domain | Core domain entities and business models |
| Persistence | Database access and Entity Framework Core configuration |
| Services | Business logic, application services, and external integrations |
| Presentation | API presentation and HTTP-related components |
| PromptChallenge | Main application entry point |
| PromptChallengeTest | Automated tests |

### Authentication Architecture

Authentication is one of the main architectural components of PromptChallenge.

The system combines ASP.NET Core Identity, JWT authentication, refresh token management, and session-based authentication.

#### 1. Pending Registration

Instead of immediately creating a permanent user account, PromptChallenge uses a `PendingRegistration` mechanism.

The registration workflow separates registration initiation from actual account creation.

**Registration Flow:**

1. The user submits registration information.
2. The system checks whether the username or email address already exists.
3. Existing pending registrations are also checked.
4. A previous pending registration associated with the same email can be replaced.
5. A new `PendingRegistration` record is created.
6. The password hash and verification information are stored.
7. An expiration period is assigned to the pending registration.
8. A verification email is sent through `SendEmailForConfirm`.
9. The user completes the registration process through email verification.

This approach ensures that permanent user account creation is separated from the initial registration request.

#### 2. Refresh Token & Session Management

PromptChallenge uses two separate entities to manage refresh tokens and authentication sessions:

- `RefreshToken`
- `RefreshTokenSession`

These entities have separate responsibilities and are maintained in different database tables.

**RefreshTokenSession**

Represents an individual authentication session.

Each session is identified by a unique `Guid` SessionId.

**RefreshToken**

Represents a refresh token associated with an authentication session.

Refresh token records are managed independently rather than being stored directly on the user entity.

This separation provides a clearer structure for managing multiple authentication sessions and refresh token lifecycles.

#### 3. Cookie-Based Authentication

PromptChallenge uses HTTP cookies to transport authentication-related information.

The session identifier and refresh token are handled separately.

The authentication flow uses:

- **SessionId:** A unique Guid identifying the authentication session.
- **Refresh Token:** The credential used to obtain a new access token.

The backend validates these values against their corresponding database records.

| Value | Purpose |
|---|---|
| SessionId | Identifies the authentication session |
| Refresh Token | Used for access token renewal |
| Token Hash | Used to locate and validate stored refresh token records |

Refresh tokens are stored using hashed values rather than storing their original raw values.

This design separates session identification from refresh token validation.

#### 4. Token Lifecycle

The authentication system includes:

- JWT access token generation.
- Refresh token generation.
- Refresh token rotation.
- Refresh token revocation.
- Session management.
- Logout functionality.

The separation between refresh token records and session records provides the foundation for managing authentication sessions independently.

## AI Integration

PromptChallenge integrates Google's Gemini API for two primary purposes.

### Challenge Generation

Gemini generates realistic ASP.NET Core backend code scenarios containing intentionally introduced bugs.

Challenges can cover different technologies, categories, and difficulty levels.

The generated scenarios are designed to resemble practical backend development problems rather than simple syntax mistakes.

### AI-Based Evaluation

After analyzing a challenge, users submit the bugs they have identified.

The evaluation system uses AI to assess the submitted findings against the expected issues associated with the generated challenge.

This allows the platform to provide a dynamic debugging experience.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| ASP.NET Core | Backend application framework |
| .NET 10 | Runtime and development platform |
| Entity Framework Core | ORM and database operations |
| SQL Server | Relational database |
| ASP.NET Core Identity | User and identity management |
| JWT | Access token authentication |
| Google Gemini API | AI-powered generation and evaluation |
| xUnit | Automated testing |
| Moq | Dependency mocking |

## Testing

PromptChallenge includes a dedicated test project.

Testing focuses on validating application behavior, business logic, authentication workflows, and critical application operations.

### Testing Technologies

- xUnit
- Moq
- ASP.NET Core testing infrastructure

### Authentication Test Scenarios

The authentication test suite covers important scenarios such as:

- Successful login.
- Invalid credentials.
- Refresh token validation.
- Expired refresh tokens.
- Revoked refresh tokens.
- Refresh token reuse.
- Logout and session revocation.
- Cookie-related authentication behavior.

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- Google Gemini API key

### Installation

Clone the repository:

```bash
git clone https://github.com/hasancangz/PromptChallenge.git
```

Navigate to the project directory:

```bash
cd PromptChallenge
```

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run tests:

```bash
dotnet test
```

### Configuration

Before running the application, configure the required application settings.

The application requires configuration for:

- SQL Server connection string.
- JWT configuration and signing secret.
- Google Gemini API key.
- Email service configuration.

Use local configuration files or environment variables to provide these values.

**Never commit API keys, passwords, JWT secrets, connection strings, or other sensitive configuration values to the repository.**

### Running the Application

Select the appropriate startup project in Visual Studio.

Configure the required application settings and database connection before running the application.

## Project Status

PromptChallenge is a personal backend engineering project under active development.

The project focuses on exploring backend architecture, authentication systems, database design, automated testing, and practical AI integration.

## Author

**Hasan Can**

Computer Engineering Student | Backend Development

GitHub: [@hasancangz](https://github.com/hasancangz)

---

*Built to explore backend engineering, software architecture, authentication systems, automated testing, and practical AI integration.*
