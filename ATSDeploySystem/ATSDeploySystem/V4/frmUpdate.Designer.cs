namespace ATSDeploySystem.V4
{
	partial class frmUpdate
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUpdate));
			this.btnSelectDir = new Sunny.UI.UISymbolButton();
			this.uiLabel1 = new Sunny.UI.UILabel();
			this.uiLabel2 = new Sunny.UI.UILabel();
			this.txtVer = new Sunny.UI.UITextBox();
			this.uiLabel3 = new Sunny.UI.UILabel();
			this.txtMask = new Sunny.UI.UITextBox();
			this.uiListBox1 = new Sunny.UI.UIListBox();
			this.uiLine1 = new Sunny.UI.UILine();
			this.uiLine2 = new Sunny.UI.UILine();
			this.btnDownLine = new Sunny.UI.UISymbolButton();
			this.btnSave = new Sunny.UI.UISymbolButton();
			this.dgvTable = new Sunny.UI.UIDataGridView();
			this.uiCbkG = new Sunny.UI.UICheckBoxGroup();
			this.VersionNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.VersionStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Marks = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dgvTable)).BeginInit();
			this.SuspendLayout();
			// 
			// btnSelectDir
			// 
			this.btnSelectDir.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnSelectDir.Font = new System.Drawing.Font("宋体", 12F);
			this.btnSelectDir.Location = new System.Drawing.Point(137, 59);
			this.btnSelectDir.MinimumSize = new System.Drawing.Size(1, 1);
			this.btnSelectDir.Name = "btnSelectDir";
			this.btnSelectDir.Padding = new System.Windows.Forms.Padding(28, 0, 0, 0);
			this.btnSelectDir.Size = new System.Drawing.Size(158, 35);
			this.btnSelectDir.Symbol = 61717;
			this.btnSelectDir.TabIndex = 73;
			this.btnSelectDir.Text = "选择文件夹";
			this.btnSelectDir.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.btnSelectDir.Click += new System.EventHandler(this.btnSelectDir_Click);
			// 
			// uiLabel1
			// 
			this.uiLabel1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel1.Location = new System.Drawing.Point(22, 71);
			this.uiLabel1.Name = "uiLabel1";
			this.uiLabel1.Size = new System.Drawing.Size(109, 23);
			this.uiLabel1.TabIndex = 74;
			this.uiLabel1.Text = "發佈文件夾：";
			// 
			// uiLabel2
			// 
			this.uiLabel2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel2.Location = new System.Drawing.Point(53, 116);
			this.uiLabel2.Name = "uiLabel2";
			this.uiLabel2.Size = new System.Drawing.Size(78, 23);
			this.uiLabel2.TabIndex = 75;
			this.uiLabel2.Text = "版本號：";
			// 
			// txtVer
			// 
			this.txtVer.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtVer.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtVer.Location = new System.Drawing.Point(138, 116);
			this.txtVer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtVer.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtVer.Name = "txtVer";
			this.txtVer.Padding = new System.Windows.Forms.Padding(5);
			this.txtVer.ShowText = false;
			this.txtVer.Size = new System.Drawing.Size(157, 29);
			this.txtVer.TabIndex = 76;
			this.txtVer.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtVer.Watermark = "3.0.0.0";
			// 
			// uiLabel3
			// 
			this.uiLabel3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel3.Location = new System.Drawing.Point(67, 172);
			this.uiLabel3.Name = "uiLabel3";
			this.uiLabel3.Size = new System.Drawing.Size(64, 23);
			this.uiLabel3.TabIndex = 77;
			this.uiLabel3.Text = "備註：";
			// 
			// txtMask
			// 
			this.txtMask.ButtonWidth = 100;
			this.txtMask.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMask.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.txtMask.Location = new System.Drawing.Point(138, 172);
			this.txtMask.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtMask.MinimumSize = new System.Drawing.Size(1, 1);
			this.txtMask.Multiline = true;
			this.txtMask.Name = "txtMask";
			this.txtMask.Padding = new System.Windows.Forms.Padding(5);
			this.txtMask.ShowScrollBar = true;
			this.txtMask.ShowText = false;
			this.txtMask.Size = new System.Drawing.Size(424, 83);
			this.txtMask.TabIndex = 78;
			this.txtMask.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtMask.Watermark = "";
			// 
			// uiListBox1
			// 
			this.uiListBox1.FillColor = System.Drawing.Color.White;
			this.uiListBox1.Font = new System.Drawing.Font("宋体", 12F);
			this.uiListBox1.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
			this.uiListBox1.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.uiListBox1.Location = new System.Drawing.Point(303, 59);
			this.uiListBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.uiListBox1.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiListBox1.Name = "uiListBox1";
			this.uiListBox1.Padding = new System.Windows.Forms.Padding(2);
			this.uiListBox1.ShowText = false;
			this.uiListBox1.Size = new System.Drawing.Size(259, 86);
			this.uiListBox1.TabIndex = 79;
			this.uiListBox1.Text = "uiListBox1";
			// 
			// uiLine1
			// 
			this.uiLine1.BackColor = System.Drawing.Color.Transparent;
			this.uiLine1.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLine1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLine1.Location = new System.Drawing.Point(25, 374);
			this.uiLine1.MinimumSize = new System.Drawing.Size(16, 16);
			this.uiLine1.Name = "uiLine1";
			this.uiLine1.Size = new System.Drawing.Size(537, 18);
			this.uiLine1.TabIndex = 80;
			this.uiLine1.Text = "更新歷史記錄";
			this.uiLine1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// uiLine2
			// 
			this.uiLine2.BackColor = System.Drawing.Color.Transparent;
			this.uiLine2.Font = new System.Drawing.Font("宋体", 12F);
			this.uiLine2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLine2.Location = new System.Drawing.Point(25, 273);
			this.uiLine2.MinimumSize = new System.Drawing.Size(16, 16);
			this.uiLine2.Name = "uiLine2";
			this.uiLine2.Size = new System.Drawing.Size(234, 18);
			this.uiLine2.TabIndex = 81;
			this.uiLine2.Text = "功能操作組";
			this.uiLine2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// btnDownLine
			// 
			this.btnDownLine.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnDownLine.Font = new System.Drawing.Font("宋体", 12F);
			this.btnDownLine.Location = new System.Drawing.Point(117, 311);
			this.btnDownLine.MinimumSize = new System.Drawing.Size(1, 1);
			this.btnDownLine.Name = "btnDownLine";
			this.btnDownLine.RadiusSides = ((Sunny.UI.UICornerRadiusSides)((Sunny.UI.UICornerRadiusSides.RightTop | Sunny.UI.UICornerRadiusSides.RightBottom)));
			this.btnDownLine.RectSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)(((System.Windows.Forms.ToolStripStatusLabelBorderSides.Top | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
			this.btnDownLine.Size = new System.Drawing.Size(102, 35);
			this.btnDownLine.Symbol = 361544;
			this.btnDownLine.TabIndex = 107;
			this.btnDownLine.Text = "下線";
			this.btnDownLine.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.btnDownLine.Click += new System.EventHandler(this.btnDownLine_Click);
			// 
			// btnSave
			// 
			this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnSave.Font = new System.Drawing.Font("宋体", 12F);
			this.btnSave.Location = new System.Drawing.Point(25, 311);
			this.btnSave.MinimumSize = new System.Drawing.Size(1, 1);
			this.btnSave.Name = "btnSave";
			this.btnSave.RadiusSides = ((Sunny.UI.UICornerRadiusSides)((Sunny.UI.UICornerRadiusSides.LeftTop | Sunny.UI.UICornerRadiusSides.LeftBottom)));
			this.btnSave.Size = new System.Drawing.Size(96, 35);
			this.btnSave.Symbol = 361543;
			this.btnSave.TabIndex = 104;
			this.btnSave.Text = "保存";
			this.btnSave.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
			// 
			// dgvTable
			// 
			dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.dgvTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
			this.dgvTable.BackgroundColor = System.Drawing.Color.White;
			this.dgvTable.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle7.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
			this.dgvTable.ColumnHeadersHeight = 32;
			this.dgvTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgvTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VersionNumber,
            this.Time,
            this.VersionStatus,
            this.Marks});
			dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle8.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvTable.DefaultCellStyle = dataGridViewCellStyle8;
			this.dgvTable.EnableHeadersVisualStyles = false;
			this.dgvTable.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.dgvTable.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			this.dgvTable.Location = new System.Drawing.Point(25, 413);
			this.dgvTable.Name = "dgvTable";
			dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle9.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
			dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle10.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.dgvTable.RowsDefaultCellStyle = dataGridViewCellStyle10;
			this.dgvTable.RowTemplate.Height = 24;
			this.dgvTable.SelectedIndex = -1;
			this.dgvTable.Size = new System.Drawing.Size(537, 142);
			this.dgvTable.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.dgvTable.TabIndex = 108;
			// 
			// uiCbkG
			// 
			this.uiCbkG.CheckBoxSize = 15;
			this.uiCbkG.ColumnCount = 3;
			this.uiCbkG.ColumnInterval = 0;
			this.uiCbkG.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiCbkG.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(236)))), ((int)(((byte)(255)))));
			this.uiCbkG.ItemSize = new System.Drawing.Size(100, 30);
			this.uiCbkG.Location = new System.Drawing.Point(266, 265);
			this.uiCbkG.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.uiCbkG.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiCbkG.Name = "uiCbkG";
			this.uiCbkG.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
			this.uiCbkG.SelectedIndexes = ((System.Collections.Generic.List<int>)(resources.GetObject("uiCbkG.SelectedIndexes")));
			this.uiCbkG.Size = new System.Drawing.Size(296, 118);
			this.uiCbkG.TabIndex = 109;
			this.uiCbkG.Text = "廠別代碼";
			this.uiCbkG.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.uiCbkG.TitleInterval = 5;
			// 
			// VersionNumber
			// 
			this.VersionNumber.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.VersionNumber.DataPropertyName = "VersionNumber";
			this.VersionNumber.FillWeight = 250F;
			this.VersionNumber.HeaderText = "版本號";
			this.VersionNumber.Name = "VersionNumber";
			// 
			// Time
			// 
			this.Time.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.Time.DataPropertyName = "Time";
			this.Time.FillWeight = 250F;
			this.Time.HeaderText = "發佈時間";
			this.Time.Name = "Time";
			// 
			// VersionStatus
			// 
			this.VersionStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.VersionStatus.DataPropertyName = "VersionStatus";
			this.VersionStatus.FillWeight = 250F;
			this.VersionStatus.HeaderText = "狀態";
			this.VersionStatus.Name = "VersionStatus";
			// 
			// Marks
			// 
			this.Marks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.Marks.DataPropertyName = "Marks";
			this.Marks.FillWeight = 250F;
			this.Marks.HeaderText = "備註";
			this.Marks.Name = "Marks";
			// 
			// frmUpdate
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(585, 580);
			this.Controls.Add(this.uiCbkG);
			this.Controls.Add(this.dgvTable);
			this.Controls.Add(this.btnDownLine);
			this.Controls.Add(this.btnSave);
			this.Controls.Add(this.uiLine2);
			this.Controls.Add(this.uiLine1);
			this.Controls.Add(this.uiListBox1);
			this.Controls.Add(this.txtMask);
			this.Controls.Add(this.uiLabel3);
			this.Controls.Add(this.txtVer);
			this.Controls.Add(this.uiLabel2);
			this.Controls.Add(this.uiLabel1);
			this.Controls.Add(this.btnSelectDir);
			this.Name = "frmUpdate";
			this.Text = "更新程式";
			this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
			this.Load += new System.EventHandler(this.frmUpdate_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvTable)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Sunny.UI.UISymbolButton btnSelectDir;
		private Sunny.UI.UILabel uiLabel1;
		private Sunny.UI.UILabel uiLabel2;
		private Sunny.UI.UITextBox txtVer;
		private Sunny.UI.UILabel uiLabel3;
		private Sunny.UI.UITextBox txtMask;
		private Sunny.UI.UIListBox uiListBox1;
		private Sunny.UI.UILine uiLine1;
		private Sunny.UI.UILine uiLine2;
		private Sunny.UI.UISymbolButton btnDownLine;
		private Sunny.UI.UISymbolButton btnSave;
		private Sunny.UI.UIDataGridView dgvTable;
		private Sunny.UI.UICheckBoxGroup uiCbkG;
		private System.Windows.Forms.DataGridViewTextBoxColumn VersionNumber;
		private System.Windows.Forms.DataGridViewTextBoxColumn Time;
		private System.Windows.Forms.DataGridViewTextBoxColumn VersionStatus;
		private System.Windows.Forms.DataGridViewTextBoxColumn Marks;
	}
}