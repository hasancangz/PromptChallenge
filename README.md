# PromptChallenge

**An AI-powered backend debugging challenge platform built with ASP.NET Core.**

PromptChallenge is a backend-focused learning platform where developers are challenged to identify and analyze bugs in AI-generated ASP.NET Core code scenarios.

Users select a technology category and difficulty level, receive a realistic buggy code scenario, identify potential issues, and submit their findings for AI-powered evaluation.

## Overview

The main goal of PromptChallenge is to help developers improve their debugging, code analysis, and backend engineering skills through realistic programming scenarios.

Instead of solving predefined exercises, users work with dynamically generated code containing intentionally introduced bugs.

## Key Features

- **AI-Powered Challenge Generation:** Generate realistic buggy ASP.NET Core code scenarios using Google's Gemini API.
- **Dynamic Difficulty Levels:** Customize challenges according to selected difficulty.
- **Bug Identification:** Analyze generated code and submit identified bugs.
- **AI-Based Evaluation:** Evaluate submitted bug reports using AI.
- **Authentication:** User authentication with ASP.NET Core Identity and JWT.
- **Refresh Token Management:** Refresh token rotation and session management.
- **Session Management:** Manage authentication sessions independently.
- **Rate Limiting:** Protect API endpoints against excessive requests.
- **Automated Testing:** Unit testing and application-level testing.

## Architecture

The solution follows a layered architecture with separated responsibilities.

| Project | Responsibility |
|---|---|
| Domain | Core domain entities and business models |
| Persistence | Database access and Entity Framework Core configuration |
| Services | Business logic, application services and integrations |
| Presentation | API presentation layer and HTTP-related components |
| PromptChallenge | Main application entry point |
| PromptChallengeTest | Automated tests |

## Technology Stack

- C#
- ASP.NET Core
- .NET 10
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- Gemini API
- xUnit
- Moq

## Authentication

The authentication system includes:

- User registration and login
- JWT-based authentication
- Refresh token rotation
- Refresh token revocation
- Session-based token management
- Logout functionality

The system separates refresh token records from user entities and maintains individual authentication sessions.

## AI Integration

PromptChallenge integrates Google's Gemini API for two main purposes:

1. Generating realistic backend debugging scenarios.
2. Evaluating user-submitted bug reports.

The generated challenges are designed to simulate real-world backend development problems rather than simple syntax exercises.

## Testing

The project includes a dedicated test project.

Testing focuses on application behavior, service logic, authentication flows, and critical business operations.

Testing technologies:
- xUnit
- Moq
- ASP.NET Core testing infrastructure

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- A Google Gemini API key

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

Before running the application, configure the required settings.

You will need to provide:

- SQL Server connection string
- JWT configuration and signing secret
- Gemini API key

Use your local configuration or environment variables.

**Never commit API keys, passwords, connection strings, or other sensitive configuration values.**

### Running the Application

Select the appropriate startup project in Visual Studio and configure the required settings before running the application.

## Project Status

PromptChallenge is an actively developed personal backend engineering project.

## Author

**Hasan Can**

Computer Engineering Student | Backend Development

GitHub: [@hasancangz](https://github.com/hasancangz)

---

*Built to explore backend engineering, software architecture, authentication systems, automated testing, and practical AI integration.*
