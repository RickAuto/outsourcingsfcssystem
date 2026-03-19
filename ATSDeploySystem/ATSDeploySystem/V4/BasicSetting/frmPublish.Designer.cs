namespace ATSDeploySystem.V4.BasicSetting
{
    partial class frmPublish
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
            this.button_save = new AntdUI.Button();
            this.input_mask = new AntdUI.Input();
            this.input_ver = new AntdUI.Input();
            this.uploadDragger1 = new AntdUI.UploadDragger();
            this.table1 = new AntdUI.Table();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button_save);
            this.panel1.Controls.Add(this.input_mask);
            this.panel1.Controls.Add(this.input_ver);
            this.panel1.Controls.Add(this.uploadDragger1);
            this.panel1.Controls.Add(this.table1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(575, 535);
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(450, 197);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(75, 45);
            this.button_save.TabIndex = 4;
            this.button_save.Text = "發佈";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // input_mask
            // 
            this.input_mask.Location = new System.Drawing.Point(130, 166);
            this.input_mask.Multiline = true;
            this.input_mask.Name = "input_mask";
            this.input_mask.PlaceholderText = "備註";
            this.input_mask.Size = new System.Drawing.Size(257, 76);
            this.input_mask.TabIndex = 3;
            // 
            // input_ver
            // 
            this.input_ver.Location = new System.Drawing.Point(130, 109);
            this.input_ver.Name = "input_ver";
            this.input_ver.PlaceholderText = "版本號";
            this.input_ver.Size = new System.Drawing.Size(257, 51);
            this.input_ver.TabIndex = 2;
            // 
            // uploadDragger1
            // 
            this.uploadDragger1.BackColor = System.Drawing.Color.White;
            this.uploadDragger1.Location = new System.Drawing.Point(130, 15);
            this.uploadDragger1.Name = "uploadDragger1";
            this.uploadDragger1.Size = new System.Drawing.Size(257, 88);
            this.uploadDragger1.TabIndex = 1;
            this.uploadDragger1.Text = "選擇發佈的文檔";
            this.uploadDragger1.DragChanged += new AntdUI.IControl.DragEventHandler(this.uploadDragger1_DragChanged);
            // 
            // table1
            // 
            this.table1.BackColor = System.Drawing.Color.White;
            this.table1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 248);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(575, 287);
            this.table1.TabIndex = 0;
            this.table1.Text = "table1";
            // 
            // frmPublish
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(575, 570);
            this.Controls.Add(this.panel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmPublish";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPublish";
            this.Load += new System.EventHandler(this.frmPublish_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Table table1;
        private AntdUI.UploadDragger uploadDragger1;
        private AntdUI.Input input_ver;
        private AntdUI.Input input_mask;
        private AntdUI.Button button_save;
    }
}