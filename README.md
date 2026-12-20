# Travel Agency Manager

**CPE 317 Visual Programming – Final Project**
C# · Windows Forms · .NET 8 · SQLite (`Microsoft.Data.Sqlite`)

A desktop program for a travel agency: staff manage customers, destinations and tour packages,
create bookings, record payments and see reports.
The code only uses what we studied in the course (Weeks 1–13).

---

## 1. How to run

1. Open `TravelAgency.sln` in **Visual Studio 2022** (workload: *.NET desktop development*).
2. Press **F5**. The first time, Visual Studio downloads the NuGet package `Microsoft.Data.Sqlite` (internet needed once).
3. The program creates `TravelAgency.db` next to the `.exe` (`bin\Debug\net8.0-windows\`) and fills it with demo data.

| Username | Password | Role |
|---|---|---|
| `admin` | `admin123` | Admin – can do everything |
| `agent` | `agent123` | Agent – no Users menu, packages are view only, cannot delete bookings |

To start again with fresh demo data: close the program and delete `TravelAgency.db`.
To look inside the database: open `TravelAgency.db` with **DB Browser for SQLite**.

---

## 2. Project structure

```
TravelAgency/
├── Program.cs        Creates the database, shows Login, then the Main window
├── Models/           One class per table (only properties) + ReportItem (Name, Value)
├── Data/
│     Db.cs                  static class: GetConnection + CREATE TABLE (Week 11)
│     DemoData.cs            fills the empty database with examples
│     CustomerRepository …   one class per table: GetAll / Add / Update / Delete
│     ReportRepository       COUNT / SUM with ExecuteScalar for the dashboard and reports
├── Images/           login.png, banner.png: pictures of the Login and Dashboard
├── Helpers/
│     Session.cs     who is logged in (static class, like AppData in Week 7)
│     ChartHelper.cs draws the bar chart with e.Graphics (Week 11 graphics)
└── Forms/            8 windows (each = Form.cs code + Form.Designer.cs layout)
```

**Flow of one click:** Button click → validate → Repository method → SQL with `$parameters` → SQLite → `grid.DataSource = list`.
Same layering as the Week 11 lecture (Form → Handler → ADO.NET → Database).

---

## 3. Database (4 tables)

| Table | Main columns | Relations / rules |
|---|---|---|
| Users | Username UNIQUE, PasswordHash, FullName, Role (Admin or Agent), IsActive | |
| Customers | FullName, Phone, Email, PassportNo UNIQUE, Nationality, DateOfBirth | |
| Packages | Name, City, StartDate, Days CHECK 1–60, Price > 0, Seats > 0, IsActive | |
| Bookings | CustomerId, PackageId, UserId, BookingDate, Persons > 0, TotalPrice, Paid >= 0, Method, Status | FK → Customers, Packages, Users |

`PRAGMA foreign_keys = ON` is run on every connection, so SQLite blocks deleting a customer, package or user that is used in a booking.

To show a name instead of an id (e.g. the customer name in the bookings grid) we do **not** use JOIN
(not in the course): the repository reads the rows, then asks `SELECT FullName ... WHERE Id = $id` with `ExecuteScalar`.

---

## 4. Modules

| Module | What it does |
|---|---|
| Login | Username + password (SHA-256), 3 wrong tries → program closes, show/hide password |
| Dashboard | 4 cards (COUNT/SUM), packages of the next 30 days (BETWEEN), revenue chart, clock (Timer) |
| Customers | CRUD, search (LIKE), validation with ErrorProvider, passport must be unique |
| Packages | CRUD (admin only), city, seats left |
| Bookings | Create with first payment, seat check, total price, status filter, change status. ComboBox bound to a List (DisplayMember / ValueMember) |
| Payments | Opened with `new PaymentsForm(bookingId)`; amount ≤ balance; **transaction**: Paid + amount and fully paid → Confirmed |
| Reports | Revenue of last 6 months, sales by package, bookings by status: grid + bar chart + total |
| Users (admin) | CRUD, roles, cannot delete or demote yourself |

---
## 5. Course features used

| Week | Feature in this project |
|---|---|
| 2–3 | Controls, events, `MessageBox`, `MessageBoxButtons.YesNo` |
| 5 | Classes, properties, constructors (`PaymentsForm(int bookingId)`), `this.` |
| 6 | Validation: `string.IsNullOrWhiteSpace`, `Length`, `Contains("@")`, `ErrorProvider`, try / catch |
| 7 | Several forms, `ShowDialog`, `DialogResult`, static class to share data (`Session`) |
| 9 | MenuStrip, StatusStrip, Timer, GroupBox, RadioButton, NumericUpDown, DateTimePicker |
| 10–11 | SQLite, `using var con`, parameters, `ExecuteReader / ExecuteScalar / ExecuteNonQuery`, FK, CHECK, transaction (Commit / Rollback), DataGridView + `SelectionChanged`, Paint / `e.Graphics` chart |
| 13 | Password hashing with SHA-256 (project checklist) |


