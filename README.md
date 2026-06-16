# Nova Books — Online Bookstore

A full-featured online bookstore built with **ASP.NET Web Forms (C#)** and
**SQL Server**. Customers can browse a catalogue, read and write reviews, manage
a cart and wishlist, and check out; administrators get a seven-tab dashboard for
managing books, orders, inventory, users, and activity logs.

<p>
  <img alt="C#" src="https://img.shields.io/badge/C%23-.NET%20Framework%204.7.2-512BD4">
  <img alt="ASP.NET" src="https://img.shields.io/badge/ASP.NET-Web%20Forms-1572B6">
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927">
</p>

> The codebase ships with extensive, page-by-page documentation in
> [`docs/`](docs/README.md) — every page's markup and code-behind is explained
> line by line.

---

## Features

### Storefront
- **Catalogue** with genre filtering, keyword search, and sorting.
- **Book detail** pages with descriptions, average rating, and customer reviews.
- **Shopping cart** with quantity updates, line totals, and a running subtotal.
- **Checkout** that places an order **transactionally** (stock, order, order
  items, and payment are written together, or not at all).
- **Wishlist / book requests** — customers can request titles the store doesn't
  stock yet and get **notified** when they're added.
- **Accounts** — register, log in, edit profile, and view order history.
- **Password reset** via a security question (no email service required).

### Admin dashboard (Admin role only)
A single page with seven tabs:
**Overview** (KPIs, top sellers, monthly revenue) · **Books** · **Categories** ·
**Orders** · **Users** · **Activity logs** · **Book requests**.

---

## Tech stack

| Layer       | Technology                                                |
|-------------|-----------------------------------------------------------|
| Language    | C# (.NET Framework 4.7.2)                                  |
| Web         | ASP.NET Web Forms (`.aspx` + code-behind)                  |
| Data        | SQL Server LocalDB, accessed with `System.Data.SqlClient` |
| Auth        | Forms Authentication + PBKDF2-SHA256 password hashing      |
| Styling     | Hand-written CSS (`Styles/Site.css`)                       |

---

## Architecture

- **`App_Code/DataAccess.cs`** is the single gateway to the database. Every query
  is **parameterized** — there is no string-concatenated SQL anywhere.
- **`App_Code/Models.cs`** holds plain data classes (one per table / view) that
  pages read instead of raw `DataReader` columns.
- **`App_Code/Auth.cs`** contains `PasswordHasher` (PBKDF2-SHA256, 100,000
  iterations, per-secret random salt) and `CurrentUser` (session-backed identity:
  `IsLoggedIn`, `InRole`, `SignIn`, `SignOut`).
- Shared UI helpers (`HeaderNav`, `NavMenu`, `NotificationWidget`) render
  login-state-aware navigation across every page.

### Security highlights
- Passwords **and** security answers are hashed with PBKDF2 — raw secrets are
  never stored.
- All SQL is parameterized (SQL-injection safe).
- User-supplied text is HTML-encoded before display (stored-XSS safe).
- Permissions are re-checked in server handlers, not just hidden in the UI.
- The post-login `returnUrl` only accepts **relative** paths (open-redirect safe).

---

## Getting started

### Prerequisites
- Windows with **Visual Studio 2019/2022** (the *ASP.NET and web development*
  workload).
- **SQL Server LocalDB** (installed with Visual Studio).

### 1. Clone and open
```bash
git clone https://github.com/<your-username>/bookstore-aspnet.git
```
Open `BookStore.sln` in Visual Studio.

### 2. Create the database
The repository does **not** include the binary `.mdf` file. Build it from the
scripts:

1. In Visual Studio open **View → SQL Server Object Explorer** and connect to
   `(localdb)\MSSQLLocalDB`.
2. Create a database named **`BookDB`** (its `.mdf` should live in the project's
   `App_Data` folder so the connection string resolves it via `|DataDirectory|`).
3. Run [`Database/schema.sql`](Database/schema.sql) — creates all tables and
   seeds roles + categories.
4. Run [`Database/seed-books.sql`](Database/seed-books.sql) — loads ~37 real
   titles with cover art.

The connection string lives in [`Web.config`](Web.config) and uses
`|DataDirectory|\BookDB.mdf`; adjust it if your database lives elsewhere.

### 3. Run
Press **F5**. The app opens at the home page.

### 4. Become an admin
Register an account, then promote it (run in the `BookDB` query window):
```sql
UPDATE Users
SET RoleId = (SELECT RoleId FROM Roles WHERE RoleName = 'Admin')
WHERE Email = 'you@example.com';
```
Sign out and back in — an **Admin** link appears in the nav.

---

## Project structure

```
BookStore.sln
BookStore.csproj
Web.config                 # app settings + connection string
Global.asax(.cs)           # application/session lifecycle hooks
Default.aspx               # home page

App_Code/
  DataAccess.cs            # all database access (parameterized)
  Models.cs                # data classes
  Auth.cs                  # PasswordHasher + CurrentUser

Pages/                     # storefront + admin pages (.aspx + code-behind)
  Books, BookDetail, Cart, Checkout, Account, Register,
  ForgotPassword, Logout, Contact, Wishlist, Notifications, Admin, About

Styles/Site.css            # site styling
Database/
  schema.sql               # full schema + lookup seed (run first)
  seed-books.sql           # catalogue data (run second)
docs/                      # line-by-line documentation, one file per page
```

---

## License

Released for portfolio and educational purposes.
