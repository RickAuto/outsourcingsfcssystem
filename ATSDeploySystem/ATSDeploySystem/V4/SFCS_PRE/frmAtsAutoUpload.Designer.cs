namespace ATSDeploySystem.V4.SFCS_PRE
{
    partial class frmAtsAutoUpload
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
            this.panel1 = new AntdUI.Panel();
            this.splitter1 = new AntdUI.Splitter();
            this.input_marks = new AntdUI.Input();
            this.btn_uploadats = new AntdUI.Button();
            this.btn_application = new AntdUI.Button();
            this.btn_search = new AntdUI.Button();
            this.select_pn = new AntdUI.Select();
            this.label2 = new AntdUI.Label();
            this.select_model = new AntdUI.Select();
            this.label1 = new AntdUI.Label();
            this.table_ats = new AntdUI.Table();
            this.table_app = new AntdUI.Table();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitter1)).BeginInit();
            this.splitter1.Panel1.SuspendLayout();
            this.splitter1.Panel2.SuspendLayout();
            this.splitter1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.splitter1);
            this.panel1.Controls.Add(this.table_app);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(982, 536);
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // splitter1
            // 
            this.splitter1.Cursor = System.Windows.Forms.Cursors.Default;
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Name = "splitter1";
            // 
            // splitter1.Panel1
            // 
            this.splitter1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitter1.Panel1.Controls.Add(this.input_marks);
            this.splitter1.Panel1.Controls.Add(this.btn_uploadats);
            this.splitter1.Panel1.Controls.Add(this.btn_application);
            this.splitter1.Panel1.Controls.Add(this.btn_search);
            this.splitter1.Panel1.Controls.Add(this.select_pn);
            this.splitter1.Panel1.Controls.Add(this.label2);
            this.splitter1.Panel1.Controls.Add(this.select_model);
            this.splitter1.Panel1.Controls.Add(this.label1);
            // 
            // splitter1.Panel2
            // 
            this.splitter1.Panel2.BackColor = System.Drawing.Color.White;
            this.splitter1.Panel2.Controls.Add(this.table_ats);
            this.splitter1.Size = new System.Drawing.Size(982, 226);
            this.splitter1.SplitterDistance = 448;
            this.splitter1.TabIndex = 1;
            // 
            // input_marks
            // 
            this.input_marks.Location = new System.Drawing.Point(41, 99);
            this.input_marks.Multiline = true;
            this.input_marks.Name = "input_marks";
            this.input_marks.PlaceholderText = "程式版本說明";
            this.input_marks.Size = new System.Drawing.Size(394, 109);
            this.input_marks.TabIndex = 7;
            // 
            // btn_uploadats
            // 
            this.btn_uploadats.Location = new System.Drawing.Point(163, 52);
            this.btn_uploadats.Name = "btn_uploadats";
            this.btn_uploadats.Size = new System.Drawing.Size(94, 41);
            this.btn_uploadats.TabIndex = 6;
            this.btn_uploadats.Text = "上傳ATS程式";
            this.btn_uploadats.Type = AntdUI.TTypeMini.Error;
            this.btn_uploadats.Click += new System.EventHandler(this.btn_uploadats_Click);
            // 
            // btn_application
            // 
            this.btn_application.Location = new System.Drawing.Point(281, 52);
            this.btn_application.Name = "btn_application";
            this.btn_application.Size = new System.Drawing.Size(94, 41);
            this.btn_application.TabIndex = 5;
            this.btn_application.Text = "查詢當站程式";
            this.btn_application.Type = AntdUI.TTypeMini.Info;
            this.btn_application.Click += new System.EventHandler(this.btn_application_Click);
            // 
            // btn_search
            // 
            this.btn_search.Location = new System.Drawing.Point(41, 52);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(94, 41);
            this.btn_search.TabIndex = 4;
            this.btn_search.Text = "查詢料號製程";
            this.btn_search.Type = AntdUI.TTypeMini.Info;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // select_pn
            // 
            this.select_pn.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.select_pn.Location = new System.Drawing.Point(281, 6);
            this.select_pn.Name = "select_pn";
            this.select_pn.Size = new System.Drawing.Size(154, 40);
            this.select_pn.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(241, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 40);
            this.label2.TabIndex = 2;
            this.label2.Text = "料號：";
            // 
            // select_model
            // 
            this.select_model.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.select_model.Location = new System.Drawing.Point(92, 6);
            this.select_model.Name = "select_model";
            this.select_model.Size = new System.Drawing.Size(130, 40);
            this.select_model.TabIndex = 1;
            this.select_model.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_model_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(41, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "機種：";
            // 
            // table_ats
            // 
            this.table_ats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table_ats.Gap = 12;
            this.table_ats.Location = new System.Drawing.Point(0, 0);
            this.table_ats.Name = "table_ats";
            this.table_ats.Size = new System.Drawing.Size(530, 226);
            this.table_ats.TabIndex = 0;
            this.table_ats.Text = "table2";
            // 
            // table_app
            // 
            this.table_app.BackColor = System.Drawing.Color.White;
            this.table_app.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.table_app.Gap = 12;
            this.table_app.Location = new System.Drawing.Point(0, 226);
            this.table_app.Name = "table_app";
            this.table_app.Size = new System.Drawing.Size(982, 310);
            this.table_app.TabIndex = 0;
            this.table_app.Text = "table1";
            this.table_app.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table_app_CellButtonClick);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmAtsAutoUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 571);
            this.Controls.Add(this.panel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmAtsAutoUpload";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAtsAutoUpload";
            this.Load += new System.EventHandler(this.frmAtsAutoUpload_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.splitter1.Panel1.ResumeLayout(false);
            this.splitter1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitter1)).EndInit();
            this.splitter1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Table table_app;
        private AntdUI.Splitter splitter1;
        private AntdUI.Label label1;
        private AntdUI.Select select_model;
        private AntdUI.Select select_pn;
        private AntdUI.Label label2;
        private AntdUI.Button btn_search;
        private AntdUI.Table table_ats;
        private AntdUI.Button btn_application;
        private AntdUI.Button btn_uploadats;
        private AntdUI.Input input_marks;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}