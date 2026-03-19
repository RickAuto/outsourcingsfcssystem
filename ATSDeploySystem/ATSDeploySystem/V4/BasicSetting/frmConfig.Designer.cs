namespace ATSDeploySystem.V4.BasicSetting
{
    partial class frmConfig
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
            this.panel1 = new AntdUI.Panel();
            this.button_add = new AntdUI.Button();
            this.button_query = new AntdUI.Button();
            this.input_key = new AntdUI.Input();
            this.table1 = new AntdUI.Table();
            this.pagination1 = new AntdUI.Pagination();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button_add);
            this.panel1.Controls.Add(this.button_query);
            this.panel1.Controls.Add(this.input_key);
            this.panel1.Controls.Add(this.table1);
            this.panel1.Controls.Add(this.pagination1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(549, 463);
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // button_add
            // 
            this.button_add.Location = new System.Drawing.Point(361, 18);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(90, 46);
            this.button_add.TabIndex = 4;
            this.button_add.Text = "新增";
            this.button_add.Type = AntdUI.TTypeMini.Primary;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // button_query
            // 
            this.button_query.Location = new System.Drawing.Point(250, 18);
            this.button_query.Name = "button_query";
            this.button_query.Size = new System.Drawing.Size(90, 46);
            this.button_query.TabIndex = 3;
            this.button_query.Text = "查詢";
            this.button_query.Type = AntdUI.TTypeMini.Success;
            this.button_query.Click += new System.EventHandler(this.button_query_Click);
            // 
            // input_key
            // 
            this.input_key.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_key.Location = new System.Drawing.Point(12, 18);
            this.input_key.Name = "input_key";
            this.input_key.PlaceholderText = "查詢關鍵詞";
            this.input_key.Size = new System.Drawing.Size(220, 46);
            this.input_key.TabIndex = 2;
            // 
            // table1
            // 
            this.table1.BackColor = System.Drawing.Color.White;
            this.table1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 93);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(549, 339);
            this.table1.TabIndex = 1;
            this.table1.Text = "table1";
            this.table1.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table1_CellButtonClick);
            // 
            // pagination1
            // 
            this.pagination1.BackColor = System.Drawing.Color.White;
            this.pagination1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pagination1.Location = new System.Drawing.Point(0, 432);
            this.pagination1.Name = "pagination1";
            this.pagination1.Size = new System.Drawing.Size(549, 31);
            this.pagination1.TabIndex = 0;
            this.pagination1.Text = "pagination1";
            this.pagination1.ValueChanged += new AntdUI.PageValueEventHandler(this.pagination1_ValueChanged);
            this.pagination1.ShowTotalChanged += new AntdUI.PageValueRtEventHandler(this.pagination1_ShowTotalChanged);
            // 
            // frmConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(549, 498);
            this.Controls.Add(this.panel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmConfig_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Table table1;
        private AntdUI.Pagination pagination1;
        private AntdUI.Input input_key;
        private AntdUI.Button button_add;
        private AntdUI.Button button_query;
    }
}