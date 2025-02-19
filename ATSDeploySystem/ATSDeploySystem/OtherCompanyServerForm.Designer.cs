namespace ATSDeploySystem
{
    partial class OtherCompanyServerForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OtherCompanyServerForm));
            this.label1 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ShowFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.HideFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ico = new System.Windows.Forms.NotifyIcon(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsBtn_Min = new System.Windows.Forms.ToolStripButton();
            this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label1.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(21, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 77);
            this.label1.TabIndex = 28;
            this.label1.Text = "NYC SFCS系统服务器应用程序，请勿关闭！！！";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ShowFormToolStripMenuItem,
            this.HideFormToolStripMenuItem,
            this.toolStripSeparator2,
            this.ExitToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(138, 76);
            // 
            // ShowFormToolStripMenuItem
            // 
            this.ShowFormToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ShowFormToolStripMenuItem.Image")));
            this.ShowFormToolStripMenuItem.Name = "ShowFormToolStripMenuItem";
            this.ShowFormToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.ShowFormToolStripMenuItem.Text = "Show Form";
            this.ShowFormToolStripMenuItem.Click += new System.EventHandler(this.ShowFormToolStripMenuItem_Click);
            // 
            // HideFormToolStripMenuItem
            // 
            this.HideFormToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("HideFormToolStripMenuItem.Image")));
            this.HideFormToolStripMenuItem.Name = "HideFormToolStripMenuItem";
            this.HideFormToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.HideFormToolStripMenuItem.Text = "Hide Form";
            this.HideFormToolStripMenuItem.Click += new System.EventHandler(this.HideFormToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(134, 6);
            // 
            // ExitToolStripMenuItem
            // 
            this.ExitToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ExitToolStripMenuItem.Image")));
            this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
            this.ExitToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.ExitToolStripMenuItem.Text = "Exit";
            this.ExitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);
            // 
            // ico
            // 
            this.ico.ContextMenuStrip = this.contextMenuStrip1;
            this.ico.Icon = ((System.Drawing.Icon)(resources.GetObject("ico.Icon")));
            this.ico.Text = "SFCSServerSystem";
            this.ico.Visible = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsBtn_Min,
            this.testToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(295, 27);
            this.menuStrip1.TabIndex = 30;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsBtn_Min
            // 
            this.tsBtn_Min.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsBtn_Min.ForeColor = System.Drawing.Color.Blue;
            this.tsBtn_Min.Image = ((System.Drawing.Image)(resources.GetObject("tsBtn_Min.Image")));
            this.tsBtn_Min.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsBtn_Min.Name = "tsBtn_Min";
            this.tsBtn_Min.Size = new System.Drawing.Size(99, 20);
            this.tsBtn_Min.Text = "最小化至托盘";
            this.tsBtn_Min.Click += new System.EventHandler(this.tsBtn_Min_Click);
            // 
            // testToolStripMenuItem
            // 
            this.testToolStripMenuItem.Name = "testToolStripMenuItem";
            this.testToolStripMenuItem.Size = new System.Drawing.Size(42, 23);
            this.testToolStripMenuItem.Text = "Test";
            this.testToolStripMenuItem.Click += new System.EventHandler(this.testToolStripMenuItem_Click);
            // 
            // OtherCompanyServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(295, 133);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "OtherCompanyServerForm";
            this.Text = "NYC-CQ-ServerForm";
            this.Load += new System.EventHandler(this.OtherCompanyServerForm_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ShowFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem HideFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem ExitToolStripMenuItem;
        private System.Windows.Forms.NotifyIcon ico;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripButton tsBtn_Min;
        private System.Windows.Forms.ToolStripMenuItem testToolStripMenuItem;
    }
}