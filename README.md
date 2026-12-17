# 🎓 Quiz Management System

A database-driven **Quiz Management System** developed using C# Windows Forms and Microsoft SQL Server. The system provides an organized platform for managing students, questions, quizzes, quiz attempts, and results.

## 📌 Project Overview

The Quiz Management System is designed to simplify quiz administration and student assessment. It provides separate functionalities for administrators and students while maintaining records in a centralized SQL Server database.

## ✨ Features

### 👨‍💻 Admin Module
- Manage student records.
- Add, update, delete, and view questions.
- Create and manage quizzes.
- Assign questions to quizzes.
- View student attempts.
- Check quiz results and scores.

### 🎓 Student Module
- Student dashboard.
- View available quizzes.
- Attempt quizzes.
- Submit answers.
- View quiz results and scores.
- Track previous attempts.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application Development |
| Windows Forms | Graphical User Interface |
| Microsoft SQL Server | Database Management |
| SQL | Database Operations |
| Visual Studio | Development Environment |

## 🗄️ Database Structure

The project uses the following main tables:

- **ADMIN** – Stores administrator credentials.
- **STUDENT** – Stores student information.
- **QUESTION** – Stores questions and multiple-choice options.
- **QUIZ** – Stores quiz information.
- **QUIZ_QUESTION** – Associates questions with quizzes.
- **ATTEMPT** – Stores student quiz attempts and scores.
- **ANSWER** – Stores answers submitted by students.

## ⚙️ Database Features

The database includes:

- Primary and Foreign Keys.
- Constraints and data validation.
- SQL Stored Procedures.
- SQL Functions.
- Table-Valued Functions.
- Database relationships.
- Automated score calculation.

## 🚀 Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/mrohan04/QuizManagementSystem.git
```

### 2. Open the Project

- Open the cloned project folder.
- Open the solution file in Visual Studio.
- Restore any required dependencies.

### 3. Setup Database

- Open SQL Server Management Studio (SSMS).
- Open `QuizManagementSystem_script.sql`.
- Execute the SQL script.
- Verify that the database has been created successfully.

### 4. Configure Database Connection

Update the SQL Server connection string in the C# application according to your local SQL Server instance.

Example:

```csharp
string connectionString =
    @"Data Source=YOUR_SERVER;
      Initial Catalog=QuizManagementSystem;
      Integrated Security=True;
      TrustServerCertificate=True";
```

### 5. Run the Application

- Build the solution in Visual Studio.
- Run the project.
- Login to access the application.

## 📂 Repository Structure

```text
QuizManagementSystem/
│
├── Quiz Management System/
│   └── Application Source Files
│
├── QuizManagementSystem_script.sql
│
└── README.md
```

## 🎯 Project Objectives

- Simplify quiz and question management.
- Maintain student records efficiently.
- Automate quiz evaluation and score calculation.
- Store and retrieve quiz attempts.
- Practice database development and C# application integration.

## 👨‍🎓 Author

**Muhammad Rohan Faridi**

GitHub: [@mrohan04](https://github.com/mrohan04)

---

⭐ If you find this project useful, consider giving it a star!
