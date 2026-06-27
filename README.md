# Cyber Security Awareness Bot

## PROG6221 – Part 3 Project

Student Name:mahapa kosias khwinana 
Module:PROG6221 – Programming 2A  
Project:Cyber Security Awareness Bot  
Programming Language:C#  

---

# Project Overview

The Cyber Security Awareness Bot is a Windows Forms desktop application designed to educate users about cybersecurity through an interactive chatbot. The application provides cybersecurity advice, allows users to manage security-related tasks, reminds users of important activities, and tests their knowledge using a multiple-choice cybersecurity quiz.

The application demonstrates object-oriented programming principles, GUI development, data management, and MySQL database connectivity.

---

# Project Objectives

The objectives of this project are to:

- Increase user awareness of cybersecurity threats.
- Provide cybersecurity advice through an intelligent chatbot.
- Help users manage cybersecurity tasks.
- Remind users of important cybersecurity activities.
- Test users' cybersecurity knowledge.
- Store task information using a MySQL database.

---

# Features

## Cybersecurity Chatbot

The chatbot can answer questions about:

- Password Security
- Phishing
- Malware
- Online Scams
- Public Wi-Fi
- Privacy
- Safe Browsing

The chatbot provides friendly and informative responses based on user input.

---

## User Memory

The chatbot remembers user information, such as the user's name, to create a more personalised experience.

Example:

```
Hello James!
Welcome back!
```

---

## Sentiment Detection

The chatbot detects simple emotions including:

- Happy
- Sad
- Worried
- Angry
- Frustrated

It responds with encouraging cybersecurity advice based on the user's mood.

---

## Cybersecurity Task Manager

Users can:

- Add tasks
- Delete tasks
- Mark tasks as completed
- Set reminder dates

Example tasks include:

- Change Password
- Enable Two-Factor Authentication
- Update Antivirus
- Backup Important Files

---

## Reminder System

The application checks reminder dates and notifies the user when tasks are due.

Example:

```
Reminder:
Update your antivirus today.
```

---

## Cybersecurity Quiz

The application includes a cybersecurity quiz containing multiple-choice questions.

Topics include:

- Password Security
- Phishing
- Malware
- Social Engineering
- Public Wi-Fi
- Email Security
- Safe Downloads
- Antivirus Software
- Online Privacy
- Two-Factor Authentication

Features include:

- Start Quiz
- Submit Answers
- Automatic Scoring
- Final Results
- Feedback Message

---

## Activity Log

The application records important events including:

- User Questions
- Bot Responses
- Tasks Added
- Tasks Deleted
- Tasks Completed

---

## MySQL Database

The application connects to MySQL and stores task information permanently.

Current database functionality includes:

- Save Tasks
- Store Reminder Dates
- Store Completion Status

---

# Technologies Used

- C#
- Windows Forms (WinForms)
- .NET
- Visual Studio 2022
- MySQL Server
- MySQL Workbench
- MySql.Data NuGet Package

---

# Project Structure

```
CyberSecurityBotGUI
│
├── Models
│   ├── CyberTask.cs
│   └── QuizQuestion.cs
│
├── Services
│   ├── Chatbot.cs
│   ├── QuizService.cs
│   ├── DatabaseHelper.cs
│   ├── AudioPlayer.cs
│   ├── ActivityLogger.cs
│   └── UserMemory.cs
│
├── Resources
│
├── SQL
│   └── CyberSecurityBotDB.sql
│
├── MainForm.cs
├── MainForm.Designer.cs
├── Program.cs
└── README.md
```

---

# Database Setup

Create the database:

```sql
CREATE DATABASE CyberSecurityBotDB;
```

Select the database:

```sql
USE CyberSecurityBotDB;
```

Create the Tasks table:

```sql
CREATE TABLE Tasks
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(255),
    Description TEXT,
    ReminderDate DATETIME,
    Completed BOOLEAN DEFAULT FALSE
);
```


#Connection String

 MY_PASSWORD FOR MySQL root password:ROOR1234.

---

# How to Run the Project

1. Open the solution in Visual Studio 2026.
2. Restore NuGet packages.
3. Install the **MySql.Data** package if required.
4. Ensure MySQL Server is running.
5. Create the database and Tasks table.
6. Update the connection string.
7. Build the solution.
8. Press **F5** to run the application.

---

#  Testing

The following functionality was tested:

- Chatbot responses
- User memory
- Sentiment detection
- Task management
- Reminder notifications
- Cybersecurity quiz
- MySQL database connection
- Saving tasks to the database

---

# Future Improvements

Future enhancements could include:

- Voice recognition
- Text-to-speech chatbot
- Password strength checker
- AI-powered chatbot responses
- Email reminder notifications
- Dark mode
- User login system
- Quiz score history
- Dashboard and analytics

---

# References

Microsoft. (2024). *Windows Forms Documentation.*  
https://learn.microsoft.com/

Microsoft. (2024). *C# Programming Guide.*  
https://learn.microsoft.com/dotnet/csharp/

Oracle. (2024). *MySQL Documentation.*  
https://dev.mysql.com/doc/

OWASP Foundation. (2024). *OWASP Top 10.*  
https://owasp.org/

---

#  Author

Mahapa josias khwinana

Module:PROG6221

Project:Cyber Security Awareness Bot

Year:2026

---

# License

This software was developed for academic purposes as part of the PROG6221 Programming assignment.
.
