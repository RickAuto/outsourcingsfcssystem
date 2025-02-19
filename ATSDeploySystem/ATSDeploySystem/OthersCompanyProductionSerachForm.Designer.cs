namespace ATSDeploySystem
{
    partial class OthersCompanyProductionSerachForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OthersCompanyProductionSerachForm));
            this.button1 = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.LabelString = new System.Windows.Forms.TextBox();
            this.CartonForm = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.MOForm = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.carton箱號查詢ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.查询SN信息ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.查询箱号信息ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sN查詢ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.by工單查詢ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.查詢當前SNToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.by日期查询ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pPID清单查询ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button1.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(607, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(78, 49);
            this.button1.TabIndex = 102;
            this.button1.Text = "導出";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CalendarFont = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dateTimePicker1.CustomFormat = "yyyy-MM-dd";
            this.dateTimePicker1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(79, 66);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(152, 27);
            this.dateTimePicker1.TabIndex = 99;
            // 
            // LabelString
            // 
            this.LabelString.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.LabelString.Location = new System.Drawing.Point(293, 66);
            this.LabelString.Name = "LabelString";
            this.LabelString.Size = new System.Drawing.Size(308, 27);
            this.LabelString.TabIndex = 98;
            // 
            // CartonForm
            // 
            this.CartonForm.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.CartonForm.Location = new System.Drawing.Point(293, 33);
            this.CartonForm.Name = "CartonForm";
            this.CartonForm.Size = new System.Drawing.Size(308, 27);
            this.CartonForm.TabIndex = 97;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(23, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 16);
            this.label3.TabIndex = 96;
            this.label3.Text = "日期：";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(251, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 16);
            this.label4.TabIndex = 95;
            this.label4.Text = "SN：";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(237, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 16);
            this.label5.TabIndex = 94;
            this.label5.Text = "箱號：";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MOForm
            // 
            this.MOForm.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.MOForm.Location = new System.Drawing.Point(79, 33);
            this.MOForm.Name = "MOForm";
            this.MOForm.Size = new System.Drawing.Size(152, 27);
            this.MOForm.TabIndex = 91;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label8.Location = new System.Drawing.Point(26, 38);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 16);
            this.label8.TabIndex = 87;
            this.label8.Text = "工單：";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 99);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(829, 336);
            this.dataGridView1.TabIndex = 86;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.carton箱號查詢ToolStripMenuItem,
            this.sN查詢ToolStripMenuItem,
            this.pPID清单查询ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(829, 28);
            this.menuStrip1.TabIndex = 88;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // carton箱號查詢ToolStripMenuItem
            // 
            this.carton箱號查詢ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.查询SN信息ToolStripMenuItem,
            this.查询箱号信息ToolStripMenuItem});
            this.carton箱號查詢ToolStripMenuItem.Name = "carton箱號查詢ToolStripMenuItem";
            this.carton箱號查詢ToolStripMenuItem.Size = new System.Drawing.Size(101, 24);
            this.carton箱號查詢ToolStripMenuItem.Text = "成品箱查詢";
            // 
            // 查询SN信息ToolStripMenuItem
            // 
            this.查询SN信息ToolStripMenuItem.Name = "查询SN信息ToolStripMenuItem";
            this.查询SN信息ToolStripMenuItem.Size = new System.Drawing.Size(174, 24);
            this.查询SN信息ToolStripMenuItem.Text = "查询SN信息";
            this.查询SN信息ToolStripMenuItem.Click += new System.EventHandler(this.查询SN信息ToolStripMenuItem_Click);
            // 
            // 查询箱号信息ToolStripMenuItem
            // 
            this.查询箱号信息ToolStripMenuItem.Name = "查询箱号信息ToolStripMenuItem";
            this.查询箱号信息ToolStripMenuItem.Size = new System.Drawing.Size(174, 24);
            this.查询箱号信息ToolStripMenuItem.Text = "查询箱号信息";
            this.查询箱号信息ToolStripMenuItem.Click += new System.EventHandler(this.查询箱号信息ToolStripMenuItem_Click);
            // 
            // sN查詢ToolStripMenuItem
            // 
            this.sN查詢ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.by工單查詢ToolStripMenuItem,
            this.查詢當前SNToolStripMenuItem,
            this.by日期查询ToolStripMenuItem});
            this.sN查詢ToolStripMenuItem.Name = "sN查詢ToolStripMenuItem";
            this.sN查詢ToolStripMenuItem.Size = new System.Drawing.Size(85, 24);
            this.sN查詢ToolStripMenuItem.Text = "测试记录";
            // 
            // by工單查詢ToolStripMenuItem
            // 
            this.by工單查詢ToolStripMenuItem.Name = "by工單查詢ToolStripMenuItem";
            this.by工單查詢ToolStripMenuItem.Size = new System.Drawing.Size(164, 24);
            this.by工單查詢ToolStripMenuItem.Text = "By 工單查詢";
            this.by工單查詢ToolStripMenuItem.Click += new System.EventHandler(this.by工單查詢ToolStripMenuItem_Click);
            // 
            // 查詢當前SNToolStripMenuItem
            // 
            this.查詢當前SNToolStripMenuItem.Name = "查詢當前SNToolStripMenuItem";
            this.查詢當前SNToolStripMenuItem.Size = new System.Drawing.Size(164, 24);
            this.查詢當前SNToolStripMenuItem.Text = "By SN查詢";
            this.查詢當前SNToolStripMenuItem.Click += new System.EventHandler(this.查詢當前SNToolStripMenuItem_Click);
            // 
            // by日期查询ToolStripMenuItem
            // 
            this.by日期查询ToolStripMenuItem.Name = "by日期查询ToolStripMenuItem";
            this.by日期查询ToolStripMenuItem.Size = new System.Drawing.Size(164, 24);
            this.by日期查询ToolStripMenuItem.Text = "By 日期查询";
            this.by日期查询ToolStripMenuItem.Click += new System.EventHandler(this.by日期查询ToolStripMenuItem_Click);
            // 
            // pPID清单查询ToolStripMenuItem
            // 
            this.pPID清单查询ToolStripMenuItem.Name = "pPID清单查询ToolStripMenuItem";
            this.pPID清单查询ToolStripMenuItem.Size = new System.Drawing.Size(90, 24);
            this.pPID清单查询ToolStripMenuItem.Text = "PPID查询";
            this.pPID清单查询ToolStripMenuItem.Click += new System.EventHandler(this.pPID清单查询ToolStripMenuItem_Click);
            // 
            // OthersCompanyProductionSerachForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(829, 431);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.LabelString);
            this.Controls.Add(this.CartonForm);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.MOForm);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "OthersCompanyProductionSerachForm";
            this.Text = "OthersCompanyProductionSerachForm";
            this.Load += new System.EventHandler(this.OthersCompanyProductionSerachForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox LabelString;
        private System.Windows.Forms.TextBox CartonForm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox MOForm;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem carton箱號查詢ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sN查詢ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem by工單查詢ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 查詢當前SNToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 查询SN信息ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 查询箱号信息ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem by日期查询ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pPID清单查询ToolStripMenuItem;
    }
}