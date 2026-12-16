namespace CodeMeticsInventory
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.DataGridView dgvProducts = null!;
        private System.Windows.Forms.ComboBox cmbCategory = null!;
        private System.Windows.Forms.TextBox txtSku = null!;
        private System.Windows.Forms.TextBox txtProductName = null!;
        private System.Windows.Forms.TextBox txtBrand = null!;
        private System.Windows.Forms.TextBox txtBinLocation = null!;
        private System.Windows.Forms.TextBox txtDescription = null!;
        private System.Windows.Forms.TextBox txtImagePath = null!;
        private System.Windows.Forms.NumericUpDown nudQuantity = null!;
        private System.Windows.Forms.NumericUpDown nudPrice = null!;
        private System.Windows.Forms.NumericUpDown nudReorderLevel = null!;
        private System.Windows.Forms.TextBox txtSearch = null!;
        private System.Windows.Forms.CheckBox chkActive = null!;
        private System.Windows.Forms.Label lblStatus = null!;
        private System.Windows.Forms.Button btnAddNew = null!;
        private System.Windows.Forms.Button btnSaveProduct = null!;
        private System.Windows.Forms.Button btnDeleteProduct = null!;
        private System.Windows.Forms.Button btnStockIn = null!;
        private System.Windows.Forms.Button btnStockOut = null!;
        private System.Windows.Forms.Button btnRefresh = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvProducts = new DataGridView();
            cmbCategory = new ComboBox();
            txtSku = new TextBox();
            txtProductName = new TextBox();
            txtBrand = new TextBox();
            txtBinLocation = new TextBox();
            txtDescription = new TextBox();
            txtImagePath = new TextBox();
            nudQuantity = new NumericUpDown();
            nudPrice = new NumericUpDown();
            nudReorderLevel = new NumericUpDown();
            txtSearch = new TextBox();
            chkActive = new CheckBox();
            lblStatus = new Label();
            btnAddNew = new Button();
            btnSaveProduct = new Button();
            btnDeleteProduct = new Button();
            btnStockIn = new Button();
            btnStockOut = new Button();
            btnRefresh = new Button();
            lblTitle = new Label();
            lblSearch = new Label();
            grpProductDetails = new GroupBox();
            lblSku = new Label();
            lblProductName = new Label();
            lblBrand = new Label();
            lblCategory = new Label();
            lblBinLocation = new Label();
            lblQuantity = new Label();
            lblUnitPrice = new Label();
            lblReorderLevel = new Label();
            lblDescription = new Label();
            lblImagePath = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudReorderLevel).BeginInit();
            grpProductDetails.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeight = 34;
            dgvProducts.Location = new Point(29, 153);
            dgvProducts.Margin = new Padding(4, 5, 4, 5);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1608, 442);
            dgvProducts.TabIndex = 3;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(26, 178);
            cmbCategory.Margin = new Padding(4, 5, 4, 5);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(298, 33);
            cmbCategory.TabIndex = 7;
            // 
            // txtSku
            // 
            txtSku.Location = new Point(26, 87);
            txtSku.Margin = new Padding(4, 5, 4, 5);
            txtSku.Name = "txtSku";
            txtSku.Size = new Size(298, 31);
            txtSku.TabIndex = 1;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(407, 87);
            txtProductName.Margin = new Padding(4, 5, 4, 5);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(427, 31);
            txtProductName.TabIndex = 3;
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(929, 87);
            txtBrand.Margin = new Padding(4, 5, 4, 5);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(355, 31);
            txtBrand.TabIndex = 5;
            // 
            // txtBinLocation
            // 
            txtBinLocation.Location = new Point(407, 178);
            txtBinLocation.Margin = new Padding(4, 5, 4, 5);
            txtBinLocation.Name = "txtBinLocation";
            txtBinLocation.Size = new Size(255, 31);
            txtBinLocation.TabIndex = 9;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(26, 278);
            txtDescription.Margin = new Padding(4, 5, 4, 5);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(570, 31);
            txtDescription.TabIndex = 17;
            // 
            // txtImagePath
            // 
            txtImagePath.Location = new Point(650, 278);
            txtImagePath.Margin = new Padding(4, 5, 4, 5);
            txtImagePath.Name = "txtImagePath";
            txtImagePath.Size = new Size(498, 31);
            txtImagePath.TabIndex = 19;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(714, 178);
            nudQuantity.Margin = new Padding(4, 5, 4, 5);
            nudQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(157, 31);
            nudQuantity.TabIndex = 11;
            // 
            // nudPrice
            // 
            nudPrice.DecimalPlaces = 2;
            nudPrice.Location = new Point(929, 178);
            nudPrice.Margin = new Padding(4, 5, 4, 5);
            nudPrice.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(186, 31);
            nudPrice.TabIndex = 13;
            // 
            // nudReorderLevel
            // 
            nudReorderLevel.Location = new Point(1171, 178);
            nudReorderLevel.Margin = new Padding(4, 5, 4, 5);
            nudReorderLevel.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudReorderLevel.Name = "nudReorderLevel";
            nudReorderLevel.Size = new Size(186, 31);
            nudReorderLevel.TabIndex = 15;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(293, 90);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(370, 31);
            txtSearch.TabIndex = 2;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.CheckState = CheckState.Checked;
            chkActive.Location = new Point(1193, 275);
            chkActive.Margin = new Padding(4, 5, 4, 5);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(86, 29);
            chkActive.TabIndex = 20;
            chkActive.Text = "Active";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(29, 1108);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 25);
            lblStatus.TabIndex = 11;
            // 
            // btnAddNew
            // 
            btnAddNew.Location = new Point(29, 1025);
            btnAddNew.Margin = new Padding(4, 5, 4, 5);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(157, 57);
            btnAddNew.TabIndex = 5;
            btnAddNew.Text = "Add New";
            // 
            // btnSaveProduct
            // 
            btnSaveProduct.Location = new Point(200, 1025);
            btnSaveProduct.Margin = new Padding(4, 5, 4, 5);
            btnSaveProduct.Name = "btnSaveProduct";
            btnSaveProduct.Size = new Size(157, 57);
            btnSaveProduct.TabIndex = 6;
            btnSaveProduct.Text = "Save Product";
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.Location = new Point(371, 1025);
            btnDeleteProduct.Margin = new Padding(4, 5, 4, 5);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(157, 57);
            btnDeleteProduct.TabIndex = 7;
            btnDeleteProduct.Text = "Delete Product";
            // 
            // btnStockIn
            // 
            btnStockIn.Location = new Point(543, 1025);
            btnStockIn.Margin = new Padding(4, 5, 4, 5);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new Size(157, 57);
            btnStockIn.TabIndex = 8;
            btnStockIn.Text = "Stock In (+)";
            // 
            // btnStockOut
            // 
            btnStockOut.Location = new Point(714, 1025);
            btnStockOut.Margin = new Padding(4, 5, 4, 5);
            btnStockOut.Name = "btnStockOut";
            btnStockOut.Size = new Size(157, 57);
            btnStockOut.TabIndex = 9;
            btnStockOut.Text = "Stock Out (-)";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(886, 1025);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(157, 57);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(26, 20);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(417, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Inventory Management";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(29, 97);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(255, 25);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search SKU, product, or brand:";
            // 
            // grpProductDetails
            // 
            grpProductDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpProductDetails.Controls.Add(lblSku);
            grpProductDetails.Controls.Add(txtSku);
            grpProductDetails.Controls.Add(lblProductName);
            grpProductDetails.Controls.Add(txtProductName);
            grpProductDetails.Controls.Add(lblBrand);
            grpProductDetails.Controls.Add(txtBrand);
            grpProductDetails.Controls.Add(lblCategory);
            grpProductDetails.Controls.Add(cmbCategory);
            grpProductDetails.Controls.Add(lblBinLocation);
            grpProductDetails.Controls.Add(txtBinLocation);
            grpProductDetails.Controls.Add(lblQuantity);
            grpProductDetails.Controls.Add(nudQuantity);
            grpProductDetails.Controls.Add(lblUnitPrice);
            grpProductDetails.Controls.Add(nudPrice);
            grpProductDetails.Controls.Add(lblReorderLevel);
            grpProductDetails.Controls.Add(nudReorderLevel);
            grpProductDetails.Controls.Add(lblDescription);
            grpProductDetails.Controls.Add(txtDescription);
            grpProductDetails.Controls.Add(lblImagePath);
            grpProductDetails.Controls.Add(txtImagePath);
            grpProductDetails.Controls.Add(chkActive);
            grpProductDetails.Location = new Point(29, 617);
            grpProductDetails.Margin = new Padding(4, 5, 4, 5);
            grpProductDetails.Name = "grpProductDetails";
            grpProductDetails.Padding = new Padding(4, 5, 4, 5);
            grpProductDetails.Size = new Size(1608, 383);
            grpProductDetails.TabIndex = 4;
            grpProductDetails.TabStop = false;
            grpProductDetails.Text = "Product Details";
            // 
            // lblSku
            // 
            lblSku.AutoSize = true;
            lblSku.Location = new Point(26, 50);
            lblSku.Margin = new Padding(4, 0, 4, 0);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(44, 25);
            lblSku.TabIndex = 0;
            lblSku.Text = "SKU";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(407, 50);
            lblProductName.Margin = new Padding(4, 0, 4, 0);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(126, 25);
            lblProductName.TabIndex = 2;
            lblProductName.Text = "Product Name";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(929, 50);
            lblBrand.Margin = new Padding(4, 0, 4, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(58, 25);
            lblBrand.TabIndex = 4;
            lblBrand.Text = "Brand";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(26, 142);
            lblCategory.Margin = new Padding(4, 0, 4, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(84, 25);
            lblCategory.TabIndex = 6;
            lblCategory.Text = "Category";
            // 
            // lblBinLocation
            // 
            lblBinLocation.AutoSize = true;
            lblBinLocation.Location = new Point(407, 142);
            lblBinLocation.Margin = new Padding(4, 0, 4, 0);
            lblBinLocation.Name = "lblBinLocation";
            lblBinLocation.Size = new Size(108, 25);
            lblBinLocation.TabIndex = 8;
            lblBinLocation.Text = "Bin Location";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(714, 142);
            lblQuantity.Margin = new Padding(4, 0, 4, 0);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 25);
            lblQuantity.TabIndex = 10;
            lblQuantity.Text = "Quantity";
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Location = new Point(929, 142);
            lblUnitPrice.Margin = new Padding(4, 0, 4, 0);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(86, 25);
            lblUnitPrice.TabIndex = 12;
            lblUnitPrice.Text = "Unit Price";
            // 
            // lblReorderLevel
            // 
            lblReorderLevel.AutoSize = true;
            lblReorderLevel.Location = new Point(1171, 142);
            lblReorderLevel.Margin = new Padding(4, 0, 4, 0);
            lblReorderLevel.Name = "lblReorderLevel";
            lblReorderLevel.Size = new Size(118, 25);
            lblReorderLevel.TabIndex = 14;
            lblReorderLevel.Text = "Reorder Level";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(26, 242);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(102, 25);
            lblDescription.TabIndex = 16;
            lblDescription.Text = "Description";
            // 
            // lblImagePath
            // 
            lblImagePath.AutoSize = true;
            lblImagePath.Location = new Point(650, 242);
            lblImagePath.Margin = new Padding(4, 0, 4, 0);
            lblImagePath.Name = "lblImagePath";
            lblImagePath.Size = new Size(101, 25);
            lblImagePath.TabIndex = 18;
            lblImagePath.Text = "Image Path";
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1694, 1050);
            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvProducts);
            Controls.Add(grpProductDetails);
            Controls.Add(btnAddNew);
            Controls.Add(btnSaveProduct);
            Controls.Add(btnDeleteProduct);
            Controls.Add(btnStockIn);
            Controls.Add(btnStockOut);
            Controls.Add(btnRefresh);
            Controls.Add(lblStatus);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1419, 1046);
            Name = "InventoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CodeMetics Inventory";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudReorderLevel).EndInit();
            grpProductDetails.ResumeLayout(false);
            grpProductDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSearch;
        private GroupBox grpProductDetails;
        private Label lblSku;
        private Label lblProductName;
        private Label lblBrand;
        private Label lblCategory;
        private Label lblBinLocation;
        private Label lblQuantity;
        private Label lblUnitPrice;
        private Label lblReorderLevel;
        private Label lblDescription;
        private Label lblImagePath;
    }
}
