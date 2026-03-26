namespace ATSDeploySystem
{
    partial class RouteOper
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
            this.button_save = new AntdUI.Button();
            this.input_stationName = new AntdUI.Input();
            this.select_stationStyle = new AntdUI.Select();
            this.select_stationNo = new AntdUI.Select();
            this.select_pn = new AntdUI.Select();
            this.select_model = new AntdUI.Select();
            this.label5 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.label1 = new AntdUI.Label();
            this.table1 = new AntdUI.Table();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button_save);
            this.panel1.Controls.Add(this.input_stationName);
            this.panel1.Controls.Add(this.select_stationStyle);
            this.panel1.Controls.Add(this.select_stationNo);
            this.panel1.Controls.Add(this.select_pn);
            this.panel1.Controls.Add(this.select_model);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.table1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(486, 472);
            this.panel1.TabIndex = 0;
            this.panel1.Text = "panel1";
            // 
            // button_save
            // 
            this.button_save.Location = new System.Drawing.Point(339, 178);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(100, 41);
            this.button_save.TabIndex = 11;
            this.button_save.Text = "保存";
            this.button_save.Type = AntdUI.TTypeMini.Primary;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // input_stationName
            // 
            this.input_stationName.Location = new System.Drawing.Point(112, 135);
            this.input_stationName.Name = "input_stationName";
            this.input_stationName.Size = new System.Drawing.Size(175, 40);
            this.input_stationName.TabIndex = 10;
            this.input_stationName.TextChanged += new System.EventHandler(this.input_stationName_TextChanged);
            // 
            // select_stationStyle
            // 
            this.select_stationStyle.Items.AddRange(new object[] {
            "投入站",
            "测试站",
            "串号站",
            "包装站"});
            this.select_stationStyle.Location = new System.Drawing.Point(306, 82);
            this.select_stationStyle.Name = "select_stationStyle";
            this.select_stationStyle.Size = new System.Drawing.Size(133, 40);
            this.select_stationStyle.TabIndex = 9;
            this.select_stationStyle.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_stationStyle_SelectedIndexChanged);
            // 
            // select_stationNo
            // 
            this.select_stationNo.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.select_stationNo.Location = new System.Drawing.Point(112, 82);
            this.select_stationNo.Name = "select_stationNo";
            this.select_stationNo.Size = new System.Drawing.Size(119, 40);
            this.select_stationNo.TabIndex = 8;
            // 
            // select_pn
            // 
            this.select_pn.Location = new System.Drawing.Point(306, 30);
            this.select_pn.Name = "select_pn";
            this.select_pn.Size = new System.Drawing.Size(133, 40);
            this.select_pn.TabIndex = 7;
            // 
            // select_model
            // 
            this.select_model.Location = new System.Drawing.Point(112, 30);
            this.select_model.Name = "select_model";
            this.select_model.Size = new System.Drawing.Size(119, 40);
            this.select_model.TabIndex = 6;
            this.select_model.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_model_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(47, 146);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 23);
            this.label5.TabIndex = 5;
            this.label5.Text = "站別名稱：";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(237, 93);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 23);
            this.label4.TabIndex = 4;
            this.label4.Text = "站別類型：";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(47, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "站別序號：";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(237, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "料號：";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(47, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "機種：";
            // 
            // table1
            // 
            this.table1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(0, 235);
            this.table1.Name = "table1";
            this.table1.Size = new System.Drawing.Size(486, 237);
            this.table1.TabIndex = 0;
            this.table1.Text = "table1";
            this.table1.CellButtonClick += new AntdUI.Table.ClickButtonEventHandler(this.table1_CellButtonClick);
            // 
            // RouteOper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "RouteOper";
            this.Size = new System.Drawing.Size(486, 472);
            this.Load += new System.EventHandler(this.RouteOper_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Table table1;
        private AntdUI.Label label2;
        private AntdUI.Label label1;
        private AntdUI.Label label3;
        private AntdUI.Label label4;
        private AntdUI.Label label5;
        private AntdUI.Select select_pn;
        private AntdUI.Select select_model;
        private AntdUI.Input input_stationName;
        private AntdUI.Select select_stationStyle;
        private AntdUI.Select select_stationNo;
        private AntdUI.Button button_save;
    }
}
