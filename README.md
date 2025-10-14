# 📰 NewMag — Newspaper & Magazine Circulation Management System

**NewMag** is a Windows desktop application built with **C# (WinForms)** that helps newspaper and magazine distributors manage subscriptions, inventory, customers, vendors and reporting. It was developed as an academic BCA project and focuses on delivering a simple, reliable tool for day-to-day circulation operations.

---

## 📌 Project Info

- **Project Title:** NEWMAG — Newspaper & Magazine Circulation Management System  
- **Type:** Academic Project (BCA)  
- **Developer:** BCA Student — Karan Raikar  
- **Institution:** Shivaji BCA Degree College, Baad, Karwar  
- **University:** Karnatak University, Dharwad  
- **Course:** Bachelor of Computer Applications (BCA)  
- **Submission Year:** 2017  
- **Version:** 1.0.0 (Stable Release)  
- **Platform:** Windows (WinForms / .NET Framework)  
- **Status:** Completed (Academic)

---

## ✨ Overview

NewMag centralizes the core tasks of circulation businesses:

- Subscription and billing management  
- Inventory tracking (magazines & newspapers)  
- Customer & vendor records  
- Basic reporting (sales, wastage, inventory)  

It favors clarity and usability so non-technical staff can operate it with minimal training.

---

## 🚀 Key Features

- **User Management** — registration, login, profile and session handling.  
- **Magazine Management** — full CRUD, language & category tagging, inventory, sold/wastage tracking.  
- **Newspaper Management** — full CRUD, sales/wastage tracking, quick search & filters.  
- **Customer Management** — contact details, subscription start dates, history.  
- **Vendor Management** — vendor contact, payment tracking, start date.  
- **Database** — SQLite for portability; EF Core for data access (app auto-creates DB on first run).  
- **Validation** — email, mobile, username/password and quantity checks.

---

## 🛠️ Tech Stack

- **Language:** C#  
- **UI:** WinForms (.NET Framework)  
- **ORM / Data Access:** Entity Framework Core (SQLite)  
- **IDE:** Visual Studio 2017 
- **Version Control:** Git & GitHub

> Note: The project was originally built targeting .NET Framework (WinForms). If you plan to modernize, consider porting to .NET 6/8 and WinForms/.NET Core tooling.

---

## 📁 System Requirements

**Hardware**
- CPU: Intel Pentium or equivalent  
- RAM: 1 GB minimum (2 GB recommended)  
- Disk space: ~250 MB  

**Software**
- Windows 7 or later (Win10 recommended)  
- .NET Framework 4.x (installed with Windows or via Visual Studio)  
- Visual Studio 2017 to build from source

---

## ⚙️ Installation

### Option A — From Git (recommended)
```bash
git clone https://github.com/KaranRaikarK95/NewMag.git
cd NewMag/NewMag.WinApp
dotnet restore
dotnet build -c Release
dotnet run
```

### Option B — Visual Studio
1. Download or clone the repository.  
2. Open `NewMag.WinApp.sln` in Visual Studio.  
3. Restore NuGet packages if prompted.  
4. Build solution (`Ctrl+Shift+B`) and run (`F5` or `Ctrl+F5`).

### Option C — ZIP / Pre-built EXE
- Extract the ZIP and run the included `NewMag.WinApp.exe` from the `publish` folder (if present).

---

## 🔑 Default Credentials

> Use these only for the first run — change immediately after login.

```
Username: admin
Password: admin123
```

---

## 🧭 Quick Usage

**Login / Register**
- New users: Register with name, email, mobile, username and password.  
- Existing users: Login using credentials.

**Main Dashboard**
- Access modules: `Magazines`, `Newspapers`, `Customers`, `Vendors`.

**Typical Magazine flow**
1. Navigate → Magazines  
2. Add details (language, type, quantity, sold, wastage)  
3. Save / Update / Delete with confirmation

*(Similar flows exist for Newspapers, Customers and Vendors.)*

---

## 🗄️ Database

- SQLite database file (`newmag.db`) is created automatically in the application directory on first run.  
- Tables: `Users`, `Magazines`, `Newspapers`, `Customers`, `Vendors`.

---

## 🩺 Troubleshooting

**App won’t start / missing DLL**
- Install Visual C++ Redistributable from Microsoft.

**Cannot find or access database**
- Ensure the app has write permission to its folder; delete `newmag.db` to let the app recreate it.

**Validation / Login issues**
- Verify input formats (email, 10-digit mobile, username length) and default credentials.

**Build errors**
- Confirm correct .NET Framework version and that NuGet packages are restored.

---

## 🔐 Security Notes & Recommendations

_Current academic implementation may store passwords in plaintext._ For production:
1. Hash passwords with a strong algorithm (bcrypt / Argon2).  
2. Use encrypted database storage or a secure server DB (SQL Server with encryption).  
3. Add role-based access control (Admin / Operator / Viewer).  
4. Add audit logging and session timeouts.

---

## ⚙️ Build & Deployment

**Publish (example using dotnet publish for self-contained installer)**:
```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ./publish
```

For installers, consider WiX, Inno Setup or Advanced Installer.

---

## 🧾 Contribution

Contributions are welcome — follow standard GitHub workflow:

1. Fork the repo  
2. Create a branch: `git checkout -b feature/your-feature`  
3. Commit changes: `git commit -m "Describe your change"`  
4. Push and open a Pull Request

---

## 📜 License

This project is licensed under the **MIT License**. See `LICENSE` for details.

---

## 🧑‍💻 Credits & Contact

**Developer:** Karan Raikar  
**Email:** raikark0@gmail.com  
**LinkedIn:** https://www.linkedin.com/in/karan-raikar-955410183  
**GitHub:** https://github.com/KaranRaikarK95

---

## 📅 Project History & Notes

- **Academic Year:** 2014–2017 (BCA final project)  
- **Initial release:** 2016–2017 (v1.0.0)  
- **Last updated (README):** 2017 (academic submission)
