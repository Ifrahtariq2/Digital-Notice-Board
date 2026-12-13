# Digital Notice Board

## Project Overview

Digital Notice Board is a desktop application developed using C# Windows Forms. It is designed to help administrators create and manage announcements and display them on classroom screens.

The project makes announcement sharing easier, faster, and more organized through database management and network communication.

## Project Objectives

- Provide a digital platform for managing announcements.
- Reduce the use of paper-based notices.
- Allow administrators to create and manage announcements.
- Display announcements on classroom screens.
- Improve communication within the institution.

## Current Features

### Completed: Frontend & User Interface

- **Admin Login:** Provides a login interface for administrators.
- **Admin Dashboard:** Provides access to the main application features.
- **Admin Management:** Allows Super Admins to manage admin accounts.
- **Create Announcement:** Allows administrators to create announcements.
- **View Announcements:** Displays saved announcements.
- **Classroom Display:** Shows announcements to classroom users.
- **Form Navigation:** Provides navigation between application forms.

### Completed: Database & ADO.NET

- **SQL Server Database:** Stores admin accounts and announcements.
- **Admin Authentication:** Verifies administrator login details.
- **Admin Management:** Supports adding, updating, viewing, and deactivating admin accounts.
- **Announcement Management:** Supports saving, retrieving, updating, and deleting announcements.
- **Database Connectivity:** Connects the application to SQL Server using ADO.NET.

### Completed: TCP Client-Server Networking

- **TCP Server:** Handles connections from classroom clients.
- **TCP Client:** Connects classroom displays to the server.
- **Announcement Broadcasting:** Sends announcements to connected classroom clients.
- **Multiple Clients:** Supports communication with multiple classroom displays.
- **Connection Handling:** Handles network connections and communication errors.

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.7.2
- Visual Studio 2026
- SQL Server
- ADO.NET
- TCP Client-Server Networking

## Team Members

| Member | Name | Roll Number | Assigned Responsibility |
|---|---|---|---|
| 1 | Ruhaab Maqsood | 24014119-021 | Frontend & UI Design |
| 2 | Ifrah Tariq | 24014119-053 | TCP Client-Server Networking |
| 3 | Eman Shakeel | 24014119-106 | SQL Server Database & ADO.NET |

## Project Structure

```text
Digital-Notice-Board/
│
├── Frontend-UI/
│   ├── frmAdminLogin.cs
│   ├── frmAdminDashboard.cs
│   ├── frmManageAdmins.cs
│   ├── frmAddAdmin.cs
│   ├── frmAnnouncement.cs
│   ├── frmViewAnnouncements.cs
│   ├── frmClassroomDisplay.cs
│   ├── DigitalNoticeBoard.csproj
│   └── Properties/
│
├── Networking/
│
├── Database/
│   └── DigitalNoticeBoard.Database/
│       ├── AdminRepository.cs
│       ├── AnnouncementRepository.cs
│       ├── DatabaseConnection.cs
│       └── InputValidator.cs
│
├── .gitignore
├── DigitalNoticeBoard.slnx
└── README.md
```

## Project Status

**Completed**

The Digital Notice Board project has been developed with frontend, database, and networking components integrated into one application. All team members have contributed according to their assigned responsibilities.

