namespace ATSDeploySystem
{
    partial class PnOper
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
            this.select_PackingType = new AntdUI.Select();
            this.select_IsWg = new AntdUI.Select();
            this.select_IsPo = new AntdUI.Select();
            this.select_IsAutoUpload = new AntdUI.Select();
            this.input_pn = new AntdUI.Input();
            this.label5 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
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
            this.panel1.Controls.Add(this.select_PackingType);
            this.panel1.Controls.Add(this.select_IsWg);
            this.panel1.Controls.Add(this.select_IsPo);
            this.panel1.Controls.Add(this.select_IsAutoUpload);
            this.panel1.Controls.Add(this.input_pn);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(483, 376);
            this.panel1.TabIndex = 0;
            this.panel1.Text = "panel1";
            // 
            // select_PackingType
            // 
            this.select_PackingType.Items.AddRange(new object[] {
            "Default",
            "CartonPn",
            "BoxPn"});
            this.select_PackingType.Location = new System.Drawing.Point(191, 221);
            this.select_PackingType.Name = "select_PackingType";
            this.select_PackingType.Size = new System.Drawing.Size(240, 40);
            this.select_PackingType.TabIndex = 9;
            // 
            // select_IsWg
            // 
            this.select_IsWg.Items.AddRange(new object[] {
            "Y",
            "N"});
            this.select_IsWg.Location = new System.Drawing.Point(191, 175);
            this.select_IsWg.Name = "select_IsWg";
            this.select_IsWg.Size = new System.Drawing.Size(240, 40);
            this.select_IsWg.TabIndex = 8;
            // 
            // select_IsPo
            // 
            this.select_IsPo.Items.AddRange(new object[] {
            "Y",
            "N"});
            this.select_IsPo.Location = new System.Drawing.Point(191, 126);
            this.select_IsPo.Name = "select_IsPo";
            this.select_IsPo.Size = new System.Drawing.Size(240, 40);
            this.select_IsPo.TabIndex = 7;
            // 
            // select_IsAutoUpload
            // 
            this.select_IsAutoUpload.Items.AddRange(new object[] {
            "Y",
            "N"});
            this.select_IsAutoUpload.Location = new System.Drawing.Point(191, 80);
            this.select_IsAutoUpload.Name = "select_IsAutoUpload";
            this.select_IsAutoUpload.Size = new System.Drawing.Size(240, 40);
            this.select_IsAutoUpload.TabIndex = 6;
            // 
            // input_pn
            // 
            this.input_pn.Location = new System.Drawing.Point(191, 34);
            this.input_pn.Name = "input_pn";
            this.input_pn.Size = new System.Drawing.Size(240, 40);
            this.input_pn.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(36, 230);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 23);
            this.label5.TabIndex = 4;
            this.label5.Text = "包裝方式：";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(36, 185);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "是否外購SN：";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(36, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "列印是否包含PO：";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(36, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "是否自動上傳：";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(36, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "料號：";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.Controls.Add(this.button_cancel);
            this.flowPanel1.Controls.Add(this.button_save);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowPanel1.Location = new System.Drawing.Point(0, 340);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.flowPanel1.Size = new System.Drawing.Size(483, 36);
            this.flowPanel1.TabIndex = 10;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // button_cancel
            // 
            this.button_cancel.Location = new System.Drawing.Point(421, 3);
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
            this.button_save.Location = new System.Drawing.Point(356, 3);
            this.button_save.Name = "button_save";
            this.button_save.Radius = 2;
            this.button_save.Size = new System.Drawing.Size(59, 30);
            this.button_save.TabIndex = 0;
            this.button_save.Text = "保存";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // PnOper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "PnOper";
            this.Size = new System.Drawing.Size(483, 376);
            this.Load += new System.EventHandler(this.PnOper_Load);
            this.panel1.ResumeLayout(false);
            this.flowPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Input input_pn;
        private AntdUI.Label label5;
        private AntdUI.Label label4;
        private AntdUI.Label label3;
        private AntdUI.Label label2;
        private AntdUI.Label label1;
        private AntdUI.Select select_PackingType;
        private AntdUI.Select select_IsWg;
        private AntdUI.Select select_IsPo;
        private AntdUI.Select select_IsAutoUpload;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button_cancel;
        private AntdUI.Button button_save;
    }
}
