# 📘 Leave Management System (LMS) - Backend

## 🚀 Overview

This project is a **Leave Management System (LMS)** built using **.NET Core Web API** and **Dapper**.
It allows employees to apply for leave and managers to approve/reject requests with proper validation and balance management.
Assumptions:
* Single role per user (Employee or Manager)
* Leave is calculated in full days (no half-day or hourly leaves)
* Leave balance is updated immediately upon application and approval, and refunded on rejection.
* Mangers can view all leave requests with filters but cannot edit them except for status updates.
* Normal users cannot view or modify other users' leave requests and only have access to their own leave history and balance.
---

## 🏗️ Tech Stack

* **.NET Core Web API**
* **Dapper ORM**
* **SQL Server**
* **Swagger (API Testing)**

---

## 📂 Project Structure

```
LMS/
│
├── Controllers/
├── Service/
├── Repo/
├── DbScript/
├── Dto/
├── appsettings.json
└── Program.cs
```

---

## 🗄️ Database Design
Kindly find the SQL scripts in the `DbScript` folder for creating tables, adding foreign keys, and seeding data.
### Tables:

* `user` → Stores employee & manager details
* `leave_type` → Sick, Casual, Earned
* `leave_status` → Pending, Approved, Rejected
* `user_leave` → Leave applications
* `user_leave_balance` → Leave balances

---

## 🌱 Seed Data

### Leave Types

* Sick
* Casual
* Earned

### Leave Status

* Pending
* Approved
* Rejected

### Users

* Employee → John Employee
* Manager → Alice Manager

---

## ⚙️ Setup Instructions

### 1️⃣ Clone Repository

```bash
git clone <your-repo-url>
cd LMS
```

---

### 2️⃣ Configure Database

Update `appsettings.json`:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YourServerName;Initial Catalog=lmsdb;User Id=username;Password=your_password;TrustServerCertificate=True;Integrated Security=True;"
  }
```

---

### 3️⃣ Run SQL Scripts

* Create tables
* Add foreign keys
* Seed data

---

### 4️⃣ Run Application

```bash
dotnet run
```

---

### 5️⃣ Swagger URL

```
https://localhost:<port>/swagger
```

---

## 📌 Features

### 👨‍💼 Employee

* Apply for leave
* View own leave requests

### 👩‍💼 Manager

* View all leave requests
* Filter by:

  * Status
  * Leave Type
  * Date Range
* Approve / Reject leave
* Add comments

---

## 🔒 Business Rules

### ✅ Leave Application

* Cannot apply for **backdated leave**
* Cannot apply for **overlapping leave**
* Must have **sufficient leave balance**

---

### ✅ Leave Approval

* Only **Pending** requests can be processed
* On **Rejection → balance is refunded**

---

## 🔁 API Endpoints

### 🟢 Apply Leave

```
POST /api/leave/apply
```

---

### 🔵 Get Employee Leaves - Can be used by both Employee (to view own leaves) and Manager (to view specific employee's leaves)

```
GET /api/leave/user/{userId}
```

---

### 🟡 Manager - Update Status

```
PUT /api/leave/update-status
```

---

### 🟣 Manager - Get All Leaves (with filters)

```
POST /api/leave/all
```

---

## 📥 Sample Request

```json
{
  "userId": 1,
  "leaveTypeId": 1,
  "startDate": "2026-03-25",
  "endDate": "2026-03-27",
  "reason": "Medical leave"
}
```

---

## 🧠 Key Concepts Implemented

* ✅ Clean Architecture (Controller → Service → Repository)
* ✅ Dapper for high performance
* ✅ SQL Joins & Filtering
* ✅ Transaction Handling
* ✅ Input Validation
* ✅ Business Logic Enforcement

---

---

## 👨‍💻 Author

Aditya Gangopadhyay

---
