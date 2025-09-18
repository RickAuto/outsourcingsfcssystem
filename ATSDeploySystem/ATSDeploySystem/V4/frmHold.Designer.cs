namespace ATSDeploySystem.V4
{
	partial class frmHold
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
			this.uiTabControl1 = new Sunny.UI.UITabControl();
			this.tabPage1 = new System.Windows.Forms.TabPage();
			this.uiComboBox1 = new Sunny.UI.UIComboBox();
			this.txtReason1 = new Sunny.UI.UITextBox();
			this.uiLabel2 = new Sunny.UI.UILabel();
			this.txtSn1 = new Sunny.UI.UITextBox();
			this.tabPage2 = new System.Windows.Forms.TabPage();
			this.cobStation = new Sunny.UI.UIComboBox();
			this.uiLabel3 = new Sunny.UI.UILabel();
			this.uiComboBox2 = new Sunny.UI.UIComboBox();
			this.txtReason2 = new Sunny.UI.UITextBox();
			this.uiLabel1 = new Sunny.UI.UILabel();
			this.txtSn2 = new Sunny.UI.UITextBox();
			this.tabPage3 = new System.Windows.Forms.TabPage();
			this.uiSymbolButton4 = new Sunny.UI.UISymbolButton();
			this.searchSn = new Sunny.UI.UITextBox();
			this.dgvHoldGrid = new Sunny.UI.UIDataGridView();
			this.SN = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ToStationName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Reason1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CreateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Reason2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.UpdateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.pnlBtm.SuspendLayout();
			this.uiTabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.tabPage3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvHoldGrid)).BeginInit();
			this.SuspendLayout();
			// 
			// pnlBtm
			// 
			this.pnlBtm.Size = new System.Drawing.Size(521, 55);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(393, 12);
			// 
			// btnOK
			// 
			this.btnOK.Location = new System.Drawing.Point(278, 12);
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			// 
			// uiTabControl1
			// 
			this.uiTabControl1.Controls.Add(this.tabPage1);
			this.uiTabControl1.Controls.Add(this.tabPage2);
			this.uiTabControl1.Controls.Add(this.tabPage3);
			this.uiTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.uiTabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
			this.uiTabControl1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiTabControl1.ItemSize = new System.Drawing.Size(150, 40);
			this.uiTabControl1.Location = new System.Drawing.Point(1, 35);
			this.uiTabControl1.MainPage = "";
			this.uiTabControl1.Name = "uiTabControl1";
			this.uiTabControl1.SelectedIndex = 0;
			this.uiTabControl1.Size = new System.Drawing.Size(521, 412);
			this.uiTabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
			this.uiTabControl1.TabIndex = 2;
			this.uiTabControl1.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			// 
			// tabPage1
			// 
			this.tabPage1.Controls.Add(this.uiComboBox1);
			this.tabPage1.Controls.Add(this.txtReason1);
			this.tabPage1.Controls.Add(this.uiLabel2);
			this.tabPage1.Controls.Add(this.txtSn1);
			this.tabPage1.Location = new System.Drawing.Point(0, 40);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Size = new System.Drawing.Size(521, 372);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Hold";
			this.tabPage1.UseVisualStyleBackColor = true;
			// 
			// uiComboBox1
			// 
			this.uiComboBox1.DataSource = null;
			this.uiComboBox1.FillColor = System.Drawing.Color.White;
			this.uiComboBox1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiComboBox1.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
			this.uiComboBox1.Items.AddRange(new object[] {
            "SN",
            "盒號",
            "箱號"});
			this.uiComboBox1.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.uiComboBox1.Location = new System.Drawing.Point(24, 25);
			this.uiComboBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.uiComboBox1.MinimumSize = new System.Drawing.Size(63, 0);
			this.uiComboBox1.Name = "uiComboBox1";
			this.uiComboBox1.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
			this.uiComboBox1.Size = new System.Drawing.Size(94, 29);
			this.uiComboBox1.SymbolSize = 24;
			this.uiComboBox1.TabIndex = 7;
			this.uiComboBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.uiComboBox1.Watermark = "";
			// 
			// txtReason1
			// 
			this.txtReason1.ButtonWidth = 100;
			this.txtReason1.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtReason1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.txtReason1.Location = new System.Drawing.Point(126, 72);
			this.txtReason1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtReason1.MinimumSize = new System.Drawing.Size(1, 1);
			this.txtReason1.Multiline = true;
			this.txtReason1.Name = "txtReason1";
			this.txtReason1.Padding = new System.Windows.Forms.Padding(5);
			this.txtReason1.ShowScrollBar = true;
			this.txtReason1.ShowText = false;
			this.txtReason1.Size = new System.Drawing.Size(308, 226);
			this.txtReason1.TabIndex = 6;
			this.txtReason1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtReason1.Watermark = "";
			// 
			// uiLabel2
			// 
			this.uiLabel2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel2.Location = new System.Drawing.Point(21, 72);
			this.uiLabel2.Name = "uiLabel2";
			this.uiLabel2.Size = new System.Drawing.Size(100, 23);
			this.uiLabel2.TabIndex = 2;
			this.uiLabel2.Text = "HOLD原因：";
			// 
			// txtSn1
			// 
			this.txtSn1.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSn1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtSn1.Location = new System.Drawing.Point(126, 25);
			this.txtSn1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtSn1.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtSn1.Name = "txtSn1";
			this.txtSn1.Padding = new System.Windows.Forms.Padding(5);
			this.txtSn1.ShowText = false;
			this.txtSn1.Size = new System.Drawing.Size(308, 29);
			this.txtSn1.TabIndex = 1;
			this.txtSn1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtSn1.Watermark = "";
			// 
			// tabPage2
			// 
			this.tabPage2.Controls.Add(this.cobStation);
			this.tabPage2.Controls.Add(this.uiLabel3);
			this.tabPage2.Controls.Add(this.uiComboBox2);
			this.tabPage2.Controls.Add(this.txtReason2);
			this.tabPage2.Controls.Add(this.uiLabel1);
			this.tabPage2.Controls.Add(this.txtSn2);
			this.tabPage2.Location = new System.Drawing.Point(0, 40);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Size = new System.Drawing.Size(521, 372);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "解HOLD";
			this.tabPage2.UseVisualStyleBackColor = true;
			// 
			// cobStation
			// 
			this.cobStation.DataSource = null;
			this.cobStation.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
			this.cobStation.DropDownWidth = 300;
			this.cobStation.FillColor = System.Drawing.Color.White;
			this.cobStation.FilterMaxCount = 50;
			this.cobStation.Font = new System.Drawing.Font("宋体", 12F);
			this.cobStation.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
			this.cobStation.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.cobStation.Location = new System.Drawing.Point(159, 61);
			this.cobStation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cobStation.MinimumSize = new System.Drawing.Size(63, 0);
			this.cobStation.Name = "cobStation";
			this.cobStation.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
			this.cobStation.ShowClearButton = true;
			this.cobStation.Size = new System.Drawing.Size(308, 29);
			this.cobStation.SymbolSize = 24;
			this.cobStation.TabIndex = 54;
			this.cobStation.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.cobStation.Watermark = "需要刷入SN 並回車";
			// 
			// uiLabel3
			// 
			this.uiLabel3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel3.Location = new System.Drawing.Point(38, 65);
			this.uiLabel3.Name = "uiLabel3";
			this.uiLabel3.Size = new System.Drawing.Size(113, 23);
			this.uiLabel3.TabIndex = 12;
			this.uiLabel3.Text = "解HOLD站點：";
			// 
			// uiComboBox2
			// 
			this.uiComboBox2.DataSource = null;
			this.uiComboBox2.FillColor = System.Drawing.Color.White;
			this.uiComboBox2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiComboBox2.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
			this.uiComboBox2.Items.AddRange(new object[] {
            "SN",
            "盒號",
            "箱號"});
			this.uiComboBox2.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.uiComboBox2.Location = new System.Drawing.Point(57, 22);
			this.uiComboBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.uiComboBox2.MinimumSize = new System.Drawing.Size(63, 0);
			this.uiComboBox2.Name = "uiComboBox2";
			this.uiComboBox2.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
			this.uiComboBox2.Size = new System.Drawing.Size(94, 29);
			this.uiComboBox2.SymbolSize = 24;
			this.uiComboBox2.TabIndex = 11;
			this.uiComboBox2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.uiComboBox2.Watermark = "";
			// 
			// txtReason2
			// 
			this.txtReason2.ButtonWidth = 100;
			this.txtReason2.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtReason2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.txtReason2.Location = new System.Drawing.Point(159, 104);
			this.txtReason2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtReason2.MinimumSize = new System.Drawing.Size(1, 1);
			this.txtReason2.Multiline = true;
			this.txtReason2.Name = "txtReason2";
			this.txtReason2.Padding = new System.Windows.Forms.Padding(5);
			this.txtReason2.ShowScrollBar = true;
			this.txtReason2.ShowText = false;
			this.txtReason2.Size = new System.Drawing.Size(308, 191);
			this.txtReason2.TabIndex = 10;
			this.txtReason2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtReason2.Watermark = "";
			// 
			// uiLabel1
			// 
			this.uiLabel1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel1.Location = new System.Drawing.Point(52, 104);
			this.uiLabel1.Name = "uiLabel1";
			this.uiLabel1.Size = new System.Drawing.Size(100, 23);
			this.uiLabel1.TabIndex = 9;
			this.uiLabel1.Text = "HOLD原因：";
			// 
			// txtSn2
			// 
			this.txtSn2.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSn2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtSn2.Location = new System.Drawing.Point(159, 22);
			this.txtSn2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtSn2.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtSn2.Name = "txtSn2";
			this.txtSn2.Padding = new System.Windows.Forms.Padding(5);
			this.txtSn2.ShowText = false;
			this.txtSn2.Size = new System.Drawing.Size(308, 29);
			this.txtSn2.TabIndex = 8;
			this.txtSn2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtSn2.Watermark = "";
			this.txtSn2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSn2_KeyPress);
			// 
			// tabPage3
			// 
			this.tabPage3.Controls.Add(this.uiSymbolButton4);
			this.tabPage3.Controls.Add(this.searchSn);
			this.tabPage3.Controls.Add(this.dgvHoldGrid);
			this.tabPage3.Location = new System.Drawing.Point(0, 40);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Size = new System.Drawing.Size(200, 60);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "HOLD記錄查詢";
			this.tabPage3.UseVisualStyleBackColor = true;
			// 
			// uiSymbolButton4
			// 
			this.uiSymbolButton4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.uiSymbolButton4.Font = new System.Drawing.Font("宋体", 12F);
			this.uiSymbolButton4.Location = new System.Drawing.Point(435, 36);
			this.uiSymbolButton4.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiSymbolButton4.Name = "uiSymbolButton4";
			this.uiSymbolButton4.Size = new System.Drawing.Size(83, 29);
			this.uiSymbolButton4.Style = Sunny.UI.UIStyle.Custom;
			this.uiSymbolButton4.StyleCustomMode = true;
			this.uiSymbolButton4.Symbol = 361529;
			this.uiSymbolButton4.TabIndex = 82;
			this.uiSymbolButton4.Text = "Query";
			this.uiSymbolButton4.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.uiSymbolButton4.Click += new System.EventHandler(this.uiSymbolButton4_Click);
			// 
			// searchSn
			// 
			this.searchSn.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.searchSn.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.searchSn.Location = new System.Drawing.Point(278, 36);
			this.searchSn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.searchSn.MinimumSize = new System.Drawing.Size(1, 16);
			this.searchSn.Name = "searchSn";
			this.searchSn.Padding = new System.Windows.Forms.Padding(5);
			this.searchSn.ShowText = false;
			this.searchSn.Size = new System.Drawing.Size(150, 29);
			this.searchSn.TabIndex = 1;
			this.searchSn.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.searchSn.Watermark = "SN";
			// 
			// dgvHoldGrid
			// 
			dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.dgvHoldGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
			this.dgvHoldGrid.BackgroundColor = System.Drawing.Color.White;
			this.dgvHoldGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle7.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvHoldGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
			this.dgvHoldGrid.ColumnHeadersHeight = 32;
			this.dgvHoldGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgvHoldGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SN,
            this.Status,
            this.ToStationName,
            this.Reason1,
            this.CreateTime,
            this.Reason2,
            this.UpdateTime});
			dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle8.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvHoldGrid.DefaultCellStyle = dataGridViewCellStyle8;
			this.dgvHoldGrid.EnableHeadersVisualStyles = false;
			this.dgvHoldGrid.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.dgvHoldGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			this.dgvHoldGrid.Location = new System.Drawing.Point(0, 108);
			this.dgvHoldGrid.Name = "dgvHoldGrid";
			dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle9.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvHoldGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
			dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle10.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.dgvHoldGrid.RowsDefaultCellStyle = dataGridViewCellStyle10;
			this.dgvHoldGrid.RowTemplate.Height = 24;
			this.dgvHoldGrid.SelectedIndex = -1;
			this.dgvHoldGrid.Size = new System.Drawing.Size(521, 209);
			this.dgvHoldGrid.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.dgvHoldGrid.TabIndex = 0;
			// 
			// SN
			// 
			this.SN.DataPropertyName = "Sn";
			this.SN.HeaderText = "SN";
			this.SN.Name = "SN";
			// 
			// Status
			// 
			this.Status.DataPropertyName = "Status";
			this.Status.HeaderText = "狀態";
			this.Status.Name = "Status";
			// 
			// ToStationName
			// 
			this.ToStationName.DataPropertyName = "ToStationName";
			this.ToStationName.HeaderText = "解Hold站點";
			this.ToStationName.Name = "ToStationName";
			// 
			// Reason1
			// 
			this.Reason1.DataPropertyName = "Reason1";
			this.Reason1.HeaderText = "HOLD原因";
			this.Reason1.Name = "Reason1";
			// 
			// CreateTime
			// 
			this.CreateTime.DataPropertyName = "CreateTime";
			this.CreateTime.HeaderText = "HOLD時間";
			this.CreateTime.Name = "CreateTime";
			// 
			// Reason2
			// 
			this.Reason2.DataPropertyName = "Reason2";
			this.Reason2.HeaderText = "解HOLD原因";
			this.Reason2.Name = "Reason2";
			// 
			// UpdateTime
			// 
			this.UpdateTime.DataPropertyName = "UpdateTime";
			this.UpdateTime.HeaderText = "解HOLD時間";
			this.UpdateTime.Name = "UpdateTime";
			// 
			// frmHold
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(523, 450);
			this.Controls.Add(this.uiTabControl1);
			this.Name = "frmHold";
			this.Text = "frmHold";
			this.Load += new System.EventHandler(this.frmHold_Load);
			this.Controls.SetChildIndex(this.uiTabControl1, 0);
			this.Controls.SetChildIndex(this.pnlBtm, 0);
			this.pnlBtm.ResumeLayout(false);
			this.uiTabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage2.ResumeLayout(false);
			this.tabPage3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvHoldGrid)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Sunny.UI.UITabControl uiTabControl1;
		private System.Windows.Forms.TabPage tabPage1;
		private System.Windows.Forms.TabPage tabPage2;
		private Sunny.UI.UITextBox txtSn1;
		private Sunny.UI.UILabel uiLabel2;
		private Sunny.UI.UITextBox txtReason1;
		private System.Windows.Forms.TabPage tabPage3;
		private Sunny.UI.UIDataGridView dgvHoldGrid;
		private Sunny.UI.UITextBox searchSn;
		private Sunny.UI.UISymbolButton uiSymbolButton4;
		private Sunny.UI.UIComboBox uiComboBox1;
		private Sunny.UI.UIComboBox uiComboBox2;
		private Sunny.UI.UITextBox txtReason2;
		private Sunny.UI.UILabel uiLabel1;
		private Sunny.UI.UITextBox txtSn2;
		private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIComboBox cobStation;
		private System.Windows.Forms.DataGridViewTextBoxColumn SN;
		private System.Windows.Forms.DataGridViewTextBoxColumn Status;
		private System.Windows.Forms.DataGridViewTextBoxColumn ToStationName;
		private System.Windows.Forms.DataGridViewTextBoxColumn Reason1;
		private System.Windows.Forms.DataGridViewTextBoxColumn CreateTime;
		private System.Windows.Forms.DataGridViewTextBoxColumn Reason2;
		private System.Windows.Forms.DataGridViewTextBoxColumn UpdateTime;
	}
}