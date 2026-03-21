namespace ATSDeploySystem.V4.Report
{
    partial class frmReport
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
            AntdUI.SegmentedItem segmentedItem1 = new AntdUI.SegmentedItem();
            AntdUI.SegmentedItem segmentedItem2 = new AntdUI.SegmentedItem();
            AntdUI.SegmentedItem segmentedItem3 = new AntdUI.SegmentedItem();
            this.segmented1 = new AntdUI.Segmented();
            this.input_key = new AntdUI.Input();
            this.table_data = new AntdUI.Table();
            this.SuspendLayout();
            // 
            // segmented1
            // 
            this.segmented1.Dock = System.Windows.Forms.DockStyle.Top;
            segmentedItem1.Text = "SN查詢";
            segmentedItem2.Text = "工單查詢";
            segmentedItem3.Text = "箱號查詢";
            this.segmented1.Items.Add(segmentedItem1);
            this.segmented1.Items.Add(segmentedItem2);
            this.segmented1.Items.Add(segmentedItem3);
            this.segmented1.Location = new System.Drawing.Point(0, 35);
            this.segmented1.Name = "segmented1";
            this.segmented1.SelectIndex = 0;
            this.segmented1.Size = new System.Drawing.Size(800, 45);
            this.segmented1.TabIndex = 1;
            this.segmented1.Text = "segmented1";
            this.segmented1.SelectIndexChanged += new AntdUI.IntEventHandler(this.segmented1_SelectIndexChanged);
            // 
            // input_key
            // 
            this.input_key.Dock = System.Windows.Forms.DockStyle.Top;
            this.input_key.Location = new System.Drawing.Point(0, 80);
            this.input_key.Name = "input_key";
            this.input_key.PlaceholderText = "請輸入你要查詢的SN,並回傳查詢";
            this.input_key.PrefixSvg = "SearchOutlined";
            this.input_key.Size = new System.Drawing.Size(800, 50);
            this.input_key.TabIndex = 2;
            this.input_key.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_key_KeyPress);
            // 
            // table_data
            // 
            this.table_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table_data.Gap = 12;
            this.table_data.Location = new System.Drawing.Point(0, 130);
            this.table_data.Name = "table_data";
            this.table_data.Size = new System.Drawing.Size(800, 320);
            this.table_data.TabIndex = 3;
            this.table_data.Text = "table1";
            // 
            // frmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.table_data);
            this.Controls.Add(this.input_key);
            this.Controls.Add(this.segmented1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmReport";
            this.Controls.SetChildIndex(this.segmented1, 0);
            this.Controls.SetChildIndex(this.input_key, 0);
            this.Controls.SetChildIndex(this.table_data, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Segmented segmented1;
        private AntdUI.Input input_key;
        private AntdUI.Table table_data;
    }
}