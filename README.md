# 🏥 SmartClinic System

A scalable clinic management backend system built using ASP.NET Core 8 and Clean Architecture principles.  
The system is designed to manage medical workflows efficiently while ensuring clean code, separation of concerns, and maintainability.

---

## 🚀 Features

- 👤 Patient Management (CRUD operations)
- 👨‍⚕️ Doctor Management
- 📅 Appointment Scheduling System
- 🩺 Diagnosis Tracking
- 💊 Prescription Management
- 💳 Payment Handling
- 🔐 Secure Authentication & Authorization (JWT + ASP.NET Identity)
- 🤖 AI-Powered Medical Features:
  - Smart Prescription Summarization
  - Retrieval-Augmented Generation (RAG) on patient history
  - Daily Reminder Agent

---

## 🧱 Architecture

This project follows Clean Architecture, ensuring separation between core business logic and external dependencies.

Layers:

- Domain → Core entities & business rules  
- Application → Use cases & business logic  
- Infrastructure → Database, external services (AI, etc.)  
- API → REST API endpoints  
- MVC → Optional UI layer  

---

## 🛠️ Tech Stack

- ASP.NET Core 8
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- JWT Authentication
- AutoMapper
- FluentValidation
- Swagger (API Documentation)

---

## 🔐 Authentication

- JWT-based authentication  
- Role-based authorization  
- Integrated with ASP.NET Identity  

---

## 📊 Background Processing

- AI-powered features using Claude API  
- Daily automated tasks (reminders & analysis)

---

## 📂 Project Struc
SmartClinicSystem
│
├── SmartClinic.API
├── SmartClinic.Application
├── SmartClinic.Domain
├── SmartClinic.Infrastructure
└── SmartClinic.MVC
:::writing{variant=“standard” id=“54322”}

▶️ Getting Started

1. Clone the repository
2. Configure your SQL Server connection string in appsettings.json
3. Run database migrations
4. Run the API project

⸻

📬 API Documentation

Swagger UI is available at:https://localhost:{port}/swagger
💡 Why This Project?

This project demonstrates:

* Real-world backend architecture
* Secure authentication & authorization
* Integration with AI services
* Scalable and maintainable code structure

⸻

👨‍💻 Author

Yousef Ayman Salama Mohamed
Backend Developer (.NET)
:::
