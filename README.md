# Employer & Insurance Management System

A full-stack web application that allows users to search for employers, manage and update their insurance plan details, and view change history through an integrated changelog system.  

This project leverages modern technologies across the stack for scalability, performance, and ease of use.

---

## 🚀 Features

- 🔍 **Employer Lookup** – Search and view employer details.  
- 📝 **Insurance Plan Updates** – Users can update their insurance information in real-time.  
- 📜 **Changelog Tracking** – MongoDB is used to store and display historical changes for auditing.  
- 🔐 **Secure Authentication** – Azure AD authentication ensures secure user access.  
- 💾 **Robust Database Layer** – Microsoft SQL Server as the primary data store for core application data.  
- 🎨 **Modern UI** – Built with [MudBlazor](https://mudblazor.com/) for a responsive, Material Design-inspired frontend.  

---

## 🛠️ Tech Stack

### Frontend
- [MudBlazor](https://mudblazor.com/)  
- Blazor Server (C#)  

### Backend
- C# / ASP.NET Core  
- RESTful APIs  

### Databases
- Microsoft SQL Server – main relational database  
- MongoDB – changelog and history tracking  

### Authentication & Cloud
- Azure AD – user authentication & identity management  
- Hosted on Azure  

---

## 📂 Project Structure

```plaintext
├── Client/               # Blazor frontend (MudBlazor components)
├── Server/               # ASP.NET Core backend
├── Models/               # Data models (C#, DTOs, etc.)
├── Data/                 # Database contexts (SQL Server + MongoDB)
├── Services/             # Business logic & integrations
└── README.md             # Project documentation
