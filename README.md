# API Documentation — ASP.NET Core Web API

**Building, documenting, and exploring modern RESTful APIs with ASP.NET Core.**

Welcome to my API Documentation project! This repository is part of my continuous journey as a Backend Developer, exploring how to build, structure, document, test, and maintain reliable APIs using modern .NET technologies.

The goal of this project is not just to create API endpoints, but to demonstrate practical backend development skills and make APIs easier for developers to understand, explore, test, and integrate into their applications.

## About the Project

This project explores the development and documentation of ASP.NET Core Web APIs, with a focus on clean API design, developer experience, maintainability, and effective documentation.

One of the key features is the integration of two API documentation experiences:

- **Scalar** — A modern, interactive API reference interface that allows developers to explore endpoints, inspect request and response structures, and test API operations.
- **Swagger UI** — An interactive API documentation interface that provides another familiar way to explore and test available endpoints.

By supporting both tools, the project demonstrates how API documentation can be made accessible to developers with different preferences and workflows.

## Key Features and Technical Highlights

- **ASP.NET Core Web API:** Building HTTP-based APIs using the ASP.NET Core framework.
- **Interactive API Documentation:** Integrating Scalar and Swagger UI to provide multiple ways to explore and test API endpoints.
- **OpenAPI Integration:** Generating an OpenAPI specification that describes API endpoints and their operations.
- **Organized Application Structure:** Separating service registration and HTTP pipeline configuration to keep the application startup code maintainable.
- **Dependency Injection:** Using the built-in .NET dependency injection container to manage application services.
- **HTTP Endpoint Testing:** Exploring API requests and responses using `.http` files directly from Visual Studio Code.
- **Backend Development Practices:** Applying concepts such as routing, controllers, HTTP methods, request handling, and response status codes.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming language |
| ASP.NET Core | Web API development |
| .NET | Application framework |
| OpenAPI | API specification and documentation |
| Scalar | Interactive API reference |
| Swagger UI | API exploration and testing |
| Visual Studio Code | Development environment |
| HTTP files | Sending and testing API requests |

## API Documentation Interfaces

This project provides two documentation interfaces for exploring the API.

### 1. Scalar

Scalar provides a modern API reference experience where developers can explore available endpoints, inspect API operations, and send requests.

**Local development URL:**

`https://localhost:<port>/scalar`

### 2. Swagger UI

Swagger UI provides an alternative interactive interface for exploring the API specification and testing endpoints.

**Local development URL:**

`https://localhost:<port>/swagger`

*Note: Replace `<port>` with the HTTPS port configured for your local application.*

## Getting Started

Follow these steps to run the project locally.

### Prerequisites

Make sure you have the following installed:

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Visual Studio Code](https://code.visualstudio.com/) or Visual Studio
- Git

### Clone the Repository

```bash
git clone https://github.com/superkingsely/api-documentation.git
```

### Navigate to the Project

```bash
cd api-documentation
```

### Restore Dependencies

```bash
dotnet restore
```

### Run the Application

Navigate to the API project directory and run:

```bash
dotnet run
```

Open the Scalar or Swagger UI URL shown above using the port displayed in your terminal.

## What This Project Demonstrates

Through this project, I am strengthening my practical understanding of:

- Designing and building RESTful APIs with ASP.NET Core.
- Generating and exposing OpenAPI documentation.
- Integrating multiple API documentation interfaces.
- Organizing application startup and configuration.
- Managing dependencies through built-in dependency injection.
- Testing API endpoints and understanding HTTP request/response behaviour.
- Writing backend code with maintainability and developer experience in mind.

I believe a good API should not only work correctly; it should also be understandable, predictable, easy to test, and straightforward for other developers to integrate.

This project reflects that philosophy.

## Future Improvements

This repository is an evolving backend learning and implementation project. Areas I intend to explore and improve include:

- JWT authentication and authorization documentation.
- Request validation and consistent API response structures.
- Global exception handling and structured logging.
- API versioning.
- Better endpoint descriptions and request/response examples.
- Production-ready API configuration and security practices.
- Automated testing and deployment workflows.

## About Me

I'm **Onwumelu Chijioke Kingsley**, a Full-Stack Developer with experience building backend applications and web solutions using the .NET and JavaScript ecosystems.

My backend interests include ASP.NET Core Web API, C#, Entity Framework Core, RESTful API design, database integration, authentication, application architecture, and building maintainable software systems.

I'm passionate about writing practical, reliable software and continuously improving the way I design and deliver applications.

**I'm open to backend engineering opportunities, full-stack development roles, freelance projects, and collaborations.**

## Let's Connect

If you're a recruiter, hiring manager, business owner, or developer looking for someone to contribute to your next project, I'd be happy to connect.

- **Phone:** +234 802 969 6733
- **Email:** [superkingsely@gmail.com](mailto:superkingsely@gmail.com)
- **LinkedIn:** [Connect with me](https://www.linkedin.com/in/onwumelu-chijioke/)
- **GitHub:** [@superkingsely](https://github.com/superkingsely)

---

**Thanks for visiting this repository!**

If you find the project interesting, feel free to explore the code, share feedback, or reach out for collaboration.

*Building better APIs, one feature at a time.*