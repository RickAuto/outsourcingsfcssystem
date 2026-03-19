namespace ATSDeploySystem.V4.BasicSetting
{
    partial class frmPrinterSetting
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
            this.alert1 = new AntdUI.Alert();
            this.button_save = new AntdUI.Button();
            this.select_printertype = new AntdUI.Select();
            this.select_printer = new AntdUI.Select();
            this.label2 = new AntdUI.Label();
            this.label1 = new AntdUI.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.alert1);
            this.panel1.Controls.Add(this.button_save);
            this.panel1.Controls.Add(this.select_printertype);
            this.panel1.Controls.Add(this.select_printer);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(395, 324);
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // alert1
            // 
            this.alert1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.alert1.Location = new System.Drawing.Point(0, 270);
            this.alert1.Name = "alert1";
            this.alert1.Size = new System.Drawing.Size(395, 54);
            this.alert1.TabIndex = 5;
            this.alert1.Text = "";
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(259, 174);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(79, 36);
            this.button_save.TabIndex = 4;
            this.button_save.Text = "保存";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // select_printertype
            // 
            this.select_printertype.Location = new System.Drawing.Point(138, 87);
            this.select_printertype.Name = "select_printertype";
            this.select_printertype.Size = new System.Drawing.Size(200, 46);
            this.select_printertype.TabIndex = 3;
            // 
            // select_printer
            // 
            this.select_printer.Location = new System.Drawing.Point(138, 19);
            this.select_printer.Name = "select_printer";
            this.select_printer.Size = new System.Drawing.Size(200, 46);
            this.select_printer.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(52, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "打印類別：";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(43, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "選擇打印機：";
            // 
            // frmPrinterSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(395, 359);
            this.Controls.Add(this.panel1);
            this.Name = "frmPrinterSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPrinterSetting";
            this.Load += new System.EventHandler(this.frmPrinterSetting_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Label label1;
        private AntdUI.Label label2;
        private AntdUI.Select select_printertype;
        private AntdUI.Select select_printer;
        private AntdUI.Button button_save;
        private AntdUI.Alert alert1;
    }
}