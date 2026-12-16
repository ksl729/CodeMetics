/* =====================================================
   CodeMetics_DB - SQL Server (T-SQL) version
   ===================================================== */

IF DB_ID('CodeMetics_DB') IS NULL
    CREATE DATABASE CodeMetics_DB;
GO

USE CodeMetics_DB;
GO

/* ---------- Drop tables if re-running (child tables first) ---------- */
IF OBJECT_ID('dbo.inventory_transactions', 'U') IS NOT NULL DROP TABLE dbo.inventory_transactions;
IF OBJECT_ID('dbo.products', 'U')               IS NOT NULL DROP TABLE dbo.products;
IF OBJECT_ID('dbo.employees', 'U')              IS NOT NULL DROP TABLE dbo.employees;
IF OBJECT_ID('dbo.categories', 'U')             IS NOT NULL DROP TABLE dbo.categories;
GO

/* =====================================================
   TABLE: categories
   ===================================================== */
CREATE TABLE dbo.categories (
    category_id          INT IDENTITY(1,1) NOT NULL,
    category_name        NVARCHAR(50)  NOT NULL,
    category_description NVARCHAR(250) NULL,
    category_image       NVARCHAR(255) NULL,
    is_active            BIT NOT NULL CONSTRAINT DF_categories_is_active DEFAULT 1,
    CONSTRAINT PK_categories PRIMARY KEY (category_id)
);
GO

/* =====================================================
   TABLE: employees
   ===================================================== */
CREATE TABLE dbo.employees (
    employee_id   INT IDENTITY(1,1) NOT NULL,
    first_name    NVARCHAR(100) NOT NULL,
    last_name     NVARCHAR(100) NOT NULL,
    username      NVARCHAR(50)  NOT NULL,
    password_hash NVARCHAR(255) NOT NULL,
    role          NVARCHAR(50)  NOT NULL,
    CONSTRAINT PK_employees PRIMARY KEY (employee_id),
    CONSTRAINT UQ_employees_username UNIQUE (username)
);
GO

/* =====================================================
   TABLE: products
   ===================================================== */
CREATE TABLE dbo.products (
    product_id    INT IDENTITY(1,1) NOT NULL,
    sku           NVARCHAR(15)  NOT NULL,
    product_name  NVARCHAR(150) NOT NULL,
    brand         NVARCHAR(150) NOT NULL,
    category_id   INT NOT NULL,
    bin_location  NVARCHAR(100) NULL,
    quantity      INT NOT NULL,
    price         DECIMAL(10,2) NOT NULL,
    reorder_level INT NOT NULL,
    description   NVARCHAR(100) NOT NULL,
    image         NVARCHAR(100) NOT NULL,
    is_active     BIT NOT NULL CONSTRAINT DF_products_is_active DEFAULT 1,
    CONSTRAINT PK_products PRIMARY KEY (product_id),
    CONSTRAINT UQ_products_sku UNIQUE (sku),
    CONSTRAINT FK_products_categories FOREIGN KEY (category_id)
        REFERENCES dbo.categories (category_id),
    CONSTRAINT CHK_products_quantity CHECK (quantity >= 0),
    CONSTRAINT CHK_products_price    CHECK (price >= 0),
    CONSTRAINT CHK_products_reorder  CHECK (reorder_level >= 0)
);
GO

/* Unique bin_location, but allow multiple NULLs */
CREATE UNIQUE NONCLUSTERED INDEX UQ_products_bin_location
    ON dbo.products (bin_location)
    WHERE bin_location IS NOT NULL;
GO

CREATE NONCLUSTERED INDEX idx_products_category
    ON dbo.products (category_id);
GO

/* =====================================================
   TABLE: inventory_transactions
   ===================================================== */
CREATE TABLE dbo.inventory_transactions (
    transaction_id   INT IDENTITY(1,1) NOT NULL,
    product_id       INT NOT NULL,
    employee_id      INT NOT NULL,
    transaction_type NVARCHAR(50) NOT NULL,
    quantity         INT NOT NULL,
    reason           NVARCHAR(MAX) NOT NULL,
    transaction_date DATETIME NOT NULL,
    comments         NVARCHAR(500) NULL,
    CONSTRAINT PK_inventory_transactions PRIMARY KEY (transaction_id),
    CONSTRAINT FK_transactions_products FOREIGN KEY (product_id)
        REFERENCES dbo.products (product_id) ON UPDATE CASCADE,
    CONSTRAINT FK_transactions_employees FOREIGN KEY (employee_id)
        REFERENCES dbo.employees (employee_id) ON UPDATE CASCADE,
    CONSTRAINT CHK_txn_quantity CHECK (quantity > 0),
    CONSTRAINT CHK_txn_type CHECK (transaction_type IN ('Stock In', 'Stock Out'))
);
GO

CREATE NONCLUSTERED INDEX idx_transactions_product  ON dbo.inventory_transactions (product_id);
CREATE NONCLUSTERED INDEX idx_transactions_employee ON dbo.inventory_transactions (employee_id);
GO

/* =====================================================
   DATA: categories
   ===================================================== */
SET IDENTITY_INSERT dbo.categories ON;

INSERT INTO dbo.categories (category_id, category_name, category_description, category_image, is_active) VALUES
(1, N'Hair Care', N'Shampoo, conditioner, treatments, oils, and styling products.', N'images/category_1_hair_care.png', 1),
(2, N'Cosmetics', N'Lip products, foundation, mascara, eyeliner, and more.', N'images/category_2_cosmetics.png', 1),
(3, N'Skin Care', N'Cleansers, moisturizers, serums, and masks.', N'images/category_3_skin_care.png', 1),
(4, N'Nail Care', N'Polish, press-ons, nail tools, and accessories.', N'images/category_4_nail_care.png', 1),
(5, N'Men''s Grooming', N'Beard care, shaving products, grooming tools, and styling essentials.', N'images/category_5_mens_grooming.png', 1),
(6, N'Wigs & Extensions', N'Wigs, extensions, hair pieces, and styling accessories.', N'images/category_6_wigs_extensions.png', 1),
(7, N'Tools & Accessories', N'Brushes, dryers, styling tools, applicators, and beauty accessories.', N'images/category_7_tools_accessories_5096b218.png', 1);

SET IDENTITY_INSERT dbo.categories OFF;
GO

/* =====================================================
   DATA: employees
   Temporary test password for all users: TempPass123!
   Passwords are stored as SHA2_256 hashes (uppercase hex, no 0x prefix)
   over NVARCHAR, matching the AuthenticateEmployee method in
   DatabaseManager.cs (SHA256 over Encoding.Unicode).
   ===================================================== */
SET IDENTITY_INSERT dbo.employees ON;

INSERT INTO dbo.employees (employee_id, first_name, last_name, username, password_hash, role) VALUES
(1, N'Griselda', N'Blanco',  N'gblanco',  CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'TempPass123!'), 2), N'Manager'),
(2, N'Tony',     N'Soprano', N'tsoprano', CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'TempPass123!'), 2), N'Inventory Associate'),
(3, N'Walter',   N'White',   N'wwhite',   CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'TempPass123!'), 2), N'Inventory Associate'),
(4, N'Jessica',  N'Rabbit',  N'jrabbit',  CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'TempPass123!'), 2), N'Inventory Associate'),
(5, N'Mike',     N'Tyson',   N'mtyson',   CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'TempPass123!'), 2), N'Inventory Associate');

SET IDENTITY_INSERT dbo.employees OFF;
GO


/* =====================================================
   DATA: products
   ===================================================== */

SET IDENTITY_INSERT dbo.products ON;
INSERT INTO dbo.products (product_id, sku, product_name, brand, category_id, bin_location, quantity, price, reorder_level, description, image, is_active) VALUES
(1, N'HC001', N'Coconut & Shea Moisture Repair Shampoo', N'CodeMetics', 1, N'A-01-01', 16, 8.99, 5, N'A moisturizing shampoo featuring coconut and shea for a nourishing hair-care routine.', N'images/HC001.png', 1),
(2, N'HC002', N'Argan Oil Moisture Repair Conditioner', N'CodeMetics', 1, N'A-01-02', 12, 8.99, 5, N'An argan oil conditioner designed to complement your moisture-focused hair-care routine.', N'images/HC002.png', 1),
(3, N'HC003', N'Rosemary & Castor Scalp Strengthening Oil', N'CodeMetics', 1, N'A-01-03', 19, 12.99, 5, N'A rosemary and castor scalp oil for adding targeted scalp care to your routine.', N'images/HC003.png', 1),
(4, N'HC004', N'Flexible Hold Hair Spray', N'CodeMetics', 1, N'A-01-04', 0, 8.49, 5, N'A flexible-hold hair spray for finishing hairstyles while allowing natural-looking movement.', N'images/HC004.png', 1),
(5, N'C001', N'Natural Wispy Strip Lashes', N'CodeMetics', 2, N'B-01-01', 11, 8.99, 5, N'Wispy strip lashes for a soft, natural-looking finishing touch to your makeup.', N'images/C001.png', 1),
(6, N'C002', N'Clear Lash Glue', N'CodeMetics', 2, N'B-01-02', 4, 5.99, 5, N'Clear lash adhesive for applying your favorite strip lashes.', N'images/C002.png', 1),
(7, N'C003', N'Gentle Oil-Free Lash Remover', N'CodeMetics', 2, N'B-01-03', 16, 7.99, 5, N'An oil-free lash remover for taking off lash adhesive as part of your beauty routine.', N'images/C003.png', 1),
(8, N'C004', N'Eyelash Lengthing Serum', N'CodeMetics', 2, N'B-01-04', 8, 20.00, 5, N'A lash serum designed for customers looking to add a lash-care step to their routine.', N'images/C004.png', 1),
(9, N'SC001', N'Oil-Free Daily Facial Cleanser', N'CodeMetics', 3, N'C-01-01', 12, 8.99, 5, N'An oil-free facial cleanser for everyday cleansing as part of your skin-care routine.', N'images/SC001.png', 1),
(10, N'SC002', N'Lightweight Hydrating Face Moisturizer', N'CodeMetics', 3, N'C-01-02', 6, 11.99, 5, N'A lightweight facial moisturizer for a simple daily hydration step.', N'images/SC002.png', 1),
(11, N'SC003', N'Hydrocolloid Acne Pimple Patches', N'CodeMetics', 3, N'C-01-03', 20, 6.50, 5, N'Hydrocolloid patches designed to cover individual blemishes as part of your skin-care routine.', N'images/SC003.png', 1),
(12, N'SC004', N'Acne Care Starter Bundle', N'CodeMetics', 3, N'C-01-04', 3, 16.99, 5, N'A convenient starter bundle for building a simple acne-care routine.', N'images/SC004.png', 1),
(13, N'MG001', N'Beard Growth & Conditioning Treatment', N'CodeMetics', 5, N'E-01-01', 8, 9.99, 5, N'A beard treatment designed to add conditioning care to your grooming routine.', N'images/MG001.png', 1),
(14, N'MG002', N'Beard Wash & Conditioning Bundle', N'CodeMetics', 5, N'E-01-02', 11, 14.99, 5, N'A beard wash and conditioning bundle for an easy two-step grooming routine.', N'images/MG002.png', 1),
(15, N'MG003', N'Men''s Hair & Beard Styling Bundle', N'CodeMetics', 5, N'E-01-03', 4, 13.99, 5, N'A convenient styling bundle for maintaining hair and beard looks.', N'images/MG003.png', 1),
(16, N'MG004', N'Medium Brown Men''s Beard Dye', N'CodeMetics', 5, N'E-01-04', 10, 20.00, 5, N'Medium brown beard dye for refreshing or changing the appearance of facial hair.', N'images/MG004.png', 1),
(17, N'NC001', N'Sky Blue Nail Polish', N'CodeMetics', 4, N'D-01-01', 7, 4.99, 5, N'Sky blue nail polish for adding a fresh pop of color to your manicure.', N'images/NC001.png', 1),
(18, N'NC002', N'Fine Grit Glass Nail File', N'CodeMetics', 4, N'D-01-02', 6, 3.99, 5, N'A fine-grit glass nail file for shaping and smoothing nail edges.', N'images/NC002.png', 1),
(19, N'NC003', N'Fast-Drying Nail Glue', N'CodeMetics', 4, N'D-01-03', 9, 4.49, 5, N'Fast-drying nail glue for applying compatible artificial nails.', N'images/NC003.png', 1),
(20, N'NC004', N'Square French Tip Press-Ons', N'CodeMetics', 4, N'D-01-04', 13, 15.00, 5, N'Square-shaped French tip press-on nails for a polished manicure look.', N'images/NC004.png', 1),
(21, N'TA001', N'Wet Hair Detangling Brush', N'CodeMetics', 7, N'G-01-01', 14, 7.99, 5, N'A detangling brush for working through wet hair during your styling routine.', N'images/TA001.png', 1),
(22, N'TA002', N'Wide-Tooth Detangling Comb', N'CodeMetics', 7, N'G-01-02', 9, 5.99, 5, N'A wide-tooth comb for gently working through tangles and sectioning hair.', N'images/TA002.png', 1),
(23, N'TA003', N'Cordless Hair Clippers', N'CodeMetics', 7, N'G-01-03', 2, 19.99, 5, N'Cordless hair clippers for convenient trimming and grooming.', N'images/TA003.png', 1),
(24, N'TA004', N'Black No-Slip Hair Rubber Bands', N'CodeMetics', 7, N'G-01-04', 22, 2.99, 5, N'Black no-slip hair bands for securing everyday hairstyles.', N'images/TA004.png', 1),
(25, N'WE001', N'Burgundy Red Lace Front Wig', N'CodeMetics', 6, N'F-01-01', 6, 49.99, 5, N'A burgundy red lace front wig for a bold change of hairstyle and color.', N'images/WE001.png', 1),
(26, N'WE002', N'Natural Black Lace Front Wig', N'CodeMetics', 6, N'F-01-02', 9, 49.99, 5, N'A natural black lace front wig for a versatile, classic hairstyle.', N'images/WE002.png', 1),
(27, N'WE003', N'Dark Brown 36-Inch Clip-In Extensions', N'CodeMetics', 6, N'F-01-03', 3, 69.99, 5, N'Dark brown 36-inch clip-in extensions for adding dramatic length to your hairstyle.', N'images/WE003.png', 1),
(28, N'WE004', N'Honey Blonde 24-Inch Clip-In Extensions', N'CodeMetics', 6, N'F-01-04', 0, 59.99, 5, N'Honey blonde 24-inch clip-in extensions for adding length and a warm blonde shade.', N'images/WE004.png', 1);
SET IDENTITY_INSERT dbo.products OFF;
GO

/* =====================================================
   DATA: inventory transactions
   ===================================================== */

SET IDENTITY_INSERT dbo.inventory_transactions ON;
INSERT INTO dbo.inventory_transactions (transaction_id, product_id, employee_id, transaction_type, quantity, reason, transaction_date, comments) VALUES
(1, 3, 2, N'Stock In', 10, N'Shipment Received', '2026-09-15 10:30:00', NULL),
(2, 1, 3, N'Stock Out', 2, N'Damaged Product', '2026-09-18 14:15:00', N'Two damaged items were removed from inventory.'),
(3, 5, 1, N'Stock In', 1, N'Inventory Adjustment', '2026-09-22 09:45:00', N'One additional item found during inventory count.'),
(4, 17, 2, N'Stock In', 3, N'Shipment Received', '2026-09-25 11:20:00', NULL),
(5, 9, 5, N'Stock Out', 2, N'Store Sale', '2026-09-26 14:35:00', NULL),
(6, 5, 4, N'Stock In', 1, N'Shipment Received', '2026-11-21 01:09:49', N'Testing Stock In functionality'),
(7, 5, 1, N'Stock Out', 1, N'Inventory Adjustment', '2026-11-21 01:13:17', N'stock out test'),
(8, 5, 3, N'Stock In', 1, N'Shipment Received', '2026-11-21 01:16:44', N'Testing multiple product transactions'),
(9, 3, 3, N'Stock In', 1, N'Shipment Received', '2026-11-21 01:16:44', N'Testing multiple product transactions'),
(10, 18, 1, N'Stock In', 4, N'Inventory Adjustment', '2026-11-22 00:42:34', N'dashboard test'),
(12, 9, 2, N'Stock In', 1, N'Customer Return', '2026-11-28 03:07:46', N'test'),
(13, 9, 5, N'Stock Out', 1, N'Damaged Product', '2026-11-28 03:08:49', N'test'),
(14, 17, 4, N'Stock Out', 1, N'Store Sale', '2026-11-28 03:13:40', N'test'),
(15, 19, 4, N'Stock Out', 1, N'Store Sale', '2026-11-28 03:13:40', N'test'),
(16, 20, 4, N'Stock Out', 1, N'Store Sale', '2026-11-28 03:13:40', N'test'),
(17, 19, 3, N'Stock Out', 1, N'Store Sale', '2026-11-28 03:16:48', N'test'),
(18, 3, 2, N'Stock In', 5, N'Shipment Received', '2026-11-28 22:31:53', N'test'),
(19, 23, 2, N'Stock In', 2, N'Shipment Received', '2026-11-28 22:31:53', N'test'),
(20, 14, 3, N'Stock Out', 1, N'Store Sale', '2026-11-28 22:32:53', NULL),
(21, 5, 3, N'Stock Out', 1, N'Store Sale', '2026-11-28 22:32:53', NULL),
(22, 19, 4, N'Stock In', 5, N'Shipment Received', '2026-11-28 22:46:38', N'test'),
(23, 9, 5, N'Stock In', 5, N'Shipment Received', '2026-11-28 23:49:44', N'test'),
(24, 20, 3, N'Stock Out', 1, N'Store Sale', '2026-11-28 23:50:39', N'test'),
(26, 23, 4, N'Stock In', 3, N'Shipment Received', '2026-11-29 11:01:13', N'test'),
(27, 23, 2, N'Stock Out', 3, N'Store Sale', '2026-11-29 11:02:41', N'test');

SET IDENTITY_INSERT dbo.inventory_transactions OFF;
GO

/* =====================================================
   Reseed auto-increment counters
   ===================================================== */

DBCC CHECKIDENT ('dbo.categories', RESEED, 34);
DBCC CHECKIDENT ('dbo.employees', RESEED, 6);
DBCC CHECKIDENT ('dbo.products', RESEED, 60);
DBCC CHECKIDENT ('dbo.inventory_transactions', RESEED, 30);
GO