namespace ATSDeploySystem
{
    partial class OtherCompanyATSDownload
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OtherCompanyATSDownload));
            this.label1 = new System.Windows.Forms.Label();
            this.cmb_SearchModel = new System.Windows.Forms.ComboBox();
            this.cmb_SerachPN = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Download = new System.Windows.Forms.Button();
            this.rth_LogShow = new System.Windows.Forms.RichTextBox();
            this.cmb_SerchStationNo = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmb_SearchStationName = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_SearchRouting = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(52, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "机种";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmb_SearchModel
            // 
            this.cmb_SearchModel.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SearchModel.FormattingEnabled = true;
            this.cmb_SearchModel.Location = new System.Drawing.Point(108, 12);
            this.cmb_SearchModel.Name = "cmb_SearchModel";
            this.cmb_SearchModel.Size = new System.Drawing.Size(202, 29);
            this.cmb_SearchModel.TabIndex = 1;
            this.cmb_SearchModel.SelectedIndexChanged += new System.EventHandler(this.cmb_SearchModel_SelectedIndexChanged);
            // 
            // cmb_SerachPN
            // 
            this.cmb_SerachPN.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SerachPN.FormattingEnabled = true;
            this.cmb_SerachPN.Location = new System.Drawing.Point(108, 58);
            this.cmb_SerachPN.Name = "cmb_SerachPN";
            this.cmb_SerachPN.Size = new System.Drawing.Size(202, 29);
            this.cmb_SerachPN.TabIndex = 3;
            this.cmb_SerachPN.SelectedIndexChanged += new System.EventHandler(this.cmb_SerachPN_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(50, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "料号";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btn_Download
            // 
            this.btn_Download.Enabled = false;
            this.btn_Download.Font = new System.Drawing.Font("新細明體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Download.Location = new System.Drawing.Point(345, 124);
            this.btn_Download.Name = "btn_Download";
            this.btn_Download.Size = new System.Drawing.Size(122, 55);
            this.btn_Download.TabIndex = 15;
            this.btn_Download.Text = "下载ATS";
            this.btn_Download.UseVisualStyleBackColor = true;
            this.btn_Download.Click += new System.EventHandler(this.bto_Download_Click);
            // 
            // rth_LogShow
            // 
            this.rth_LogShow.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.rth_LogShow.Location = new System.Drawing.Point(1, 185);
            this.rth_LogShow.Name = "rth_LogShow";
            this.rth_LogShow.Size = new System.Drawing.Size(489, 180);
            this.rth_LogShow.TabIndex = 16;
            this.rth_LogShow.Text = "";
            // 
            // cmb_SerchStationNo
            // 
            this.cmb_SerchStationNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SerchStationNo.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SerchStationNo.FormattingEnabled = true;
            this.cmb_SerchStationNo.Location = new System.Drawing.Point(108, 104);
            this.cmb_SerchStationNo.Name = "cmb_SerchStationNo";
            this.cmb_SerchStationNo.Size = new System.Drawing.Size(202, 29);
            this.cmb_SerchStationNo.TabIndex = 18;
            this.cmb_SerchStationNo.SelectedIndexChanged += new System.EventHandler(this.cmb_SerchStationNo_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(10, 107);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 21);
            this.label6.TabIndex = 17;
            this.label6.Text = "站别序号";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // cmb_SearchStationName
            // 
            this.cmb_SearchStationName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SearchStationName.Enabled = false;
            this.cmb_SearchStationName.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SearchStationName.FormattingEnabled = true;
            this.cmb_SearchStationName.Location = new System.Drawing.Point(108, 150);
            this.cmb_SearchStationName.Name = "cmb_SearchStationName";
            this.cmb_SearchStationName.Size = new System.Drawing.Size(202, 29);
            this.cmb_SearchStationName.TabIndex = 20;
            this.cmb_SearchStationName.SelectedIndexChanged += new System.EventHandler(this.cmb_SearchStationName_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(10, 152);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 21);
            this.label7.TabIndex = 19;
            this.label7.Text = "站别名称";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // btn_SearchRouting
            // 
            this.btn_SearchRouting.Enabled = false;
            this.btn_SearchRouting.Font = new System.Drawing.Font("新細明體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_SearchRouting.Location = new System.Drawing.Point(345, 58);
            this.btn_SearchRouting.Name = "btn_SearchRouting";
            this.btn_SearchRouting.Size = new System.Drawing.Size(122, 55);
            this.btn_SearchRouting.TabIndex = 21;
            this.btn_SearchRouting.Text = "查询制程";
            this.btn_SearchRouting.UseVisualStyleBackColor = true;
            this.btn_SearchRouting.Click += new System.EventHandler(this.btn_SearchRouting_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "HXH",
            "HHT",
            "SF",
            "ZT",
            "JH",
            "HXH2",
            "NYC"});
            this.comboBox1.Location = new System.Drawing.Point(345, 12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(122, 29);
            this.comboBox1.TabIndex = 22;
            // 
            // OtherCompanyATSDownload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(489, 367);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btn_SearchRouting);
            this.Controls.Add(this.cmb_SearchStationName);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmb_SerchStationNo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.rth_LogShow);
            this.Controls.Add(this.btn_Download);
            this.Controls.Add(this.cmb_SerachPN);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmb_SearchModel);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "OtherCompanyATSDownload";
            this.Text = "ATSDownload";
            this.Load += new System.EventHandler(this.OtherCompanyATSDownload_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmb_SearchModel;
        private System.Windows.Forms.ComboBox cmb_SerachPN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Download;
        private System.Windows.Forms.RichTextBox rth_LogShow;
        private System.Windows.Forms.ComboBox cmb_SerchStationNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmb_SearchStationName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btn_SearchRouting;
		private System.Windows.Forms.ComboBox comboBox1;
	}
}