# Digital Notice Board

## Project Overview

Digital Notice Board is a desktop application developed using C# Windows Forms. It is designed to help administrators create and manage announcements and display them on classroom screens.

The project aims to make announcement sharing easier, faster, and more organized.

## Project Objectives

- Provide a digital platform for managing announcements.
- Reduce the use of paper-based notices.
- Allow administrators to create and view announcements.
- Display announcements on classroom screens.
- Improve communication within the institution.

## Current Features

### Completed: Frontend & User Interface

- **Admin Login:** Login interface for the administrator.
- **Admin Dashboard:** Main dashboard with navigation buttons.
- **Create Announcement:** Interface to enter an announcement title and message.
- **View Announcements:** Interface designed to display announcements.
- **Classroom Display:** Interface designed to show announcements to classroom users.
- **Form Navigation:** Navigation between the application forms.
- **Basic UI Testing:** Forms, buttons, and navigation tested.

**Note:** Announcement publishing currently displays a success message and clears the input fields. Database storage and network delivery have not yet been implemented.

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.7.2
- Visual Studio 2026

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
│   ├── frmAnnouncement.cs
│   ├── frmViewAnnouncements.cs
│   ├── frmClassroomDisplay.cs
│   ├── DigitalNoticeBoard.csproj
│   └── Properties/
│
├── Networking/
│
├── DigitalNoticeBoard.slnx
├── .gitignore
└── README.md
```

## Pending Work

The following parts are assigned to team members and are not yet completed:

- TCP Client-Server communication for sending announcements to classroom displays.
- Handling multiple classroom clients and network errors.
- SQL Server database integration.
- ADO.NET connectivity and announcement CRUD operations.
- Integration of the frontend, networking, and database components.

## Project Status

The frontend user interface has been completed and uploaded to GitHub.

Networking and database development are still pending. This README will be updated as the remaining project components are completed.
