namespace ATSDeploySystem.V4
{
	partial class frmPrinter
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrinter));
			this.uiPanel1 = new Sunny.UI.UIPanel();
			this.btnSearch = new Sunny.UI.UIButton();
			this.txtNo = new Sunny.UI.UITextBox();
			this.uiLabel1 = new Sunny.UI.UILabel();
			this.dgvTable = new Sunny.UI.UIDataGridView();
			this.pageControl = new Sunny.UI.UIPagination();
			this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Num = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.PrinterTemplate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.PrinterParameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.PrinterType = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CreateBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CreateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.PrinterId = new System.Windows.Forms.DataGridViewButtonColumn();
			this.uiPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvTable)).BeginInit();
			this.SuspendLayout();
			// 
			// uiPanel1
			// 
			this.uiPanel1.Controls.Add(this.btnSearch);
			this.uiPanel1.Controls.Add(this.txtNo);
			this.uiPanel1.Controls.Add(this.uiLabel1);
			this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.uiPanel1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiPanel1.Location = new System.Drawing.Point(0, 35);
			this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiPanel1.Name = "uiPanel1";
			this.uiPanel1.Size = new System.Drawing.Size(800, 62);
			this.uiPanel1.TabIndex = 0;
			this.uiPanel1.Text = null;
			this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// btnSearch
			// 
			this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
			this.btnSearch.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
			this.btnSearch.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
			this.btnSearch.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
			this.btnSearch.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
			this.btnSearch.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.btnSearch.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
			this.btnSearch.Location = new System.Drawing.Point(385, 8);
			this.btnSearch.MinimumSize = new System.Drawing.Size(1, 1);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
			this.btnSearch.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
			this.btnSearch.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
			this.btnSearch.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
			this.btnSearch.Size = new System.Drawing.Size(100, 35);
			this.btnSearch.Style = Sunny.UI.UIStyle.Custom;
			this.btnSearch.TabIndex = 2;
			this.btnSearch.Text = "查詢";
			this.btnSearch.TipsFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// txtNo
			// 
			this.txtNo.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtNo.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.txtNo.Location = new System.Drawing.Point(152, 14);
			this.txtNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtNo.MinimumSize = new System.Drawing.Size(1, 16);
			this.txtNo.Name = "txtNo";
			this.txtNo.Padding = new System.Windows.Forms.Padding(5);
			this.txtNo.ShowText = false;
			this.txtNo.Size = new System.Drawing.Size(217, 29);
			this.txtNo.TabIndex = 1;
			this.txtNo.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.txtNo.Watermark = "";
			// 
			// uiLabel1
			// 
			this.uiLabel1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLabel1.Location = new System.Drawing.Point(40, 20);
			this.uiLabel1.Name = "uiLabel1";
			this.uiLabel1.Size = new System.Drawing.Size(125, 23);
			this.uiLabel1.TabIndex = 0;
			this.uiLabel1.Text = "箱號或盒號：";
			// 
			// dgvTable
			// 
			this.dgvTable.AllowUserToDeleteRows = false;
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.dgvTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			this.dgvTable.BackgroundColor = System.Drawing.Color.White;
			this.dgvTable.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgvTable.ColumnHeadersHeight = 32;
			this.dgvTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgvTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.Num,
            this.PrinterTemplate,
            this.PrinterParameter,
            this.PrinterType,
            this.CreateBy,
            this.CreateTime,
            this.PrinterId});
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvTable.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgvTable.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvTable.EnableHeadersVisualStyles = false;
			this.dgvTable.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.dgvTable.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			this.dgvTable.Location = new System.Drawing.Point(0, 97);
			this.dgvTable.Name = "dgvTable";
			this.dgvTable.ReadOnly = true;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.dgvTable.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgvTable.RowTemplate.Height = 24;
			this.dgvTable.SelectedIndex = -1;
			this.dgvTable.Size = new System.Drawing.Size(800, 353);
			this.dgvTable.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
			this.dgvTable.TabIndex = 1;
			this.dgvTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTable_CellContentClick);
			// 
			// pageControl
			// 
			this.pageControl.ButtonFillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(204)))));
			this.pageControl.ButtonStyleInherited = false;
			this.pageControl.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pageControl.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.pageControl.Location = new System.Drawing.Point(0, 415);
			this.pageControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.pageControl.MinimumSize = new System.Drawing.Size(1, 1);
			this.pageControl.Name = "pageControl";
			this.pageControl.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
			this.pageControl.ShowText = false;
			this.pageControl.Size = new System.Drawing.Size(800, 35);
			this.pageControl.TabIndex = 2;
			this.pageControl.Text = "uiPagination1";
			this.pageControl.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// No
			// 
			this.No.DataPropertyName = "No";
			this.No.HeaderText = "編號";
			this.No.Name = "No";
			this.No.ReadOnly = true;
			// 
			// Num
			// 
			this.Num.DataPropertyName = "Num";
			this.Num.HeaderText = "列印次數";
			this.Num.Name = "Num";
			this.Num.ReadOnly = true;
			// 
			// PrinterTemplate
			// 
			this.PrinterTemplate.DataPropertyName = "PrinterTemplate";
			this.PrinterTemplate.HeaderText = "列印模板";
			this.PrinterTemplate.Name = "PrinterTemplate";
			this.PrinterTemplate.ReadOnly = true;
			// 
			// PrinterParameter
			// 
			this.PrinterParameter.DataPropertyName = "PrinterParameter";
			this.PrinterParameter.HeaderText = "列印參數";
			this.PrinterParameter.Name = "PrinterParameter";
			this.PrinterParameter.ReadOnly = true;
			// 
			// PrinterType
			// 
			this.PrinterType.DataPropertyName = "PrinterType";
			this.PrinterType.HeaderText = "打印機";
			this.PrinterType.Name = "PrinterType";
			this.PrinterType.ReadOnly = true;
			// 
			// CreateBy
			// 
			this.CreateBy.DataPropertyName = "CreateBy";
			this.CreateBy.HeaderText = "創建人";
			this.CreateBy.Name = "CreateBy";
			this.CreateBy.ReadOnly = true;
			// 
			// CreateTime
			// 
			this.CreateTime.DataPropertyName = "CreateTime";
			this.CreateTime.HeaderText = "創建時間";
			this.CreateTime.Name = "CreateTime";
			this.CreateTime.ReadOnly = true;
			// 
			// PrinterId
			// 
			this.PrinterId.HeaderText = "操作";
			this.PrinterId.Name = "PrinterId";
			this.PrinterId.ReadOnly = true;
			this.PrinterId.Text = "補印";
			this.PrinterId.UseColumnTextForButtonValue = true;
			// 
			// frmPrinter
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.pageControl);
			this.Controls.Add(this.dgvTable);
			this.Controls.Add(this.uiPanel1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "frmPrinter";
			this.Text = "列印管理";
			this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
			this.Load += new System.EventHandler(this.frmPrinter_Load);
			this.uiPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvTable)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Sunny.UI.UIPanel uiPanel1;
		private Sunny.UI.UITextBox txtNo;
		private Sunny.UI.UILabel uiLabel1;
		private Sunny.UI.UIButton btnSearch;
		private Sunny.UI.UIPagination pageControl;
		private Sunny.UI.UIDataGridView dgvTable;
		private System.Windows.Forms.DataGridViewTextBoxColumn No;
		private System.Windows.Forms.DataGridViewTextBoxColumn Num;
		private System.Windows.Forms.DataGridViewTextBoxColumn PrinterTemplate;
		private System.Windows.Forms.DataGridViewTextBoxColumn PrinterParameter;
		private System.Windows.Forms.DataGridViewTextBoxColumn PrinterType;
		private System.Windows.Forms.DataGridViewTextBoxColumn CreateBy;
		private System.Windows.Forms.DataGridViewTextBoxColumn CreateTime;
		private System.Windows.Forms.DataGridViewButtonColumn PrinterId;
	}
}