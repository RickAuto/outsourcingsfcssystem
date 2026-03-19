namespace ATSDeploySystem.V4
{
	partial class frmRepairOld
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
			this.uiTabControl1 = new Sunny.UI.UITabControl();
			this.tabPage1 = new System.Windows.Forms.TabPage();
			this.txtSN = new Sunny.UI.UITextBox();
			this.uiLabel5 = new Sunny.UI.UILabel();
			this.cobErrorCode = new Sunny.UI.UIComboBox();
			this.uiLabel1 = new Sunny.UI.UILabel();
			this.uiLine1 = new Sunny.UI.UILine();
			this.tabPage2 = new System.Windows.Forms.TabPage();
			this.txtLocation = new Sunny.UI.UITextBox();
			this.uiLabel4 = new Sunny.UI.UILabel();
			this.txtDefectParts = new Sunny.UI.UITextBox();
			this.uiLabel3 = new Sunny.UI.UILabel();
			this.txtSsn2 = new Sunny.UI.UITextBox();
			this.uiLabel6 = new Sunny.UI.UILabel();
			this.cobReasonCode = new Sunny.UI.UIComboBox();
			this.uiLabel9 = new Sunny.UI.UILabel();
			this.uiLine2 = new Sunny.UI.UILine();
			this.tabPage4 = new System.Windows.Forms.TabPage();
			this.txtScrapReason = new Sunny.UI.UITextBox();
			this.uiLabel7 = new Sunny.UI.UILabel();
			this.txtSsn3 = new Sunny.UI.UITextBox();
			this.uiLabel2 = new Sunny.UI.UILabel();
			this.uiLine3 = new Sunny.UI.UILine();
			this.tabPage3 = new System.Windows.Forms.TabPage();
			this.searchSn = new Sunny.UI.UITextBox();
			this.uiSymbolButton4 = new Sunny.UI.UISymbolButton();
			this.dgvRepairGrid = new Sunny.UI.UIDataGridView();
			this.SN = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DefectParts = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ErrorCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ReasonCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Location = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CheckInTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CheckOutTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ScrapTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.pnlBtm.SuspendLayout();
			this.uiTabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.tabPage4.SuspendLayout();
			this.tabPage3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvRepairGrid)).BeginInit();
			this.SuspendLayout();
			// 
			// pnlBtm
			// 
			this.pnlBtm.Size = new System.Drawing.Size(658, 55);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(530, 12);
			// 
			// btnOK
			// 
			this.btnOK.Location = new System.Drawing.Point(415, 12);
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			// 
			// uiTabControl1
			// 
			this.uiTabControl1.Controls.Add(this.tabPage1);
			this.uiTabControl1.Controls.Add(this.tabPage2);
			this.uiTabControl1.Controls.Add(this.tabPage4);
			this.uiTabControl1.Controls.Add(this.tabPage3);
			this.uiTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.uiTabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
			this.uiTabControl1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiTabControl1.ItemSize = new System.Drawing.Size(150, 40);
			this.uiTabControl1.Location = new System.Drawing.Point(1, 35);
			this.uiTabControl1.MainPage = "";
			this.uiTabControl1.Name = "uiTabControl1";
			this.uiTabControl1.SelectedIndex = 0;
			this.uiTabControl1.Size = new System.Drawing.Size(658, 412);
			this.uiTabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
			this.uiTabControl1.TabIndex = 0;
			this.uiTabControl1.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			// 
			// tabPage1
			// 
			this.tabPage1.Controls.Add(this.txtSN);
			this.tabPage1.Controls.Add(this.uiLabel5);
			this.tabPage1.Controls.Add(this.cobErrorCode);
			this.tabPage1.Controls.Add(this.uiLabel1);
			this.tabPage1.Controls.Add(this.uiLine1);
			this.tabPage1.Location = new System.Drawing.Point(0, 40);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Size = new System.Drawing.Size(658, 372);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "轉維修";
			this.tabPage1.UseVisualStyleBackColor = true;
			// 
			// txtSN
			// 
			this.txtSN.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSN.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtSN.Location = new System.Drawing.Point(158, 57);
			this.txtSN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtSN.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtSN.Name = "txtSN";
			this.txtSN.Padding = new System.Windows.Forms.Padding(5);
			this.txtSN.ShowText = false;
			this.txtSN.Size = new System.Drawing.Size(285, 29);
			this.txtSN.TabIndex = 85;
			this.txtSN.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtSN.Watermark = "";
			this.txtSN.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSN_KeyPress);
			// 
			// uiLabel5
			// 
			this.uiLabel5.AutoSize = true;
			this.uiLabel5.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel5.Location = new System.Drawing.Point(103, 70);
			this.uiLabel5.Name = "uiLabel5";
			this.uiLabel5.Size = new System.Drawing.Size(39, 16);
			this.uiLabel5.TabIndex = 84;
			this.uiLabel5.Text = "SN：";
			this.uiLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// cobErrorCode
			// 
			this.cobErrorCode.DataSource = null;
			this.cobErrorCode.DropDownWidth = 300;
			this.cobErrorCode.FillColor = System.Drawing.Color.White;
			this.cobErrorCode.FilterMaxCount = 50;
			this.cobErrorCode.Font = new System.Drawing.Font("宋体", 12F);
			this.cobErrorCode.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
			this.cobErrorCode.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.cobErrorCode.Location = new System.Drawing.Point(158, 106);
			this.cobErrorCode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cobErrorCode.MinimumSize = new System.Drawing.Size(63, 0);
			this.cobErrorCode.Name = "cobErrorCode";
			this.cobErrorCode.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
			this.cobErrorCode.ShowFilter = true;
			this.cobErrorCode.Size = new System.Drawing.Size(285, 29);
			this.cobErrorCode.SymbolSize = 24;
			this.cobErrorCode.TabIndex = 77;
			this.cobErrorCode.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.cobErrorCode.Watermark = "";
			// 
			// uiLabel1
			// 
			this.uiLabel1.AutoSize = true;
			this.uiLabel1.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel1.Location = new System.Drawing.Point(55, 119);
			this.uiLabel1.Name = "uiLabel1";
			this.uiLabel1.Size = new System.Drawing.Size(87, 16);
			this.uiLabel1.TabIndex = 48;
			this.uiLabel1.Text = "故障原因：";
			this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// uiLine1
			// 
			this.uiLine1.BackColor = System.Drawing.Color.Transparent;
			this.uiLine1.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLine1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLine1.Location = new System.Drawing.Point(38, 26);
			this.uiLine1.MinimumSize = new System.Drawing.Size(16, 16);
			this.uiLine1.Name = "uiLine1";
			this.uiLine1.Size = new System.Drawing.Size(405, 20);
			this.uiLine1.TabIndex = 47;
			this.uiLine1.Text = "維修";
			this.uiLine1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// tabPage2
			// 
			this.tabPage2.Controls.Add(this.txtLocation);
			this.tabPage2.Controls.Add(this.uiLabel4);
			this.tabPage2.Controls.Add(this.txtDefectParts);
			this.tabPage2.Controls.Add(this.uiLabel3);
			this.tabPage2.Controls.Add(this.txtSsn2);
			this.tabPage2.Controls.Add(this.uiLabel6);
			this.tabPage2.Controls.Add(this.cobReasonCode);
			this.tabPage2.Controls.Add(this.uiLabel9);
			this.tabPage2.Controls.Add(this.uiLine2);
			this.tabPage2.Location = new System.Drawing.Point(0, 40);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Size = new System.Drawing.Size(200, 60);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "解維修";
			this.tabPage2.UseVisualStyleBackColor = true;
			// 
			// txtLocation
			// 
			this.txtLocation.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtLocation.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtLocation.Location = new System.Drawing.Point(172, 193);
			this.txtLocation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtLocation.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtLocation.Name = "txtLocation";
			this.txtLocation.Padding = new System.Windows.Forms.Padding(5);
			this.txtLocation.ShowText = false;
			this.txtLocation.Size = new System.Drawing.Size(285, 29);
			this.txtLocation.TabIndex = 100;
			this.txtLocation.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtLocation.Watermark = "";
			// 
			// uiLabel4
			// 
			this.uiLabel4.AutoSize = true;
			this.uiLabel4.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel4.Location = new System.Drawing.Point(69, 206);
			this.uiLabel4.Name = "uiLabel4";
			this.uiLabel4.Size = new System.Drawing.Size(87, 16);
			this.uiLabel4.TabIndex = 99;
			this.uiLabel4.Text = "維修位置：";
			this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// txtDefectParts
			// 
			this.txtDefectParts.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDefectParts.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtDefectParts.Location = new System.Drawing.Point(172, 153);
			this.txtDefectParts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtDefectParts.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtDefectParts.Name = "txtDefectParts";
			this.txtDefectParts.Padding = new System.Windows.Forms.Padding(5);
			this.txtDefectParts.ShowText = false;
			this.txtDefectParts.Size = new System.Drawing.Size(285, 29);
			this.txtDefectParts.TabIndex = 98;
			this.txtDefectParts.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtDefectParts.Watermark = "";
			// 
			// uiLabel3
			// 
			this.uiLabel3.AutoSize = true;
			this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel3.Location = new System.Drawing.Point(69, 166);
			this.uiLabel3.Name = "uiLabel3";
			this.uiLabel3.Size = new System.Drawing.Size(87, 16);
			this.uiLabel3.TabIndex = 97;
			this.uiLabel3.Text = "材料料號：";
			this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// txtSsn2
			// 
			this.txtSsn2.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSsn2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtSsn2.Location = new System.Drawing.Point(172, 74);
			this.txtSsn2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtSsn2.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtSsn2.Name = "txtSsn2";
			this.txtSsn2.Padding = new System.Windows.Forms.Padding(5);
			this.txtSsn2.ShowText = false;
			this.txtSsn2.Size = new System.Drawing.Size(285, 29);
			this.txtSsn2.TabIndex = 96;
			this.txtSsn2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtSsn2.Watermark = "";
			this.txtSsn2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSsn2_KeyPress);
			// 
			// uiLabel6
			// 
			this.uiLabel6.AutoSize = true;
			this.uiLabel6.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel6.Location = new System.Drawing.Point(117, 87);
			this.uiLabel6.Name = "uiLabel6";
			this.uiLabel6.Size = new System.Drawing.Size(39, 16);
			this.uiLabel6.TabIndex = 95;
			this.uiLabel6.Text = "SN：";
			this.uiLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// cobReasonCode
			// 
			this.cobReasonCode.DataSource = null;
			this.cobReasonCode.DropDownWidth = 300;
			this.cobReasonCode.FillColor = System.Drawing.Color.White;
			this.cobReasonCode.FilterMaxCount = 50;
			this.cobReasonCode.Font = new System.Drawing.Font("宋体", 12F);
			this.cobReasonCode.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
			this.cobReasonCode.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.cobReasonCode.Location = new System.Drawing.Point(172, 114);
			this.cobReasonCode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cobReasonCode.MinimumSize = new System.Drawing.Size(63, 0);
			this.cobReasonCode.Name = "cobReasonCode";
			this.cobReasonCode.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
			this.cobReasonCode.ShowFilter = true;
			this.cobReasonCode.Size = new System.Drawing.Size(285, 29);
			this.cobReasonCode.SymbolSize = 24;
			this.cobReasonCode.TabIndex = 90;
			this.cobReasonCode.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.cobReasonCode.Watermark = "";
			// 
			// uiLabel9
			// 
			this.uiLabel9.AutoSize = true;
			this.uiLabel9.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel9.Location = new System.Drawing.Point(69, 127);
			this.uiLabel9.Name = "uiLabel9";
			this.uiLabel9.Size = new System.Drawing.Size(87, 16);
			this.uiLabel9.TabIndex = 89;
			this.uiLabel9.Text = "解修原因：";
			this.uiLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// uiLine2
			// 
			this.uiLine2.BackColor = System.Drawing.Color.Transparent;
			this.uiLine2.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLine2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLine2.Location = new System.Drawing.Point(52, 22);
			this.uiLine2.MinimumSize = new System.Drawing.Size(16, 16);
			this.uiLine2.Name = "uiLine2";
			this.uiLine2.Size = new System.Drawing.Size(405, 20);
			this.uiLine2.TabIndex = 86;
			this.uiLine2.Text = "解修";
			this.uiLine2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// tabPage4
			// 
			this.tabPage4.Controls.Add(this.txtScrapReason);
			this.tabPage4.Controls.Add(this.uiLabel7);
			this.tabPage4.Controls.Add(this.txtSsn3);
			this.tabPage4.Controls.Add(this.uiLabel2);
			this.tabPage4.Controls.Add(this.uiLine3);
			this.tabPage4.Location = new System.Drawing.Point(0, 40);
			this.tabPage4.Name = "tabPage4";
			this.tabPage4.Size = new System.Drawing.Size(200, 60);
			this.tabPage4.TabIndex = 3;
			this.tabPage4.Text = "報廢";
			this.tabPage4.UseVisualStyleBackColor = true;
			// 
			// txtScrapReason
			// 
			this.txtScrapReason.ButtonWidth = 100;
			this.txtScrapReason.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtScrapReason.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.txtScrapReason.Location = new System.Drawing.Point(210, 121);
			this.txtScrapReason.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtScrapReason.MinimumSize = new System.Drawing.Size(1, 1);
			this.txtScrapReason.Multiline = true;
			this.txtScrapReason.Name = "txtScrapReason";
			this.txtScrapReason.Padding = new System.Windows.Forms.Padding(5);
			this.txtScrapReason.ShowScrollBar = true;
			this.txtScrapReason.ShowText = false;
			this.txtScrapReason.Size = new System.Drawing.Size(285, 156);
			this.txtScrapReason.TabIndex = 103;
			this.txtScrapReason.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtScrapReason.Watermark = "";
			// 
			// uiLabel7
			// 
			this.uiLabel7.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel7.Location = new System.Drawing.Point(94, 135);
			this.uiLabel7.Name = "uiLabel7";
			this.uiLabel7.Size = new System.Drawing.Size(100, 23);
			this.uiLabel7.TabIndex = 102;
			this.uiLabel7.Text = "報廢原因：";
			// 
			// txtSsn3
			// 
			this.txtSsn3.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtSsn3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtSsn3.Location = new System.Drawing.Point(210, 82);
			this.txtSsn3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtSsn3.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtSsn3.Name = "txtSsn3";
			this.txtSsn3.Padding = new System.Windows.Forms.Padding(5);
			this.txtSsn3.ShowText = false;
			this.txtSsn3.Size = new System.Drawing.Size(285, 29);
			this.txtSsn3.TabIndex = 101;
			this.txtSsn3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtSsn3.Watermark = "";
			this.txtSsn3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSsn3_KeyPress);
			// 
			// uiLabel2
			// 
			this.uiLabel2.AutoSize = true;
			this.uiLabel2.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel2.Location = new System.Drawing.Point(155, 95);
			this.uiLabel2.Name = "uiLabel2";
			this.uiLabel2.Size = new System.Drawing.Size(39, 16);
			this.uiLabel2.TabIndex = 100;
			this.uiLabel2.Text = "SN：";
			this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// uiLine3
			// 
			this.uiLine3.BackColor = System.Drawing.Color.Transparent;
			this.uiLine3.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLine3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLine3.Location = new System.Drawing.Point(90, 25);
			this.uiLine3.MinimumSize = new System.Drawing.Size(16, 16);
			this.uiLine3.Name = "uiLine3";
			this.uiLine3.Size = new System.Drawing.Size(405, 20);
			this.uiLine3.TabIndex = 97;
			this.uiLine3.Text = "報廢";
			this.uiLine3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// tabPage3
			// 
			this.tabPage3.Controls.Add(this.searchSn);
			this.tabPage3.Controls.Add(this.uiSymbolButton4);
			this.tabPage3.Controls.Add(this.dgvRepairGrid);
			this.tabPage3.Location = new System.Drawing.Point(0, 40);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Size = new System.Drawing.Size(200, 60);
			this.tabPage3.TabIndex = 4;
			this.tabPage3.Text = "維修報廢記錄";
			this.tabPage3.UseVisualStyleBackColor = true;
			// 
			// searchSn
			// 
			this.searchSn.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.searchSn.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.searchSn.Location = new System.Drawing.Point(327, 19);
			this.searchSn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.searchSn.MinimumSize = new System.Drawing.Size(1, 16);
			this.searchSn.Name = "searchSn";
			this.searchSn.Padding = new System.Windows.Forms.Padding(5);
			this.searchSn.ShowText = false;
			this.searchSn.Size = new System.Drawing.Size(196, 29);
			this.searchSn.TabIndex = 83;
			this.searchSn.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.searchSn.Watermark = "SN";
			// 
			// uiSymbolButton4
			// 
			this.uiSymbolButton4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.uiSymbolButton4.Font = new System.Drawing.Font("宋体", 12F);
			this.uiSymbolButton4.Location = new System.Drawing.Point(530, 19);
			this.uiSymbolButton4.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiSymbolButton4.Name = "uiSymbolButton4";
			this.uiSymbolButton4.Size = new System.Drawing.Size(100, 29);
			this.uiSymbolButton4.Style = Sunny.UI.UIStyle.Custom;
			this.uiSymbolButton4.StyleCustomMode = true;
			this.uiSymbolButton4.Symbol = 361529;
			this.uiSymbolButton4.TabIndex = 82;
			this.uiSymbolButton4.Text = "查詢";
			this.uiSymbolButton4.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.uiSymbolButton4.Click += new System.EventHandler(this.uiSymbolButton4_Click);
			// 
			// dgvRepairGrid
			// 
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.dgvRepairGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			this.dgvRepairGrid.BackgroundColor = System.Drawing.Color.White;
			this.dgvRepairGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvRepairGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgvRepairGrid.ColumnHeadersHeight = 32;
			this.dgvRepairGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgvRepairGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SN,
            this.DefectParts,
            this.ErrorCode,
            this.ReasonCode,
            this.Location,
            this.Status,
            this.CheckInTime,
            this.CheckOutTime,
            this.ScrapTime});
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvRepairGrid.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgvRepairGrid.EnableHeadersVisualStyles = false;
			this.dgvRepairGrid.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.dgvRepairGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			this.dgvRepairGrid.Location = new System.Drawing.Point(0, 60);
			this.dgvRepairGrid.Name = "dgvRepairGrid";
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvRepairGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.dgvRepairGrid.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgvRepairGrid.RowTemplate.Height = 24;
			this.dgvRepairGrid.SelectedIndex = -1;
			this.dgvRepairGrid.Size = new System.Drawing.Size(658, 249);
			this.dgvRepairGrid.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.dgvRepairGrid.TabIndex = 0;
			// 
			// SN
			// 
			this.SN.DataPropertyName = "Ssn";
			this.SN.HeaderText = "SN";
			this.SN.Name = "SN";
			// 
			// DefectParts
			// 
			this.DefectParts.DataPropertyName = "DefectParts";
			this.DefectParts.HeaderText = "材料編碼";
			this.DefectParts.Name = "DefectParts";
			// 
			// ErrorCode
			// 
			this.ErrorCode.DataPropertyName = "ErrorCode";
			this.ErrorCode.HeaderText = "不良代碼";
			this.ErrorCode.Name = "ErrorCode";
			// 
			// ReasonCode
			// 
			this.ReasonCode.DataPropertyName = "ReasonCode";
			this.ReasonCode.HeaderText = "解修原因";
			this.ReasonCode.Name = "ReasonCode";
			// 
			// Location
			// 
			this.Location.DataPropertyName = "Location";
			this.Location.HeaderText = "位置";
			this.Location.Name = "Location";
			// 
			// Status
			// 
			this.Status.DataPropertyName = "Status";
			this.Status.HeaderText = "狀態";
			this.Status.Name = "Status";
			// 
			// CheckInTime
			// 
			this.CheckInTime.DataPropertyName = "CheckInTime";
			this.CheckInTime.HeaderText = "送修時間";
			this.CheckInTime.Name = "CheckInTime";
			// 
			// CheckOutTime
			// 
			this.CheckOutTime.DataPropertyName = "CheckOutTime";
			this.CheckOutTime.HeaderText = "解修時間";
			this.CheckOutTime.Name = "CheckOutTime";
			// 
			// ScrapTime
			// 
			this.ScrapTime.DataPropertyName = "ScrapTime";
			this.ScrapTime.HeaderText = "報廢時間";
			this.ScrapTime.Name = "ScrapTime";
			// 
			// frmRepair
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(660, 450);
			this.Controls.Add(this.uiTabControl1);
			this.Name = "frmRepair";
			this.Text = "維修流程";
			this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
			this.Load += new System.EventHandler(this.frmRepair_Load);
			this.Controls.SetChildIndex(this.uiTabControl1, 0);
			this.Controls.SetChildIndex(this.pnlBtm, 0);
			this.pnlBtm.ResumeLayout(false);
			this.uiTabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage1.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.tabPage2.PerformLayout();
			this.tabPage4.ResumeLayout(false);
			this.tabPage4.PerformLayout();
			this.tabPage3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvRepairGrid)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Sunny.UI.UITabControl uiTabControl1;
		private System.Windows.Forms.TabPage tabPage1;
		private System.Windows.Forms.TabPage tabPage2;
		private Sunny.UI.UILine uiLine1;
		private Sunny.UI.UIComboBox cobErrorCode;
		private Sunny.UI.UILabel uiLabel1;
		private Sunny.UI.UILabel uiLabel5;
		private Sunny.UI.UITextBox txtSN;
		private Sunny.UI.UITextBox txtSsn2;
		private Sunny.UI.UILabel uiLabel6;
		private Sunny.UI.UIComboBox cobReasonCode;
		private Sunny.UI.UILabel uiLabel9;
		private Sunny.UI.UILine uiLine2;
		private System.Windows.Forms.TabPage tabPage4;
		private System.Windows.Forms.TabPage tabPage3;
		private Sunny.UI.UIDataGridView dgvRepairGrid;
		private System.Windows.Forms.DataGridViewTextBoxColumn SN;
		private System.Windows.Forms.DataGridViewTextBoxColumn DefectParts;
		private System.Windows.Forms.DataGridViewTextBoxColumn ErrorCode;
		private System.Windows.Forms.DataGridViewTextBoxColumn ReasonCode;
		private System.Windows.Forms.DataGridViewTextBoxColumn Location;
		private System.Windows.Forms.DataGridViewTextBoxColumn Status;
		private System.Windows.Forms.DataGridViewTextBoxColumn CheckInTime;
		private System.Windows.Forms.DataGridViewTextBoxColumn CheckOutTime;
		private System.Windows.Forms.DataGridViewTextBoxColumn ScrapTime;
		private Sunny.UI.UISymbolButton uiSymbolButton4;
		private Sunny.UI.UITextBox txtSsn3;
		private Sunny.UI.UILabel uiLabel2;
		private Sunny.UI.UILine uiLine3;
		private Sunny.UI.UITextBox txtDefectParts;
		private Sunny.UI.UILabel uiLabel3;
		private Sunny.UI.UITextBox txtLocation;
		private Sunny.UI.UILabel uiLabel4;
		private Sunny.UI.UILabel uiLabel7;
		private Sunny.UI.UITextBox txtScrapReason;
		private Sunny.UI.UITextBox searchSn;
	}
}