namespace ATSDeploySystem.V4.SFCS
{
    partial class frmAtsDownLoad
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
            this.button_download = new AntdUI.Button();
            this.select_stationName = new AntdUI.Select();
            this.select_stationNo = new AntdUI.Select();
            this.label4 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.button_query = new AntdUI.Button();
            this.select_pn = new AntdUI.Select();
            this.select_model = new AntdUI.Select();
            this.label2 = new AntdUI.Label();
            this.label1 = new AntdUI.Label();
            this.alert1 = new AntdUI.Alert();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button_download);
            this.panel1.Controls.Add(this.select_stationName);
            this.panel1.Controls.Add(this.select_stationNo);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.button_query);
            this.panel1.Controls.Add(this.select_pn);
            this.panel1.Controls.Add(this.select_model);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.alert1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(498, 415);
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // button_download
            // 
            this.button_download.Location = new System.Drawing.Point(346, 125);
            this.button_download.Name = "button_download";
            this.button_download.Size = new System.Drawing.Size(107, 49);
            this.button_download.TabIndex = 10;
            this.button_download.Text = "下載ATS";
            this.button_download.Type = AntdUI.TTypeMini.Warn;
            this.button_download.Click += new System.EventHandler(this.button_download_Click);
            // 
            // select_stationName
            // 
            this.select_stationName.Location = new System.Drawing.Point(134, 154);
            this.select_stationName.Name = "select_stationName";
            this.select_stationName.Size = new System.Drawing.Size(180, 40);
            this.select_stationName.TabIndex = 9;
            // 
            // select_stationNo
            // 
            this.select_stationNo.Location = new System.Drawing.Point(134, 108);
            this.select_stationNo.Name = "select_stationNo";
            this.select_stationNo.Size = new System.Drawing.Size(180, 40);
            this.select_stationNo.TabIndex = 8;
            this.select_stationNo.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_stationNo_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(65, 165);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 23);
            this.label4.TabIndex = 7;
            this.label4.Text = "站別名稱：";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(65, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 23);
            this.label3.TabIndex = 6;
            this.label3.Text = "站別序號：";
            // 
            // button_query
            // 
            this.button_query.Location = new System.Drawing.Point(346, 33);
            this.button_query.Name = "button_query";
            this.button_query.Size = new System.Drawing.Size(107, 49);
            this.button_query.TabIndex = 5;
            this.button_query.Text = "查詢製程";
            this.button_query.Type = AntdUI.TTypeMini.Primary;
            this.button_query.Click += new System.EventHandler(this.button_query_Click);
            // 
            // select_pn
            // 
            this.select_pn.Location = new System.Drawing.Point(134, 62);
            this.select_pn.Name = "select_pn";
            this.select_pn.Size = new System.Drawing.Size(180, 40);
            this.select_pn.TabIndex = 4;
            this.select_pn.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_pn_SelectedIndexChanged);
            // 
            // select_model
            // 
            this.select_model.Location = new System.Drawing.Point(134, 16);
            this.select_model.Name = "select_model";
            this.select_model.Size = new System.Drawing.Size(180, 40);
            this.select_model.TabIndex = 3;
            this.select_model.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_model_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(86, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "料號：";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(86, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "機種：";
            // 
            // alert1
            // 
            this.alert1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.alert1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.alert1.Location = new System.Drawing.Point(0, 339);
            this.alert1.Name = "alert1";
            this.alert1.Size = new System.Drawing.Size(498, 76);
            this.alert1.TabIndex = 0;
            this.alert1.Text = "";
            // 
            // frmAtsDownLoad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(498, 450);
            this.Controls.Add(this.panel1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmAtsDownLoad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAtsDownLoad";
            this.Load += new System.EventHandler(this.frmAtsDownLoad_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Alert alert1;
        private AntdUI.Label label2;
        private AntdUI.Label label1;
        private AntdUI.Select select_model;
        private AntdUI.Select select_pn;
        private AntdUI.Button button_query;
        private AntdUI.Label label4;
        private AntdUI.Label label3;
        private AntdUI.Select select_stationNo;
        private AntdUI.Select select_stationName;
        private AntdUI.Button button_download;
    }
}