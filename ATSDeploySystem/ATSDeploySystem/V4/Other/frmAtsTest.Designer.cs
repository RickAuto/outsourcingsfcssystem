namespace ATSDeploySystem.V4.Other
{
    partial class frmAtsTest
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
            this.input_key = new AntdUI.Input();
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.button_add = new AntdUI.Button();
            this.pagination1 = new AntdUI.Pagination();
            this.table_data = new AntdUI.Table();
            this.flowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // input_key
            // 
            this.input_key.Dock = System.Windows.Forms.DockStyle.Top;
            this.input_key.Location = new System.Drawing.Point(0, 35);
            this.input_key.Name = "input_key";
            this.input_key.PlaceholderText = "請輸入要查詢的關鍵詞";
            this.input_key.Size = new System.Drawing.Size(539, 40);
            this.input_key.TabIndex = 1;
            // 
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.Controls.Add(this.button_add);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowPanel1.Location = new System.Drawing.Point(0, 75);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.Size = new System.Drawing.Size(539, 45);
            this.flowPanel1.TabIndex = 2;
            // 
            // button_add
            // 
            this.button_add.Location = new System.Drawing.Point(461, 3);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(75, 39);
            this.button_add.TabIndex = 0;
            this.button_add.Text = "新增";
            this.button_add.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(119)))), ((int)(((byte)(255)))));
            this.button_add.Type = AntdUI.TTypeMini.Primary;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // pagination1
            // 
            this.pagination1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pagination1.Location = new System.Drawing.Point(0, 505);
            this.pagination1.Name = "pagination1";
            this.pagination1.Size = new System.Drawing.Size(539, 43);
            this.pagination1.TabIndex = 3;
            this.pagination1.Text = "pagination1";
            this.pagination1.ValueChanged += new AntdUI.PageValueEventHandler(this.pagination1_ValueChanged);
            this.pagination1.ShowTotalChanged += new AntdUI.PageValueRtEventHandler(this.pagination1_ShowTotalChanged);
            // 
            // table_data
            // 
            this.table_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table_data.Gap = 12;
            this.table_data.Location = new System.Drawing.Point(0, 120);
            this.table_data.Name = "table_data";
            this.table_data.Size = new System.Drawing.Size(539, 385);
            this.table_data.TabIndex = 4;
            this.table_data.Text = "table1";
            this.table_data.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table_data_CellButtonClick);
            // 
            // frmAtsTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(539, 548);
            this.Controls.Add(this.table_data);
            this.Controls.Add(this.pagination1);
            this.Controls.Add(this.flowPanel1);
            this.Controls.Add(this.input_key);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmAtsTest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAtsTest";
            this.Load += new System.EventHandler(this.frmAtsTest_Load);
            this.Controls.SetChildIndex(this.input_key, 0);
            this.Controls.SetChildIndex(this.flowPanel1, 0);
            this.Controls.SetChildIndex(this.pagination1, 0);
            this.Controls.SetChildIndex(this.table_data, 0);
            this.flowPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Input input_key;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button_add;
        private AntdUI.Pagination pagination1;
        private AntdUI.Table table_data;
    }
}