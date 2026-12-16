using System;

namespace CodeMeticsInventory
{
    // Represents one row in dbo.categories.
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public string? CategoryDescription { get; set; }
        public string? CategoryImage { get; set; }
        public bool IsActive { get; set; } = true;

        public override string ToString() => CategoryName;
    }

    // Represents one row in dbo.products.
    public class Product
    {
        public int ProductId { get; set; }
        public string Sku { get; set; } = "";
        public string ProductName { get; set; } = "";
        public string Brand { get; set; } = "";
        public int CategoryId { get; set; }
        public string? BinLocation { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int ReorderLevel { get; set; }
        public string Description { get; set; } = "";
        public string Image { get; set; } = "";
        public bool IsActive { get; set; } = true;

        // Helpful display value for the product grid.
        public string StockStatus => Quantity <= ReorderLevel ? "Reorder" : "In Stock";
    }

    // Represents one row in dbo.employees.
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "";
    }

    // Represents one row in dbo.inventory_transactions.
    public class InventoryTransaction
    {
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public int EmployeeId { get; set; }
        public string TransactionType { get; set; } = "";
        public int Quantity { get; set; }
        public string Reason { get; set; } = "";
        public DateTime TransactionDate { get; set; }
        public string? Comments { get; set; }
    }
}
