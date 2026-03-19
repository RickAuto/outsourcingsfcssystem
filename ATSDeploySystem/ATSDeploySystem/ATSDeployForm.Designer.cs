namespace ATSDeploySystem
{
    partial class ATSDeployForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ATSDeployForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.自动部署 = new System.Windows.Forms.TabPage();
            this.cobOutCompany = new Sunny.UI.UIComboBox();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.btnSync = new Sunny.UI.UIButton();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txt_releaseremarks = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dg_StationShow = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.btu_Approve = new System.Windows.Forms.Button();
            this.btu_update = new System.Windows.Forms.Button();
            this.txt_model = new System.Windows.Forms.ComboBox();
            this.dg_ShowATSdeployDetails = new System.Windows.Forms.DataGridView();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.btu_serach = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_pn = new System.Windows.Forms.ComboBox();
            this.账号管理 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.txt_Function = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.自动部署.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg_StationShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dg_ShowATSdeployDetails)).BeginInit();
            this.账号管理.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.自动部署);
            this.tabControl1.Controls.Add(this.账号管理);
            this.tabControl1.Location = new System.Drawing.Point(0, 35);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(878, 565);
            this.tabControl1.TabIndex = 0;
            // 
            // 自动部署
            // 
            this.自动部署.BackColor = System.Drawing.SystemColors.Control;
            this.自动部署.Controls.Add(this.cobOutCompany);
            this.自动部署.Controls.Add(this.uiPanel1);
            this.自动部署.Controls.Add(this.btnSync);
            this.自动部署.Controls.Add(this.button4);
            this.自动部署.Controls.Add(this.button3);
            this.自动部署.Controls.Add(this.button2);
            this.自动部署.Controls.Add(this.txt_releaseremarks);
            this.自动部署.Controls.Add(this.label3);
            this.自动部署.Controls.Add(this.dg_StationShow);
            this.自动部署.Controls.Add(this.button1);
            this.自动部署.Controls.Add(this.btu_Approve);
            this.自动部署.Controls.Add(this.btu_update);
            this.自动部署.Controls.Add(this.txt_model);
            this.自动部署.Controls.Add(this.dg_ShowATSdeployDetails);
            this.自动部署.Controls.Add(this.label1);
            this.自动部署.Controls.Add(this.btu_serach);
            this.自动部署.Controls.Add(this.label2);
            this.自动部署.Controls.Add(this.txt_pn);
            this.自动部署.Location = new System.Drawing.Point(4, 26);
            this.自动部署.Name = "自动部署";
            this.自动部署.Padding = new System.Windows.Forms.Padding(3);
            this.自动部署.Size = new System.Drawing.Size(870, 535);
            this.自动部署.TabIndex = 0;
            this.自动部署.Text = "自动部署";
            // 
            // cobOutCompany
            // 
            this.cobOutCompany.DataSource = null;
            this.cobOutCompany.Enabled = false;
            this.cobOutCompany.FillColor = System.Drawing.Color.White;
            this.cobOutCompany.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cobOutCompany.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cobOutCompany.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cobOutCompany.Location = new System.Drawing.Point(24, 248);
            this.cobOutCompany.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cobOutCompany.MinimumSize = new System.Drawing.Size(63, 0);
            this.cobOutCompany.Name = "cobOutCompany";
            this.cobOutCompany.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cobOutCompany.Size = new System.Drawing.Size(100, 29);
            this.cobOutCompany.SymbolSize = 24;
            this.cobOutCompany.TabIndex = 0;
            this.cobOutCompany.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cobOutCompany.Watermark = "";
            // 
            // uiPanel1
            // 
            this.uiPanel1.AutoSize = true;
            this.uiPanel1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.uiPanel1.Location = new System.Drawing.Point(143, 208);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Size = new System.Drawing.Size(724, 91);
            this.uiPanel1.TabIndex = 16;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSync
            // 
            this.btnSync.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSync.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSync.Location = new System.Drawing.Point(24, 205);
            this.btnSync.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSync.Name = "btnSync";
            this.btnSync.Size = new System.Drawing.Size(100, 35);
            this.btnSync.TabIndex = 15;
            this.btnSync.Text = "同步外包商";
            this.btnSync.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSync.Click += new System.EventHandler(this.btnSync_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button4.Location = new System.Drawing.Point(21, 158);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(103, 39);
            this.button4.TabIndex = 14;
            this.button4.Text = "查询所有程序";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button3.Location = new System.Drawing.Point(143, 158);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(117, 39);
            this.button3.TabIndex = 13;
            this.button3.Text = "下载选中程序";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button2.Location = new System.Drawing.Point(21, 104);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(103, 39);
            this.button2.TabIndex = 12;
            this.button2.Text = "查询当站程序";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txt_releaseremarks
            // 
            this.txt_releaseremarks.Location = new System.Drawing.Point(277, 121);
            this.txt_releaseremarks.Multiline = true;
            this.txt_releaseremarks.Name = "txt_releaseremarks";
            this.txt_releaseremarks.Size = new System.Drawing.Size(105, 79);
            this.txt_releaseremarks.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(277, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "程序版本说明";
            // 
            // dg_StationShow
            // 
            this.dg_StationShow.AllowUserToAddRows = false;
            this.dg_StationShow.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dg_StationShow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_StationShow.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn5,
            this.Column12,
            this.Column10});
            this.dg_StationShow.Location = new System.Drawing.Point(397, 6);
            this.dg_StationShow.Name = "dg_StationShow";
            this.dg_StationShow.ReadOnly = true;
            this.dg_StationShow.RowTemplate.Height = 24;
            this.dg_StationShow.Size = new System.Drawing.Size(470, 199);
            this.dg_StationShow.TabIndex = 9;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn2.HeaderText = "Model";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 72;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn3.HeaderText = "PN";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 48;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn5.HeaderText = "StationNo";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Width = 104;
            // 
            // Column12
            // 
            this.Column12.HeaderText = "站别类型";
            this.Column12.Name = "Column12";
            this.Column12.ReadOnly = true;
            // 
            // Column10
            // 
            this.Column10.HeaderText = "站别名称";
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button1.Location = new System.Drawing.Point(143, 104);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(117, 40);
            this.button1.TabIndex = 8;
            this.button1.Text = "禁用选中程序";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btu_Approve
            // 
            this.btu_Approve.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btu_Approve.Location = new System.Drawing.Point(143, 50);
            this.btu_Approve.Name = "btu_Approve";
            this.btu_Approve.Size = new System.Drawing.Size(117, 39);
            this.btu_Approve.TabIndex = 7;
            this.btu_Approve.Text = "Approve选中程序";
            this.btu_Approve.UseVisualStyleBackColor = true;
            this.btu_Approve.Click += new System.EventHandler(this.btu_Approve_Click);
            // 
            // btu_update
            // 
            this.btu_update.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btu_update.Location = new System.Drawing.Point(279, 50);
            this.btu_update.Name = "btu_update";
            this.btu_update.Size = new System.Drawing.Size(103, 39);
            this.btu_update.TabIndex = 5;
            this.btu_update.Text = "上传当站程序";
            this.btu_update.UseVisualStyleBackColor = true;
            this.btu_update.Click += new System.EventHandler(this.btu_update_Click);
            // 
            // txt_model
            // 
            this.txt_model.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_model.FormattingEnabled = true;
            this.txt_model.Location = new System.Drawing.Point(68, 20);
            this.txt_model.Name = "txt_model";
            this.txt_model.Size = new System.Drawing.Size(105, 24);
            this.txt_model.TabIndex = 1;
            // 
            // dg_ShowATSdeployDetails
            // 
            this.dg_ShowATSdeployDetails.AllowUserToAddRows = false;
            this.dg_ShowATSdeployDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dg_ShowATSdeployDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_ShowATSdeployDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column2,
            this.Column3,
            this.Column1,
            this.Column13,
            this.Column4,
            this.Column9,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column11});
            this.dg_ShowATSdeployDetails.Location = new System.Drawing.Point(-40, 307);
            this.dg_ShowATSdeployDetails.Name = "dg_ShowATSdeployDetails";
            this.dg_ShowATSdeployDetails.ReadOnly = true;
            this.dg_ShowATSdeployDetails.RowTemplate.Height = 24;
            this.dg_ShowATSdeployDetails.Size = new System.Drawing.Size(864, 192);
            this.dg_ShowATSdeployDetails.TabIndex = 0;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column2.HeaderText = "Model";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 72;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column3.HeaderText = "PN";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 48;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column1.HeaderText = "StationNo";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 104;
            // 
            // Column13
            // 
            this.Column13.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column13.HeaderText = "StationName";
            this.Column13.Name = "Column13";
            this.Column13.ReadOnly = true;
            this.Column13.Width = 120;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column4.HeaderText = "Ver";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 56;
            // 
            // Column9
            // 
            this.Column9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column9.HeaderText = "Status";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            this.Column9.Width = 80;
            // 
            // Column5
            // 
            this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column5.HeaderText = "CreateAccount";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 136;
            // 
            // Column6
            // 
            this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column6.HeaderText = "CreateTime";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 112;
            // 
            // Column7
            // 
            this.Column7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column7.HeaderText = "ApproveAccount";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 144;
            // 
            // Column8
            // 
            this.Column8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column8.HeaderText = "ApproveTime";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            this.Column8.Width = 120;
            // 
            // Column11
            // 
            this.Column11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column11.HeaderText = "Remarks";
            this.Column11.Name = "Column11";
            this.Column11.ReadOnly = true;
            this.Column11.Width = 88;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(18, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "机种";
            // 
            // btu_serach
            // 
            this.btu_serach.Font = new System.Drawing.Font("新細明體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btu_serach.Location = new System.Drawing.Point(21, 50);
            this.btu_serach.Name = "btu_serach";
            this.btu_serach.Size = new System.Drawing.Size(103, 39);
            this.btu_serach.TabIndex = 4;
            this.btu_serach.Text = "查询料号制程";
            this.btu_serach.UseVisualStyleBackColor = true;
            this.btu_serach.Click += new System.EventHandler(this.btu_serach_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(183, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "料号";
            // 
            // txt_pn
            // 
            this.txt_pn.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_pn.FormattingEnabled = true;
            this.txt_pn.Location = new System.Drawing.Point(233, 20);
            this.txt_pn.Name = "txt_pn";
            this.txt_pn.Size = new System.Drawing.Size(149, 24);
            this.txt_pn.TabIndex = 3;
            // 
            // 账号管理
            // 
            this.账号管理.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.账号管理.Controls.Add(this.panel1);
            this.账号管理.Location = new System.Drawing.Point(4, 26);
            this.账号管理.Name = "账号管理";
            this.账号管理.Padding = new System.Windows.Forms.Padding(3);
            this.账号管理.Size = new System.Drawing.Size(870, 535);
            this.账号管理.TabIndex = 1;
            this.账号管理.Text = "账号管理";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txt_ID);
            this.panel1.Controls.Add(this.dataGridView2);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.txt_Function);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.button6);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.txt_Name);
            this.panel1.Location = new System.Drawing.Point(3, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(799, 493);
            this.panel1.TabIndex = 106;
            // 
            // txt_ID
            // 
            this.txt_ID.AcceptsReturn = true;
            this.txt_ID.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_ID.Location = new System.Drawing.Point(144, 47);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.Size = new System.Drawing.Size(154, 30);
            this.txt_ID.TabIndex = 99;
            // 
            // dataGridView2
            // 
            this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(3, 154);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(790, 336);
            this.dataGridView2.TabIndex = 103;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label11.Font = new System.Drawing.Font("新細明體", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(192, 7);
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
            this.label12.Location = new System.Drawing.Point(91, 125);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 19);
            this.label12.TabIndex = 96;
            this.label12.Text = "權限";
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button5.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button5.Location = new System.Drawing.Point(327, 107);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(136, 41);
            this.button5.TabIndex = 104;
            this.button5.Text = "人員權限查詢";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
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
            this.txt_Function.Location = new System.Drawing.Point(144, 121);
            this.txt_Function.Name = "txt_Function";
            this.txt_Function.Size = new System.Drawing.Size(154, 27);
            this.txt_Function.TabIndex = 97;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label10.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(72, 53);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 19);
            this.label10.TabIndex = 98;
            this.label10.Text = "工號ID";
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button6.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button6.Location = new System.Drawing.Point(327, 53);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(136, 41);
            this.button6.TabIndex = 102;
            this.button6.Text = "更改人員權限";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label9.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.Location = new System.Drawing.Point(91, 89);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 19);
            this.label9.TabIndex = 100;
            this.label9.Text = "姓名";
            // 
            // txt_Name
            // 
            this.txt_Name.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_Name.Location = new System.Drawing.Point(144, 84);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(154, 30);
            this.txt_Name.TabIndex = 101;
            // 
            // ATSDeployForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(877, 563);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ATSDeployForm";
            this.Text = "ATS自动部署";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 812, 523);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.自动部署.ResumeLayout(false);
            this.自动部署.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dg_StationShow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dg_ShowATSdeployDetails)).EndInit();
            this.账号管理.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage 自动部署;
        private System.Windows.Forms.TabPage 账号管理;
        private System.Windows.Forms.Button btu_update;
        private System.Windows.Forms.DataGridView dg_ShowATSdeployDetails;
        private System.Windows.Forms.Button btu_serach;
        private System.Windows.Forms.ComboBox txt_pn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox txt_model;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btu_Approve;
        private System.Windows.Forms.DataGridView dg_StationShow;
        private System.Windows.Forms.TextBox txt_releaseremarks;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column13;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox txt_Function;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel1;
		private Sunny.UI.UIButton btnSync;
		private Sunny.UI.UIPanel uiPanel1;
		private Sunny.UI.UIComboBox cobOutCompany;
	}
}

