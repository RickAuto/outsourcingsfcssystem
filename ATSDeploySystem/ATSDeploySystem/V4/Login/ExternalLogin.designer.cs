namespace ATSDeploySystem
{
    partial class ExternalLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExternalLogin));
            this.pageHeader1 = new AntdUI.PageHeader();
            this.panel1 = new AntdUI.Panel();
            this.btnClose = new AntdUI.Button();
            this.alert1 = new AntdUI.Alert();
            this.btnLogin = new AntdUI.Button();
            this.txtPassword = new AntdUI.Input();
            this.txtUserName = new AntdUI.Input();
            this.label2 = new AntdUI.Label();
            this.label1 = new AntdUI.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageHeader1
            // 
            this.pageHeader1.BackgroundImage = global::ATSDeploySystem.Properties.Resources.bg_top;
            this.pageHeader1.CloseSize = 42;
            this.pageHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Bold);
            this.pageHeader1.ForeColor = System.Drawing.Color.White;
            this.pageHeader1.Gap = 400;
            this.pageHeader1.Location = new System.Drawing.Point(0, 0);
            this.pageHeader1.MaximizeBox = false;
            this.pageHeader1.MinimizeBox = false;
            this.pageHeader1.Name = "pageHeader1";
            this.pageHeader1.Size = new System.Drawing.Size(1047, 84);
            this.pageHeader1.TabIndex = 13;
            this.pageHeader1.Text = "SFCS Application";
            this.pageHeader1.UseForeColorDrawIcons = true;
            this.pageHeader1.UseSystemStyleColor = true;
            this.pageHeader1.UseTitleFont = true;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::ATSDeploySystem.Properties.Resources.Enterprise_Background_Globe;
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.alert1);
            this.panel1.Controls.Add(this.btnLogin);
            this.panel1.Controls.Add(this.txtPassword);
            this.panel1.Controls.Add(this.txtUserName);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 84);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1047, 495);
            this.panel1.TabIndex = 14;
            this.panel1.Text = "panel1";
            // 
            // btnClose
            // 
            this.btnClose.BorderWidth = 2F;
            this.btnClose.Location = new System.Drawing.Point(575, 188);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(139, 40);
            this.btnClose.TabIndex = 19;
            this.btnClose.Text = "關閉";
            this.btnClose.Type = AntdUI.TTypeMini.Error;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // alert1
            // 
            this.alert1.Location = new System.Drawing.Point(376, 152);
            this.alert1.Name = "alert1";
            this.alert1.Size = new System.Drawing.Size(314, 30);
            this.alert1.TabIndex = 18;
            this.alert1.Text = "";
            // 
            // btnLogin
            // 
            this.btnLogin.BorderWidth = 2F;
            this.btnLogin.Location = new System.Drawing.Point(376, 188);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(150, 40);
            this.btnLogin.TabIndex = 17;
            this.btnLogin.Text = "登录";
            this.btnLogin.Type = AntdUI.TTypeMini.Primary;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(460, 106);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "請輸入密碼（廠內使用開機密碼）";
            this.txtPassword.Size = new System.Drawing.Size(230, 40);
            this.txtPassword.TabIndex = 16;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(460, 60);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.PlaceholderText = "請輸入工號";
            this.txtUserName.Size = new System.Drawing.Size(230, 40);
            this.txtUserName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(376, 106);
            this.label2.Name = "label2";
            this.label2.PrefixSvg = "LockOutlined";
            this.label2.Size = new System.Drawing.Size(50, 40);
            this.label2.TabIndex = 14;
            this.label2.Text = "密码";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.label1.IconRatio = 1F;
            this.label1.Location = new System.Drawing.Point(376, 60);
            this.label1.Margin = new System.Windows.Forms.Padding(4);
            this.label1.Name = "label1";
            this.label1.PrefixSvg = "UserOutlined";
            this.label1.Size = new System.Drawing.Size(58, 50);
            this.label1.TabIndex = 13;
            this.label1.Text = "账号";
            // 
            // ExternalLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1047, 579);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pageHeader1);
            this.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.ForeColor = System.Drawing.Color.Black;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ExternalLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Activated += new System.EventHandler(this.ExternalLogin_Activated);
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private AntdUI.PageHeader pageHeader1;
        private AntdUI.Panel panel1;
        private AntdUI.Alert alert1;
        private AntdUI.Button btnLogin;
        private AntdUI.Input txtPassword;
        private AntdUI.Input txtUserName;
        private AntdUI.Label label2;
        private AntdUI.Label label1;
        private AntdUI.Button btnClose;
    }
}

