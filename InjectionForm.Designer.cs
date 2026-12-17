namespace InjectionDemo
{
    partial class InjectionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnUnsafe = new System.Windows.Forms.Button();
            this.btnSafe = new System.Windows.Forms.Button();
            this.lblSqlHeader = new System.Windows.Forms.Label();
            this.txtSql = new System.Windows.Forms.TextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
        
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(256, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Why we ALWAYS use parameters";
         
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(22, 62);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(60, 15);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Username";
          
            this.txtUsername.Location = new System.Drawing.Point(94, 59);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(220, 23);
            this.txtUsername.TabIndex = 2;
            this.txtUsername.Text = "admin' --";
         
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(22, 98);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(57, 15);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password";
        
            this.txtPassword.Location = new System.Drawing.Point(94, 95);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(220, 23);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.Text = "wrongpass";
            this.txtPassword.UseSystemPasswordChar = true;
         
            this.btnUnsafe.BackColor = System.Drawing.Color.MistyRose;
            this.btnUnsafe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnsafe.Location = new System.Drawing.Point(338, 57);
            this.btnUnsafe.Name = "btnUnsafe";
            this.btnUnsafe.Size = new System.Drawing.Size(210, 28);
            this.btnUnsafe.TabIndex = 5;
            this.btnUnsafe.Text = "Login (UNSAFE)";
            this.btnUnsafe.UseVisualStyleBackColor = false;
            this.btnUnsafe.Click += new System.EventHandler(this.btnUnsafe_Click);
          
            this.btnSafe.BackColor = System.Drawing.Color.Honeydew;
            this.btnSafe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSafe.Location = new System.Drawing.Point(338, 93);
            this.btnSafe.Name = "btnSafe";
            this.btnSafe.Size = new System.Drawing.Size(210, 28);
            this.btnSafe.TabIndex = 6;
            this.btnSafe.Text = "Login (SAFE - parameters)";
            this.btnSafe.UseVisualStyleBackColor = false;
            this.btnSafe.Click += new System.EventHandler(this.btnSafe_Click);
          
            this.lblSqlHeader.AutoSize = true;
            this.lblSqlHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSqlHeader.Location = new System.Drawing.Point(22, 138);
            this.lblSqlHeader.Name = "lblSqlHeader";
            this.lblSqlHeader.Size = new System.Drawing.Size(141, 15);
            this.lblSqlHeader.TabIndex = 7;
            this.lblSqlHeader.Text = "SQL text sent to SQL Server:";
         
            this.txtSql.BackColor = System.Drawing.Color.White;
            this.txtSql.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtSql.Location = new System.Drawing.Point(25, 160);
            this.txtSql.Multiline = true;
            this.txtSql.Name = "txtSql";
            this.txtSql.ReadOnly = true;
            this.txtSql.Size = new System.Drawing.Size(523, 125);
            this.txtSql.TabIndex = 8;
         
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(22, 302);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 19);
            this.lblResult.TabIndex = 9;
         
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(574, 342);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtSql);
            this.Controls.Add(this.lblSqlHeader);
            this.Controls.Add(this.btnSafe);
            this.Controls.Add(this.btnUnsafe);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "InjectionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SQL Injection Demo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnUnsafe;
        private System.Windows.Forms.Button btnSafe;
        private System.Windows.Forms.Label lblSqlHeader;
        private System.Windows.Forms.TextBox txtSql;
        private System.Windows.Forms.Label lblResult;
    }
}
