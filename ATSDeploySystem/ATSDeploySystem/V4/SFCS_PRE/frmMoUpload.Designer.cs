namespace ATSDeploySystem
{
    partial class frmMoUpload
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
            this.virtualPanel1 = new AntdUI.VirtualPanel();
            this.splitter1 = new AntdUI.Splitter();
            this.divider1 = new AntdUI.Divider();
            this.btnUpload = new AntdUI.Button();
            this.btnExcel = new AntdUI.Button();
            this.table1 = new AntdUI.Table();
            this.btnSearch = new AntdUI.Button();
            this.label1 = new AntdUI.Label();
            this.input_mo = new AntdUI.Input();
            this.table2 = new AntdUI.Table();
            ((System.ComponentModel.ISupportInitialize)(this.splitter1)).BeginInit();
            this.splitter1.Panel1.SuspendLayout();
            this.splitter1.Panel2.SuspendLayout();
            this.splitter1.SuspendLayout();
            this.SuspendLayout();
            // 
            // virtualPanel1
            // 
            this.virtualPanel1.BackColor = System.Drawing.Color.White;
            this.virtualPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.virtualPanel1.Location = new System.Drawing.Point(0, 35);
            this.virtualPanel1.Name = "virtualPanel1";
            this.virtualPanel1.Size = new System.Drawing.Size(800, 415);
            this.virtualPanel1.TabIndex = 1;
            this.virtualPanel1.Text = "virtualPanel1";
            // 
            // splitter1
            // 
            this.splitter1.Cursor = System.Windows.Forms.Cursors.Default;
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitter1.Location = new System.Drawing.Point(0, 35);
            this.splitter1.Name = "splitter1";
            // 
            // splitter1.Panel1
            // 
            this.splitter1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitter1.Panel1.Controls.Add(this.divider1);
            this.splitter1.Panel1.Controls.Add(this.btnUpload);
            this.splitter1.Panel1.Controls.Add(this.btnExcel);
            this.splitter1.Panel1.Controls.Add(this.table1);
            this.splitter1.Panel1.Controls.Add(this.btnSearch);
            this.splitter1.Panel1.Controls.Add(this.label1);
            this.splitter1.Panel1.Controls.Add(this.input_mo);
            // 
            // splitter1.Panel2
            // 
            this.splitter1.Panel2.BackColor = System.Drawing.Color.White;
            this.splitter1.Panel2.Controls.Add(this.table2);
            this.splitter1.Size = new System.Drawing.Size(800, 415);
            this.splitter1.SplitterDistance = 401;
            this.splitter1.TabIndex = 2;
            // 
            // divider1
            // 
            this.divider1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.divider1.Location = new System.Drawing.Point(0, 252);
            this.divider1.Name = "divider1";
            this.divider1.Size = new System.Drawing.Size(401, 45);
            this.divider1.TabIndex = 6;
            this.divider1.Text = "";
            this.divider1.Thickness = 1.2F;
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(66, 174);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(300, 45);
            this.btnUpload.TabIndex = 5;
            this.btnUpload.Text = "上傳工單";
            this.btnUpload.Type = AntdUI.TTypeMini.Success;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(66, 111);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(300, 45);
            this.btnExcel.TabIndex = 4;
            this.btnExcel.Text = "PPID上傳（EXCEL）";
            this.btnExcel.Type = AntdUI.TTypeMini.Warn;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // table1
            // 
            this.table1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 297);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(401, 118);
            this.table1.TabIndex = 3;
            this.table1.Text = "table1";
            // 
            // btnSearch
            // 
            this.btnSearch.JoinMode = AntdUI.TJoinMode.Right;
            this.btnSearch.Location = new System.Drawing.Point(287, 27);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(79, 54);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "查詢工單";
            this.btnSearch.Type = AntdUI.TTypeMini.Primary;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(53, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "工單：";
            // 
            // input_mo
            // 
            this.input_mo.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_mo.JoinMode = AntdUI.TJoinMode.Left;
            this.input_mo.Location = new System.Drawing.Point(109, 27);
            this.input_mo.Name = "input_mo";
            this.input_mo.Size = new System.Drawing.Size(179, 54);
            this.input_mo.TabIndex = 0;
            // 
            // table2
            // 
            this.table2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table2.Gap = 12;
            this.table2.Location = new System.Drawing.Point(0, 0);
            this.table2.Name = "table2";
            this.table2.Size = new System.Drawing.Size(395, 415);
            this.table2.TabIndex = 0;
            this.table2.Text = "table2";
            // 
            // frmMoUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.virtualPanel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmMoUpload";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.SetChildIndex(this.virtualPanel1, 0);
            this.Controls.SetChildIndex(this.splitter1, 0);
            this.splitter1.Panel1.ResumeLayout(false);
            this.splitter1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitter1)).EndInit();
            this.splitter1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.VirtualPanel virtualPanel1;
        private AntdUI.Splitter splitter1;
        private AntdUI.Label label1;
        private AntdUI.Input input_mo;
        private AntdUI.Table table1;
        private AntdUI.Button btnSearch;
        private AntdUI.Button btnUpload;
        private AntdUI.Button btnExcel;
        private AntdUI.Divider divider1;
        private AntdUI.Table table2;
    }
}