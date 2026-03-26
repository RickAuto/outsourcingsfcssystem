namespace ATSDeploySystem.V4.SFCS
{
    partial class frmPackingPrinter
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
            AntdUI.Tabs.StyleLine styleLine1 = new AntdUI.Tabs.StyleLine();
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
            this.tabs1 = new AntdUI.Tabs();
            this.tabPage1 = new AntdUI.TabPage();
            this.button_change = new AntdUI.Button();
            this.shield2 = new AntdUI.Shield();
            this.shield1 = new AntdUI.Shield();
            this.input_sn1 = new AntdUI.Input();
            this.label11 = new AntdUI.Label();
            this.input_fullqty1 = new AntdUI.InputNumber();
            this.label12 = new AntdUI.Label();
            this.input_carton1 = new AntdUI.Input();
            this.label13 = new AntdUI.Label();
            this.tabPage2 = new AntdUI.TabPage();
            this.button_changeCarton2 = new AntdUI.Button();
            this.button_changeBox = new AntdUI.Button();
            this.input_sn2 = new AntdUI.Input();
            this.label16 = new AntdUI.Label();
            this.input_boxqty = new AntdUI.Input();
            this.input_box2 = new AntdUI.Input();
            this.input_fullqty2 = new AntdUI.Input();
            this.input_carton2 = new AntdUI.Input();
            this.shield5 = new AntdUI.Shield();
            this.shield4 = new AntdUI.Shield();
            this.shield3 = new AntdUI.Shield();
            this.label15 = new AntdUI.Label();
            this.label14 = new AntdUI.Label();
            this.label7 = new AntdUI.Label();
            this.label6 = new AntdUI.Label();
            this.tabPage3 = new AntdUI.TabPage();
            this.button_close = new AntdUI.Button();
            this.input_xz = new AntdUI.Input();
            this.label5 = new AntdUI.Label();
            this.panel1 = new AntdUI.Panel();
            this.alert1 = new AntdUI.Alert();
            this.flowPanel2 = new AntdUI.FlowPanel();
            this.button_query = new AntdUI.Button();
            this.button_carton = new AntdUI.Button();
            this.label8 = new AntdUI.Label();
            this.label9 = new AntdUI.Label();
            this.label10 = new AntdUI.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitter1)).BeginInit();
            this.splitter1.Panel1.SuspendLayout();
            this.splitter1.Panel2.SuspendLayout();
            this.splitter1.SuspendLayout();
            this.tabs1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.flowPanel2.SuspendLayout();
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
            this.splitter1.Panel2.Controls.Add(this.tabs1);
            this.splitter1.Panel2.Controls.Add(this.panel1);
            this.splitter1.Size = new System.Drawing.Size(1044, 489);
            this.splitter1.SplitterDistance = 270;
            this.splitter1.TabIndex = 1;
            // 
            // select_pn
            // 
            this.select_pn.Location = new System.Drawing.Point(91, 76);
            this.select_pn.Name = "select_pn";
            this.select_pn.Size = new System.Drawing.Size(150, 40);
            this.select_pn.TabIndex = 13;
            this.select_pn.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_pn_SelectedIndexChanged);
            // 
            // input_stationName
            // 
            this.input_stationName.Enabled = false;
            this.input_stationName.Location = new System.Drawing.Point(91, 168);
            this.input_stationName.Name = "input_stationName";
            this.input_stationName.Size = new System.Drawing.Size(150, 40);
            this.input_stationName.TabIndex = 12;
            // 
            // input_stationNo
            // 
            this.input_stationNo.Enabled = false;
            this.input_stationNo.Location = new System.Drawing.Point(91, 122);
            this.input_stationNo.Name = "input_stationNo";
            this.input_stationNo.Size = new System.Drawing.Size(150, 40);
            this.input_stationNo.TabIndex = 11;
            // 
            // button_sure
            // 
            this.button_sure.Location = new System.Drawing.Point(26, 233);
            this.button_sure.Name = "button_sure";
            this.button_sure.Size = new System.Drawing.Size(215, 45);
            this.button_sure.TabIndex = 9;
            this.button_sure.Text = "確認製程，開始包裝";
            this.button_sure.Type = AntdUI.TTypeMini.Primary;
            this.button_sure.Click += new System.EventHandler(this.button_sure_Click);
            // 
            // select_model
            // 
            this.select_model.Location = new System.Drawing.Point(91, 30);
            this.select_model.Name = "select_model";
            this.select_model.Size = new System.Drawing.Size(150, 40);
            this.select_model.TabIndex = 5;
            this.select_model.SelectedIndexChanged += new AntdUI.IntEventHandler(this.select_model_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(26, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 23);
            this.label4.TabIndex = 4;
            this.label4.Text = "站別名稱：";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(26, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "站別序號：";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(48, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "料號：";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("新細明體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(48, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "機種：";
            // 
            // tabs1
            // 
            this.tabs1.Controls.Add(this.tabPage1);
            this.tabs1.Controls.Add(this.tabPage2);
            this.tabs1.Controls.Add(this.tabPage3);
            this.tabs1.Cursor = System.Windows.Forms.Cursors.Default;
            this.tabs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs1.Location = new System.Drawing.Point(0, 0);
            this.tabs1.Name = "tabs1";
            this.tabs1.Pages.Add(this.tabPage1);
            this.tabs1.Pages.Add(this.tabPage2);
            this.tabs1.Pages.Add(this.tabPage3);
            this.tabs1.SelectedIndex = 1;
            this.tabs1.Size = new System.Drawing.Size(770, 392);
            this.tabs1.Style = styleLine1;
            this.tabs1.TabIndex = 2;
            this.tabs1.Text = "tabs1";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.button_change);
            this.tabPage1.Controls.Add(this.shield2);
            this.tabPage1.Controls.Add(this.shield1);
            this.tabPage1.Controls.Add(this.input_sn1);
            this.tabPage1.Controls.Add(this.label11);
            this.tabPage1.Controls.Add(this.input_fullqty1);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.input_carton1);
            this.tabPage1.Controls.Add(this.label13);
            this.tabPage1.Location = new System.Drawing.Point(-1540, -726);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(770, 363);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "單箱包裝";
            // 
            // button_change
            // 
            this.button_change.JoinMode = AntdUI.TJoinMode.Right;
            this.button_change.Location = new System.Drawing.Point(586, 6);
            this.button_change.Name = "button_change";
            this.button_change.Size = new System.Drawing.Size(75, 50);
            this.button_change.TabIndex = 17;
            this.button_change.Text = "更換箱號";
            this.button_change.Type = AntdUI.TTypeMini.Warn;
            this.button_change.Click += new System.EventHandler(this.button_change_Click);
            // 
            // shield2
            // 
            this.shield2.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.shield2.BackColor = System.Drawing.SystemColors.Window;
            this.shield2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            this.shield2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.shield2.Label = "待包裝：";
            this.shield2.Location = new System.Drawing.Point(489, 229);
            this.shield2.Name = "shield2";
            this.shield2.Size = new System.Drawing.Size(100, 33);
            this.shield2.TabIndex = 16;
            this.shield2.Text = "0";
            // 
            // shield1
            // 
            this.shield1.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.shield1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.shield1.Label = "已包裝：";
            this.shield1.Location = new System.Drawing.Point(259, 229);
            this.shield1.Name = "shield1";
            this.shield1.Size = new System.Drawing.Size(100, 33);
            this.shield1.TabIndex = 15;
            this.shield1.Text = "0";
            // 
            // input_sn1
            // 
            this.input_sn1.Enabled = false;
            this.input_sn1.Location = new System.Drawing.Point(259, 146);
            this.input_sn1.Name = "input_sn1";
            this.input_sn1.Size = new System.Drawing.Size(330, 50);
            this.input_sn1.TabIndex = 14;
            this.input_sn1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_sn1_KeyPress);
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.Location = new System.Drawing.Point(219, 158);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(44, 23);
            this.label11.TabIndex = 13;
            this.label11.Text = "SN：";
            // 
            // input_fullqty1
            // 
            this.input_fullqty1.Enabled = false;
            this.input_fullqty1.Location = new System.Drawing.Point(259, 76);
            this.input_fullqty1.Name = "input_fullqty1";
            this.input_fullqty1.Size = new System.Drawing.Size(330, 50);
            this.input_fullqty1.TabIndex = 12;
            this.input_fullqty1.Text = "0";
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label12.Location = new System.Drawing.Point(174, 93);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 23);
            this.label12.TabIndex = 11;
            this.label12.Text = "滿箱數量：";
            // 
            // input_carton1
            // 
            this.input_carton1.Enabled = false;
            this.input_carton1.JoinMode = AntdUI.TJoinMode.Left;
            this.input_carton1.Location = new System.Drawing.Point(259, 6);
            this.input_carton1.Name = "input_carton1";
            this.input_carton1.Size = new System.Drawing.Size(330, 50);
            this.input_carton1.TabIndex = 10;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label13.Location = new System.Drawing.Point(205, 17);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(58, 23);
            this.label13.TabIndex = 9;
            this.label13.Text = "箱號：";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button_changeCarton2);
            this.tabPage2.Controls.Add(this.button_changeBox);
            this.tabPage2.Controls.Add(this.input_sn2);
            this.tabPage2.Controls.Add(this.label16);
            this.tabPage2.Controls.Add(this.input_boxqty);
            this.tabPage2.Controls.Add(this.input_box2);
            this.tabPage2.Controls.Add(this.input_fullqty2);
            this.tabPage2.Controls.Add(this.input_carton2);
            this.tabPage2.Controls.Add(this.shield5);
            this.tabPage2.Controls.Add(this.shield4);
            this.tabPage2.Controls.Add(this.shield3);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Controls.Add(this.label14);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage2.Location = new System.Drawing.Point(0, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(770, 363);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "盒箱包裝";
            // 
            // button_changeCarton2
            // 
            this.button_changeCarton2.JoinMode = AntdUI.TJoinMode.Right;
            this.button_changeCarton2.Location = new System.Drawing.Point(502, 27);
            this.button_changeCarton2.Name = "button_changeCarton2";
            this.button_changeCarton2.Size = new System.Drawing.Size(75, 40);
            this.button_changeCarton2.TabIndex = 26;
            this.button_changeCarton2.Text = "更換箱子";
            this.button_changeCarton2.Type = AntdUI.TTypeMini.Error;
            this.button_changeCarton2.Click += new System.EventHandler(this.button_changeCarton2_Click);
            // 
            // button_changeBox
            // 
            this.button_changeBox.JoinMode = AntdUI.TJoinMode.Right;
            this.button_changeBox.Location = new System.Drawing.Point(502, 102);
            this.button_changeBox.Name = "button_changeBox";
            this.button_changeBox.Size = new System.Drawing.Size(75, 40);
            this.button_changeBox.TabIndex = 25;
            this.button_changeBox.Text = "更換盒子";
            this.button_changeBox.Type = AntdUI.TTypeMini.Warn;
            this.button_changeBox.Click += new System.EventHandler(this.button_changeBox_Click);
            // 
            // input_sn2
            // 
            this.input_sn2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_sn2.Location = new System.Drawing.Point(182, 175);
            this.input_sn2.Name = "input_sn2";
            this.input_sn2.Size = new System.Drawing.Size(324, 52);
            this.input_sn2.TabIndex = 24;
            this.input_sn2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_sn2_KeyPress);
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label16.Location = new System.Drawing.Point(145, 194);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(42, 23);
            this.label16.TabIndex = 23;
            this.label16.Text = "SN：";
            // 
            // input_boxqty
            // 
            this.input_boxqty.Location = new System.Drawing.Point(182, 139);
            this.input_boxqty.Name = "input_boxqty";
            this.input_boxqty.Size = new System.Drawing.Size(324, 40);
            this.input_boxqty.TabIndex = 22;
            // 
            // input_box2
            // 
            this.input_box2.JoinMode = AntdUI.TJoinMode.Left;
            this.input_box2.Location = new System.Drawing.Point(182, 102);
            this.input_box2.Name = "input_box2";
            this.input_box2.Size = new System.Drawing.Size(324, 40);
            this.input_box2.TabIndex = 21;
            // 
            // input_fullqty2
            // 
            this.input_fullqty2.Location = new System.Drawing.Point(182, 64);
            this.input_fullqty2.Name = "input_fullqty2";
            this.input_fullqty2.Size = new System.Drawing.Size(324, 40);
            this.input_fullqty2.TabIndex = 20;
            // 
            // input_carton2
            // 
            this.input_carton2.JoinMode = AntdUI.TJoinMode.Left;
            this.input_carton2.Location = new System.Drawing.Point(182, 27);
            this.input_carton2.Name = "input_carton2";
            this.input_carton2.Size = new System.Drawing.Size(324, 40);
            this.input_carton2.TabIndex = 19;
            // 
            // shield5
            // 
            this.shield5.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.shield5.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.shield5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.shield5.Label = "箱子待包裝：";
            this.shield5.Location = new System.Drawing.Point(245, 249);
            this.shield5.Name = "shield5";
            this.shield5.Size = new System.Drawing.Size(132, 33);
            this.shield5.TabIndex = 18;
            this.shield5.Text = "0";
            // 
            // shield4
            // 
            this.shield4.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.shield4.Color = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.shield4.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.shield4.Label = "盒子待包裝：";
            this.shield4.Location = new System.Drawing.Point(418, 249);
            this.shield4.Name = "shield4";
            this.shield4.Size = new System.Drawing.Size(132, 33);
            this.shield4.TabIndex = 17;
            this.shield4.Text = "0";
            // 
            // shield3
            // 
            this.shield3.AutoSizeMode = AntdUI.TAutoSize.Auto;
            this.shield3.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.shield3.Label = "箱子已包裝：";
            this.shield3.Location = new System.Drawing.Point(55, 249);
            this.shield3.Name = "shield3";
            this.shield3.Size = new System.Drawing.Size(132, 33);
            this.shield3.TabIndex = 16;
            this.shield3.Text = "0";
            // 
            // label15
            // 
            this.label15.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label15.Location = new System.Drawing.Point(100, 146);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(87, 23);
            this.label15.TabIndex = 3;
            this.label15.Text = "滿盒數量：";
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label14.Location = new System.Drawing.Point(132, 110);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(55, 23);
            this.label14.TabIndex = 2;
            this.label14.Text = "盒號：";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(100, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 23);
            this.label7.TabIndex = 1;
            this.label7.Text = "滿箱數量：";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(132, 35);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 23);
            this.label6.TabIndex = 0;
            this.label6.Text = "箱號：";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.button_close);
            this.tabPage3.Controls.Add(this.input_xz);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Location = new System.Drawing.Point(-1540, -726);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(770, 363);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "關箱作業";
            // 
            // button_close
            // 
            this.button_close.Location = new System.Drawing.Point(384, 110);
            this.button_close.Name = "button_close";
            this.button_close.Size = new System.Drawing.Size(97, 35);
            this.button_close.TabIndex = 2;
            this.button_close.Text = "關閉";
            this.button_close.Type = AntdUI.TTypeMini.Error;
            this.button_close.Click += new System.EventHandler(this.button_close_Click);
            // 
            // input_xz
            // 
            this.input_xz.Location = new System.Drawing.Point(232, 47);
            this.input_xz.Name = "input_xz";
            this.input_xz.Size = new System.Drawing.Size(249, 40);
            this.input_xz.TabIndex = 1;
            this.input_xz.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.input_xz_KeyPress);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(119, 56);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(106, 23);
            this.label5.TabIndex = 0;
            this.label5.Text = "箱號或盒號：";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.alert1);
            this.panel1.Controls.Add(this.flowPanel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 392);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(770, 97);
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // alert1
            // 
            this.alert1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alert1.Location = new System.Drawing.Point(0, 0);
            this.alert1.Name = "alert1";
            this.alert1.Size = new System.Drawing.Size(645, 97);
            this.alert1.TabIndex = 2;
            this.alert1.Text = "";
            // 
            // flowPanel2
            // 
            this.flowPanel2.Controls.Add(this.button_query);
            this.flowPanel2.Controls.Add(this.button_carton);
            this.flowPanel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowPanel2.Location = new System.Drawing.Point(645, 0);
            this.flowPanel2.Name = "flowPanel2";
            this.flowPanel2.Size = new System.Drawing.Size(125, 97);
            this.flowPanel2.TabIndex = 1;
            this.flowPanel2.Text = "flowPanel2";
            // 
            // button_query
            // 
            this.button_query.Location = new System.Drawing.Point(3, 46);
            this.button_query.Name = "button_query";
            this.button_query.Size = new System.Drawing.Size(119, 37);
            this.button_query.TabIndex = 1;
            this.button_query.Text = "查詢當前包裝記錄";
            this.button_query.Type = AntdUI.TTypeMini.Success;
            this.button_query.Click += new System.EventHandler(this.button_query_Click);
            // 
            // button_carton
            // 
            this.button_carton.Location = new System.Drawing.Point(3, 3);
            this.button_carton.Name = "button_carton";
            this.button_carton.Size = new System.Drawing.Size(119, 37);
            this.button_carton.TabIndex = 0;
            this.button_carton.Text = "查詢當前箱號記錄";
            this.button_carton.Type = AntdUI.TTypeMini.Primary;
            this.button_carton.Click += new System.EventHandler(this.button_carton_Click);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label8.Location = new System.Drawing.Point(219, 158);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 23);
            this.label8.TabIndex = 13;
            this.label8.Text = "SN：";
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.Location = new System.Drawing.Point(174, 93);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(89, 23);
            this.label9.TabIndex = 11;
            this.label9.Text = "滿箱數量：";
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(205, 17);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 23);
            this.label10.TabIndex = 9;
            this.label10.Text = "箱號：";
            // 
            // frmPackingPrinter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 524);
            this.Controls.Add(this.splitter1);
            this.Icon = global::ATSDeploySystem.Properties.Resources.favicon;
            this.Name = "frmPackingPrinter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPackingPrinter";
            this.Load += new System.EventHandler(this.frmPackingPrinter_Load);
            this.Controls.SetChildIndex(this.splitter1, 0);
            this.splitter1.Panel1.ResumeLayout(false);
            this.splitter1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitter1)).EndInit();
            this.splitter1.ResumeLayout(false);
            this.tabs1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.flowPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Splitter splitter1;
        private AntdUI.Label label2;
        private AntdUI.Label label1;
        private AntdUI.Label label4;
        private AntdUI.Label label3;
        private AntdUI.Select select_model;
        private AntdUI.Button button_sure;
        private AntdUI.Input input_stationName;
        private AntdUI.Input input_stationNo;
        private AntdUI.Panel panel1;
        private AntdUI.Alert alert1;
        private AntdUI.FlowPanel flowPanel2;
        private AntdUI.Button button_query;
        private AntdUI.Button button_carton;
        private AntdUI.Label label8;
        private AntdUI.Label label9;
        private AntdUI.Label label10;
        private AntdUI.Tabs tabs1;
        private AntdUI.TabPage tabPage1;
        private AntdUI.TabPage tabPage2;
        private AntdUI.TabPage tabPage3;
        private AntdUI.Label label11;
        private AntdUI.InputNumber input_fullqty1;
        private AntdUI.Label label12;
        private AntdUI.Input input_carton1;
        private AntdUI.Label label13;
        private AntdUI.Input input_sn1;
        private AntdUI.Shield shield2;
        private AntdUI.Shield shield1;
        private AntdUI.Button button_change;
        private AntdUI.Label label5;
        private AntdUI.Input input_xz;
        private AntdUI.Button button_close;
        private AntdUI.Label label7;
        private AntdUI.Label label6;
        private AntdUI.Label label14;
        private AntdUI.Label label15;
        private AntdUI.Shield shield4;
        private AntdUI.Shield shield3;
        private AntdUI.Shield shield5;
        private AntdUI.Input input_boxqty;
        private AntdUI.Input input_box2;
        private AntdUI.Input input_fullqty2;
        private AntdUI.Input input_carton2;
        private AntdUI.Input input_sn2;
        private AntdUI.Label label16;
        private AntdUI.Button button_changeCarton2;
        private AntdUI.Button button_changeBox;
        private AntdUI.Select select_pn;
    }
}