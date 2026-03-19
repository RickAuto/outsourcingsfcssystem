namespace ATSDeploySystem
{
    partial class DictOper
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
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.button_cancel = new AntdUI.Button();
            this.button_save = new AntdUI.Button();
            this.input_dictLabel = new AntdUI.Input();
            this.label3 = new AntdUI.Label();
            this.input_dictType = new AntdUI.Input();
            this.label2 = new AntdUI.Label();
            this.input_dictValue = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.panel1.SuspendLayout();
            this.flowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.flowPanel1);
            this.panel1.Controls.Add(this.input_dictLabel);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.input_dictType);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.input_dictValue);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(428, 510);
            this.panel1.TabIndex = 0;
            this.panel1.Text = "panel1";
            // 
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.Controls.Add(this.button_cancel);
            this.flowPanel1.Controls.Add(this.button_save);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowPanel1.Location = new System.Drawing.Point(0, 474);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.flowPanel1.Size = new System.Drawing.Size(428, 36);
            this.flowPanel1.TabIndex = 10;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // button_cancel
            // 
            this.button_cancel.Location = new System.Drawing.Point(366, 3);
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
            this.button_save.Location = new System.Drawing.Point(301, 3);
            this.button_save.Name = "button_save";
            this.button_save.Radius = 2;
            this.button_save.Size = new System.Drawing.Size(59, 30);
            this.button_save.TabIndex = 0;
            this.button_save.Text = "保存";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // input_dictLabel
            // 
            this.input_dictLabel.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_dictLabel.Location = new System.Drawing.Point(139, 108);
            this.input_dictLabel.Name = "input_dictLabel";
            this.input_dictLabel.Size = new System.Drawing.Size(229, 57);
            this.input_dictLabel.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(58, 189);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "字典值：";
            // 
            // input_dictType
            // 
            this.input_dictType.Enabled = false;
            this.input_dictType.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_dictType.Location = new System.Drawing.Point(139, 45);
            this.input_dictType.Name = "input_dictType";
            this.input_dictType.Size = new System.Drawing.Size(229, 57);
            this.input_dictType.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(58, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "類型：";
            // 
            // input_dictValue
            // 
            this.input_dictValue.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_dictValue.Location = new System.Drawing.Point(139, 171);
            this.input_dictValue.Name = "input_dictValue";
            this.input_dictValue.Size = new System.Drawing.Size(229, 57);
            this.input_dictValue.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(58, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "字典標籤：";
            // 
            // DictOper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "DictOper";
            this.Size = new System.Drawing.Size(428, 510);
            this.panel1.ResumeLayout(false);
            this.flowPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Input input_dictValue;
        private AntdUI.Label label1;
        private AntdUI.Input input_dictType;
        private AntdUI.Label label2;
        private AntdUI.Input input_dictLabel;
        private AntdUI.Label label3;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button_cancel;
        private AntdUI.Button button_save;
    }
}
