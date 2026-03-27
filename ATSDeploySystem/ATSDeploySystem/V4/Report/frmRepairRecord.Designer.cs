namespace ATSDeploySystem.V4.Report
{
    partial class frmRepairRecord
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
            this.input_key = new AntdUI.Input();
            this.pagination1 = new AntdUI.Pagination();
            this.table_data = new AntdUI.Table();
            this.SuspendLayout();
            // 
            // input_key
            // 
            this.input_key.Dock = System.Windows.Forms.DockStyle.Top;
            this.input_key.Location = new System.Drawing.Point(0, 35);
            this.input_key.Name = "input_key";
            this.input_key.PlaceholderText = "輸入你要查詢的關鍵詞，並回車";
            this.input_key.Size = new System.Drawing.Size(800, 50);
            this.input_key.TabIndex = 1;
            this.input_key.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_key_KeyPress);
            // 
            // pagination1
            // 
            this.pagination1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pagination1.Location = new System.Drawing.Point(0, 414);
            this.pagination1.Name = "pagination1";
            this.pagination1.Size = new System.Drawing.Size(800, 36);
            this.pagination1.TabIndex = 2;
            this.pagination1.Text = "pagination1";
            this.pagination1.ValueChanged += new AntdUI.PageValueEventHandler(this.pagination1_ValueChanged);
            this.pagination1.ShowTotalChanged += new AntdUI.PageValueRtEventHandler(this.pagination1_ShowTotalChanged);
            // 
            // table_data
            // 
            this.table_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table_data.Gap = 12;
            this.table_data.Location = new System.Drawing.Point(0, 85);
            this.table_data.Name = "table_data";
            this.table_data.Size = new System.Drawing.Size(800, 329);
            this.table_data.TabIndex = 3;
            this.table_data.Text = "table1";
            // 
            // frmRepairRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.table_data);
            this.Controls.Add(this.pagination1);
            this.Controls.Add(this.input_key);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmRepairRecord";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmRepairRecord";
            this.Load += new System.EventHandler(this.frmRepairRecord_Load);
            this.Controls.SetChildIndex(this.input_key, 0);
            this.Controls.SetChildIndex(this.pagination1, 0);
            this.Controls.SetChildIndex(this.table_data, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Input input_key;
        private AntdUI.Pagination pagination1;
        private AntdUI.Table table_data;
    }
}