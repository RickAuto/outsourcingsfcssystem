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
            AntdUI.SegmentedItem segmentedItem7 = new AntdUI.SegmentedItem();
            AntdUI.SegmentedItem segmentedItem8 = new AntdUI.SegmentedItem();
            AntdUI.SegmentedItem segmentedItem9 = new AntdUI.SegmentedItem();
            this.segmented1 = new AntdUI.Segmented();
            this.input_key = new AntdUI.Input();
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.button_export = new AntdUI.Button();
            this.table_data = new AntdUI.Table();
            this.flowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // segmented1
            // 
            this.segmented1.Dock = System.Windows.Forms.DockStyle.Top;
            segmentedItem7.Text = "SN查詢";
            segmentedItem8.Text = "工單查詢";
            segmentedItem9.Text = "箱號查詢";
            this.segmented1.Items.Add(segmentedItem7);
            this.segmented1.Items.Add(segmentedItem8);
            this.segmented1.Items.Add(segmentedItem9);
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
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.BorderWidth = 2F;
            this.flowPanel1.Controls.Add(this.button_export);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowPanel1.Location = new System.Drawing.Point(0, 130);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.Size = new System.Drawing.Size(800, 44);
            this.flowPanel1.TabIndex = 3;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // button_export
            // 
            this.button_export.Location = new System.Drawing.Point(722, 3);
            this.button_export.Name = "button_export";
            this.button_export.Size = new System.Drawing.Size(75, 41);
            this.button_export.TabIndex = 0;
            this.button_export.Text = "導出";
            this.button_export.Type = AntdUI.TTypeMini.Success;
            this.button_export.Click += new System.EventHandler(this.button_export_Click);
            // 
            // table_data
            // 
            this.table_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table_data.Gap = 12;
            this.table_data.Location = new System.Drawing.Point(0, 174);
            this.table_data.Name = "table_data";
            this.table_data.Size = new System.Drawing.Size(800, 276);
            this.table_data.TabIndex = 4;
            this.table_data.Text = "table1";
            // 
            // frmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.table_data);
            this.Controls.Add(this.flowPanel1);
            this.Controls.Add(this.input_key);
            this.Controls.Add(this.segmented1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmReport";
            this.Controls.SetChildIndex(this.segmented1, 0);
            this.Controls.SetChildIndex(this.input_key, 0);
            this.Controls.SetChildIndex(this.flowPanel1, 0);
            this.Controls.SetChildIndex(this.table_data, 0);
            this.flowPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Segmented segmented1;
        private AntdUI.Input input_key;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Table table_data;
        private AntdUI.Button button_export;
    }
}