# ShopEase — Role-Based E-Commerce Security & Authentication System (OOP2 Lab 09)






A Windows Forms desktop application and companion SQL Injection demonstration built for **CSC 2210: Object Oriented Programming 2 (Lab 09)** at AIUB (**Student ID: `25-63875-3`**). The system implements secure user registration, SHA-256 password hashing, role-based access control via runtime polymorphism (`SuperAdmin`, `ShopOwner`, and `Customer`), brute-force login lockout, and an interactive comparison between vulnerable string-concatenated SQL queries and safe parameterized queries.

> **Demonstration Video:** [Watch the Full Lab 09 Walkthrough on YouTube](https://youtu.be/5sLri6BdVvQ?si=UQnl_F6gMLlYczDY) 
---

## Table of Contents

- [Architecture & Project Structure](#architecture--project-structure)
- [Key Features & Functionalities](#key-features--functionalities)
- [Screenshots](#screenshots)
- [Database Schema & Seeded Accounts](#database-schema--seeded-accounts)
- [Getting Started](#getting-started)
- [SQL Injection Demonstration (`admin' --`)](#sql-injection-demonstration-admin---)
- [OOP & Security Design Highlights](#oop--security-design-highlights)

---

## Architecture & Project Structure

The Visual Studio solution (`Lab09_25-63875-3.sln`) is organized into two standalone projects backed by a shared `ShopEaseDB` SQL Server database:

```text
Lab09_25-63875-3/
├── Lab09_25-63875-3.sln              # Visual Studio 2022 Solution
├── Database/
│   └── ShopEaseDB.sql                # Schema, constraints, SHA-256 hashes & seed data
├── Lab09_ShopEase/                   # Main Role-Based WinForms Application
│   ├── App.config                    # Connection string -> (localdb)\MSSQLLocalDB
│   ├── Data/
│   │   ├── DbHelper.cs               # Centralized SqlConnection factory
│   │   └── UserRepository.cs         # Parameterized CRUD, LEFT JOIN login & duplicate checks
│   ├── Forms/
│   │   ├── LoginForm.cs              # Authentication, 3-attempt lockout & polymorphic redirect
│   │   ├── RegisterForm.cs           # ErrorProvider validation & role-based status assignment
│   │   ├── SuperAdminForm.cs         # User directory, keyword search, filters & Approve/Suspend
│   │   ├── ShopOwnerForm.cs          # Shop-scoped seller workspace
│   │   └── CustomerForm.cs           # Customer shopping workspace
│   ├── Models/
│   │   ├── User.cs                   # Abstract base class with abstract CreateDashboard()
│   │   └── RoleUsers.cs              # SuperAdmin, ShopOwner & Customer subclasses
│   ├── Security/
│   │   ├── PasswordHasher.cs         # One-way SHA-256 hex digest generator
│   │   └── Session.cs                # Static CurrentUser session state manager
│   └── Validation/
│       └── Validator.cs              # Input validation rules for forms
└── InjectionDemo/                    # Standalone SQL Injection Security Lab App
    ├── App.config                    # Connection string -> (localdb)\MSSQLLocalDB
    └── InjectionForm.cs              # Side-by-side Unsafe vs. Parameterized login testbed
```

---

## Key Features & Functionalities

### 1. Secure Registration (`RegisterForm`)
- **Real-Time Input Validation:** Uses WinForms `ErrorProvider` icons to flag empty fields, malformed email addresses, short passwords, and mismatched password confirmations before touching the database.
- **Duplicate Prevention:** Queries `UserRepository` to block duplicate `Username` or `Email` registrations with clear user feedback instead of database exceptions.
- **Role-Aware Onboarding:**
  - `Customer` accounts are created with `Status = 'Active'` and can log in immediately.
  - `ShopOwner` accounts create both a `Users` row and a linked `Shops` row inside a SQL transaction with `Status = 'Pending'` until approved by a Super Admin.

### 2. Authentication & Brute-Force Protection (`LoginForm`)
- **Cryptographic Hashing:** Hashes entered passwords with `SHA256` (`PasswordHasher.HashPassword`) and compares the 64-character hex digest against `dbo.Users.PasswordHash`.
- **Account Status Enforcement:** Blocks `Pending` and `Suspended` users from opening a dashboard and displays an explicit status notice.
- **3-Attempt Lockout:** Tracks consecutive failed login attempts and disables the **Login** button after **3 failed attempts** to mitigate brute-force guessing.
- **Clean Session Lifecycle:** Stores the authenticated polymorphic object in `Session.CurrentUser` and clears both session state and textboxes upon **Logout**.

### 3. Role-Based Dashboards via Polymorphism
- **Super Admin (`SuperAdminForm`):** Lists all registered accounts in a `DataGridView`, supports live keyword search plus `Role` and `Status` dropdown filters, and allows approving `Pending` shop owners or suspending accounts with confirmation dialogs.
- **Shop Owner (`ShopOwnerForm`):** Displays the logged-in owner's profile and linked shop details (`ShopId`, `ShopName`) loaded via `LEFT JOIN Shops`.
- **Customer (`CustomerForm`):** Displays the customer's personalized welcome header and storefront workspace.

### 4. SQL Injection Attack vs. Defense (`InjectionDemo`)
- **Unsafe Login Panel:** Constructs a query via raw string concatenation (`WHERE Username = '" + user + "' AND PasswordHash = '" + hash + "'`), allowing `admin' --` to bypass password verification.
- **Safe Parameterized Panel:** Uses `SqlCommand.Parameters.AddWithValue("@Username", ...)` so SQL Server treats `admin' --` strictly as literal text data.

---

## Screenshots

| Login & 3-Attempt Lockout | Registration & `ErrorProvider` |
| :---: | :---: |
| ![Login & 3-Attempt Lockout](<img width="477" height="537" alt="Screenshot 2026-12-17 231508" src="https://github.com/user-attachments/assets/be673ddf-7459-4672-b475-5562ff224506" />
) | ![Registration & ErrorProvider](<img width="502" height="615" alt="Screenshot 2026-12-17 231519" src="https://github.com/user-attachments/assets/986d9024-2d21-4ff4-8458-c2342436ca00" />
) |
| *Login screen showing failed attempt counter and options* | *Registration form with `ErrorProvider` icons and role selection* |

| Super Admin User Management | SQL Injection (`admin' --`) Comparison |
| :---: | :---: |
| ![Super Admin User Management](<img width="1046" height="661" alt="Screenshot 2026-12-17 231541" src="https://github.com/user-attachments/assets/a5297219-a0aa-4093-a623-fcb9921da87d" />
) | ![SQL Injection Comparison](<img width="720" height="465" alt="Screenshot 2026-12-17 231626" src="https://github.com/user-attachments/assets/9de9fac7-afa8-40f2-ac0f-f8785735d7d6" />
) |
| *User directory with Search, Role/Status filters, and Approve/Suspend* | *SQL Injection demo with `admin' --` payload and Unsafe/Safe actions* |

---

## Database Schema & Seeded Accounts

The `ShopEaseDB` database enforces integrity at the schema level using `UNIQUE` constraints (`UQ_Users_Username`, `UQ_Users_Email`) and `CHECK` constraints (`CK_Users_Role`, `CK_Users_Status`).

All pre-seeded accounts use the password **`1234`** (stored as SHA-256 hash `03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4`):

| Username | Full Name | Role | Status | Password | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `admin` | Platform Owner | `SuperAdmin` | `Active` | `1234` | Full user approval & moderation access |
| `karim` | Karim Uddin | `ShopOwner` | `Active` | `1234` | Owns **TechZone** (Dhaka) |
| `nasrin` | Nasrin Akter | `ShopOwner` | `Active` | `1234` | Owns **BookHouse** (Chattogram) |
| `tanvir` | Tanvir Hasan | `ShopOwner` | `Pending` | `1234` | Blocked at login until approved by `admin` |
| `rafi` | Rafi Ahmed | `Customer` | `Active` | `1234` | Standard active customer account |
| `sadia` | Sadia Islam | `Customer` | `Active` | `1234` | Standard active customer account |

---

## Getting Started

### Prerequisites
- **Visual Studio 2022** (with *.NET desktop development* workload, .NET Framework 4.8)
- **SQL Server Express LocalDB** (`(localdb)\MSSQLLocalDB`)
- **SQL Server Management Studio (SSMS)** (optional, for inspecting tables)

### Installation & Setup

1. **Start LocalDB in Command Prompt (`cmd`):**
   ```cmd
   sqllocaldb create MSSQLLocalDB
   sqllocaldb start MSSQLLocalDB
   ```

2. **Create and Seed `ShopEaseDB`:**
   - Open SQL Server Management Studio (or Visual Studio SQL Server Object Explorer) and connect to `(localdb)\MSSQLLocalDB`.
   - Open `Database/ShopEaseDB.sql` and execute the script.

3. **Open and Run the Solution:**
   - Open `Lab09_25-63875-3.sln` in Visual Studio 2022.
   - Verify `App.config` in both projects uses:
     ```xml
     <add name="ShopEaseDb"
          connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ShopEaseDB;Integrated Security=True;TrustServerCertificate=True;"
          providerName="System.Data.SqlClient" />
     ```
   - Set **`Lab09_ShopEase`** as the Startup Project and press **F5**.

---

## SQL Injection Demonstration (`admin' --`)

To test the security vulnerability lab:
1. Right-click **`InjectionDemo`** in Solution Explorer and select **Set as Startup Project**, then press **F5**.
2. In the **Unsafe Login** panel, enter:
   - **Username:** `admin' --`
   - **Password:** `anything`
   - **Result:** The single quote closes the SQL string early and `--` comments out the `PasswordHash` condition, bypassing authentication as `admin`.
3. Enter the exact same payload (`admin' --`) into the **Safe Parameterized Login** panel below it:
   - **Result:** `SqlParameter` binds the input as a literal value, neutralizing the injection and rejecting the login.

---

## OOP & Security Design Highlights

- **Runtime Polymorphism (`User.CreateDashboard()`):** `User` is an `abstract` base class declaring `public abstract Form CreateDashboard();`. `LoginForm` calls `Form dashboard = user.CreateDashboard();` without `if/else` or `switch` statements on `user.Role`.
- **Why `LEFT JOIN` in Login Queries:** `SuperAdmin` and `Customer` users do not own rows in `dbo.Shops`. Using `LEFT JOIN Shops s ON u.UserId = s.OwnerUserId` ensures all roles authenticate cleanly while returning `NULL` for `ShopId` and `ShopName` when no shop exists.
