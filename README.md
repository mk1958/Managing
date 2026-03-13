# Management System Web API

## Overview

The **Management System Web API** is a backend application built using **ASP.NET Core Web API** and **Entity Framework Core** with **SQL Server** as the database.

This project provides RESTful APIs to manage users, projects, tasks, and other organizational data. The APIs are tested using **Swagger UI**, which allows easy interaction with all endpoints.

The system demonstrates how a real-world backend application manages data using a layered architecture.

---

## Technologies Used

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* Swagger (API Testing)
* C#

---

## Project Architecture

Client (Swagger / Frontend)
↓
ASP.NET Core Web API Controllers
↓
Entity Framework Core (ORM)
↓
SQL Server Database

---

## Modules Implemented

### Users

Manages system users and their details such as name, email, password, and role.

### Projects

Stores project information including project name, description, start date, and end date.

### Tasks

Tracks tasks assigned to users under specific projects.

### Comments

Allows users to add comments to tasks.

### Attachments

Handles file attachments related to tasks.

### Notifications

Manages notifications sent to users within the system.

### Roles

Defines different roles assigned to users.

### Salaries

Stores employee salary information.

### Activity Logs

Tracks important system activities for monitoring purposes.

### Task Histories

Maintains a history of updates and changes made to tasks.

---

## API Operations

### GET

Retrieves data from the database.

Example:
GET /api/Users
GET /api/Projects
GET /api/Tasks

---

### POST

Creates new records in the database.

Example:
POST /api/Users
POST /api/Projects
POST /api/Tasks

---

### PUT

Updates existing records.

Example:
PUT /api/Users/{id}
PUT /api/Projects/{id}

---

### DELETE

Deletes records from the database.

Example:
DELETE /api/Users/{id}
DELETE /api/Tasks/{id}

---

## Testing the API

All APIs can be tested using **Swagger UI**.

After running the project, Swagger opens automatically:

[https://localhost:{port}/swagger](https://localhost:{port}/swagger)

Swagger allows you to:

* View all API endpoints
* Send requests
* Test responses

---

## Database

Database used: **SQL Server**

Tables included in this project:

* Users
* Projects
* Tasks
* Comments
* Attachments
* Notifications
* Roles
* Salaries
* ActivityLogs
* TaskHistories

Entity Framework Core is used to manage database operations.

---

## How to Run the Project

1. Clone the repository
2. Open the project in **Visual Studio 2022**
3. Configure SQL Server connection in **appsettings.json**
4. Run the project
5. Swagger UI will open automatically
6. Test APIs using Swagger

---

## Author

ASP.NET Core Web API Backend Project
