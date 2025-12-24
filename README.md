# HR Management System

An ASP.NET Web Forms application for managing Human Resources in a university setting.

## Features

### Multiple Login Dashboards
- **HR Staff Login** (`login.aspx`) - Main administrative dashboard
  - Username: `admin`
  - Password: `1234`
  - Access to comprehensive HR management features

- **HR Employee Login** (`HREmployeeLogin.aspx`) - HR department employees
  - Manage leave requests
  - Process payroll
  - Handle deductions

- **Dean/Vice-dean/President Login** (`DeanLogin.aspx`) - Leadership dashboard
  - Approve/reject unpaid leaves
  - Approve/reject annual leaves
  - Evaluate employee performance

- **Academic Employee Login** (`EmployeeLogin.aspx`) - Regular employees
  - View personal information
  - Check attendance records
  - View performance data
  - Apply for various leave types
  - View payroll information

## Dashboard Features

### HR Staff Dashboard
- View all employee profiles
- Department statistics
- Rejected medical leaves
- Yesterday's attendance records
- Winter semester performance
- Remove holiday attendance records
- Remove resigned employee deductions
- Initiate today's attendance
- Update employee attendance
- Add official holidays
- Remove unattended day-off records
- Remove approved leave attendance records
- Replace employees
- Update employment status

### HR Employee Dashboard
- Manage leave requests (approve/reject)
- Add hours deductions
- Add days deductions (annual/unpaid)
- Add unpaid leave deductions
- Generate monthly payroll

### Dean Dashboard
- Approve/reject unpaid leaves
- Approve/reject annual leaves
- Evaluate employees

### Employee Dashboard
- View personal profile
- View attendance records
- View performance data
- View payroll information
- View deductions
- Apply for leaves (Annual, Accidental, Medical, Unpaid, Compensation)
- Check leave status

## Technology Stack
- ASP.NET Web Forms
- C#
- SQL Server (LocalDB)
- Entity Framework

## Database
- Database Name: `University_HR_ManagementSystem_69`
- Connection: LocalDB with Integrated Security

## Getting Started

1. Clone the repository
2. Open the solution in Visual Studio
3. Ensure SQL Server LocalDB is installed
4. Restore the database (if needed)
5. Build and run the project

## Project Structure
```
m3/
├── Dashboard.aspx          # HR Staff Dashboard
├── HREmployeeDashboard.aspx # HR Employee Dashboard
├── DeanDashboard.aspx      # Dean/Vice-dean/President Dashboard
├── EmployeeDashboard.aspx   # Academic Employee Dashboard
├── login.aspx              # HR Staff Login
├── HREmployeeLogin.aspx    # HR Employee Login
├── DeanLogin.aspx          # Dean Login
├── EmployeeLogin.aspx      # Employee Login
└── Web.config              # Configuration file
```

## Notes
- The HR Staff login uses hardcoded credentials (admin/1234)
- Other logins authenticate against the Employee table in the database
- Each dashboard has role-based access control

