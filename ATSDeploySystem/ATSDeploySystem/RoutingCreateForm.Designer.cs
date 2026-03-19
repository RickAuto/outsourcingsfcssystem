namespace ATSDeploySystem
{
    partial class RoutingCreateForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RoutingCreateForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnSyncCompany = new Sunny.UI.UIButton();
            this.btn_Frozen = new System.Windows.Forms.Button();
            this.dg_SearchStationDetails = new System.Windows.Forms.DataGridView();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dg_SerachPNDetails = new System.Windows.Forms.DataGridView();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmb_SearchPN = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cmb_SearchModel = new System.Windows.Forms.ComboBox();
            this.btn_Approve = new System.Windows.Forms.Button();
            this.btn_SerachRouting = new System.Windows.Forms.Button();
            this.btn_SerachPN = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dg_addstation = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_pn = new System.Windows.Forms.ComboBox();
            this.cmb_AddStationName = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmb_AddStationNo = new System.Windows.Forms.ComboBox();
            this.txt_model = new System.Windows.Forms.ComboBox();
            this.button3 = new System.Windows.Forms.Button();
            this.cmb_AddStationStyle = new System.Windows.Forms.ComboBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.txt_Function = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg_SearchStationDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dg_SerachPNDetails)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg_addstation)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(2, 35);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(987, 538);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 26);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(979, 508);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Routing建立";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.btnSyncCompany);
            this.panel2.Controls.Add(this.btn_Frozen);
            this.panel2.Controls.Add(this.dg_SearchStationDetails);
            this.panel2.Controls.Add(this.dg_SerachPNDetails);
            this.panel2.Controls.Add(this.cmb_SearchPN);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.cmb_SearchModel);
            this.panel2.Controls.Add(this.btn_Approve);
            this.panel2.Controls.Add(this.btn_SerachRouting);
            this.panel2.Controls.Add(this.btn_SerachPN);
            this.panel2.Location = new System.Drawing.Point(397, 6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(576, 456);
            this.panel2.TabIndex = 29;
            // 
            // btnSyncCompany
            // 
            this.btnSyncCompany.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSyncCompany.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSyncCompany.Location = new System.Drawing.Point(41, 189);
            this.btnSyncCompany.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSyncCompany.Name = "btnSyncCompany";
            this.btnSyncCompany.Size = new System.Drawing.Size(117, 28);
            this.btnSyncCompany.TabIndex = 28;
            this.btnSyncCompany.Text = "同步外包商資料";
            this.btnSyncCompany.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSyncCompany.Click += new System.EventHandler(this.btnSyncCompany_Click);
            // 
            // btn_Frozen
            // 
            this.btn_Frozen.Location = new System.Drawing.Point(41, 160);
            this.btn_Frozen.Name = "btn_Frozen";
            this.btn_Frozen.Size = new System.Drawing.Size(117, 23);
            this.btn_Frozen.TabIndex = 27;
            this.btn_Frozen.Text = "禁用当前Routing";
            this.btn_Frozen.UseVisualStyleBackColor = true;
            this.btn_Frozen.Click += new System.EventHandler(this.btn_Frozen_Click);
            // 
            // dg_SearchStationDetails
            // 
            this.dg_SearchStationDetails.AllowUserToAddRows = false;
            this.dg_SearchStationDetails.AllowUserToDeleteRows = false;
            this.dg_SearchStationDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_SearchStationDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7});
            this.dg_SearchStationDetails.Location = new System.Drawing.Point(175, 3);
            this.dg_SearchStationDetails.Name = "dg_SearchStationDetails";
            this.dg_SearchStationDetails.ReadOnly = true;
            this.dg_SearchStationDetails.RowTemplate.Height = 24;
            this.dg_SearchStationDetails.Size = new System.Drawing.Size(394, 214);
            this.dg_SearchStationDetails.TabIndex = 26;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column4.HeaderText = "No";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 48;
            // 
            // Column5
            // 
            this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column5.HeaderText = "Ver";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 56;
            // 
            // Column6
            // 
            this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column6.HeaderText = "站别类型";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 96;
            // 
            // Column7
            // 
            this.Column7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column7.HeaderText = "站别名称";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 96;
            // 
            // dg_SerachPNDetails
            // 
            this.dg_SerachPNDetails.AllowUserToAddRows = false;
            this.dg_SerachPNDetails.AllowUserToDeleteRows = false;
            this.dg_SerachPNDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_SerachPNDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column8,
            this.Column9,
            this.Column10,
            this.Column11,
            this.Column12,
            this.Column13,
            this.Column14,
            this.Column15});
            this.dg_SerachPNDetails.Location = new System.Drawing.Point(8, 223);
            this.dg_SerachPNDetails.Name = "dg_SerachPNDetails";
            this.dg_SerachPNDetails.ReadOnly = true;
            this.dg_SerachPNDetails.RowTemplate.Height = 24;
            this.dg_SerachPNDetails.Size = new System.Drawing.Size(566, 216);
            this.dg_SerachPNDetails.TabIndex = 16;
            // 
            // Column8
            // 
            this.Column8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column8.HeaderText = "机种";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            this.Column8.Width = 64;
            // 
            // Column9
            // 
            this.Column9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column9.HeaderText = "料号";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            this.Column9.Width = 64;
            // 
            // Column10
            // 
            this.Column10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column10.HeaderText = "Ver";
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            this.Column10.Width = 56;
            // 
            // Column11
            // 
            this.Column11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column11.HeaderText = "状态";
            this.Column11.Name = "Column11";
            this.Column11.ReadOnly = true;
            this.Column11.Width = 64;
            // 
            // Column12
            // 
            this.Column12.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column12.HeaderText = "创建人";
            this.Column12.Name = "Column12";
            this.Column12.ReadOnly = true;
            this.Column12.Width = 80;
            // 
            // Column13
            // 
            this.Column13.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column13.HeaderText = "创建时间";
            this.Column13.Name = "Column13";
            this.Column13.ReadOnly = true;
            this.Column13.Width = 96;
            // 
            // Column14
            // 
            this.Column14.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column14.HeaderText = "Approve人";
            this.Column14.Name = "Column14";
            this.Column14.ReadOnly = true;
            this.Column14.Width = 104;
            // 
            // Column15
            // 
            this.Column15.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column15.HeaderText = "Approve时间";
            this.Column15.Name = "Column15";
            this.Column15.ReadOnly = true;
            this.Column15.Width = 120;
            // 
            // cmb_SearchPN
            // 
            this.cmb_SearchPN.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SearchPN.FormattingEnabled = true;
            this.cmb_SearchPN.Location = new System.Drawing.Point(41, 46);
            this.cmb_SearchPN.Name = "cmb_SearchPN";
            this.cmb_SearchPN.Size = new System.Drawing.Size(128, 20);
            this.cmb_SearchPN.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(6, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 12);
            this.label7.TabIndex = 11;
            this.label7.Text = "料号";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.Location = new System.Drawing.Point(6, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(29, 12);
            this.label9.TabIndex = 9;
            this.label9.Text = "机种";
            // 
            // cmb_SearchModel
            // 
            this.cmb_SearchModel.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SearchModel.FormattingEnabled = true;
            this.cmb_SearchModel.Location = new System.Drawing.Point(41, 12);
            this.cmb_SearchModel.Name = "cmb_SearchModel";
            this.cmb_SearchModel.Size = new System.Drawing.Size(128, 20);
            this.cmb_SearchModel.TabIndex = 10;
            // 
            // btn_Approve
            // 
            this.btn_Approve.Location = new System.Drawing.Point(41, 131);
            this.btn_Approve.Name = "btn_Approve";
            this.btn_Approve.Size = new System.Drawing.Size(117, 23);
            this.btn_Approve.TabIndex = 23;
            this.btn_Approve.Text = "Approve当前Routing";
            this.btn_Approve.UseVisualStyleBackColor = true;
            this.btn_Approve.Click += new System.EventHandler(this.btn_Approve_Click);
            // 
            // btn_SerachRouting
            // 
            this.btn_SerachRouting.Location = new System.Drawing.Point(41, 102);
            this.btn_SerachRouting.Name = "btn_SerachRouting";
            this.btn_SerachRouting.Size = new System.Drawing.Size(117, 23);
            this.btn_SerachRouting.TabIndex = 22;
            this.btn_SerachRouting.Text = "查询当前Routing";
            this.btn_SerachRouting.UseVisualStyleBackColor = true;
            this.btn_SerachRouting.Click += new System.EventHandler(this.btn_SerachRouting_Click);
            // 
            // btn_SerachPN
            // 
            this.btn_SerachPN.Location = new System.Drawing.Point(41, 75);
            this.btn_SerachPN.Name = "btn_SerachPN";
            this.btn_SerachPN.Size = new System.Drawing.Size(117, 23);
            this.btn_SerachPN.TabIndex = 21;
            this.btn_SerachPN.Text = "查询当前料号";
            this.btn_SerachPN.UseVisualStyleBackColor = true;
            this.btn_SerachPN.Click += new System.EventHandler(this.button6_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.dg_addstation);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txt_pn);
            this.panel1.Controls.Add(this.cmb_AddStationName);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cmb_AddStationNo);
            this.panel1.Controls.Add(this.txt_model);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.cmb_AddStationStyle);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Location = new System.Drawing.Point(6, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(385, 456);
            this.panel1.TabIndex = 28;
            // 
            // dg_addstation
            // 
            this.dg_addstation.AllowUserToAddRows = false;
            this.dg_addstation.AllowUserToDeleteRows = false;
            this.dg_addstation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_addstation.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column3,
            this.Column1,
            this.Column2});
            this.dg_addstation.Location = new System.Drawing.Point(3, 131);
            this.dg_addstation.Name = "dg_addstation";
            this.dg_addstation.ReadOnly = true;
            this.dg_addstation.RowTemplate.Height = 24;
            this.dg_addstation.Size = new System.Drawing.Size(374, 308);
            this.dg_addstation.TabIndex = 16;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column3.HeaderText = "No";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 48;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column1.HeaderText = "站别类型";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 96;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column2.HeaderText = "站别名称";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 96;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(16, 107);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 26;
            this.label6.Text = "站别名称";
            // 
            // txt_pn
            // 
            this.txt_pn.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_pn.FormattingEnabled = true;
            this.txt_pn.Location = new System.Drawing.Point(226, 8);
            this.txt_pn.Name = "txt_pn";
            this.txt_pn.Size = new System.Drawing.Size(128, 20);
            this.txt_pn.TabIndex = 12;
            this.txt_pn.SelectedIndexChanged += new System.EventHandler(this.txt_pn_SelectedIndexChanged);
            this.txt_pn.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_pn_KeyPress);
            // 
            // cmb_AddStationName
            // 
            this.cmb_AddStationName.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_AddStationName.FormattingEnabled = true;
            this.cmb_AddStationName.Location = new System.Drawing.Point(69, 104);
            this.cmb_AddStationName.Name = "cmb_AddStationName";
            this.cmb_AddStationName.Size = new System.Drawing.Size(102, 20);
            this.cmb_AddStationName.TabIndex = 27;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(191, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 11;
            this.label2.Text = "料号";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(10, 43);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 24;
            this.label5.Text = "站别序号";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(34, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 9;
            this.label1.Text = "机种";
            // 
            // cmb_AddStationNo
            // 
            this.cmb_AddStationNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_AddStationNo.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_AddStationNo.FormattingEnabled = true;
            this.cmb_AddStationNo.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cmb_AddStationNo.Location = new System.Drawing.Point(69, 40);
            this.cmb_AddStationNo.Name = "cmb_AddStationNo";
            this.cmb_AddStationNo.Size = new System.Drawing.Size(102, 20);
            this.cmb_AddStationNo.TabIndex = 25;
            // 
            // txt_model
            // 
            this.txt_model.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_model.FormattingEnabled = true;
            this.txt_model.Location = new System.Drawing.Point(69, 8);
            this.txt_model.Name = "txt_model";
            this.txt_model.Size = new System.Drawing.Size(102, 20);
            this.txt_model.TabIndex = 10;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(225, 102);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(129, 23);
            this.button3.TabIndex = 23;
            this.button3.Text = "创建Routing";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // cmb_AddStationStyle
            // 
            this.cmb_AddStationStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_AddStationStyle.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_AddStationStyle.FormattingEnabled = true;
            this.cmb_AddStationStyle.Items.AddRange(new object[] {
            "投入站",
            "测试站",
            "串号站",
            "包装站"});
            this.cmb_AddStationStyle.Location = new System.Drawing.Point(69, 72);
            this.cmb_AddStationStyle.Name = "cmb_AddStationStyle";
            this.cmb_AddStationStyle.Size = new System.Drawing.Size(102, 20);
            this.cmb_AddStationStyle.TabIndex = 20;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(225, 70);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(129, 23);
            this.button2.TabIndex = 22;
            this.button2.Text = "删除选中站别";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(10, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 19;
            this.label4.Text = "站别类型";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(225, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(129, 23);
            this.button1.TabIndex = 21;
            this.button1.Text = "添加站别";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.tabPage2.Controls.Add(this.panel3);
            this.tabPage2.Location = new System.Drawing.Point(4, 26);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(979, 508);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "权限维护";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dataGridView2);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.button4);
            this.panel3.Controls.Add(this.txt_Function);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.button5);
            this.panel3.Controls.Add(this.txt_ID);
            this.panel3.Controls.Add(this.txt_Name);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(6, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(519, 420);
            this.panel3.TabIndex = 106;
            // 
            // dataGridView2
            // 
            this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(3, 164);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(513, 253);
            this.dataGridView2.TabIndex = 103;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label11.Font = new System.Drawing.Font("新細明體", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(197, 17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(174, 27);
            this.label11.TabIndex = 105;
            this.label11.Text = "人員權限維護";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label12.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label12.Location = new System.Drawing.Point(96, 135);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 19);
            this.label12.TabIndex = 96;
            this.label12.Text = "權限";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button4.Location = new System.Drawing.Point(332, 117);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(136, 41);
            this.button4.TabIndex = 104;
            this.button4.Text = "人員權限查詢";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // txt_Function
            // 
            this.txt_Function.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txt_Function.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_Function.FormattingEnabled = true;
            this.txt_Function.Items.AddRange(new object[] {
            "增加管理員",
            "增加作業員",
            "刪除人員權限"});
            this.txt_Function.Location = new System.Drawing.Point(149, 131);
            this.txt_Function.Name = "txt_Function";
            this.txt_Function.Size = new System.Drawing.Size(154, 27);
            this.txt_Function.TabIndex = 97;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label10.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(77, 63);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 19);
            this.label10.TabIndex = 98;
            this.label10.Text = "工號ID";
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button5.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button5.Location = new System.Drawing.Point(332, 63);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(136, 41);
            this.button5.TabIndex = 102;
            this.button5.Text = "更改人員權限";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // txt_ID
            // 
            this.txt_ID.AcceptsReturn = true;
            this.txt_ID.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_ID.Location = new System.Drawing.Point(149, 57);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.Size = new System.Drawing.Size(154, 30);
            this.txt_ID.TabIndex = 99;
            // 
            // txt_Name
            // 
            this.txt_Name.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_Name.Location = new System.Drawing.Point(149, 94);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(154, 30);
            this.txt_Name.TabIndex = 101;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label3.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(96, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 19);
            this.label3.TabIndex = 100;
            this.label3.Text = "姓名";
            // 
            // tabPage3
            // 
            this.tabPage3.Location = new System.Drawing.Point(4, 26);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(979, 508);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "工單Routing";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // RoutingCreateForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(991, 541);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "RoutingCreateForm";
            this.Text = "RoutingCreateForm";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 991, 461);
            this.Load += new System.EventHandler(this.RoutingCreateForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg_SearchStationDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dg_SerachPNDetails)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg_addstation)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dg_SerachPNDetails;
        private System.Windows.Forms.ComboBox cmb_SearchPN;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmb_SearchModel;
        private System.Windows.Forms.Button btn_Approve;
        private System.Windows.Forms.Button btn_SerachRouting;
        private System.Windows.Forms.Button btn_SerachPN;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dg_addstation;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox txt_pn;
        private System.Windows.Forms.ComboBox cmb_AddStationName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmb_AddStationNo;
        private System.Windows.Forms.ComboBox txt_model;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ComboBox cmb_AddStationStyle;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn_Frozen;
        private System.Windows.Forms.DataGridView dg_SearchStationDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column13;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column14;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column15;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox txt_Function;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel3;
		private Sunny.UI.UIButton btnSyncCompany;
		private System.Windows.Forms.TabPage tabPage3;
	}
}