namespace ATSDeploySystem.V4
{
    partial class frmInputStation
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
            this.virtualPanel1 = new AntdUI.VirtualPanel();
            this.label1 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.alert1 = new AntdUI.Alert();
            this.input_mo = new AntdUI.Input();
            this.input_num = new AntdUI.Input();
            this.input_sn = new AntdUI.Input();
            this.label4 = new AntdUI.Label();
            this.input_rnum = new AntdUI.Input();
            this.label5 = new AntdUI.Label();
            this.input_pn = new AntdUI.Input();
            this.label6 = new AntdUI.Label();
            this.input_model = new AntdUI.Input();
            this.button1 = new AntdUI.Button();
            this.button2 = new AntdUI.Button();
            this.SuspendLayout();
            // 
            // virtualPanel1
            // 
            this.virtualPanel1.BackColor = System.Drawing.Color.White;
            this.virtualPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.virtualPanel1.Location = new System.Drawing.Point(0, 35);
            this.virtualPanel1.Name = "virtualPanel1";
            this.virtualPanel1.Size = new System.Drawing.Size(646, 460);
            this.virtualPanel1.TabIndex = 1;
            this.virtualPanel1.Text = "virtualPanel1";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(57, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "投入工單：";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(57, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "工單總數：";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(97, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "SN：";
            // 
            // alert1
            // 
            this.alert1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.alert1.Font = new System.Drawing.Font("新細明體", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.alert1.Location = new System.Drawing.Point(0, 436);
            this.alert1.Name = "alert1";
            this.alert1.Size = new System.Drawing.Size(646, 59);
            this.alert1.TabIndex = 5;
            this.alert1.Text = "";
            // 
            // input_mo
            // 
            this.input_mo.Location = new System.Drawing.Point(144, 67);
            this.input_mo.Name = "input_mo";
            this.input_mo.PlaceholderText = "請輸入工單";
            this.input_mo.Size = new System.Drawing.Size(464, 47);
            this.input_mo.TabIndex = 6;
            this.input_mo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_mo_KeyPress);
            // 
            // input_num
            // 
            this.input_num.Enabled = false;
            this.input_num.Location = new System.Drawing.Point(144, 120);
            this.input_num.Name = "input_num";
            this.input_num.Size = new System.Drawing.Size(174, 47);
            this.input_num.TabIndex = 7;
            this.input_num.Variant = AntdUI.TVariant.Underlined;
            this.input_num.WaveSize = 0;
            // 
            // input_sn
            // 
            this.input_sn.Location = new System.Drawing.Point(144, 236);
            this.input_sn.Name = "input_sn";
            this.input_sn.PlaceholderText = "請輸入SN";
            this.input_sn.Size = new System.Drawing.Size(464, 47);
            this.input_sn.TabIndex = 8;
            this.input_sn.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_sn_KeyPress);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(335, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 23);
            this.label4.TabIndex = 9;
            this.label4.Text = "已刷SN數：";
            // 
            // input_rnum
            // 
            this.input_rnum.Enabled = false;
            this.input_rnum.Location = new System.Drawing.Point(434, 120);
            this.input_rnum.Name = "input_rnum";
            this.input_rnum.Size = new System.Drawing.Size(174, 47);
            this.input_rnum.TabIndex = 10;
            this.input_rnum.Variant = AntdUI.TVariant.Underlined;
            this.input_rnum.WaveSize = 0;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.LocalizationText = "PN";
            this.label5.Location = new System.Drawing.Point(92, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 23);
            this.label5.TabIndex = 11;
            this.label5.Text = "料號";
            // 
            // input_pn
            // 
            this.input_pn.Enabled = false;
            this.input_pn.Location = new System.Drawing.Point(144, 183);
            this.input_pn.Name = "input_pn";
            this.input_pn.Size = new System.Drawing.Size(174, 47);
            this.input_pn.TabIndex = 12;
            this.input_pn.Variant = AntdUI.TVariant.Underlined;
            this.input_pn.WaveSize = 0;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(370, 193);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 23);
            this.label6.TabIndex = 13;
            this.label6.Text = "機種：";
            // 
            // input_model
            // 
            this.input_model.Enabled = false;
            this.input_model.Location = new System.Drawing.Point(434, 183);
            this.input_model.Name = "input_model";
            this.input_model.Size = new System.Drawing.Size(174, 47);
            this.input_model.TabIndex = 14;
            this.input_model.Variant = AntdUI.TVariant.Underlined;
            this.input_model.WaveSize = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(547, 353);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(87, 36);
            this.button1.TabIndex = 15;
            this.button1.Text = "工單查詢";
            this.button1.Type = AntdUI.TTypeMini.Info;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(547, 395);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(87, 35);
            this.button2.TabIndex = 16;
            this.button2.Text = "SN刷入記錄";
            this.button2.Type = AntdUI.TTypeMini.Warn;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // frmInputStation
            // 
            this.ClientSize = new System.Drawing.Size(646, 495);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.input_model);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.input_pn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.input_rnum);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.input_sn);
            this.Controls.Add(this.input_num);
            this.Controls.Add(this.input_mo);
            this.Controls.Add(this.alert1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.virtualPanel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmInputStation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmInputStation_Load);
            this.Controls.SetChildIndex(this.virtualPanel1, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.alert1, 0);
            this.Controls.SetChildIndex(this.input_mo, 0);
            this.Controls.SetChildIndex(this.input_num, 0);
            this.Controls.SetChildIndex(this.input_sn, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.input_rnum, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.input_pn, 0);
            this.Controls.SetChildIndex(this.label6, 0);
            this.Controls.SetChildIndex(this.input_model, 0);
            this.Controls.SetChildIndex(this.button1, 0);
            this.Controls.SetChildIndex(this.button2, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.VirtualPanel virtualPanel1;
        private AntdUI.Label label1;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Alert alert1;
        private AntdUI.Input input_mo;
        private AntdUI.Input input_num;
        private AntdUI.Input input_sn;
        private AntdUI.Label label4;
        private AntdUI.Input input_rnum;
        private AntdUI.Label label5;
        private AntdUI.Input input_pn;
        private AntdUI.Label label6;
        private AntdUI.Input input_model;
        private AntdUI.Button button1;
        private AntdUI.Button button2;
    }
}