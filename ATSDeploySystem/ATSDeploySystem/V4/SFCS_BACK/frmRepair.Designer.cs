namespace ATSDeploySystem.V4.SFCS_BACK
{
    partial class frmRepair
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
            AntdUI.Tabs.StyleCard styleCard2 = new AntdUI.Tabs.StyleCard();
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.button_cancel = new AntdUI.Button();
            this.button_save = new AntdUI.Button();
            this.tabs1 = new AntdUI.Tabs();
            this.tabPage1 = new AntdUI.TabPage();
            this.select_reason1 = new AntdUI.Select();
            this.label2 = new AntdUI.Label();
            this.input_sn1 = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.tabPage2 = new AntdUI.TabPage();
            this.input_location = new AntdUI.Input();
            this.label6 = new AntdUI.Label();
            this.input_defectparts = new AntdUI.Input();
            this.label5 = new AntdUI.Label();
            this.select_reason2 = new AntdUI.Select();
            this.label4 = new AntdUI.Label();
            this.input_sn2 = new AntdUI.Input();
            this.label3 = new AntdUI.Label();
            this.tabPage3 = new AntdUI.TabPage();
            this.input_reason3 = new AntdUI.Input();
            this.label8 = new AntdUI.Label();
            this.input_sn3 = new AntdUI.Input();
            this.label7 = new AntdUI.Label();
            this.flowPanel1.SuspendLayout();
            this.tabs1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.Controls.Add(this.button_cancel);
            this.flowPanel1.Controls.Add(this.button_save);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowPanel1.Location = new System.Drawing.Point(0, 388);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.Size = new System.Drawing.Size(800, 62);
            this.flowPanel1.TabIndex = 2;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // button_cancel
            // 
            this.button_cancel.Location = new System.Drawing.Point(693, 3);
            this.button_cancel.Name = "button_cancel";
            this.button_cancel.Size = new System.Drawing.Size(104, 47);
            this.button_cancel.TabIndex = 1;
            this.button_cancel.Text = "取消";
            this.button_cancel.Type = AntdUI.TTypeMini.Error;
            this.button_cancel.Click += new System.EventHandler(this.button_cancel_Click);
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(583, 3);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(104, 47);
            this.button_save.TabIndex = 0;
            this.button_save.Text = "確定";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // tabs1
            // 
            this.tabs1.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tabs1.Controls.Add(this.tabPage1);
            this.tabs1.Controls.Add(this.tabPage2);
            this.tabs1.Controls.Add(this.tabPage3);
            this.tabs1.Cursor = System.Windows.Forms.Cursors.Default;
            this.tabs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs1.Font = new System.Drawing.Font("細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabs1.Gap = 18;
            this.tabs1.Location = new System.Drawing.Point(0, 35);
            this.tabs1.Name = "tabs1";
            this.tabs1.Pages.Add(this.tabPage1);
            this.tabs1.Pages.Add(this.tabPage2);
            this.tabs1.Pages.Add(this.tabPage3);
            this.tabs1.Size = new System.Drawing.Size(800, 353);
            this.tabs1.Style = styleCard2;
            this.tabs1.TabIndex = 2;
            this.tabs1.Text = "tabs1";
            this.tabs1.Type = AntdUI.TabType.Card;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.select_reason1);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.input_sn1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage1.Location = new System.Drawing.Point(79, 0);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(721, 353);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "轉維修";
            // 
            // select_reason1
            // 
            this.select_reason1.Location = new System.Drawing.Point(179, 77);
            this.select_reason1.Name = "select_reason1";
            this.select_reason1.Size = new System.Drawing.Size(344, 40);
            this.select_reason1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(77, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 40);
            this.label2.TabIndex = 2;
            this.label2.Text = "故障原因：";
            // 
            // input_sn1
            // 
            this.input_sn1.Location = new System.Drawing.Point(179, 31);
            this.input_sn1.Name = "input_sn1";
            this.input_sn1.Size = new System.Drawing.Size(344, 40);
            this.input_sn1.TabIndex = 1;
            this.input_sn1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_sn1_KeyPress);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(130, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "SN：";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.input_location);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.input_defectparts);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.select_reason2);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.input_sn2);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Location = new System.Drawing.Point(-1442, -706);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(721, 353);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "解維修";
            // 
            // input_location
            // 
            this.input_location.Location = new System.Drawing.Point(164, 211);
            this.input_location.Name = "input_location";
            this.input_location.Size = new System.Drawing.Size(344, 40);
            this.input_location.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(75, 211);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 40);
            this.label6.TabIndex = 7;
            this.label6.Text = "維修位置：";
            // 
            // input_defectparts
            // 
            this.input_defectparts.Location = new System.Drawing.Point(164, 150);
            this.input_defectparts.Name = "input_defectparts";
            this.input_defectparts.Size = new System.Drawing.Size(344, 40);
            this.input_defectparts.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(75, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 40);
            this.label5.TabIndex = 5;
            this.label5.Text = "材料料號：";
            // 
            // select_reason2
            // 
            this.select_reason2.Location = new System.Drawing.Point(164, 88);
            this.select_reason2.Name = "select_reason2";
            this.select_reason2.Size = new System.Drawing.Size(344, 40);
            this.select_reason2.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(75, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 40);
            this.label4.TabIndex = 3;
            this.label4.Text = "解修原因：";
            // 
            // input_sn2
            // 
            this.input_sn2.Location = new System.Drawing.Point(164, 25);
            this.input_sn2.Name = "input_sn2";
            this.input_sn2.Size = new System.Drawing.Size(344, 40);
            this.input_sn2.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(115, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 40);
            this.label3.TabIndex = 1;
            this.label3.Text = "SN：";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.input_reason3);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.input_sn3);
            this.tabPage3.Controls.Add(this.label7);
            this.tabPage3.Location = new System.Drawing.Point(-1442, -706);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(721, 353);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "報廢";
            // 
            // input_reason3
            // 
            this.input_reason3.Location = new System.Drawing.Point(171, 76);
            this.input_reason3.Multiline = true;
            this.input_reason3.Name = "input_reason3";
            this.input_reason3.Size = new System.Drawing.Size(344, 154);
            this.input_reason3.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label8.Location = new System.Drawing.Point(72, 76);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 40);
            this.label8.TabIndex = 4;
            this.label8.Text = "報廢原因：";
            // 
            // input_sn3
            // 
            this.input_sn3.Location = new System.Drawing.Point(171, 30);
            this.input_sn3.Name = "input_sn3";
            this.input_sn3.Size = new System.Drawing.Size(344, 40);
            this.input_sn3.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(122, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 40);
            this.label7.TabIndex = 2;
            this.label7.Text = "SN：";
            // 
            // frmRepair
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabs1);
            this.Controls.Add(this.flowPanel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmRepair";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmRepair";
            this.Load += new System.EventHandler(this.frmRepair_Load);
            this.Controls.SetChildIndex(this.flowPanel1, 0);
            this.Controls.SetChildIndex(this.tabs1, 0);
            this.flowPanel1.ResumeLayout(false);
            this.tabs1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Tabs tabs1;
        private AntdUI.TabPage tabPage1;
        private AntdUI.TabPage tabPage2;
        private AntdUI.TabPage tabPage3;
        private AntdUI.Label label1;
        private AntdUI.Input input_sn1;
        private AntdUI.Label label2;
        private AntdUI.Button button_save;
        private AntdUI.Button button_cancel;
        private AntdUI.Select select_reason1;
        private AntdUI.Label label3;
        private AntdUI.Input input_sn2;
        private AntdUI.Label label4;
        private AntdUI.Select select_reason2;
        private AntdUI.Label label5;
        private AntdUI.Input input_defectparts;
        private AntdUI.Label label6;
        private AntdUI.Input input_location;
        private AntdUI.Input input_sn3;
        private AntdUI.Label label7;
        private AntdUI.Label label8;
        private AntdUI.Input input_reason3;
    }
}