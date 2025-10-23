namespace ATSDeploySystem.V4
{
	partial class frmSetting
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSetting));
			this.uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
			this.uiDataGridView1 = new Sunny.UI.UIDataGridView();
			this.uiPanel1 = new Sunny.UI.UIPanel();
			this.uiButton2 = new Sunny.UI.UIButton();
			this.uiButton1 = new Sunny.UI.UIButton();
			this.btnEdit = new Sunny.UI.UIButton();
			this.btnAdd = new Sunny.UI.UIButton();
			this.uiPanel2 = new Sunny.UI.UIPanel();
			this.txtSearch = new Sunny.UI.UIButton();
			this.txtId = new Sunny.UI.UITextBox();
			this.uiCbkG = new Sunny.UI.UICheckBoxGroup();
			this.txtWarningValueSet = new Sunny.UI.UITextBox();
			this.uiLabel3 = new Sunny.UI.UILabel();
			this.txtWarningItem = new Sunny.UI.UITextBox();
			this.uiLabel2 = new Sunny.UI.UILabel();
			this.labFormControl = new Sunny.UI.UILabel();
			this.txtFormControl = new Sunny.UI.UITextBox();
			this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.UserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Passwd = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.uiTableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.uiDataGridView1)).BeginInit();
			this.uiPanel1.SuspendLayout();
			this.uiPanel2.SuspendLayout();
			this.SuspendLayout();
			// 
			// uiTableLayoutPanel1
			// 
			this.uiTableLayoutPanel1.ColumnCount = 1;
			this.uiTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.uiTableLayoutPanel1.Controls.Add(this.uiDataGridView1, 0, 2);
			this.uiTableLayoutPanel1.Controls.Add(this.uiPanel1, 0, 1);
			this.uiTableLayoutPanel1.Controls.Add(this.uiPanel2, 0, 0);
			this.uiTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.uiTableLayoutPanel1.Location = new System.Drawing.Point(0, 35);
			this.uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
			this.uiTableLayoutPanel1.RowCount = 3;
			this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 237F));
			this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
			this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.uiTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
			this.uiTableLayoutPanel1.Size = new System.Drawing.Size(523, 516);
			this.uiTableLayoutPanel1.TabIndex = 0;
			this.uiTableLayoutPanel1.TagString = null;
			// 
			// uiDataGridView1
			// 
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.uiDataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			this.uiDataGridView1.BackgroundColor = System.Drawing.Color.White;
			this.uiDataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.uiDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.uiDataGridView1.ColumnHeadersHeight = 32;
			this.uiDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.uiDataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.UserName,
            this.Passwd});
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.uiDataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
			this.uiDataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.uiDataGridView1.EnableHeadersVisualStyles = false;
			this.uiDataGridView1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiDataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			this.uiDataGridView1.Location = new System.Drawing.Point(3, 296);
			this.uiDataGridView1.Name = "uiDataGridView1";
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.uiDataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiDataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.uiDataGridView1.RowTemplate.Height = 24;
			this.uiDataGridView1.SelectedIndex = -1;
			this.uiDataGridView1.Size = new System.Drawing.Size(517, 217);
			this.uiDataGridView1.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.uiDataGridView1.TabIndex = 0;
			this.uiDataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.uiDataGridView1_CellDoubleClick);
			// 
			// uiPanel1
			// 
			this.uiPanel1.Controls.Add(this.uiButton2);
			this.uiPanel1.Controls.Add(this.uiButton1);
			this.uiPanel1.Controls.Add(this.btnEdit);
			this.uiPanel1.Controls.Add(this.btnAdd);
			this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.uiPanel1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiPanel1.Location = new System.Drawing.Point(4, 242);
			this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiPanel1.Name = "uiPanel1";
			this.uiPanel1.Size = new System.Drawing.Size(515, 46);
			this.uiPanel1.TabIndex = 1;
			this.uiPanel1.Text = null;
			this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// uiButton2
			// 
			this.uiButton2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.uiButton2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(155)))), ((int)(((byte)(40)))));
			this.uiButton2.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(155)))), ((int)(((byte)(40)))));
			this.uiButton2.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(175)))), ((int)(((byte)(83)))));
			this.uiButton2.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(124)))), ((int)(((byte)(32)))));
			this.uiButton2.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(124)))), ((int)(((byte)(32)))));
			this.uiButton2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiButton2.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(241)))));
			this.uiButton2.Location = new System.Drawing.Point(313, -3);
			this.uiButton2.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiButton2.Name = "uiButton2";
			this.uiButton2.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(155)))), ((int)(((byte)(40)))));
			this.uiButton2.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(175)))), ((int)(((byte)(83)))));
			this.uiButton2.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(124)))), ((int)(((byte)(32)))));
			this.uiButton2.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(124)))), ((int)(((byte)(32)))));
			this.uiButton2.Size = new System.Drawing.Size(100, 35);
			this.uiButton2.Style = Sunny.UI.UIStyle.Custom;
			this.uiButton2.TabIndex = 3;
			this.uiButton2.Text = "同步";
			this.uiButton2.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiButton2.Click += new System.EventHandler(this.uiButton2_Click);
			// 
			// uiButton1
			// 
			this.uiButton1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.uiButton1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
			this.uiButton1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
			this.uiButton1.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
			this.uiButton1.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.uiButton1.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.uiButton1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiButton1.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
			this.uiButton1.Location = new System.Drawing.Point(220, -3);
			this.uiButton1.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiButton1.Name = "uiButton1";
			this.uiButton1.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
			this.uiButton1.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
			this.uiButton1.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.uiButton1.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.uiButton1.Size = new System.Drawing.Size(100, 35);
			this.uiButton1.Style = Sunny.UI.UIStyle.Custom;
			this.uiButton1.TabIndex = 2;
			this.uiButton1.Text = "刪除";
			this.uiButton1.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiButton1.Click += new System.EventHandler(this.uiButton1_Click);
			// 
			// btnEdit
			// 
			this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnEdit.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.btnEdit.Location = new System.Drawing.Point(120, -3);
			this.btnEdit.MinimumSize = new System.Drawing.Size(1, 1);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(100, 35);
			this.btnEdit.Style = Sunny.UI.UIStyle.Custom;
			this.btnEdit.TabIndex = 1;
			this.btnEdit.Text = "編輯";
			this.btnEdit.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnAdd.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
			this.btnAdd.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
			this.btnAdd.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
			this.btnAdd.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
			this.btnAdd.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
			this.btnAdd.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.btnAdd.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
			this.btnAdd.Location = new System.Drawing.Point(20, -3);
			this.btnAdd.Margin = new System.Windows.Forms.Padding(20, 3, 3, 3);
			this.btnAdd.MinimumSize = new System.Drawing.Size(1, 1);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
			this.btnAdd.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
			this.btnAdd.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
			this.btnAdd.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
			this.btnAdd.Size = new System.Drawing.Size(100, 35);
			this.btnAdd.Style = Sunny.UI.UIStyle.Custom;
			this.btnAdd.TabIndex = 0;
			this.btnAdd.Text = "新增";
			this.btnAdd.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// uiPanel2
			// 
			this.uiPanel2.Controls.Add(this.txtSearch);
			this.uiPanel2.Controls.Add(this.txtId);
			this.uiPanel2.Controls.Add(this.uiCbkG);
			this.uiPanel2.Controls.Add(this.txtWarningValueSet);
			this.uiPanel2.Controls.Add(this.uiLabel3);
			this.uiPanel2.Controls.Add(this.txtWarningItem);
			this.uiPanel2.Controls.Add(this.uiLabel2);
			this.uiPanel2.Controls.Add(this.labFormControl);
			this.uiPanel2.Controls.Add(this.txtFormControl);
			this.uiPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.uiPanel2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiPanel2.Location = new System.Drawing.Point(4, 5);
			this.uiPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.uiPanel2.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiPanel2.Name = "uiPanel2";
			this.uiPanel2.Size = new System.Drawing.Size(515, 227);
			this.uiPanel2.TabIndex = 2;
			this.uiPanel2.Text = null;
			this.uiPanel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// txtSearch
			// 
			this.txtSearch.Cursor = System.Windows.Forms.Cursors.Hand;
			this.txtSearch.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtSearch.Location = new System.Drawing.Point(436, 89);
			this.txtSearch.MinimumSize = new System.Drawing.Size(1, 1);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(58, 28);
			this.txtSearch.TabIndex = 6;
			this.txtSearch.Text = "查詢";
			this.txtSearch.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtSearch.Click += new System.EventHandler(this.txtSearch_Click);
			// 
			// txtId
			// 
			this.txtId.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtId.Enabled = false;
			this.txtId.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtId.Location = new System.Drawing.Point(436, 6);
			this.txtId.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtId.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtId.Name = "txtId";
			this.txtId.Padding = new System.Windows.Forms.Padding(5);
			this.txtId.ShowText = false;
			this.txtId.Size = new System.Drawing.Size(75, 29);
			this.txtId.TabIndex = 9;
			this.txtId.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtId.Watermark = "";
			// 
			// uiCbkG
			// 
			this.uiCbkG.CheckBoxSize = 15;
			this.uiCbkG.ColumnCount = 3;
			this.uiCbkG.ColumnInterval = 0;
			this.uiCbkG.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiCbkG.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(236)))), ((int)(((byte)(255)))));
			this.uiCbkG.ItemSize = new System.Drawing.Size(120, 29);
			this.uiCbkG.Location = new System.Drawing.Point(47, 132);
			this.uiCbkG.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.uiCbkG.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiCbkG.Name = "uiCbkG";
			this.uiCbkG.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
			this.uiCbkG.SelectedIndexes = ((System.Collections.Generic.List<int>)(resources.GetObject("uiCbkG.SelectedIndexes")));
			this.uiCbkG.Size = new System.Drawing.Size(447, 92);
			this.uiCbkG.TabIndex = 8;
			this.uiCbkG.Text = "廠別代碼";
			this.uiCbkG.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.uiCbkG.TitleInterval = 5;
			this.uiCbkG.ValueChanged += new Sunny.UI.UICheckBoxGroup.OnValueChanged(this.uiCbkG_ValueChanged);
			// 
			// txtWarningValueSet
			// 
			this.txtWarningValueSet.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtWarningValueSet.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtWarningValueSet.Location = new System.Drawing.Point(109, 83);
			this.txtWarningValueSet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtWarningValueSet.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtWarningValueSet.Multiline = true;
			this.txtWarningValueSet.Name = "txtWarningValueSet";
			this.txtWarningValueSet.Padding = new System.Windows.Forms.Padding(5);
			this.txtWarningValueSet.ShowText = false;
			this.txtWarningValueSet.Size = new System.Drawing.Size(304, 49);
			this.txtWarningValueSet.TabIndex = 5;
			this.txtWarningValueSet.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtWarningValueSet.Watermark = "";
			// 
			// uiLabel3
			// 
			this.uiLabel3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel3.Location = new System.Drawing.Point(44, 89);
			this.uiLabel3.Name = "uiLabel3";
			this.uiLabel3.Size = new System.Drawing.Size(76, 23);
			this.uiLabel3.TabIndex = 4;
			this.uiLabel3.Text = "設定值：";
			// 
			// txtWarningItem
			// 
			this.txtWarningItem.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtWarningItem.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtWarningItem.Location = new System.Drawing.Point(109, 44);
			this.txtWarningItem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtWarningItem.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtWarningItem.Name = "txtWarningItem";
			this.txtWarningItem.Padding = new System.Windows.Forms.Padding(5);
			this.txtWarningItem.ShowText = false;
			this.txtWarningItem.Size = new System.Drawing.Size(304, 29);
			this.txtWarningItem.TabIndex = 3;
			this.txtWarningItem.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtWarningItem.Watermark = "";
			// 
			// uiLabel2
			// 
			this.uiLabel2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel2.Location = new System.Drawing.Point(44, 48);
			this.uiLabel2.Name = "uiLabel2";
			this.uiLabel2.Size = new System.Drawing.Size(76, 23);
			this.uiLabel2.TabIndex = 2;
			this.uiLabel2.Text = "設定項：";
			// 
			// labFormControl
			// 
			this.labFormControl.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.labFormControl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.labFormControl.Location = new System.Drawing.Point(50, 6);
			this.labFormControl.Name = "labFormControl";
			this.labFormControl.Size = new System.Drawing.Size(58, 23);
			this.labFormControl.TabIndex = 1;
			this.labFormControl.Text = "類型：";
			// 
			// txtFormControl
			// 
			this.txtFormControl.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtFormControl.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtFormControl.Location = new System.Drawing.Point(109, 5);
			this.txtFormControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtFormControl.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtFormControl.Name = "txtFormControl";
			this.txtFormControl.Padding = new System.Windows.Forms.Padding(5);
			this.txtFormControl.ShowText = false;
			this.txtFormControl.Size = new System.Drawing.Size(304, 29);
			this.txtFormControl.TabIndex = 0;
			this.txtFormControl.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtFormControl.Watermark = "";
			// 
			// ID
			// 
			this.ID.DataPropertyName = "FormControl";
			this.ID.HeaderText = "類型";
			this.ID.Name = "ID";
			this.ID.Width = 150;
			// 
			// UserName
			// 
			this.UserName.DataPropertyName = "WarningItem";
			this.UserName.HeaderText = "設定項";
			this.UserName.Name = "UserName";
			this.UserName.Width = 120;
			// 
			// Passwd
			// 
			this.Passwd.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.Passwd.DataPropertyName = "WarningValueSet";
			this.Passwd.HeaderText = "設定值";
			this.Passwd.Name = "Passwd";
			// 
			// frmSetting
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(523, 551);
			this.Controls.Add(this.uiTableLayoutPanel1);
			this.Name = "frmSetting";
			this.Text = "設定管理";
			this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
			this.Load += new System.EventHandler(this.frmSetting_Load);
			this.uiTableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.uiDataGridView1)).EndInit();
			this.uiPanel1.ResumeLayout(false);
			this.uiPanel2.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
		private Sunny.UI.UIDataGridView uiDataGridView1;
		private Sunny.UI.UIPanel uiPanel1;
		private Sunny.UI.UIButton btnAdd;
		private Sunny.UI.UIButton btnEdit;
		private Sunny.UI.UIButton uiButton1;
		private Sunny.UI.UIPanel uiPanel2;
		private Sunny.UI.UITextBox txtFormControl;
		private Sunny.UI.UILabel labFormControl;
		private Sunny.UI.UILabel uiLabel2;
		private Sunny.UI.UITextBox txtWarningItem;
		private Sunny.UI.UITextBox txtWarningValueSet;
		private Sunny.UI.UILabel uiLabel3;
		private Sunny.UI.UIButton txtSearch;
		private Sunny.UI.UIButton uiButton2;
		private Sunny.UI.UICheckBoxGroup uiCbkG;
		private Sunny.UI.UITextBox txtId;
		private System.Windows.Forms.DataGridViewTextBoxColumn ID;
		private System.Windows.Forms.DataGridViewTextBoxColumn UserName;
		private System.Windows.Forms.DataGridViewTextBoxColumn Passwd;
	}
}