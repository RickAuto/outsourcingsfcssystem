namespace ATSDeploySystem
{
    partial class LoginForm
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置 Managed 資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.LoginPasswd = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LoginCount = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Warehouse10S = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cobCompany = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // LoginPasswd
            // 
            this.LoginPasswd.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LoginPasswd.Location = new System.Drawing.Point(71, 55);
            this.LoginPasswd.Name = "LoginPasswd";
            this.LoginPasswd.PasswordChar = '*';
            this.LoginPasswd.Size = new System.Drawing.Size(165, 30);
            this.LoginPasswd.TabIndex = 19;
            this.LoginPasswd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LoginPasswd_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(10, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 19);
            this.label2.TabIndex = 21;
            this.label2.Text = "密碼：";
            // 
            // LoginCount
            // 
            this.LoginCount.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LoginCount.Location = new System.Drawing.Point(71, 16);
            this.LoginCount.Name = "LoginCount";
            this.LoginCount.Size = new System.Drawing.Size(165, 30);
            this.LoginCount.TabIndex = 18;
            this.LoginCount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LoginCount_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(10, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 19);
            this.label4.TabIndex = 20;
            this.label4.Text = "帳號：";
            // 
            // Warehouse10S
            // 
            this.Warehouse10S.BackColor = System.Drawing.Color.Transparent;
            this.Warehouse10S.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Warehouse10S.BackgroundImage")));
            this.Warehouse10S.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Warehouse10S.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Warehouse10S.ForeColor = System.Drawing.Color.Red;
            this.Warehouse10S.Location = new System.Drawing.Point(242, 37);
            this.Warehouse10S.Name = "Warehouse10S";
            this.Warehouse10S.Size = new System.Drawing.Size(76, 69);
            this.Warehouse10S.TabIndex = 17;
            this.Warehouse10S.UseVisualStyleBackColor = false;
            this.Warehouse10S.Click += new System.EventHandler(this.Warehouse10S_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(10, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 19);
            this.label1.TabIndex = 22;
            this.label1.Text = "廠別：";
            // 
            // cobCompany
            // 
            this.cobCompany.Font = new System.Drawing.Font("新細明體", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cobCompany.FormattingEnabled = true;
            this.cobCompany.ItemHeight = 20;
            this.cobCompany.Items.AddRange(new object[] {
            "HXH",
            "NYC-CQ",
            "HHT",
            "SF",
            "ZT",
            "JH",
            "HXH2",
            "NYC"});
            this.cobCompany.Location = new System.Drawing.Point(71, 91);
            this.cobCompany.Name = "cobCompany";
            this.cobCompany.Size = new System.Drawing.Size(165, 28);
            this.cobCompany.TabIndex = 23;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(328, 137);
            this.Controls.Add(this.cobCompany);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LoginPasswd);
            this.Controls.Add(this.LoginCount);
            this.Controls.Add(this.Warehouse10S);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.Text = "登陸界面";
            this.Load += new System.EventHandler(this.LDSAutoMachineATS_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox LoginPasswd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox LoginCount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Warehouse10S;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cobCompany;
    }
}

