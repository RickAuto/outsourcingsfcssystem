namespace ATSDeploySystem
{
    partial class UserOper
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
            this.select_permission = new AntdUI.Select();
            this.label4 = new AntdUI.Label();
            this.input_pw = new AntdUI.Input();
            this.label3 = new AntdUI.Label();
            this.input_name = new AntdUI.Input();
            this.label2 = new AntdUI.Label();
            this.input_Id = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.button_cancel = new AntdUI.Button();
            this.button_save = new AntdUI.Button();
            this.panel1.SuspendLayout();
            this.flowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.flowPanel1);
            this.panel1.Controls.Add(this.select_permission);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.input_pw);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.input_name);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.input_Id);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(399, 355);
            this.panel1.TabIndex = 0;
            this.panel1.Text = "panel1";
            // 
            // select_permission
            // 
            this.select_permission.Items.AddRange(new object[] {
            "Admin",
            "Normal",
            "User"});
            this.select_permission.Location = new System.Drawing.Point(110, 203);
            this.select_permission.Name = "select_permission";
            this.select_permission.Size = new System.Drawing.Size(233, 46);
            this.select_permission.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(52, 217);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "權限：";
            // 
            // input_pw
            // 
            this.input_pw.Location = new System.Drawing.Point(110, 151);
            this.input_pw.Name = "input_pw";
            this.input_pw.Size = new System.Drawing.Size(233, 46);
            this.input_pw.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(52, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "密碼：";
            // 
            // input_name
            // 
            this.input_name.Location = new System.Drawing.Point(110, 99);
            this.input_name.Name = "input_name";
            this.input_name.Size = new System.Drawing.Size(233, 46);
            this.input_name.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(52, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "姓名：";
            // 
            // input_Id
            // 
            this.input_Id.Location = new System.Drawing.Point(110, 47);
            this.input_Id.Name = "input_Id";
            this.input_Id.Size = new System.Drawing.Size(233, 46);
            this.input_Id.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(52, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "賬號：";
            // 
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.Controls.Add(this.button_cancel);
            this.flowPanel1.Controls.Add(this.button_save);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowPanel1.Location = new System.Drawing.Point(0, 319);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.flowPanel1.Size = new System.Drawing.Size(399, 36);
            this.flowPanel1.TabIndex = 9;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // button_cancel
            // 
            this.button_cancel.Location = new System.Drawing.Point(337, 3);
            this.button_cancel.Name = "button_cancel";
            this.button_cancel.Radius = 2;
            this.button_cancel.Size = new System.Drawing.Size(59, 30);
            this.button_cancel.TabIndex = 1;
            this.button_cancel.Text = "取消";
            this.button_cancel.Type = AntdUI.TTypeMini.Error;
            this.button_cancel.Click += new System.EventHandler(this.button_cancel_Click);
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(272, 3);
            this.button_save.Name = "button_save";
            this.button_save.Radius = 2;
            this.button_save.Size = new System.Drawing.Size(59, 30);
            this.button_save.TabIndex = 0;
            this.button_save.Text = "保存";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // UserOper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "UserOper";
            this.Size = new System.Drawing.Size(399, 355);
            this.Load += new System.EventHandler(this.UserOper_Load);
            this.panel1.ResumeLayout(false);
            this.flowPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Input input_pw;
        private AntdUI.Label label3;
        private AntdUI.Input input_name;
        private AntdUI.Label label2;
        private AntdUI.Input input_Id;
        private AntdUI.Label label1;
        private AntdUI.Select select_permission;
        private AntdUI.Label label4;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button_cancel;
        private AntdUI.Button button_save;
    }
}
