namespace ATSDeploySystem.V4.SFCS
{
    partial class frmPacking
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
            this.splitter1 = new AntdUI.Splitter();
            this.select_pn = new AntdUI.Select();
            this.input_stationName = new AntdUI.Input();
            this.input_stationNo = new AntdUI.Input();
            this.button_sure = new AntdUI.Button();
            this.select_model = new AntdUI.Select();
            this.label4 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.label1 = new AntdUI.Label();
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.button_query = new AntdUI.Button();
            this.button_carton = new AntdUI.Button();
            this.alert1 = new AntdUI.Alert();
            this.shield2 = new AntdUI.Shield();
            this.shield1 = new AntdUI.Shield();
            this.checkbox_sn2 = new AntdUI.Checkbox();
            this.checkbox_sn1 = new AntdUI.Checkbox();
            this.input_length2 = new AntdUI.InputNumber();
            this.input_firstword2 = new AntdUI.Input();
            this.input_sn2 = new AntdUI.Input();
            this.input_length1 = new AntdUI.InputNumber();
            this.input_firstword1 = new AntdUI.Input();
            this.input_sn1 = new AntdUI.Input();
            this.input_length = new AntdUI.InputNumber();
            this.input_firstword = new AntdUI.Input();
            this.input_sn = new AntdUI.Input();
            this.label5 = new AntdUI.Label();
            this.button_change = new AntdUI.Button();
            this.input_fullqty = new AntdUI.InputNumber();
            this.label7 = new AntdUI.Label();
            this.input_carton = new AntdUI.Input();
            this.label13 = new AntdUI.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitter1)).BeginInit();
            this.splitter1.Panel1.SuspendLayout();
            this.splitter1.Panel2.SuspendLayout();
            this.splitter1.SuspendLayout();
            this.flowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitter1
            // 
            this.splitter1.BackColor = System.Drawing.Color.White;
            this.splitter1.Cursor = System.Windows.Forms.Cursors.Default;
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitter1.Location = new System.Drawing.Point(0, 35);
            this.splitter1.Name = "splitter1";
            // 
            // splitter1.Panel1
            // 
            this.splitter1.Panel1.Controls.Add(this.select_pn);
            this.splitter1.Panel1.Controls.Add(this.input_stationName);
            this.splitter1.Panel1.Controls.Add(this.input_stationNo);
            this.splitter1.Panel1.Controls.Add(this.button_sure);
            this.splitter1.Panel1.Controls.Add(this.select_model);
            this.splitter1.Panel1.Controls.Add(this.label4);
            this.splitter1.Panel1.Controls.Add(this.label3);
            this.splitter1.Panel1.Controls.Add(this.label2);
            this.splitter1.Panel1.Controls.Add(this.label1);
            // 
            // splitter1.Panel2
            // 
            this.splitter1.Panel2.Controls.Add(this.flowPanel1);
            this.splitter1.Panel2.Controls.Add(this.alert1);
            this.splitter1.Panel2.Controls.Add(this.shield2);
            this.splitter1.Panel2.Controls.Add(this.shield1);
            this.splitter1.Panel2.Controls.Add(this.checkbox_sn2);
            this.splitter1.Panel2.Controls.Add(this.checkbox_sn1);
            this.splitter1.Panel2.Controls.Add(this.input_length2);
            this.splitter1.Panel2.Controls.Add(this.input_firstword2);
            this.splitter1.Panel2.Controls.Add(this.input_sn2);
            this.splitter1.Panel2.Controls.Add(this.input_length1);
            this.splitter1.Panel2.Controls.Add(this.input_firstword1);
            this.splitter1.Panel2.Controls.Add(this.input_sn1);
            this.splitter1.Panel2.Controls.Add(this.input_length);
            this.splitter1.Panel2.Controls.Add(this.input_firstword);
            this.splitter1.Panel2.Controls.Add(this.input_sn);
            this.splitter1.Panel2.Controls.Add(this.label5);
            this.splitter1.Panel2.Controls.Add(this.button_change);
            this.splitter1.Panel2.Controls.Add(this.input_fullqty);
            this.splitter1.Panel2.Controls.Add(this.label7);
            this.splitter1.Panel2.Controls.Add(this.input_carton);
            this.splitter1.Panel2.Controls.Add(this.label13);
            this.splitter1.Size = new System.Drawing.Size(1044, 489);
            this.splitter1.SplitterDistance = 348;
            this.splitter1.TabIndex = 1;
            // 
            // select_pn
            // 
            this.select_pn.Location = new System.Drawing.Point(123, 91);
            this.select_pn.Name = "select_pn";
            this.select_pn.Size = new System.Drawing.Size(150, 40);
            this.select_pn.TabIndex = 22;
            this.select_pn.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_pn_SelectedIndexChanged);
            // 
            // input_stationName
            // 
            this.input_stationName.Enabled = false;
            this.input_stationName.Location = new System.Drawing.Point(123, 183);
            this.input_stationName.Name = "input_stationName";
            this.input_stationName.Size = new System.Drawing.Size(150, 40);
            this.input_stationName.TabIndex = 21;
            // 
            // input_stationNo
            // 
            this.input_stationNo.Enabled = false;
            this.input_stationNo.Location = new System.Drawing.Point(123, 137);
            this.input_stationNo.Name = "input_stationNo";
            this.input_stationNo.Size = new System.Drawing.Size(150, 40);
            this.input_stationNo.TabIndex = 20;
            // 
            // button_sure
            // 
            this.button_sure.Location = new System.Drawing.Point(58, 248);
            this.button_sure.Name = "button_sure";
            this.button_sure.Size = new System.Drawing.Size(215, 45);
            this.button_sure.TabIndex = 18;
            this.button_sure.Text = "確認製程，開始包裝";
            this.button_sure.Type = AntdUI.TTypeMini.Primary;
            this.button_sure.Click += new System.EventHandler(this.button_sure_Click);
            // 
            // select_model
            // 
            this.select_model.Location = new System.Drawing.Point(123, 45);
            this.select_model.Name = "select_model";
            this.select_model.Size = new System.Drawing.Size(150, 40);
            this.select_model.TabIndex = 17;
            this.select_model.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_model_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(58, 190);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 23);
            this.label4.TabIndex = 16;
            this.label4.Text = "站別名稱：";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(58, 145);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 23);
            this.label3.TabIndex = 15;
            this.label3.Text = "站別序號：";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(80, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 23);
            this.label2.TabIndex = 14;
            this.label2.Text = "料號：";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(80, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 23);
            this.label1.TabIndex = 13;
            this.label1.Text = "機種：";
            // 
            // flowPanel1
            // 
            this.flowPanel1.Align = AntdUI.TAlignFlow.RightCenter;
            this.flowPanel1.Controls.Add(this.button_query);
            this.flowPanel1.Controls.Add(this.button_carton);
            this.flowPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowPanel1.Location = new System.Drawing.Point(0, 375);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.Size = new System.Drawing.Size(692, 46);
            this.flowPanel1.TabIndex = 46;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // button_query
            // 
            this.button_query.Location = new System.Drawing.Point(570, 3);
            this.button_query.Name = "button_query";
            this.button_query.Size = new System.Drawing.Size(119, 37);
            this.button_query.TabIndex = 2;
            this.button_query.Text = "查詢當前包裝記錄";
            this.button_query.Type = AntdUI.TTypeMini.Success;
            this.button_query.Click += new System.EventHandler(this.button_query_Click);
            // 
            // button_carton
            // 
            this.button_carton.Location = new System.Drawing.Point(445, 3);
            this.button_carton.Name = "button_carton";
            this.button_carton.Size = new System.Drawing.Size(119, 37);
            this.button_carton.TabIndex = 1;
            this.button_carton.Text = "查詢當前箱號記錄";
            this.button_carton.Type = AntdUI.TTypeMini.Primary;
            this.button_carton.Click += new System.EventHandler(this.button_carton_Click);
            // 
            // alert1
            // 
            this.alert1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.alert1.Location = new System.Drawing.Point(0, 421);
            this.alert1.Name = "alert1";
            this.alert1.Size = new System.Drawing.Size(692, 68);
            this.alert1.TabIndex = 45;
            this.alert1.Text = "";
            // 
            // shield2
            // 
            this.shield2.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.shield2.BackColor = System.Drawing.SystemColors.Window;
            this.shield2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            this.shield2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.shield2.Label = "待包裝：";
            this.shield2.Location = new System.Drawing.Point(359, 315);
            this.shield2.Name = "shield2";
            this.shield2.Size = new System.Drawing.Size(100, 33);
            this.shield2.TabIndex = 44;
            this.shield2.Text = "0";
            // 
            // shield1
            // 
            this.shield1.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.shield1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.shield1.Label = "已包裝：";
            this.shield1.Location = new System.Drawing.Point(228, 315);
            this.shield1.Name = "shield1";
            this.shield1.Size = new System.Drawing.Size(100, 33);
            this.shield1.TabIndex = 43;
            this.shield1.Text = "0";
            // 
            // checkbox_sn2
            // 
            this.checkbox_sn2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkbox_sn2.Location = new System.Drawing.Point(96, 253);
            this.checkbox_sn2.Name = "checkbox_sn2";
            this.checkbox_sn2.Size = new System.Drawing.Size(116, 40);
            this.checkbox_sn2.TabIndex = 42;
            this.checkbox_sn2.Text = "串號SN2：";
            this.checkbox_sn2.CheckedChanged += new AntdUI.BoolEventHandler(this.checkbox_sn2_CheckedChanged);
            // 
            // checkbox_sn1
            // 
            this.checkbox_sn1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkbox_sn1.Location = new System.Drawing.Point(96, 205);
            this.checkbox_sn1.Name = "checkbox_sn1";
            this.checkbox_sn1.Size = new System.Drawing.Size(116, 40);
            this.checkbox_sn1.TabIndex = 41;
            this.checkbox_sn1.Text = "串號SN1：";
            this.checkbox_sn1.CheckedChanged += new AntdUI.BoolEventHandler(this.checkbox_sn1_CheckedChanged);
            // 
            // input_length2
            // 
            this.input_length2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_length2.JoinMode = AntdUI.TJoinMode.Left;
            this.input_length2.Location = new System.Drawing.Point(219, 253);
            this.input_length2.Name = "input_length2";
            this.input_length2.PlaceholderText = "長度";
            this.input_length2.Size = new System.Drawing.Size(77, 40);
            this.input_length2.TabIndex = 40;
            this.input_length2.Text = "0";
            // 
            // input_firstword2
            // 
            this.input_firstword2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_firstword2.JoinMode = AntdUI.TJoinMode.LR;
            this.input_firstword2.Location = new System.Drawing.Point(291, 253);
            this.input_firstword2.Name = "input_firstword2";
            this.input_firstword2.PlaceholderText = "FirstWord";
            this.input_firstword2.Size = new System.Drawing.Size(84, 40);
            this.input_firstword2.TabIndex = 39;
            // 
            // input_sn2
            // 
            this.input_sn2.JoinMode = AntdUI.TJoinMode.Right;
            this.input_sn2.Location = new System.Drawing.Point(370, 253);
            this.input_sn2.Name = "input_sn2";
            this.input_sn2.Size = new System.Drawing.Size(270, 40);
            this.input_sn2.TabIndex = 38;
            this.input_sn2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_sn2_KeyPress);
            // 
            // input_length1
            // 
            this.input_length1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_length1.JoinMode = AntdUI.TJoinMode.Left;
            this.input_length1.Location = new System.Drawing.Point(218, 205);
            this.input_length1.Name = "input_length1";
            this.input_length1.PlaceholderText = "長度";
            this.input_length1.Size = new System.Drawing.Size(77, 40);
            this.input_length1.TabIndex = 36;
            this.input_length1.Text = "0";
            // 
            // input_firstword1
            // 
            this.input_firstword1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_firstword1.JoinMode = AntdUI.TJoinMode.LR;
            this.input_firstword1.Location = new System.Drawing.Point(290, 205);
            this.input_firstword1.Name = "input_firstword1";
            this.input_firstword1.PlaceholderText = "FirstWord";
            this.input_firstword1.Size = new System.Drawing.Size(84, 40);
            this.input_firstword1.TabIndex = 35;
            // 
            // input_sn1
            // 
            this.input_sn1.JoinMode = AntdUI.TJoinMode.Right;
            this.input_sn1.Location = new System.Drawing.Point(369, 205);
            this.input_sn1.Name = "input_sn1";
            this.input_sn1.Size = new System.Drawing.Size(270, 40);
            this.input_sn1.TabIndex = 34;
            this.input_sn1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_sn1_KeyPress);
            // 
            // input_length
            // 
            this.input_length.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_length.JoinMode = AntdUI.TJoinMode.Left;
            this.input_length.Location = new System.Drawing.Point(218, 154);
            this.input_length.Name = "input_length";
            this.input_length.PlaceholderText = "長度";
            this.input_length.Size = new System.Drawing.Size(77, 40);
            this.input_length.TabIndex = 32;
            this.input_length.Text = "0";
            // 
            // input_firstword
            // 
            this.input_firstword.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_firstword.JoinMode = AntdUI.TJoinMode.LR;
            this.input_firstword.Location = new System.Drawing.Point(290, 154);
            this.input_firstword.Name = "input_firstword";
            this.input_firstword.PlaceholderText = "FirstWord";
            this.input_firstword.Size = new System.Drawing.Size(84, 40);
            this.input_firstword.TabIndex = 31;
            // 
            // input_sn
            // 
            this.input_sn.JoinMode = AntdUI.TJoinMode.Right;
            this.input_sn.Location = new System.Drawing.Point(369, 154);
            this.input_sn.Name = "input_sn";
            this.input_sn.Size = new System.Drawing.Size(270, 40);
            this.input_sn.TabIndex = 29;
            this.input_sn.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_sn_KeyPress);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(163, 161);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 23);
            this.label5.TabIndex = 28;
            this.label5.Text = "PSN：";
            // 
            // button_change
            // 
            this.button_change.JoinMode = AntdUI.TJoinMode.Right;
            this.button_change.Location = new System.Drawing.Point(564, 45);
            this.button_change.Name = "button_change";
            this.button_change.Size = new System.Drawing.Size(75, 40);
            this.button_change.TabIndex = 27;
            this.button_change.Text = "設定";
            this.button_change.Type = AntdUI.TTypeMini.Error;
            this.button_change.Click += new System.EventHandler(this.button_change_Click);
            // 
            // input_fullqty
            // 
            this.input_fullqty.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_fullqty.Location = new System.Drawing.Point(218, 100);
            this.input_fullqty.Name = "input_fullqty";
            this.input_fullqty.Size = new System.Drawing.Size(421, 40);
            this.input_fullqty.TabIndex = 22;
            this.input_fullqty.Text = "0";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(135, 108);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 23);
            this.label7.TabIndex = 21;
            this.label7.Text = "滿箱數量：";
            // 
            // input_carton
            // 
            this.input_carton.Enabled = false;
            this.input_carton.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_carton.JoinMode = AntdUI.TJoinMode.Left;
            this.input_carton.Location = new System.Drawing.Point(218, 45);
            this.input_carton.Name = "input_carton";
            this.input_carton.Size = new System.Drawing.Size(353, 40);
            this.input_carton.TabIndex = 20;
            this.input_carton.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_carton_KeyPress);
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label13.Location = new System.Drawing.Point(164, 55);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(58, 23);
            this.label13.TabIndex = 10;
            this.label13.Text = "箱號：";
            // 
            // frmPacking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 524);
            this.Controls.Add(this.splitter1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmPacking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPacking";
            this.Load += new System.EventHandler(this.frmPacking_Load);
            this.Controls.SetChildIndex(this.splitter1, 0);
            this.splitter1.Panel1.ResumeLayout(false);
            this.splitter1.Panel2.ResumeLayout(false);
            this.splitter1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitter1)).EndInit();
            this.splitter1.ResumeLayout(false);
            this.flowPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Splitter splitter1;
        private AntdUI.Input input_stationName;
        private AntdUI.Input input_stationNo;
        private AntdUI.Button button_sure;
        private AntdUI.Select select_model;
        private AntdUI.Label label4;
        private AntdUI.Label label3;
        private AntdUI.Label label2;
        private AntdUI.Label label1;
        private AntdUI.Label label13;
        private AntdUI.Input input_carton;
        private AntdUI.Label label7;
        private AntdUI.InputNumber input_fullqty;
        private AntdUI.Button button_change;
        private AntdUI.Label label5;
        private AntdUI.Input input_sn;
        private AntdUI.Input input_firstword;
        private AntdUI.InputNumber input_length;
        private AntdUI.InputNumber input_length2;
        private AntdUI.Input input_firstword2;
        private AntdUI.Input input_sn2;
        private AntdUI.InputNumber input_length1;
        private AntdUI.Input input_firstword1;
        private AntdUI.Input input_sn1;
        private AntdUI.Checkbox checkbox_sn1;
        private AntdUI.Checkbox checkbox_sn2;
        private AntdUI.Shield shield1;
        private AntdUI.Shield shield2;
        private AntdUI.Alert alert1;
        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Button button_carton;
        private AntdUI.Button button_query;
        private AntdUI.Select select_pn;
    }
}