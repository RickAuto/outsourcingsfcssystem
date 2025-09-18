namespace ATSDeploySystem
{
    partial class LRMOUpdateForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LRMOUpdateForm));
			this.label1 = new System.Windows.Forms.Label();
			this.txt_SearchMO = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.dg_MODetails = new System.Windows.Forms.DataGridView();
			this.dg_PPIDDetails = new System.Windows.Forms.DataGridView();
			this.CSN = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.tabControl1 = new System.Windows.Forms.TabControl();
			this.自动部署 = new System.Windows.Forms.TabPage();
			this.button3 = new System.Windows.Forms.Button();
			this.账号管理 = new System.Windows.Forms.TabPage();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button5 = new System.Windows.Forms.Button();
			this.dataGridView2 = new System.Windows.Forms.DataGridView();
			this.label11 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.button4 = new System.Windows.Forms.Button();
			this.txt_Function = new System.Windows.Forms.ComboBox();
			this.label10 = new System.Windows.Forms.Label();
			this.txt_ID = new System.Windows.Forms.TextBox();
			this.txt_Name = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dg_MODetails)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dg_PPIDDetails)).BeginInit();
			this.tabControl1.SuspendLayout();
			this.自动部署.SuspendLayout();
			this.账号管理.SuspendLayout();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.label1.Location = new System.Drawing.Point(13, 13);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(47, 19);
			this.label1.TabIndex = 0;
			this.label1.Text = "工单";
			// 
			// txt_SearchMO
			// 
			this.txt_SearchMO.Location = new System.Drawing.Point(66, 10);
			this.txt_SearchMO.Name = "txt_SearchMO";
			this.txt_SearchMO.Size = new System.Drawing.Size(146, 26);
			this.txt_SearchMO.TabIndex = 2;
			// 
			// button1
			// 
			this.button1.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.button1.Location = new System.Drawing.Point(67, 38);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(146, 43);
			this.button1.TabIndex = 4;
			this.button1.Text = "查询工单明细";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// button2
			// 
			this.button2.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.button2.Location = new System.Drawing.Point(66, 124);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(146, 43);
			this.button2.TabIndex = 5;
			this.button2.Text = "上传工单";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			// 
			// dg_MODetails
			// 
			this.dg_MODetails.AllowUserToAddRows = false;
			this.dg_MODetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dg_MODetails.Location = new System.Drawing.Point(4, 192);
			this.dg_MODetails.Name = "dg_MODetails";
			this.dg_MODetails.ReadOnly = true;
			this.dg_MODetails.RowTemplate.Height = 24;
			this.dg_MODetails.Size = new System.Drawing.Size(565, 142);
			this.dg_MODetails.TabIndex = 6;
			// 
			// dg_PPIDDetails
			// 
			this.dg_PPIDDetails.AllowUserToAddRows = false;
			this.dg_PPIDDetails.AllowUserToDeleteRows = false;
			this.dg_PPIDDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dg_PPIDDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CSN});
			this.dg_PPIDDetails.Location = new System.Drawing.Point(236, 26);
			this.dg_PPIDDetails.Name = "dg_PPIDDetails";
			this.dg_PPIDDetails.ReadOnly = true;
			this.dg_PPIDDetails.RowTemplate.Height = 24;
			this.dg_PPIDDetails.Size = new System.Drawing.Size(333, 141);
			this.dg_PPIDDetails.TabIndex = 7;
			// 
			// CSN
			// 
			this.CSN.HeaderText = "CSN";
			this.CSN.Name = "CSN";
			this.CSN.ReadOnly = true;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(240, 7);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(71, 16);
			this.label3.TabIndex = 8;
			this.label3.Text = "PPID明细";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(6, 170);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(71, 16);
			this.label4.TabIndex = 9;
			this.label4.Text = "工单明细";
			// 
			// tabControl1
			// 
			this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.tabControl1.Controls.Add(this.自动部署);
			this.tabControl1.Controls.Add(this.账号管理);
			this.tabControl1.Location = new System.Drawing.Point(1, 35);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new System.Drawing.Size(580, 370);
			this.tabControl1.TabIndex = 10;
			// 
			// 自动部署
			// 
			this.自动部署.BackColor = System.Drawing.SystemColors.Control;
			this.自动部署.Controls.Add(this.button3);
			this.自动部署.Controls.Add(this.button1);
			this.自动部署.Controls.Add(this.label4);
			this.自动部署.Controls.Add(this.label1);
			this.自动部署.Controls.Add(this.label3);
			this.自动部署.Controls.Add(this.txt_SearchMO);
			this.自动部署.Controls.Add(this.dg_PPIDDetails);
			this.自动部署.Controls.Add(this.button2);
			this.自动部署.Controls.Add(this.dg_MODetails);
			this.自动部署.Location = new System.Drawing.Point(4, 26);
			this.自动部署.Name = "自动部署";
			this.自动部署.Padding = new System.Windows.Forms.Padding(3);
			this.自动部署.Size = new System.Drawing.Size(572, 340);
			this.自动部署.TabIndex = 0;
			this.自动部署.Text = "自动部署";
			// 
			// button3
			// 
			this.button3.Enabled = false;
			this.button3.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.button3.Location = new System.Drawing.Point(66, 81);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(146, 43);
			this.button3.TabIndex = 10;
			this.button3.Text = "上传PPID";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// 账号管理
			// 
			this.账号管理.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.账号管理.Controls.Add(this.panel1);
			this.账号管理.Location = new System.Drawing.Point(4, 26);
			this.账号管理.Name = "账号管理";
			this.账号管理.Padding = new System.Windows.Forms.Padding(3);
			this.账号管理.Size = new System.Drawing.Size(572, 340);
			this.账号管理.TabIndex = 1;
			this.账号管理.Text = "账号管理";
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.button5);
			this.panel1.Controls.Add(this.dataGridView2);
			this.panel1.Controls.Add(this.label11);
			this.panel1.Controls.Add(this.label12);
			this.panel1.Controls.Add(this.button4);
			this.panel1.Controls.Add(this.txt_Function);
			this.panel1.Controls.Add(this.label10);
			this.panel1.Controls.Add(this.txt_ID);
			this.panel1.Controls.Add(this.txt_Name);
			this.panel1.Controls.Add(this.label9);
			this.panel1.Location = new System.Drawing.Point(3, 6);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(564, 328);
			this.panel1.TabIndex = 96;
			// 
			// button5
			// 
			this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.button5.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.button5.Location = new System.Drawing.Point(339, 54);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(136, 41);
			this.button5.TabIndex = 92;
			this.button5.Text = "更改人員權限";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			// 
			// dataGridView2
			// 
			this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView2.Location = new System.Drawing.Point(0, 155);
			this.dataGridView2.Name = "dataGridView2";
			this.dataGridView2.RowTemplate.Height = 24;
			this.dataGridView2.Size = new System.Drawing.Size(561, 170);
			this.dataGridView2.TabIndex = 93;
			this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
			// 
			// label11
			// 
			this.label11.AutoSize = true;
			this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.label11.Font = new System.Drawing.Font("新細明體", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.label11.ForeColor = System.Drawing.Color.Red;
			this.label11.Location = new System.Drawing.Point(204, 8);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(174, 27);
			this.label11.TabIndex = 95;
			this.label11.Text = "人員權限維護";
			this.label11.Click += new System.EventHandler(this.label11_Click);
			// 
			// label12
			// 
			this.label12.AutoSize = true;
			this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.label12.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.label12.Location = new System.Drawing.Point(103, 126);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(47, 19);
			this.label12.TabIndex = 86;
			this.label12.Text = "權限";
			this.label12.Click += new System.EventHandler(this.label12_Click);
			// 
			// button4
			// 
			this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.button4.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.button4.Location = new System.Drawing.Point(339, 108);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(136, 41);
			this.button4.TabIndex = 94;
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
			this.txt_Function.Location = new System.Drawing.Point(156, 122);
			this.txt_Function.Name = "txt_Function";
			this.txt_Function.Size = new System.Drawing.Size(154, 27);
			this.txt_Function.TabIndex = 87;
			this.txt_Function.SelectedIndexChanged += new System.EventHandler(this.txt_Function_SelectedIndexChanged);
			// 
			// label10
			// 
			this.label10.AutoSize = true;
			this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.label10.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.label10.Location = new System.Drawing.Point(84, 54);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(66, 19);
			this.label10.TabIndex = 88;
			this.label10.Text = "工號ID";
			this.label10.Click += new System.EventHandler(this.label10_Click);
			// 
			// txt_ID
			// 
			this.txt_ID.AcceptsReturn = true;
			this.txt_ID.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txt_ID.Location = new System.Drawing.Point(156, 48);
			this.txt_ID.Name = "txt_ID";
			this.txt_ID.Size = new System.Drawing.Size(154, 30);
			this.txt_ID.TabIndex = 89;
			this.txt_ID.TextChanged += new System.EventHandler(this.txt_ID_TextChanged);
			// 
			// txt_Name
			// 
			this.txt_Name.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txt_Name.Location = new System.Drawing.Point(156, 85);
			this.txt_Name.Name = "txt_Name";
			this.txt_Name.Size = new System.Drawing.Size(154, 30);
			this.txt_Name.TabIndex = 91;
			this.txt_Name.TextChanged += new System.EventHandler(this.txt_Name_TextChanged);
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.label9.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.label9.Location = new System.Drawing.Point(103, 90);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(47, 19);
			this.label9.TabIndex = 90;
			this.label9.Text = "姓名";
			this.label9.Click += new System.EventHandler(this.label9_Click);
			// 
			// LRMOUpdateForm
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.ClientSize = new System.Drawing.Size(584, 408);
			this.Controls.Add(this.tabControl1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.Name = "LRMOUpdateForm";
			this.Text = "LRMOUpdateForm";
			this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 584, 340);
			this.Load += new System.EventHandler(this.LRMOUpdateForm_Load);
			((System.ComponentModel.ISupportInitialize)(this.dg_MODetails)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dg_PPIDDetails)).EndInit();
			this.tabControl1.ResumeLayout(false);
			this.自动部署.ResumeLayout(false);
			this.自动部署.PerformLayout();
			this.账号管理.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_SearchMO;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dg_MODetails;
        private System.Windows.Forms.DataGridView dg_PPIDDetails;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage 自动部署;
        private System.Windows.Forms.TabPage 账号管理;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox txt_Function;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridViewTextBoxColumn CSN;
    }
}