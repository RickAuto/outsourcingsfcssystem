namespace ATSDeploySystem.V4.BasicSetting
{
    partial class frmUserManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.virtualPanel1 = new AntdUI.VirtualPanel();
            this.pageHeader1 = new AntdUI.PageHeader();
            this.button2 = new AntdUI.Button();
            this.button1 = new AntdUI.Button();
            this.input_key = new AntdUI.Input();
            this.pagination1 = new AntdUI.Pagination();
            this.table1 = new AntdUI.Table();
            this.pageHeader1.SuspendLayout();
            this.SuspendLayout();
            // 
            // virtualPanel1
            // 
            this.virtualPanel1.BackColor = System.Drawing.Color.White;
            this.virtualPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.virtualPanel1.Location = new System.Drawing.Point(0, 35);
            this.virtualPanel1.Name = "virtualPanel1";
            this.virtualPanel1.Size = new System.Drawing.Size(719, 415);
            this.virtualPanel1.TabIndex = 1;
            // 
            // pageHeader1
            // 
            this.pageHeader1.BackColor = System.Drawing.Color.White;
            this.pageHeader1.Controls.Add(this.button2);
            this.pageHeader1.Controls.Add(this.button1);
            this.pageHeader1.Controls.Add(this.input_key);
            this.pageHeader1.DividerShow = true;
            this.pageHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader1.Location = new System.Drawing.Point(0, 35);
            this.pageHeader1.Name = "pageHeader1";
            this.pageHeader1.Size = new System.Drawing.Size(719, 56);
            this.pageHeader1.TabIndex = 2;
            this.pageHeader1.Text = "";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(379, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(120, 50);
            this.button2.TabIndex = 2;
            this.button2.Text = "新增";
            this.button2.Type = AntdUI.TTypeMini.Primary;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(253, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 50);
            this.button1.TabIndex = 1;
            this.button1.Text = "查詢";
            this.button1.Type = AntdUI.TTypeMini.Warn;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // input_key
            // 
            this.input_key.Location = new System.Drawing.Point(12, 3);
            this.input_key.Name = "input_key";
            this.input_key.Size = new System.Drawing.Size(235, 50);
            this.input_key.TabIndex = 0;
            // 
            // pagination1
            // 
            this.pagination1.BackColor = System.Drawing.Color.White;
            this.pagination1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pagination1.Location = new System.Drawing.Point(0, 415);
            this.pagination1.Name = "pagination1";
            this.pagination1.Size = new System.Drawing.Size(719, 35);
            this.pagination1.TabIndex = 4;
            this.pagination1.Text = "pagination1";
            this.pagination1.ValueChanged += new AntdUI.PageValueEventHandler(this.pagination1_ValueChanged);
            this.pagination1.ShowTotalChanged += new AntdUI.PageValueRtEventHandler(this.pagination1_ShowTotalChanged);
            // 
            // table1
            // 
            this.table1.BackColor = System.Drawing.Color.White;
            this.table1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 91);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(719, 324);
            this.table1.TabIndex = 5;
            this.table1.Text = "table1";
            this.table1.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table1_CellButtonClick);
            // 
            // frmUserManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(719, 450);
            this.Controls.Add(this.table1);
            this.Controls.Add(this.pagination1);
            this.Controls.Add(this.pageHeader1);
            this.Controls.Add(this.virtualPanel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmUserManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmUserManager";
            this.Load += new System.EventHandler(this.frmUserManager_Load);
            this.Controls.SetChildIndex(this.virtualPanel1, 0);
            this.Controls.SetChildIndex(this.pageHeader1, 0);
            this.Controls.SetChildIndex(this.pagination1, 0);
            this.Controls.SetChildIndex(this.table1, 0);
            this.pageHeader1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.VirtualPanel virtualPanel1;
        private AntdUI.PageHeader pageHeader1;
        private AntdUI.Input input_key;
        private AntdUI.Button button2;
        private AntdUI.Button button1;
        private AntdUI.Pagination pagination1;
        private AntdUI.Table table1;
    }
}