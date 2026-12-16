using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CodeMeticsInventory
{
    public partial class InventoryForm : Form
    {
        private readonly DatabaseManager _database = new DatabaseManager();
        private readonly Employee _employee;
        private int _selectedProductId;

        public InventoryForm(Employee employee)
        {
            _employee = employee;
            InitializeComponent();
            Text = $"CodeMetics Inventory - {_employee.FirstName} {_employee.LastName} ({_employee.Role})";
            txtSearch.TextChanged += (_, _) => LoadProducts();
            dgvProducts.SelectionChanged += Grid_SelectionChanged;
            btnAddNew.Click += (_, _) => ClearFields();
            btnSaveProduct.Click += SaveProduct_Click;
            btnDeleteProduct.Click += DeleteProduct_Click;
            btnStockIn.Click += (_, _) => AdjustStock(true);
            btnStockOut.Click += (_, _) => AdjustStock(false);
            btnRefresh.Click += (_, _) => LoadProducts();
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            cmbCategory.DataSource = _database.GetCategories();
            cmbCategory.DisplayMember = nameof(Category.CategoryName);
            cmbCategory.ValueMember = nameof(Category.CategoryId);
        }

        private void LoadProducts()
        {
            try
            {
                dgvProducts.DataSource = new BindingList<Product>(_database.GetProducts(txtSearch.Text));
                if (dgvProducts.Columns[nameof(Product.ProductId)] != null)
                    dgvProducts.Columns[nameof(Product.ProductId)].Visible = false;
                if (dgvProducts.Columns[nameof(Product.CategoryId)] != null)
                    dgvProducts.Columns[nameof(Product.CategoryId)].Visible = false;
                if (dgvProducts.Columns[nameof(Product.Description)] != null)
                    dgvProducts.Columns[nameof(Product.Description)].Visible = false;
                if (dgvProducts.Columns[nameof(Product.Image)] != null)
                    dgvProducts.Columns[nameof(Product.Image)].Visible = false;
                if (dgvProducts.Columns[nameof(Product.StockStatus)] != null)
                    dgvProducts.Columns[nameof(Product.StockStatus)].HeaderText = "Stock Status";
                lblStatus.Text = $"Signed in as {_employee.Username}. Products loaded: {dgvProducts.Rows.Count}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products.\n\n" + ex.Message);
            }
        }

        private void Grid_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is not Product product) return;
            _selectedProductId = product.ProductId;
            txtSku.Text = product.Sku;
            txtProductName.Text = product.ProductName;
            txtBrand.Text = product.Brand;
            cmbCategory.SelectedValue = product.CategoryId;
            txtBinLocation.Text = product.BinLocation ?? "";
            nudQuantity.Value = Math.Max(nudQuantity.Minimum, Math.Min(nudQuantity.Maximum, product.Quantity));
            nudPrice.Value = Math.Max(nudPrice.Minimum, Math.Min(nudPrice.Maximum, product.Price));
            nudReorderLevel.Value = Math.Max(nudReorderLevel.Minimum, Math.Min(nudReorderLevel.Maximum, product.ReorderLevel));
            txtDescription.Text = product.Description;
            txtImagePath.Text = product.Image;
            chkActive.Checked = product.IsActive;
        }

        private void SaveProduct_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbCategory.SelectedValue == null) throw new ArgumentException("Select a category.");
                var product = new Product
                {
                    ProductId = _selectedProductId,
                    Sku = txtSku.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Brand = txtBrand.Text.Trim(),
                    CategoryId = Convert.ToInt32(cmbCategory.SelectedValue),
                    BinLocation = txtBinLocation.Text.Trim(),
                    Quantity = Decimal.ToInt32(nudQuantity.Value),
                    Price = nudPrice.Value,
                    ReorderLevel = Decimal.ToInt32(nudReorderLevel.Value),
                    Description = txtDescription.Text.Trim(),
                    Image = txtImagePath.Text.Trim(),
                    IsActive = chkActive.Checked
                };
                _selectedProductId = _database.SaveProduct(product, _employee.EmployeeId);
                LoadProducts();
                MessageBox.Show("Product saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to save product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteProduct_Click(object? sender, EventArgs e)
        {
            if (_selectedProductId == 0) { MessageBox.Show("Select a product first."); return; }
            if (MessageBox.Show("Delete the selected product?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _database.DeleteProduct(_selectedProductId);
                ClearFields();
                LoadProducts();
                MessageBox.Show("Product deleted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Product could not be deleted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AdjustStock(bool stockIn)
        {
            if (_selectedProductId == 0) { MessageBox.Show("Select a product first."); return; }
            using var dialog = new StockAdjustmentForm(stockIn);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                int delta = stockIn ? dialog.AdjustmentQuantity : -dialog.AdjustmentQuantity;
                _database.AdjustStock(_selectedProductId, _employee.EmployeeId, delta, dialog.Reason, dialog.Comments);
                LoadProducts();
                MessageBox.Show("Inventory quantity updated and transaction recorded.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Stock adjustment failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearFields()
        {
            _selectedProductId = 0;
            dgvProducts.ClearSelection();
            txtSku.Clear(); txtProductName.Clear(); txtBrand.Clear(); txtBinLocation.Clear();
            txtDescription.Clear(); txtImagePath.Clear();
            nudQuantity.Value = 0; nudPrice.Value = 0; nudReorderLevel.Value = 0;
            chkActive.Checked = true;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }
    }

    internal class StockAdjustmentForm : Form
    {
        private readonly NumericUpDown _quantity = new NumericUpDown { Minimum = 1, Maximum = 1000000, Value = 1 };
        private readonly TextBox _reason = new TextBox();
        private readonly TextBox _comments = new TextBox();

        public int AdjustmentQuantity => Decimal.ToInt32(_quantity.Value);
        public string Reason => _reason.Text;
        public string Comments => _comments.Text;

        public StockAdjustmentForm(bool stockIn)
        {
            Text = stockIn ? "Stock In" : "Stock Out";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            Size = new Size(390, 260);

            Controls.Add(new Label { Text = "Quantity", Location = new Point(20, 20), AutoSize = true });
            _quantity.SetBounds(130, 16, 210, 27); Controls.Add(_quantity);
            Controls.Add(new Label { Text = "Reason", Location = new Point(20, 60), AutoSize = true });
            _reason.SetBounds(130, 56, 210, 27); Controls.Add(_reason);
            Controls.Add(new Label { Text = "Comments", Location = new Point(20, 100), AutoSize = true });
            _comments.SetBounds(130, 96, 210, 55); _comments.Multiline = true; Controls.Add(_comments);

            var ok = new Button { Text = "Save Adjustment", Location = new Point(130, 170), Width = 125, DialogResult = DialogResult.OK };
            ok.Click += (_, e) =>
            {
                if (string.IsNullOrWhiteSpace(_reason.Text))
                {
                    MessageBox.Show("Enter a reason for the adjustment.");
                    DialogResult = DialogResult.None;
                }
            };
            var cancel = new Button { Text = "Cancel", Location = new Point(265, 170), Width = 75, DialogResult = DialogResult.Cancel };
            Controls.Add(ok); Controls.Add(cancel);
            AcceptButton = ok; CancelButton = cancel;
        }
    }
}
