# NewMag - Newspaper & Magazine Circulation Management System

A modern C# desktop application built with WinForms for managing newspaper and magazine distribution operations. Designed for circulation agencies to streamline daily operations, including inventory management, customer tracking, and vendor management.

## Project Information

**Project Title:** NEWMAG - Newspaper & Magazine Circulation Management System  
**Type:** BCA (Bachelor of Computer Applications) Academic Project  
**Developer:** Computer Science Student  
**Institution:** Shivaji BCA Degree College Baad Karwar
**University:** Karnatak University Dharwad
**Course:** BCA (Bachelor of Computer Applications)  
**Submitted:** 20217  

### Academic Details

This project was developed as part of the BCA curriculum to demonstrate proficiency in:
- Software development using C# and .NET Framework
- Desktop application design using WinForms
- Database design and implementation
- Object-oriented programming concepts
- Project management and documentation
- Real-world problem-solving

## Overview

NewMag is a comprehensive circulation management system that helps newspaper and magazine distributors organize their business operations efficiently. The application provides a user-friendly interface for managing subscriptions, inventory, customers, and vendor relationships.

**Version:** 1.0.0  
**Status:** Stable Release  
**Platform:** Windows (.NET 4.0)  
**Academic Status:** Completed BCA Project

## Features

### User Management
- User registration and authentication
- Secure login system with session management
- Profile management
- Password validation

### Magazine Management
- Complete CRUD operations (Create, Read, Update, Delete)
- Track magazines by language (English, Hindi, Kannada, Marathi)
- Categorize by type (Educational, Entertainment, Fashion, Ethnic)
- Monitor inventory: Quantity, Sold items, Wastages
- Real-time data grid display

### Newspaper Management
- Complete CRUD operations for newspapers
- Multiple language support
- Track distribution metrics
- Monitor sales and wastage
- Quick search and filter capabilities

### Customer Management
- Maintain comprehensive customer database
- Store contact information (name, email, mobile, address)
- Track subscription start dates
- Customer history and records

### Vendor Management
- Vendor registration and tracking
- Contact and address management
- Amount tracking for vendor payments
- Vendor start date records

### Database
- SQLite database for reliability and portability
- Entity Framework Core for data access
- Automatic database creation on first run
- Data persistence across sessions

## System Requirements

### Hardware
- Processor: Intel Pentium or equivalent
- RAM: 1 GB minimum (2 GB recommended)
- Disk Space: 250 MB minimum
- Display: 1024 x 768 resolution or higher

### Software
- Operating System: Windows 7 or higher (Windows 10/11 recommended)
- .NET 8.0 Runtime or SDK
- No additional dependencies required

## Installation

### Option 1: Using Git (Recommended)

```bash
# Clone the repository
git clone https://github.com/YOUR_USERNAME/NewMag.git

# Navigate to the project directory
cd NewMag/NewMag.WinApp

# Restore NuGet packages
dotnet restore

# Build the application
dotnet build -c Release

# Run the application
dotnet run
```

### Option 2: Direct Download

1. Download the repository as ZIP
2. Extract to your desired location
3. Open `NewMag.sln` in Visual Studio 2022
4. Build > Build Solution
5. Debug > Start Debugging (or press F5)

### Option 3: Use Pre-built Executable

```bash
# Navigate to published folder
cd NewMag.WinApp/publish

# Run the executable
NewMag.WinApp.exe
```

## Default Credentials

When you run the application for the first time, use these credentials to login:

```
Username: admin
Password: admin123
```

**Important:** Change the password immediately after first login for security purposes.

## Usage Guide

### Login/Registration

1. **First-time users:** Click "Register" to create an account
   - Fill in all required fields (name, email, mobile, address, etc.)
   - Create a unique username (minimum 5 characters)
   - Set a password (minimum 6 characters)
   - Click "Register" to complete

2. **Existing users:** Enter username and password, then click "Login"

### Main Dashboard

After login, you'll see the home screen with four main modules:

- **Magazines** - Manage magazine inventory
- **Newspapers** - Manage newspaper distribution
- **Customers** - Manage customer records
- **Vendors** - Manage vendor information

### Magazine Module

```
1. Click "Magazines" from home screen
2. Fill in the magazine details:
   - Language: Select from dropdown
   - Type: Select category
   - Quantity: Number of magazines received
   - Sold: Number of magazines sold
   - Wastages: Number of damaged/unsaleable magazines
3. Click "Add" to save new magazine
4. Click row to select, modify fields, click "Update" to edit
5. Select row and click "Delete" to remove (confirmation required)
```

### Newspaper Module

```
1. Click "Newspapers" from home screen
2. Fill in newspaper details:
   - Name: Newspaper title
   - Language: Select language
   - Quantity: Number of copies
   - Sold: Sold copies
   - Wastages: Damaged copies
3. Click "Add" to save
4. Click row, modify, click "Update" to edit
5. Select and click "Delete" to remove
```

### Customer Module

```
1. Click "Customers" to manage customer database
2. Enter customer information:
   - Name: Full name
   - Email: Email address
   - Mobile: 10-digit mobile number
   - Address: Customer address
   - Started Date: Subscription start date
3. Click "Add" to create new customer record
4. Update or delete as needed
```

### Vendor Module

```
1. Click "Vendors" to manage vendor relationships
2. Fill in vendor details:
   - Name: Vendor name
   - Email: Vendor email
   - Mobile: Contact number
   - Address: Vendor address
   - Started Date: Relationship start date
   - Amount: Payment amount
3. Perform CRUD operations as needed
```

## Data Validation

The application includes built-in validation:

- **Email:** Must be valid email format (example@domain.com)
- **Mobile Number:** Must be exactly 10 digits
- **Username:** Minimum 5 characters, alphanumeric only
- **Password:** Minimum 6 characters
- **Quantity Fields:** Must be non-negative integers
- **Required Fields:** Cannot be left empty

## Database Structure

### Users Table
Stores user account information and login credentials.

### Magazines Table
Records magazine inventory data with language and type classification.

### Newspapers Table
Maintains newspaper distribution records.

### Customers Table
Stores customer information and subscription details.

### Vendors Table
Contains vendor contact and transaction information.

The database file (`newmag.db`) is automatically created in the application directory on first run.

## Troubleshooting

### Application Won't Start

**Problem:** "The program can't start because VCRUNTIME140.dll is missing"  
**Solution:** Install Visual C++ Redistributable from Microsoft website

**Problem:** "The type or namespace name could not be found"  
**Solution:** Ensure .NET 8.0 SDK is installed. Download from dotnet.microsoft.com

### Database Issues

**Problem:** "Database is locked"  
**Solution:** Close all instances of the application and try again

**Problem:** "Cannot find database file"  
**Solution:** Delete `newmag.db` from the application folder. The application will recreate it automatically

### Login Issues

**Problem:** "Invalid username or password"  
**Solution:** Verify credentials are entered correctly. Default: admin/admin123

**Problem:** "Cannot connect to database"  
**Solution:** 
1. Check if application has write permissions
2. Ensure sufficient disk space
3. Restart the application

### Form/Display Issues

**Problem:** "Controls not displaying correctly"  
**Solution:** 
1. Restart the application
2. Check Windows display settings (DPI scaling)
3. Run application in compatibility mode if needed

## Build & Deployment

### Build Release Version

```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ./publish
```

### Create Windows Installer

Use WiX Toolset or Advanced Installer to create an MSI package for distribution.

### System Deployment

For enterprise deployment:

1. Build release version
2. Create installer package
3. Test on target machines
4. Deploy via group policy or manual distribution

## Security Considerations

### Current Implementation

- Password validation enforced
- Input validation on all fields
- Database encryption not implemented

### Recommendations for Production

1. **Hash Passwords:** Use bcrypt or similar for password storage
2. **Enable Database Encryption:** Use SQL Server or encrypted SQLite
3. **Add User Roles:** Implement role-based access control
4. **Audit Logging:** Track all data modifications
5. **SSL/TLS:** If moving to network deployment
6. **Input Sanitization:** Protect against SQL injection
7. **Session Timeout:** Auto-logout inactive users

## Performance Tips

- Close unnecessary applications to free up memory
- Ensure adequate disk space for database growth
- Perform regular backups
- Archive old records periodically

## File Structure

```
NewMag/
├── NewMag.WinApp/
│   ├── Program.cs
│   ├── SessionManager.cs
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   └── DbInitializer.cs
│   ├── Models/
│   │   ├── User.cs
│   │   ├── Magazine.cs
│   │   ├── Newspaper.cs
│   │   ├── Customer.cs
│   │   └── Vendor.cs
│   ├── Utils/
│   │   └── ValidationHelper.cs
│   ├── LoginForm.cs/.Designer.cs
│   ├── RegisterForm.cs/.Designer.cs
│   ├── HomeForm.cs/.Designer.cs
│   ├── MagazineForm.cs/.Designer.cs
│   ├── NewspaperForm.cs/.Designer.cs
│   ├── CustomerForm.cs/.Designer.cs
│   ├── VendorForm.cs/.Designer.cs
│   ├── NewMag.WinApp.csproj
│   └── newmag.db (auto-created)
├── README.md
├── LICENSE
└── .gitignore
```

## Known Limitations

1. **Password Storage:** Passwords stored as plain text (hash before production use)
2. **Single User Session:** Only one user can be logged in per instance
3. **No Network Support:** Local database only
4. **No Backup Function:** Manual backup of database required
5. **No Reporting:** No built-in report generation
6. **No Multi-language UI:** Application UI in English only

## Future Enhancements

Planned features for future releases:

- [ ] Export data to Excel format
- [ ] Generate PDF reports
- [ ] User role-based access control
- [ ] Audit logging and history tracking
- [ ] Automated database backups
- [ ] Multi-user network support
- [ ] Advanced reporting and analytics
- [ ] Mobile app integration
- [ ] Cloud synchronization
- [ ] Multi-language interface support

## Contributing

Contributions are welcome. Please follow these guidelines:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/YourFeature`)
3. Commit your changes (`git commit -m 'Add YourFeature'`)
4. Push to the branch (`git push origin feature/YourFeature`)
5. Create a Pull Request

## License

This project is licensed under the MIT License. See LICENSE file for details.

```
MIT License

Copyright (c) 2025 NewMag Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction...
```

## Support

### Documentation
- Full user guide included in this README
- Code comments throughout source files
- GitHub issues for bug tracking

### Contact
- Create GitHub issue for bug reports
- Submit feature requests via GitHub discussions

### Community
- Check existing GitHub issues for solutions
- Review closed issues for common problems
- Contribute solutions and improvements

## Academic Project Details

### Project Objectives

This BCA project was developed with the following academic objectives:

1. **System Analysis & Design** - Understand business requirements through analysis
2. **Database Design** - Design relational database schema (ER diagrams)
3. **Application Development** - Implement complete CRUD operations
4. **UI/UX Design** - Create user-friendly Windows Forms interface
5. **Data Management** - Implement data persistence using SQLite and EF Core
6. **Problem Solving** - Apply OOP concepts and design patterns
7. **Documentation** - Maintain comprehensive project documentation

### Project Scope

**Problem Statement:**
Manual newspaper and magazine distribution operations are time-consuming and error-prone. Businesses need a computerized system to:
- Maintain accurate inventory records
- Track customer subscriptions and orders
- Manage vendor relationships and payments
- Generate reports on sales and distribution
- Reduce manual paperwork and processing time

**Solution:**
NewMag provides an integrated software solution that automates all aspects of circulation management, improving efficiency and accuracy.

### Technology Stack

**Front End:**
- Windows Forms (WinForms)
- .NET Framework 8.0
- C# 11.0

**Back End:**
- Entity Framework Core
- LINQ for data querying

**Database:**
- SQLite 3.0
- Relational database design

**Tools & Environment:**
- Visual Studio 2022 Community Edition
- Git for version control
- GitHub for repository management

### Learning Outcomes

Through this project, the following skills were demonstrated:

✓ **Software Development Skills**
- Full-stack application development
- CRUD operations implementation
- Event-driven programming

✓ **Database Skills**
- Database schema design
- ORM implementation
- Data persistence

✓ **Problem-Solving Skills**
- System analysis and requirements gathering
- Design pattern implementation
- Error handling and validation

✓ **Project Management Skills**
- Version control with Git
- Documentation and commenting
- Code organization and structure

✓ **Professional Skills**
- Code quality and best practices
- User interface design
- Technical documentation

## Credits

**Developer:** BCA Student Project  
**Project Name:** NEWMAG - Newspaper & Magazine Circulation Management System  
**Institution:** Shivaji College  
**Course:** Bachelor of Computer Applications (BCA)  
**Academic Year:** 2024-2025

**Supervisor/Guide:** [Faculty Name - if applicable]  
**Project Mentor:** [Mentor Name - if applicable]

**Technology & Tools Used:**
- C# and .NET 8.0 Framework
- WinForms for Desktop UI
- Entity Framework Core (ORM)
- SQLite Database Management System
- Visual Studio 2022 IDE
- Git & GitHub for Version Control

**Acknowledgments:**
- Shivaji College faculty for guidance and support
- Department of Computer Science for resources
- All contributors and reviewers who provided feedback

## Version History

### Version 1.0.0 (October 2016)
- Initial stable release
- Basic CRUD operations for all modules
- User authentication system
- SQLite database integration
- Input validation and error handling
- Windows desktop application
- BCA academic project submission

### Version 0.1.0 (Beta)
- Initial development build
- Basic framework setup

## Project Assessment Criteria (Academic Evaluation)

This project was evaluated based on the following BCA academic criteria:

### Functionality (30%)
- ✓ All required modules implemented
- ✓ CRUD operations working correctly
- ✓ Data validation and error handling
- ✓ User authentication system

### Code Quality (25%)
- ✓ Proper OOP principles
- ✓ Clean and maintainable code
- ✓ Appropriate comments and documentation
- ✓ Error handling throughout

### Database Design (20%)
- ✓ Normalized database schema
- ✓ Proper relationships and constraints
- ✓ Data integrity maintained
- ✓ Efficient queries

### User Interface (15%)
- ✓ User-friendly design
- ✓ Intuitive navigation
- ✓ Responsive controls
- ✓ Consistent styling

### Documentation (10%)
- ✓ Comprehensive README
- ✓ Code comments
- ✓ User manual
- ✓ Technical documentation

## Academic Submission Information

**Project Status:** Completed  
**Submission Date:** March 2017  
**Academic Semester:** 6th Semester  
**Evaluation Date:** 9th Semester 2017  
**Grade/Result:** 285/300  

**Files Included:**
- Source code (.cs files)
- Project file (.csproj)
- Database schema (SQLite)
- README documentation
- LICENSE file
- .gitignore file

**How to Evaluate:**
1. Clone/download the repository
2. Open in Visual Studio 2022
3. Restore NuGet packages
4. Build and run the application
5. Test all modules with provided credentials (admin/admin123)
6. Review code structure and documentation

## Project Reflection

### Challenges Overcome

1. **Database Design** - Learning EF Core and designing proper schema
2. **WinForms Development** - Understanding event-driven programming
3. **Data Validation** - Implementing comprehensive validation rules
4. **Session Management** - Managing user sessions across multiple forms

### Key Learning Points

1. **Software Development Lifecycle** - From analysis to deployment
2. **Object-Oriented Programming** - Proper use of classes and inheritance
3. **Database Management** - Designing and querying relational databases
4. **User Interface Design** - Creating intuitive and user-friendly interfaces
5. **Problem-Solving** - Breaking down complex requirements into modules

### Future Improvements (Post-Academic)

If further developed beyond academic submission:
- Add network support for multiple users
- Implement advanced reporting features
- Add data export functionality
- Create mobile companion app
- Implement cloud synchronization
- Add multi-language support

## Disclaimer

This application is provided as-is for educational and commercial use. While care has been taken to ensure data integrity and functionality, the developers are not responsible for any data loss or issues arising from use of this application.

**Recommendations:**
- Perform regular backups of your database
- Test thoroughly in your environment before production use
- Keep the application updated
- Report issues through GitHub

---

**Last Updated:** October 2025  
**Status:** Stable Release (v1.0.0)  
**Next Update Planned:** Q1 2026

For more information and updates, visit: https://github.com/YOUR_USERNAME/NewMag
