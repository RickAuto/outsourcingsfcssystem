namespace ATSDeploySystem.V4.Report
{
    partial class frmPrinterRecord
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
            this.table_data = new AntdUI.Table();
            this.input_key = new AntdUI.Input();
            this.pagination1 = new AntdUI.Pagination();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.table_data);
            this.panel1.Controls.Add(this.input_key);
            this.panel1.Controls.Add(this.pagination1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 565);
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // table_data
            // 
            this.table_data.BackColor = System.Drawing.Color.White;
            this.table_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table_data.Gap = 12;
            this.table_data.Location = new System.Drawing.Point(0, 51);
            this.table_data.Name = "table_data";
            this.table_data.Size = new System.Drawing.Size(800, 477);
            this.table_data.TabIndex = 3;
            this.table_data.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table_data_CellButtonClick);
            // 
            // input_key
            // 
            this.input_key.Dock = System.Windows.Forms.DockStyle.Top;
            this.input_key.Location = new System.Drawing.Point(0, 0);
            this.input_key.Name = "input_key";
            this.input_key.PlaceholderText = "輸入你要查詢的關鍵詞,並回車";
            this.input_key.Size = new System.Drawing.Size(800, 51);
            this.input_key.TabIndex = 2;
            this.input_key.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_key_KeyPress);
            // 
            // pagination1
            // 
            this.pagination1.BackColor = System.Drawing.Color.White;
            this.pagination1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pagination1.Location = new System.Drawing.Point(0, 528);
            this.pagination1.Name = "pagination1";
            this.pagination1.Size = new System.Drawing.Size(800, 37);
            this.pagination1.TabIndex = 1;
            this.pagination1.Text = "pagination1";
            this.pagination1.ValueChanged += new AntdUI.PageValueEventHandler(this.pagination1_ValueChanged);
            this.pagination1.ShowTotalChanged += new AntdUI.PageValueRtEventHandler(this.pagination1_ShowTotalChanged);
            // 
            // frmPrinterRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.panel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmPrinterRecord";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPrinterRecord";
            this.Load += new System.EventHandler(this.frmPrinterRecord_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Pagination pagination1;
        private AntdUI.Input input_key;
        private AntdUI.Table table_data;
    }
}