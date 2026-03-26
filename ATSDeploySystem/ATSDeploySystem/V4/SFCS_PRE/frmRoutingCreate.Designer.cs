namespace ATSDeploySystem.V4.SFCS_PRE
{
    partial class frmRoutingCreate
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
            AntdUI.Tabs.StyleCard2 styleCard21 = new AntdUI.Tabs.StyleCard2();
            this.tabs1 = new AntdUI.Tabs();
            this.tabPage1 = new AntdUI.TabPage();
            this.input_ver = new AntdUI.Input();
            this.label3 = new AntdUI.Label();
            this.table_routing = new AntdUI.Table();
            this.pagination1 = new AntdUI.Pagination();
            this.button_search = new AntdUI.Button();
            this.button_add = new AntdUI.Button();
            this.select_pn = new AntdUI.Select();
            this.select_model = new AntdUI.Select();
            this.label2 = new AntdUI.Label();
            this.label1 = new AntdUI.Label();
            this.tabPage2 = new AntdUI.TabPage();
            this.button1 = new AntdUI.Button();
            this.btn_add = new AntdUI.Button();
            this.table1 = new AntdUI.Table();
            this.input_mo = new AntdUI.Input();
            this.label4 = new AntdUI.Label();
            this.tabs1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabs1
            // 
            this.tabs1.BackColor = System.Drawing.Color.White;
            this.tabs1.Controls.Add(this.tabPage1);
            this.tabs1.Controls.Add(this.tabPage2);
            this.tabs1.Cursor = System.Windows.Forms.Cursors.Default;
            this.tabs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs1.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabs1.Gap = 12;
            this.tabs1.Location = new System.Drawing.Point(0, 35);
            this.tabs1.Name = "tabs1";
            this.tabs1.Pages.Add(this.tabPage1);
            this.tabs1.Pages.Add(this.tabPage2);
            this.tabs1.Size = new System.Drawing.Size(778, 517);
            styleCard21.Closable = AntdUI.Tabs.StyleCard2.CloseType.none;
            this.tabs1.Style = styleCard21;
            this.tabs1.TabIndex = 1;
            this.tabs1.Type = AntdUI.TabType.Card2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.input_ver);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.table_routing);
            this.tabPage1.Controls.Add(this.pagination1);
            this.tabPage1.Controls.Add(this.button_search);
            this.tabPage1.Controls.Add(this.button_add);
            this.tabPage1.Controls.Add(this.select_pn);
            this.tabPage1.Controls.Add(this.select_model);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage1.Location = new System.Drawing.Point(0, 34);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(778, 483);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "料號Routing";
            // 
            // input_ver
            // 
            this.input_ver.Location = new System.Drawing.Point(549, 14);
            this.input_ver.Name = "input_ver";
            this.input_ver.Size = new System.Drawing.Size(150, 40);
            this.input_ver.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(485, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 23);
            this.label3.TabIndex = 15;
            this.label3.Text = "版本：";
            // 
            // table_routing
            // 
            this.table_routing.Bordered = true;
            this.table_routing.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.table_routing.Gap = 12;
            this.table_routing.Location = new System.Drawing.Point(0, 138);
            this.table_routing.Name = "table_routing";
            this.table_routing.Size = new System.Drawing.Size(778, 314);
            this.table_routing.TabIndex = 14;
            this.table_routing.Text = "table1";
            this.table_routing.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table_routing_CellButtonClick);
            // 
            // pagination1
            // 
            this.pagination1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pagination1.Location = new System.Drawing.Point(0, 452);
            this.pagination1.Name = "pagination1";
            this.pagination1.Size = new System.Drawing.Size(778, 31);
            this.pagination1.TabIndex = 13;
            this.pagination1.Text = "pagination1";
            this.pagination1.ValueChanged += new AntdUI.PageValueEventHandler(this.pagination1_ValueChanged);
            this.pagination1.ShowTotalChanged += new AntdUI.PageValueRtEventHandler(this.pagination1_ShowTotalChanged);
            // 
            // button_search
            // 
            this.button_search.Location = new System.Drawing.Point(519, 80);
            this.button_search.Name = "button_search";
            this.button_search.Size = new System.Drawing.Size(75, 40);
            this.button_search.TabIndex = 12;
            this.button_search.Text = "查詢";
            this.button_search.Type = AntdUI.TTypeMini.Success;
            this.button_search.Click += new System.EventHandler(this.button_search_Click);
            // 
            // button_add
            // 
            this.button_add.Location = new System.Drawing.Point(624, 80);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(75, 40);
            this.button_add.TabIndex = 11;
            this.button_add.Text = "新增";
            this.button_add.Type = AntdUI.TTypeMini.Primary;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // select_pn
            // 
            this.select_pn.Location = new System.Drawing.Point(309, 14);
            this.select_pn.Name = "select_pn";
            this.select_pn.Size = new System.Drawing.Size(150, 40);
            this.select_pn.TabIndex = 6;
            // 
            // select_model
            // 
            this.select_model.Location = new System.Drawing.Point(88, 14);
            this.select_model.Name = "select_model";
            this.select_model.Size = new System.Drawing.Size(150, 40);
            this.select_model.TabIndex = 5;
            this.select_model.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_model_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(245, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "料號：";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(46, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "機種：";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.btn_add);
            this.tabPage2.Controls.Add(this.table1);
            this.tabPage2.Controls.Add(this.input_mo);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Location = new System.Drawing.Point(-1556, -966);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(778, 483);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "工單routing";
            // 
            // button1
            // 
            this.button1.JoinMode = AntdUI.TJoinMode.Right;
            this.button1.Location = new System.Drawing.Point(435, 17);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 46);
            this.button1.TabIndex = 13;
            this.button1.Text = "查詢";
            this.button1.Type = AntdUI.TTypeMini.Success;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(555, 17);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(75, 46);
            this.btn_add.TabIndex = 12;
            this.btn_add.Text = "新增";
            this.btn_add.Type = AntdUI.TTypeMini.Primary;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // table1
            // 
            this.table1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 113);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(778, 370);
            this.table1.TabIndex = 2;
            this.table1.Text = "table1";
            this.table1.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table1_CellButtonClick);
            // 
            // input_mo
            // 
            this.input_mo.JoinMode = AntdUI.TJoinMode.Left;
            this.input_mo.Location = new System.Drawing.Point(140, 17);
            this.input_mo.Name = "input_mo";
            this.input_mo.Size = new System.Drawing.Size(298, 46);
            this.input_mo.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(97, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 23);
            this.label4.TabIndex = 0;
            this.label4.Text = "工單：";
            // 
            // frmRoutingCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(778, 552);
            this.Controls.Add(this.tabs1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmRoutingCreate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmRoutingCreate";
            this.Load += new System.EventHandler(this.frmRoutingCreate_Load);
            this.Controls.SetChildIndex(this.tabs1, 0);
            this.tabs1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Tabs tabs1;
        private AntdUI.TabPage tabPage1;
        private AntdUI.TabPage tabPage2;
        private AntdUI.Label label2;
        private AntdUI.Label label1;
        private AntdUI.Select select_pn;
        private AntdUI.Select select_model;
        private AntdUI.Button button_search;
        private AntdUI.Button button_add;
        private AntdUI.Table table_routing;
        private AntdUI.Pagination pagination1;
        private AntdUI.Input input_ver;
        private AntdUI.Label label3;
        private AntdUI.Input input_mo;
        private AntdUI.Label label4;
        private AntdUI.Table table1;
        private AntdUI.Button button1;
        private AntdUI.Button btn_add;
    }
}