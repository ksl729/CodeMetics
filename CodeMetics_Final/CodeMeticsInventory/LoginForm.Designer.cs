namespace CodeMeticsInventory
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.Label lblHeading = null!;
        private System.Windows.Forms.Label lblUsername = null!;
        private System.Windows.Forms.Label lblPassword = null!;
        private System.Windows.Forms.TextBox txtUsername = null!;
        private System.Windows.Forms.TextBox txtPassword = null!;
        private System.Windows.Forms.Button btnLogin = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            lblPassword = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            txtPassword = new System.Windows.Forms.TextBox();
            btnLogin = new System.Windows.Forms.Button();
            SuspendLayout();
            // lblHeading
            lblHeading.AutoSize = true;
            lblHeading.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblHeading.Location = new System.Drawing.Point(75, 20);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new System.Drawing.Size(230, 30);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "CodeMetics Inventory";
            // lblUsername
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(35, 80);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(60, 15);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // txtUsername
            txtUsername.Location = new System.Drawing.Point(130, 76);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(200, 23);
            txtUsername.TabIndex = 2;
            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(35, 120);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(57, 15);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // txtPassword
            txtPassword.Location = new System.Drawing.Point(130, 116);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(200, 23);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // btnLogin
            btnLogin.Location = new System.Drawing.Point(130, 160);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(95, 27);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = true;
            // LoginForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(380, 230);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblHeading);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "CodeMetics - Employee Login";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
