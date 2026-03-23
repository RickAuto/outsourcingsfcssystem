namespace ATSDeploySystem
{
    partial class AtsTestOper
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
            this.label1 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.button_close = new AntdUI.Button();
            this.button_save = new AntdUI.Button();
            this.select_model = new AntdUI.Select();
            this.select_pn = new AntdUI.Select();
            this.select_company = new AntdUI.Select();
            this.input_ats_version = new AntdUI.Input();
            this.label5 = new AntdUI.Label();
            this.uploadDragger1 = new AntdUI.UploadDragger();
            this.flowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(60, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "機種：";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(60, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "料號：";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(35, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "ATS版本：";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(48, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "外包商：";
            // 
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.Controls.Add(this.button_close);
            this.flowPanel1.Controls.Add(this.button_save);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowPanel1.Location = new System.Drawing.Point(0, 400);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.Size = new System.Drawing.Size(394, 44);
            this.flowPanel1.TabIndex = 4;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // button_close
            // 
            this.button_close.Location = new System.Drawing.Point(316, 3);
            this.button_close.Name = "button_close";
            this.button_close.Size = new System.Drawing.Size(75, 38);
            this.button_close.TabIndex = 1;
            this.button_close.Text = "取消";
            this.button_close.Type = AntdUI.TTypeMini.Error;
            this.button_close.Click += new System.EventHandler(this.button_close_Click);
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(235, 3);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(75, 38);
            this.button_save.TabIndex = 0;
            this.button_save.Text = "保存";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // select_model
            // 
            this.select_model.Location = new System.Drawing.Point(124, 32);
            this.select_model.Name = "select_model";
            this.select_model.Size = new System.Drawing.Size(218, 40);
            this.select_model.TabIndex = 5;
            this.select_model.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_model_SelectedIndexChanged);
            // 
            // select_pn
            // 
            this.select_pn.Location = new System.Drawing.Point(124, 78);
            this.select_pn.Name = "select_pn";
            this.select_pn.Size = new System.Drawing.Size(218, 40);
            this.select_pn.TabIndex = 6;
            // 
            // select_company
            // 
            this.select_company.Location = new System.Drawing.Point(124, 131);
            this.select_company.Name = "select_company";
            this.select_company.Size = new System.Drawing.Size(218, 40);
            this.select_company.TabIndex = 7;
            // 
            // input_ats_version
            // 
            this.input_ats_version.Location = new System.Drawing.Point(124, 197);
            this.input_ats_version.Name = "input_ats_version";
            this.input_ats_version.Size = new System.Drawing.Size(213, 40);
            this.input_ats_version.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(35, 266);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.TabIndex = 9;
            this.label5.Text = "ATS程式：";
            // 
            // uploadDragger1
            // 
            this.uploadDragger1.Filter = "壓縮程式檔|*.zip";
            this.uploadDragger1.Location = new System.Drawing.Point(124, 275);
            this.uploadDragger1.Multiselect = false;
            this.uploadDragger1.Name = "uploadDragger1";
            this.uploadDragger1.Size = new System.Drawing.Size(213, 88);
            this.uploadDragger1.TabIndex = 10;
            this.uploadDragger1.Text = "選擇或拖曳ATS文件";
            this.uploadDragger1.DragChanged += new AntdUI.IControl.DragEventHandler(this.uploadDragger1_DragChanged);
            // 
            // AtsTestOper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.uploadDragger1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.input_ats_version);
            this.Controls.Add(this.select_company);
            this.Controls.Add(this.select_pn);
            this.Controls.Add(this.select_model);
            this.Controls.Add(this.flowPanel1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "AtsTestOper";
            this.Size = new System.Drawing.Size(394, 444);
            this.Load += new System.EventHandler(this.AtsTestOper_Load);
            this.flowPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label label1;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Label label4;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button_save;
        private AntdUI.Button button_close;
        private AntdUI.Select select_model;
        private AntdUI.Select select_pn;
        private AntdUI.Select select_company;
        private AntdUI.Input input_ats_version;
        private AntdUI.Label label5;
        private AntdUI.UploadDragger uploadDragger1;
    }
}
