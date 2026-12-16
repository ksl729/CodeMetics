using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace CodeMeticsInventory
{
    public class DatabaseManager
    {
        // Change only the Server value if SQL Server is installed under a different instance name.
        private readonly string _connectionString =
            @"Server=IO126-1\SQLEXPRESS;Database=CodeMetics_DB;Trusted_Connection=True;TrustServerCertificate=True;";

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        public List<Category> GetCategories()
        {
            var categories = new List<Category>();
            using var connection = CreateConnection();
            connection.Open();

            const string sql = @"
                SELECT category_id, category_name, category_description, category_image, is_active
                FROM dbo.categories
                WHERE is_active = 1
                ORDER BY category_name;";

            using var command = new SqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                categories.Add(new Category
                {
                    CategoryId = Convert.ToInt32(reader["category_id"]),
                    CategoryName = Convert.ToString(reader["category_name"]) ?? "",
                    CategoryDescription = reader["category_description"] == DBNull.Value ? null : Convert.ToString(reader["category_description"]),
                    CategoryImage = reader["category_image"] == DBNull.Value ? null : Convert.ToString(reader["category_image"]),
                    IsActive = Convert.ToBoolean(reader["is_active"])
                });
            }
            return categories;
        }

        public List<Product> GetProducts(string? searchText = null)
        {
            var products = new List<Product>();
            using var connection = CreateConnection();
            connection.Open();

            const string sql = @"
                SELECT p.product_id, p.sku, p.product_name, p.brand, p.category_id,
                       c.category_name, p.bin_location, p.quantity, p.price,
                       p.reorder_level, p.description, p.image, p.is_active
                FROM dbo.products AS p
                INNER JOIN dbo.categories AS c ON c.category_id = p.category_id
                WHERE (@search IS NULL
                    OR p.sku LIKE '%' + @search + '%'
                    OR p.product_name LIKE '%' + @search + '%'
                    OR p.brand LIKE '%' + @search + '%')
                ORDER BY p.product_name;";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@search", SqlDbType.NVarChar, 150).Value =
                string.IsNullOrWhiteSpace(searchText) ? DBNull.Value : searchText.Trim();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductId = Convert.ToInt32(reader["product_id"]),
                    Sku = Convert.ToString(reader["sku"]) ?? "",
                    ProductName = Convert.ToString(reader["product_name"]) ?? "",
                    Brand = Convert.ToString(reader["brand"]) ?? "",
                    CategoryId = Convert.ToInt32(reader["category_id"]),
                    BinLocation = reader["bin_location"] == DBNull.Value ? null : Convert.ToString(reader["bin_location"]),
                    Quantity = Convert.ToInt32(reader["quantity"]),
                    Price = Convert.ToDecimal(reader["price"]),
                    ReorderLevel = Convert.ToInt32(reader["reorder_level"]),
                    Description = Convert.ToString(reader["description"]) ?? "",
                    Image = Convert.ToString(reader["image"]) ?? "",
                    IsActive = Convert.ToBoolean(reader["is_active"])
                });
            }
            return products;
        }

        public int SaveProduct(Product product, int employeeId)
        {
            ValidateProduct(product);
            using var connection = CreateConnection();
            connection.Open();

            if (product.ProductId == 0)
            {
                const string insertSql = @"
                    INSERT INTO dbo.products
                    (sku, product_name, brand, category_id, bin_location, quantity,
                     price, reorder_level, description, image, is_active)
                    VALUES
                    (@sku, @name, @brand, @category, @bin, @quantity,
                     @price, @reorder, @description, @image, @active);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using var command = new SqlCommand(insertSql, connection);
                AddProductParameters(command, product);
                return Convert.ToInt32(command.ExecuteScalar());
            }
            else
            {
                using var transaction = connection.BeginTransaction();
                try
                {
                    int oldQuantity;
                    using (var current = new SqlCommand(
                        "SELECT quantity FROM dbo.products WHERE product_id=@id;", connection, transaction))
                    {
                        current.Parameters.Add("@id", SqlDbType.Int).Value = product.ProductId;
                        object? result = current.ExecuteScalar();
                        if (result == null) throw new InvalidOperationException("The product could not be found to update.");
                        oldQuantity = Convert.ToInt32(result);
                    }

                    const string updateSql = @"
                        UPDATE dbo.products
                        SET sku=@sku, product_name=@name, brand=@brand, category_id=@category,
                            bin_location=@bin, quantity=@quantity, price=@price,
                            reorder_level=@reorder, description=@description,
                            image=@image, is_active=@active
                        WHERE product_id=@id;";

                    using (var command = new SqlCommand(updateSql, connection, transaction))
                    {
                        AddProductParameters(command, product);
                        command.Parameters.Add("@id", SqlDbType.Int).Value = product.ProductId;
                        command.ExecuteNonQuery();
                    }

                    // If the quantity was edited directly, record the difference in the transaction history.
                    int difference = product.Quantity - oldQuantity;
                    if (difference != 0)
                    {
                        const string historySql = @"
                            INSERT INTO dbo.inventory_transactions
                            (product_id, employee_id, transaction_type, quantity, reason, transaction_date, comments)
                            VALUES (@productId, @employeeId, @type, @quantity, @reason, @date, @comments);";
                        using var history = new SqlCommand(historySql, connection, transaction);
                        history.Parameters.Add("@productId", SqlDbType.Int).Value = product.ProductId;
                        history.Parameters.Add("@employeeId", SqlDbType.Int).Value = employeeId;
                        history.Parameters.Add("@type", SqlDbType.NVarChar, 50).Value = difference > 0 ? "Stock In" : "Stock Out";
                        history.Parameters.Add("@quantity", SqlDbType.Int).Value = Math.Abs(difference);
                        history.Parameters.Add("@reason", SqlDbType.NVarChar).Value = "Direct quantity update";
                        history.Parameters.Add("@date", SqlDbType.DateTime).Value = DateTime.Now;
                        history.Parameters.Add("@comments", SqlDbType.NVarChar, 500).Value = "Quantity changed from the product edit screen.";
                        history.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return product.ProductId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void DeleteProduct(int productId)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var command = new SqlCommand("DELETE FROM dbo.products WHERE product_id = @id;", connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = productId;

            try
            {
                int rows = command.ExecuteNonQuery();
                if (rows == 0) throw new InvalidOperationException("The product was not found.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException(
                    "This product cannot be deleted because inventory transaction records reference it. Keep the record or mark it inactive instead.", ex);
            }
        }

        // Records the stock change and updates dbo.products.quantity as one transaction.
        public void AdjustStock(int productId, int employeeId, int delta, string reason, string? comments = null)
        {
            if (delta == 0) throw new ArgumentException("Enter a quantity greater than zero.");
            if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("A reason is required.");

            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string updateSql = @"
                    UPDATE dbo.products
                    SET quantity = quantity + @delta
                    WHERE product_id = @productId AND quantity + @delta >= 0;";

                using (var update = new SqlCommand(updateSql, connection, transaction))
                {
                    update.Parameters.Add("@delta", SqlDbType.Int).Value = delta;
                    update.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
                    if (update.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Stock was not changed. Check that the product exists and that the adjustment will not make stock negative.");
                }

                const string insertSql = @"
                    INSERT INTO dbo.inventory_transactions
                    (product_id, employee_id, transaction_type, quantity, reason, transaction_date, comments)
                    VALUES (@productId, @employeeId, @type, @quantity, @reason, @date, @comments);";

                using (var insert = new SqlCommand(insertSql, connection, transaction))
                {
                    insert.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
                    insert.Parameters.Add("@employeeId", SqlDbType.Int).Value = employeeId;
                    insert.Parameters.Add("@type", SqlDbType.NVarChar, 50).Value = delta > 0 ? "Stock In" : "Stock Out";
                    insert.Parameters.Add("@quantity", SqlDbType.Int).Value = Math.Abs(delta);
                    insert.Parameters.Add("@reason", SqlDbType.NVarChar).Value = reason.Trim();
                    insert.Parameters.Add("@date", SqlDbType.DateTime).Value = DateTime.Now;
                    insert.Parameters.Add("@comments", SqlDbType.NVarChar, 500).Value =
                        string.IsNullOrWhiteSpace(comments) ? DBNull.Value : comments.Trim();
                    insert.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // The supplied SQL seed script hashes TempPass123! with SHA2_256 over NVARCHAR.
        // Encoding.Unicode matches SQL Server's NVARCHAR byte representation.
        public Employee? AuthenticateEmployee(string username, string password)
        {
            byte[] hashBytes = SHA256.HashData(Encoding.Unicode.GetBytes(password));
            string hash = Convert.ToHexString(hashBytes);

            using var connection = CreateConnection();
            connection.Open();
            const string sql = @"
                SELECT employee_id, first_name, last_name, username, password_hash, role
                FROM dbo.employees
                WHERE username = @username AND UPPER(password_hash) = @hash;";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username.Trim();
            command.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = hash;

            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return new Employee
            {
                EmployeeId = Convert.ToInt32(reader["employee_id"]),
                FirstName = Convert.ToString(reader["first_name"]) ?? "",
                LastName = Convert.ToString(reader["last_name"]) ?? "",
                Username = Convert.ToString(reader["username"]) ?? "",
                PasswordHash = Convert.ToString(reader["password_hash"]) ?? "",
                Role = Convert.ToString(reader["role"]) ?? ""
            };
        }

        private static void AddProductParameters(SqlCommand command, Product product)
        {
            command.Parameters.Add("@sku", SqlDbType.NVarChar, 15).Value = product.Sku.Trim();
            command.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = product.ProductName.Trim();
            command.Parameters.Add("@brand", SqlDbType.NVarChar, 150).Value = product.Brand.Trim();
            command.Parameters.Add("@category", SqlDbType.Int).Value = product.CategoryId;
            command.Parameters.Add("@bin", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(product.BinLocation) ? DBNull.Value : product.BinLocation.Trim();
            command.Parameters.Add("@quantity", SqlDbType.Int).Value = product.Quantity;
            command.Parameters.Add("@price", SqlDbType.Decimal).Value = product.Price;
            command.Parameters["@price"].Precision = 10;
            command.Parameters["@price"].Scale = 2;
            command.Parameters.Add("@reorder", SqlDbType.Int).Value = product.ReorderLevel;
            command.Parameters.Add("@description", SqlDbType.NVarChar, 100).Value = product.Description.Trim();
            command.Parameters.Add("@image", SqlDbType.NVarChar, 100).Value = product.Image.Trim();
            command.Parameters.Add("@active", SqlDbType.Bit).Value = product.IsActive;
        }

        private static void ValidateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Sku)) throw new ArgumentException("SKU is required.");
            if (string.IsNullOrWhiteSpace(product.ProductName)) throw new ArgumentException("Product name is required.");
            if (string.IsNullOrWhiteSpace(product.Brand)) throw new ArgumentException("Brand is required.");
            if (product.CategoryId <= 0) throw new ArgumentException("Select a category.");
            if (product.Quantity < 0) throw new ArgumentException("Quantity cannot be negative.");
            if (product.Price <= 0) throw new ArgumentException("Unit price must be greater than zero.");
            if (product.ReorderLevel < 0) throw new ArgumentException("Reorder level cannot be negative.");
            if (string.IsNullOrWhiteSpace(product.Description)) throw new ArgumentException("Description is required by the database.");
            if (string.IsNullOrWhiteSpace(product.Image)) throw new ArgumentException("Image path is required by the database.");
        }
    }
}
