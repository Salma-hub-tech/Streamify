# 🎬 Streamfy API

A modern **RESTful Web API** for a Netflix-like streaming platform built with **ASP.NET Core 9**, following **Clean Architecture**, **CQRS**, and **Domain-Driven Design (DDD)** principles.

The API provides secure authentication, subscription management, content management, payment processing with **Paymob**, and a scalable architecture suitable for real-world production applications.

---

# 🚀 Features

## Authentication

* User Registration
* User Login
* JWT Authentication
* Refresh Token
* Logout
* Email Confirmation
* Forgot Password
* Reset Password
* Email Verification

---

## Content Management

* Create Content
* Update Content
* Soft Delete Content
* Get All Content
* Get Content By Id
* Search Content

---

## Seasons & Episodes

* Create Seasons
* Update Seasons
* Delete Seasons
* Get Seasons by Content
* Episode Management

---

## Subscription Plans

* Browse Available Plans
* Subscribe to Plans
* Subscription Status Management

---

## Reviews

* Add Reviews
* Retrieve Reviews

---

## Payments

* Paymob Hosted Checkout Integration
* Payment Intention Creation
* Secure Webhook Processing
* Payment Verification
* Payment History

---

## Security

* JWT Authentication
* Role-Based Authorization
* Admin Policies
* Password Hashing
* Secure Email Verification
* Webhook HMAC Validation

---

# 🏗️ Architecture

The project follows **Clean Architecture** with clear separation of concerns.

```text
Streamfy.API
│
├── Controllers
├── Middlewares
├── Extensions
│
▼
Streamfy.Application
│
├── CQRS (Commands & Queries)
├── Validators
├── Behaviors
├── DTOs
├── Interfaces
│
▼
Streamfy.Domain
│
├── Entities
├── Enums
├── Common
│
▼
Streamfy.Infrastructure
│
├── Persistence
├── Repositories
├── Identity
├── Email Service
├── Payment Gateway (Paymob)
```

---

# 🛠️ Technologies Used

* ASP.NET Core 9
* C#
* Entity Framework Core
* SQL Server
* ASP.NET Identity
* JWT Authentication
* MediatR
* FluentValidation
* AutoMapper
* Clean Architecture
* CQRS Pattern
* Domain-Driven Design (DDD)
* Paymob Payment Gateway
* Swagger / OpenAPI
* Postman

---

# 📦 Packages

* MediatR
* FluentValidation
* Microsoft.AspNetCore.Identity
* Microsoft.EntityFrameworkCore.SqlServer
* Microsoft.EntityFrameworkCore.Tools
* Swashbuckle.AspNetCore

---

# 🔐 Authentication

The API uses **JWT Bearer Authentication**.

After login, include the access token in every protected request:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

---

# 💳 Payment Flow

The project integrates with **Paymob Hosted Checkout**.

Flow:

1. User subscribes to a plan.
2. Payment Intention is created.
3. Paymob Hosted Checkout is returned.
4. User completes payment.
5. Paymob sends a Webhook.
6. Payment is verified.
7. Subscription becomes Active.
8. Payment History is updated.

---

# 📚 API Documentation

Postman Collection

https://abdelazizsalma790-8787647.postman.co/workspace/Salma-Abdelaziz's-Workspace~72d7a3f9-5648-452f-86ea-e2535c4bc33b/collection/55993550-eeb3002c-71aa-4441-83df-d4e0fa32da2d?action=share&creator=55993550&active-environment=55993550-863a030c-3274-40f1-a74f-1e9bea199161
---

# 📂 Project Structure

```text
Streamfy
│
├── Streamfy.API
├── Streamfy.Application
├── Streamfy.Domain
└── Streamfy.Infrastructure
```

---

# ▶️ Getting Started

## Clone the repository

```bash
git clone https://github.com/yourusername/Streamfy.git
```

## Navigate to the project

```bash
cd Streamfy
```

## Restore packages

```bash
dotnet restore
```

## Update the database

```bash
dotnet ef database update
```

## Run the project

```bash
dotnet run
```

---

# 📌 API Highlights

* Clean Architecture
* CQRS with MediatR
* Repository Pattern
* Entity Framework Core
* JWT Authentication
* Role-Based Authorization
* Email Confirmation
* Password Reset
* Paymob Integration
* Payment History
* Soft Delete
* Global Exception Handling
* Request Logging Middleware
* Performance Middleware
* FluentValidation Pipeline

---

# 📈 Future Improvements

* Watchlist
* Favorites
* Recommendations
* Trending Content
* Ratings
* User Profiles
* Streaming Progress
* Background Jobs
* Caching with Redis
* Docker Support
* CI/CD Pipeline

---

# 👩‍💻 Author

**Salma Abdelaziz**

Backend Developer (.NET)

