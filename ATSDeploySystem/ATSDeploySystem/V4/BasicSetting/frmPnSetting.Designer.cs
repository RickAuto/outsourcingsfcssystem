namespace ATSDeploySystem
{
    partial class frmPnSetting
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
            this.flowLayoutPanel1 = new AntdUI.In.FlowLayoutPanel();
            this.input_pn = new AntdUI.Input();
            this.button1 = new AntdUI.Button();
            this.button_search = new AntdUI.Button();
            this.panel1 = new AntdUI.Panel();
            this.table1 = new AntdUI.Table();
            this.pagination1 = new AntdUI.Pagination();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.flowLayoutPanel1.Controls.Add(this.input_pn);
            this.flowLayoutPanel1.Controls.Add(this.button_search);
            this.flowLayoutPanel1.Controls.Add(this.button1);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 35);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(764, 49);
            this.flowLayoutPanel1.TabIndex = 3;
            // 
            // input_pn
            // 
            this.input_pn.Location = new System.Drawing.Point(3, 3);
            this.input_pn.Name = "input_pn";
            this.input_pn.PlaceholderText = "查詢的料號";
            this.input_pn.Size = new System.Drawing.Size(183, 43);
            this.input_pn.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button1.IconSvg = "PlusOutlined";
            this.button1.Location = new System.Drawing.Point(300, 3);
            this.button1.Name = "button1";
            this.button1.Radius = 2;
            this.button1.Size = new System.Drawing.Size(102, 43);
            this.button1.TabIndex = 0;
            this.button1.Text = "新增";
            this.button1.Type = AntdUI.TTypeMini.Primary;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button_search
            // 
            this.button_search.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button_search.IconSvg = "SearchOutlined";
            this.button_search.Location = new System.Drawing.Point(192, 3);
            this.button_search.Name = "button_search";
            this.button_search.Radius = 2;
            this.button_search.Size = new System.Drawing.Size(102, 43);
            this.button_search.TabIndex = 4;
            this.button_search.Tag = "";
            this.button_search.Text = "查詢";
            this.button_search.Type = AntdUI.TTypeMini.Success;
            this.button_search.Click += new System.EventHandler(this.button_search_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.table1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 84);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(764, 488);
            this.panel1.TabIndex = 6;
            // 
            // table1
            // 
            this.table1.BackColor = System.Drawing.Color.White;
            this.table1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 0);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(764, 488);
            this.table1.TabIndex = 6;
            this.table1.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table1_CellButtonClick);
            // 
            // pagination1
            // 
            this.pagination1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pagination1.Location = new System.Drawing.Point(0, 539);
            this.pagination1.Name = "pagination1";
            this.pagination1.Size = new System.Drawing.Size(764, 33);
            this.pagination1.TabIndex = 7;
            this.pagination1.Text = "pagination1";
            this.pagination1.ValueChanged += new AntdUI.PageValueEventHandler(this.pagination1_ValueChanged);
            this.pagination1.ShowTotalChanged += new AntdUI.PageValueRtEventHandler(this.pagination1_ShowTotalChanged);
            // 
            // frmPnSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(764, 572);
            this.Controls.Add(this.pagination1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmPnSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmDictOper";
            this.Load += new System.EventHandler(this.frmPnSetting_Load);
            this.Controls.SetChildIndex(this.flowLayoutPanel1, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pagination1, 0);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private AntdUI.In.FlowLayoutPanel flowLayoutPanel1;
        private AntdUI.Button button1;
        private AntdUI.Button button_search;
        private AntdUI.Panel panel1;
        private AntdUI.Input input_pn;
        private AntdUI.Table table1;
        private AntdUI.Pagination pagination1;
    }
}