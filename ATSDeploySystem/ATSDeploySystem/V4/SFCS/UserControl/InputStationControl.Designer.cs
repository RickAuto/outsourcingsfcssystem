namespace ATSDeploySystem
{
    partial class InputStationControl
    {
        /// <summary> 
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 元件設計工具產生的程式碼

        /// <summary> 
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.virtualPanel1 = new AntdUI.VirtualPanel();
            this.pageHeader1 = new AntdUI.PageHeader();
            this.panel1 = new AntdUI.Panel();
            this.table1 = new AntdUI.Table();
            this.input_key = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.pageHeader1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // virtualPanel1
            // 
            this.virtualPanel1.BackColor = System.Drawing.Color.White;
            this.virtualPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.virtualPanel1.Location = new System.Drawing.Point(0, 0);
            this.virtualPanel1.Name = "virtualPanel1";
            this.virtualPanel1.Size = new System.Drawing.Size(455, 509);
            this.virtualPanel1.TabIndex = 0;
            // 
            // pageHeader1
            // 
            this.pageHeader1.BackColor = System.Drawing.Color.White;
            this.pageHeader1.Controls.Add(this.label1);
            this.pageHeader1.Controls.Add(this.input_key);
            this.pageHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader1.Location = new System.Drawing.Point(0, 0);
            this.pageHeader1.Name = "pageHeader1";
            this.pageHeader1.Size = new System.Drawing.Size(455, 72);
            this.pageHeader1.TabIndex = 1;
            this.pageHeader1.Text = "";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.table1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 72);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(455, 437);
            this.panel1.TabIndex = 2;
            this.panel1.Text = "panel1";
            // 
            // table1
            // 
            this.table1.BackColor = System.Drawing.Color.White;
            this.table1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 0);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(455, 437);
            this.table1.TabIndex = 0;
            // 
            // input_key
            // 
            this.input_key.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.input_key.Location = new System.Drawing.Point(0, 29);
            this.input_key.Name = "input_key";
            this.input_key.PlaceholderText = "輸入關鍵字查詢";
            this.input_key.Size = new System.Drawing.Size(455, 43);
            this.input_key.TabIndex = 0;
            this.input_key.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_key_KeyPress);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(455, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "";
            // 
            // InputStationControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pageHeader1);
            this.Controls.Add(this.virtualPanel1);
            this.Name = "InputStationControl";
            this.Size = new System.Drawing.Size(455, 509);
            this.Load += new System.EventHandler(this.InputStationControl_Load);
            this.pageHeader1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.VirtualPanel virtualPanel1;
        private AntdUI.PageHeader pageHeader1;
        private AntdUI.Panel panel1;
        private AntdUI.Table table1;
        private AntdUI.Input input_key;
        private AntdUI.Label label1;
    }
}
