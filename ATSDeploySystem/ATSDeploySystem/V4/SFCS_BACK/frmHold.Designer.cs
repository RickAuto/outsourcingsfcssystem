namespace ATSDeploySystem
{
    partial class frmHold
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
            AntdUI.Tabs.StyleCard2 styleCard21 = new AntdUI.Tabs.StyleCard2();
            this.tabs1 = new AntdUI.Tabs();
            this.tabPage1 = new AntdUI.TabPage();
            this.flowLayoutPanel1 = new AntdUI.In.FlowLayoutPanel();
            this.button1 = new AntdUI.Button();
            this.input_reason1 = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.input_sn1 = new AntdUI.Input();
            this.select1 = new AntdUI.Select();
            this.tabPage2 = new AntdUI.TabPage();
            this.flowLayoutPanel2 = new AntdUI.In.FlowLayoutPanel();
            this.button2 = new AntdUI.Button();
            this.input_reason2 = new AntdUI.Input();
            this.label3 = new AntdUI.Label();
            this.selStation = new AntdUI.Select();
            this.label2 = new AntdUI.Label();
            this.input_sn2 = new AntdUI.Input();
            this.select2 = new AntdUI.Select();
            this.tabPage3 = new AntdUI.TabPage();
            this.table1 = new AntdUI.Table();
            this.flowLayoutPanel3 = new AntdUI.In.FlowLayoutPanel();
            this.button3 = new AntdUI.Button();
            this.input_sn3 = new AntdUI.Input();
            this.tabs1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.flowLayoutPanel2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.flowLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabs1
            // 
            this.tabs1.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tabs1.Controls.Add(this.tabPage1);
            this.tabs1.Controls.Add(this.tabPage2);
            this.tabs1.Controls.Add(this.tabPage3);
            this.tabs1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs1.Font = new System.Drawing.Font("新細明體", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabs1.Location = new System.Drawing.Point(0, 35);
            this.tabs1.Name = "tabs1";
            this.tabs1.Pages.Add(this.tabPage1);
            this.tabs1.Pages.Add(this.tabPage2);
            this.tabs1.Pages.Add(this.tabPage3);
            this.tabs1.Size = new System.Drawing.Size(705, 415);
            styleCard21.Closable = AntdUI.Tabs.StyleCard2.CloseType.none;
            this.tabs1.Style = styleCard21;
            this.tabs1.TabIndex = 1;
            this.tabs1.Text = "tabs1";
            this.tabs1.Type = AntdUI.TabType.Card2;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.flowLayoutPanel1);
            this.tabPage1.Controls.Add(this.input_reason1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.input_sn1);
            this.tabPage1.Controls.Add(this.select1);
            this.tabPage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabPage1.Location = new System.Drawing.Point(115, 0);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(590, 415);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "HOLD";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.button1);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 362);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.flowLayoutPanel1.Size = new System.Drawing.Size(590, 53);
            this.flowLayoutPanel1.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(512, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 43);
            this.button1.TabIndex = 0;
            this.button1.Text = "保存";
            this.button1.Type = AntdUI.TTypeMini.Primary;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // input_reason1
            // 
            this.input_reason1.Location = new System.Drawing.Point(197, 76);
            this.input_reason1.Multiline = true;
            this.input_reason1.Name = "input_reason1";
            this.input_reason1.PlaceholderText = "原因必須填寫";
            this.input_reason1.Size = new System.Drawing.Size(321, 207);
            this.input_reason1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(75, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 45);
            this.label1.TabIndex = 2;
            this.label1.Text = "HOLD原因：";
            // 
            // input_sn1
            // 
            this.input_sn1.Location = new System.Drawing.Point(197, 6);
            this.input_sn1.Name = "input_sn1";
            this.input_sn1.Size = new System.Drawing.Size(321, 50);
            this.input_sn1.TabIndex = 1;
            // 
            // select1
            // 
            this.select1.Items.AddRange(new object[] {
            "SN",
            "盒號",
            "箱號"});
            this.select1.Location = new System.Drawing.Point(57, 6);
            this.select1.Name = "select1";
            this.select1.Size = new System.Drawing.Size(134, 50);
            this.select1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Controls.Add(this.flowLayoutPanel2);
            this.tabPage2.Controls.Add(this.input_reason2);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.selStation);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.input_sn2);
            this.tabPage2.Controls.Add(this.select2);
            this.tabPage2.Location = new System.Drawing.Point(-1180, -830);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(590, 415);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "解HOLD";
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Controls.Add(this.button2);
            this.flowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(0, 362);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.flowLayoutPanel2.Size = new System.Drawing.Size(590, 53);
            this.flowLayoutPanel2.TabIndex = 8;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button2.Location = new System.Drawing.Point(512, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 43);
            this.button2.TabIndex = 0;
            this.button2.Text = "保存";
            this.button2.Type = AntdUI.TTypeMini.Success;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // input_reason2
            // 
            this.input_reason2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_reason2.Location = new System.Drawing.Point(213, 156);
            this.input_reason2.Multiline = true;
            this.input_reason2.Name = "input_reason2";
            this.input_reason2.PlaceholderText = "原因必須填寫";
            this.input_reason2.Size = new System.Drawing.Size(321, 151);
            this.input_reason2.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(73, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 45);
            this.label3.TabIndex = 6;
            this.label3.Text = "解HOLD原因：";
            // 
            // selStation
            // 
            this.selStation.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.selStation.Location = new System.Drawing.Point(213, 86);
            this.selStation.Name = "selStation";
            this.selStation.Size = new System.Drawing.Size(321, 50);
            this.selStation.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(73, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 45);
            this.label2.TabIndex = 4;
            this.label2.Text = "解HOLD站點：";
            // 
            // input_sn2
            // 
            this.input_sn2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_sn2.Location = new System.Drawing.Point(213, 17);
            this.input_sn2.Name = "input_sn2";
            this.input_sn2.Size = new System.Drawing.Size(321, 50);
            this.input_sn2.TabIndex = 3;
            this.input_sn2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_sn2_KeyPress);
            // 
            // select2
            // 
            this.select2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.select2.Items.AddRange(new object[] {
            "SN",
            "盒號",
            "箱號"});
            this.select2.Location = new System.Drawing.Point(73, 17);
            this.select2.Name = "select2";
            this.select2.Size = new System.Drawing.Size(134, 50);
            this.select2.TabIndex = 2;
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.White;
            this.tabPage3.Controls.Add(this.table1);
            this.tabPage3.Controls.Add(this.flowLayoutPanel3);
            this.tabPage3.Location = new System.Drawing.Point(-1180, -830);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(590, 415);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "HOLD查詢";
            // 
            // table1
            // 
            this.table1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 53);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(590, 362);
            this.table1.TabIndex = 10;
            this.table1.Text = "table1";
            // 
            // flowLayoutPanel3
            // 
            this.flowLayoutPanel3.Controls.Add(this.button3);
            this.flowLayoutPanel3.Controls.Add(this.input_sn3);
            this.flowLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.flowLayoutPanel3.Size = new System.Drawing.Size(590, 53);
            this.flowLayoutPanel3.TabIndex = 9;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button3.Location = new System.Drawing.Point(512, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 43);
            this.button3.TabIndex = 0;
            this.button3.Text = "查詢";
            this.button3.Type = AntdUI.TTypeMini.Warn;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // input_sn3
            // 
            this.input_sn3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_sn3.Location = new System.Drawing.Point(179, 3);
            this.input_sn3.Name = "input_sn3";
            this.input_sn3.Size = new System.Drawing.Size(327, 43);
            this.input_sn3.TabIndex = 1;
            // 
            // frmHold
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(705, 450);
            this.Controls.Add(this.tabs1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmHold";
            this.Text = "frmHold";
            this.Controls.SetChildIndex(this.tabs1, 0);
            this.tabs1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.flowLayoutPanel2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.flowLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Tabs tabs1;
        private AntdUI.TabPage tabPage1;
        private AntdUI.TabPage tabPage2;
        private AntdUI.TabPage tabPage3;
        private AntdUI.Select select1;
        private AntdUI.Input input_sn1;
        private AntdUI.Label label1;
        private AntdUI.Input input_reason1;
        private AntdUI.In.FlowLayoutPanel flowLayoutPanel1;
        private AntdUI.Button button1;
        private AntdUI.Input input_sn2;
        private AntdUI.Select select2;
        private AntdUI.Label label2;
        private AntdUI.Select selStation;
        private AntdUI.Label label3;
        private AntdUI.Input input_reason2;
        private AntdUI.In.FlowLayoutPanel flowLayoutPanel2;
        private AntdUI.Button button2;
        private AntdUI.In.FlowLayoutPanel flowLayoutPanel3;
        private AntdUI.Button button3;
        private AntdUI.Input input_sn3;
        private AntdUI.Table table1;
    }
}