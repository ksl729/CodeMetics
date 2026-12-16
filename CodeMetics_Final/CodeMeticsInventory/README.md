# CodeMetics Inventory System (converted from LibraryObject)

This Windows Forms project replaces the LibraryObject example with the tables and fields in `CodeMetics_DB`.

## Included source files

- `Models.cs` — Category, Product, Employee, and InventoryTransaction classes.
- `DatabaseManager.cs` — SQL Server connection, category/product reads, product create/update/delete, employee authentication, and stock adjustments.
- `LoginForm.cs` — employee login behavior.
- `LoginForm.Designer.cs` — visual layout for the login form.
- `InventoryForm.cs` — inventory behavior, search, add/update/delete, stock-in and stock-out.
- `InventoryForm.Designer.cs` — visual layout for the inventory form.
- `Program.cs` — starts the login form.

## Database setup

1. Open `CodeMetics_DB.sql` in SQL Server Management Studio.
2. Execute the script to create and seed the `CodeMetics_DB` database.
3. In `DatabaseManager.cs`, check the `Server` part of `_connectionString`. It currently retains the SQL Express server name from the supplied LibraryObject project:
   `IO126-1\\SQLEXPRESS`
4. If your SQL Server instance has a different name, replace only that server value. The database name must remain `CodeMetics_DB`.
5. Build and run the project.

## Seeded test login

The supplied SQL seed script hashes `TempPass123!` for each seeded employee. For initial testing, use one of these usernames:

- `gblanco`
- `tsoprano`
- `wwhite`
- `jrabbit`
- `mtyson`

Password: `TempPass123!`

These are demonstration credentials from the supplied seed script. Replace them with secure application-generated password hashes before using real employee accounts. The current login verification intentionally matches the SHA2_256 hash format in that SQL seed script so the seeded accounts can be tested.

## Important notes about the supplied database design

The supplied SQL script contains these four tables: `categories`, `employees`, `products`, and `inventory_transactions`.

It does **not** currently define separate `Locations` or `StockOnHand` tables. The C# `Product.BinLocation` property maps to `products.bin_location`, and `Product.Quantity` maps to `products.quantity`. This supports one quantity and one bin location per product in the current schema; it does not represent separate quantities for the same product at multiple named locations. If your instructor expects true Storefront/Warehouse stock balances, the database schema will need additional `locations` and `stock_on_hand` tables and related repository code.

The database also has no `orders` table. Product deletion is protected when a product is referenced by `inventory_transactions`, because that foreign key blocks deletion. That is not the same as checking an order reference. If the final project needs a real order-reference rule, the database needs an orders/order-details relationship or another agreed reference source.

## Current application scope

This is a converted starting point that connects the existing LibraryObject WinForms project to the actual CodeMetics schema. It provides employee login, product listing/search, product create/update/delete, and stock adjustments that write to `inventory_transactions`.

It does not yet include the full dashboard, location management, or inventory reports. Those can be added after this project is confirmed to connect and run against the team's database.
