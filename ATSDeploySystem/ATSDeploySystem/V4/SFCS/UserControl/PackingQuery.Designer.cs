namespace ATSDeploySystem
{
    partial class PackingQuery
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
            this.panel1 = new AntdUI.Panel();
            this.table1 = new AntdUI.Table();
            this.input_key = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.table1);
            this.panel1.Controls.Add(this.input_key);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(331, 431);
            this.panel1.TabIndex = 0;
            this.panel1.Text = "panel1";
            // 
            // table1
            // 
            this.table1.BackColor = System.Drawing.Color.White;
            this.table1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 84);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(331, 347);
            this.table1.TabIndex = 2;
            this.table1.Text = "table1";
            // 
            // input_key
            // 
            this.input_key.Dock = System.Windows.Forms.DockStyle.Top;
            this.input_key.Location = new System.Drawing.Point(0, 36);
            this.input_key.Name = "input_key";
            this.input_key.PlaceholderText = "輸入你要查詢的關鍵詞，並回車";
            this.input_key.Size = new System.Drawing.Size(331, 48);
            this.input_key.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(331, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            // 
            // PackingQuery
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "PackingQuery";
            this.Size = new System.Drawing.Size(331, 431);
            this.Load += new System.EventHandler(this.PackingQuery_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Label label1;
        private AntdUI.Input input_key;
        private AntdUI.Table table1;
    }
}
