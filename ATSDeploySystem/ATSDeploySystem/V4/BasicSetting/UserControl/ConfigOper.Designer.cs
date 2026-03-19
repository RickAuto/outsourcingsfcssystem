namespace ATSDeploySystem
{
    partial class ConfigOper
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
            this.label1 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.input_FormControl = new AntdUI.Input();
            this.input_WarningItem = new AntdUI.Input();
            this.input_WarningValueSet = new AntdUI.Input();
            this.select_to = new AntdUI.Select();
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.button_save = new AntdUI.Button();
            this.button_cancel = new AntdUI.Button();
            this.label5 = new AntdUI.Label();
            this.input_Marks = new AntdUI.Input();
            this.panel1.SuspendLayout();
            this.flowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.input_Marks);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.flowPanel1);
            this.panel1.Controls.Add(this.select_to);
            this.panel1.Controls.Add(this.input_WarningValueSet);
            this.panel1.Controls.Add(this.input_WarningItem);
            this.panel1.Controls.Add(this.input_FormControl);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(304, 358);
            this.panel1.TabIndex = 0;
            this.panel1.Text = "panel1";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(23, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "類型：";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(23, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "設定項：";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(23, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "設定值：";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(23, 168);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "設定給：";
            // 
            // input_FormControl
            // 
            this.input_FormControl.Location = new System.Drawing.Point(86, 19);
            this.input_FormControl.Name = "input_FormControl";
            this.input_FormControl.Size = new System.Drawing.Size(150, 40);
            this.input_FormControl.TabIndex = 4;
            // 
            // input_WarningItem
            // 
            this.input_WarningItem.Location = new System.Drawing.Point(86, 65);
            this.input_WarningItem.Name = "input_WarningItem";
            this.input_WarningItem.Size = new System.Drawing.Size(150, 40);
            this.input_WarningItem.TabIndex = 5;
            // 
            // input_WarningValueSet
            // 
            this.input_WarningValueSet.Location = new System.Drawing.Point(86, 111);
            this.input_WarningValueSet.Name = "input_WarningValueSet";
            this.input_WarningValueSet.Size = new System.Drawing.Size(150, 40);
            this.input_WarningValueSet.TabIndex = 6;
            // 
            // select_to
            // 
            this.select_to.Location = new System.Drawing.Point(86, 157);
            this.select_to.Name = "select_to";
            this.select_to.Size = new System.Drawing.Size(150, 40);
            this.select_to.TabIndex = 7;
            // 
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.Controls.Add(this.button_cancel);
            this.flowPanel1.Controls.Add(this.button_save);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowPanel1.Location = new System.Drawing.Point(0, 322);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.flowPanel1.Size = new System.Drawing.Size(304, 36);
            this.flowPanel1.TabIndex = 8;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(177, 3);
            this.button_save.Name = "button_save";
            this.button_save.Radius = 2;
            this.button_save.Size = new System.Drawing.Size(59, 30);
            this.button_save.TabIndex = 0;
            this.button_save.Text = "保存";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // button_cancel
            // 
            this.button_cancel.Location = new System.Drawing.Point(242, 3);
            this.button_cancel.Name = "button_cancel";
            this.button_cancel.Radius = 2;
            this.button_cancel.Size = new System.Drawing.Size(59, 30);
            this.button_cancel.TabIndex = 1;
            this.button_cancel.Text = "取消";
            this.button_cancel.Type = AntdUI.TTypeMini.Error;
            this.button_cancel.Click += new System.EventHandler(this.button_cancel_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(30, 221);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 23);
            this.label5.TabIndex = 9;
            this.label5.Text = "備註：";
            // 
            // input_Marks
            // 
            this.input_Marks.Location = new System.Drawing.Point(86, 221);
            this.input_Marks.Multiline = true;
            this.input_Marks.Name = "input_Marks";
            this.input_Marks.Size = new System.Drawing.Size(150, 77);
            this.input_Marks.TabIndex = 10;
            // 
            // ConfigOper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "ConfigOper";
            this.Size = new System.Drawing.Size(304, 358);
            this.Load += new System.EventHandler(this.ConfigOper_Load);
            this.panel1.ResumeLayout(false);
            this.flowPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Label label4;
        private AntdUI.Label label3;
        private AntdUI.Label label2;
        private AntdUI.Label label1;
        private AntdUI.Input input_FormControl;
        private AntdUI.Select select_to;
        private AntdUI.Input input_WarningValueSet;
        private AntdUI.Input input_WarningItem;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button_cancel;
        private AntdUI.Button button_save;
        private AntdUI.Label label5;
        private AntdUI.Input input_Marks;
    }
}
