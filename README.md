# Point of Sale (PoS)

A desktop Point of Sale (PoS) application built with C# Windows Forms (.NET 10) and integrated with a MySQL/MariaDB (XAMPP) database. This project is an assignment for the **Desktop Programming** subject taught by **Bu Sinta** and was created for assignment submission.

---

## Assignment Information

| Field | Details |
| :--- | :--- |
| Subject | Desktop Programming |
| Teacher | Bu Sinta |
| Purpose | Desktop Application Assignment Submission |

---

## Key Features

1. **Cashier Authentication (`LoginPage.cs`)**
   - Login using username and password verified against a BCrypt hash in the database.
   - Includes an application exit button with a confirmation dialog.

2. **Cashier Profile (`ProfileControl.cs`)**
   - Displays cashier information based on the signed-in account, including employee ID (`EMP-xxx`), full name, username, shift schedule (`07:00 - 14:00` for `daytime`, `14:00 - 21:00` for other shifts), and profile picture (`BLOB`) from the database.

3. **Catalog & Stock Management (`CatalogControl.cs`)**
   - Displays all menu items in card layouts (name, category, Rupiah price, and stock controls).
   - Supports adding new products through a modal input dialog and updating stock (`+`, `-`, or direct input) synchronized with the database.

4. **Transaction & Checkout (`TransactionControl.cs`)**
   - Selects menu items from the list with real-time stock availability validation.
   - Manages the shopping cart and calculates subtotal, 10% tax, and grand total.
   - Saves transactions to `header_transaction` and `detail_transaction` while deducting `menu` stock atomically using `MySqlTransaction`, then displays a payment receipt preview.

5. **Transaction History (`HistoryControl.cs`)**
   - Lists all transactions ordered from newest to oldest with transaction code (`TRX-yyyyMMdd-xxx`), timestamp, total payment, and cashier name.
   - Provides a `Receipt` button on each transaction row to view the purchase receipt details again.

6. **Sales Insights (`InsightsControl.cs`)**
   - Displays a line chart of customer transaction frequency over the last 7 days.
   - Displays a bar chart of the top 5 best-selling menu items over the last 1 month, rendered directly with `System.Drawing`.

---

## Technologies Used

- **Language & Framework:** C# with Windows Forms (`.NET 10` / `net10.0-windows`)
- **Database:** MySQL / MariaDB (XAMPP)
- **Libraries / NuGet Packages:**
  - `MySql.Data` (`26.7.0`)
  - `BCrypt.Net-Next` (`4.2.0`)

---

## Project Structure

```text
PoS/
├── PoS.slnx
├── README.md
└── PoS/
    ├── PoS.csproj
    ├── Program.cs
    ├── LoginPage.cs
    ├── DashboardPage.cs
    ├── ProfileControl.cs
    ├── CatalogControl.cs
    ├── TransactionControl.cs
    ├── HistoryControl.cs
    ├── InsightsControl.cs
    ├── Properties/
    └── images/
```

---

## Database Structure (`pos_db`)

The application uses a MySQL database named `pos_db` with four main tables:

| Table | Key Columns | Description |
| :--- | :--- | :--- |
| `cashier` | `id_cashier`, `profile_picture`, `cashier_name`, `username`, `password`, `shift` | Cashier accounts and profile data |
| `menu` | `id_menu`, `menu_name`, `category`, `price`, `stock` | Product list and available stock |
| `header_transaction` | `id_transaction`, `transaction_date`, `total_price`, `id_cashier` | Sales transaction headers |
| `detail_transaction` | `id_detail`, `id_transaction`, `id_menu`, `quantity`, `subtotal` | Itemized details per transaction |

---

## Prerequisites & How to Run

### Prerequisites
- Windows operating system
- .NET 10 SDK (or Visual Studio with the **.NET desktop development** workload)
- XAMPP (with the MySQL/MariaDB service active)

### Steps to Run
1. Open XAMPP Control Panel and start the **MySQL** module.
2. Create a MySQL database named `pos_db` along with the `cashier`, `menu`, `header_transaction`, and `detail_transaction` tables (as well as initial cashier and menu data).
3. Ensure the database connection configuration in `GetConnection()` inside `PoS/LoginPage.cs` matches your local MySQL settings:
   ```csharp
   server=localhost;database=pos_db;user=root;password=;
   ```
4. Run the application using either of the following methods:
   - **Visual Studio:** Open `PoS.slnx`, then press `F5` (Start Debugging).
   - **Terminal (.NET CLI):**
     ```powershell
     dotnet run --project PoS/PoS.csproj
     ```
