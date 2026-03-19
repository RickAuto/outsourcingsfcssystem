namespace ATSDeploySystem
{
    partial class OthersCompanyPackingForm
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
            this.rth_LogShow = new System.Windows.Forms.RichTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btn_SearchRouting = new System.Windows.Forms.Button();
            this.cmb_SearchStationName = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmb_SerchStationNo = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btn_Download = new System.Windows.Forms.Button();
            this.cmb_SerachPN = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_SearchModel = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_SN2 = new Sunny.UI.UITextBox();
            this.txtPSNFirstWord2 = new Sunny.UI.UITextBox();
            this.txtPSNLength2 = new Sunny.UI.UITextBox();
            this.uiTextBox2 = new Sunny.UI.UITextBox();
            this.txtPSNLength1 = new Sunny.UI.UITextBox();
            this.txtPSNFirstWord1 = new Sunny.UI.UITextBox();
            this.txt_SN1 = new Sunny.UI.UITextBox();
            this.txt_PSN = new Sunny.UI.UITextBox();
            this.txtPSNFirstWord = new Sunny.UI.UITextBox();
            this.txtPSNLength = new Sunny.UI.UITextBox();
            this.txt_CartonID = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_CartonIDQty = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.ch_SN2 = new System.Windows.Forms.CheckBox();
            this.ch_SN1 = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_SetCartonID = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.txtPSNLength2.SuspendLayout();
            this.SuspendLayout();
            // 
            // rth_LogShow
            // 
            this.rth_LogShow.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rth_LogShow.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.rth_LogShow.Location = new System.Drawing.Point(0, 328);
            this.rth_LogShow.Name = "rth_LogShow";
            this.rth_LogShow.Size = new System.Drawing.Size(936, 218);
            this.rth_LogShow.TabIndex = 17;
            this.rth_LogShow.Text = "";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label13.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label13.Location = new System.Drawing.Point(46, 205);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(78, 21);
            this.label13.TabIndex = 38;
            this.label13.Text = "已包装:";
            // 
            // btn_SearchRouting
            // 
            this.btn_SearchRouting.Enabled = false;
            this.btn_SearchRouting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SearchRouting.Font = new System.Drawing.Font("新細明體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_SearchRouting.Location = new System.Drawing.Point(51, 236);
            this.btn_SearchRouting.Name = "btn_SearchRouting";
            this.btn_SearchRouting.Size = new System.Drawing.Size(122, 55);
            this.btn_SearchRouting.TabIndex = 51;
            this.btn_SearchRouting.Text = "查询制程";
            this.btn_SearchRouting.UseVisualStyleBackColor = true;
            this.btn_SearchRouting.Click += new System.EventHandler(this.btn_SearchRouting_Click);
            // 
            // cmb_SearchStationName
            // 
            this.cmb_SearchStationName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SearchStationName.Enabled = false;
            this.cmb_SearchStationName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_SearchStationName.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SearchStationName.FormattingEnabled = true;
            this.cmb_SearchStationName.Location = new System.Drawing.Point(133, 191);
            this.cmb_SearchStationName.Name = "cmb_SearchStationName";
            this.cmb_SearchStationName.Size = new System.Drawing.Size(202, 29);
            this.cmb_SearchStationName.TabIndex = 50;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(33, 191);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 21);
            this.label7.TabIndex = 49;
            this.label7.Text = "站别名称";
            // 
            // cmb_SerchStationNo
            // 
            this.cmb_SerchStationNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SerchStationNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_SerchStationNo.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SerchStationNo.FormattingEnabled = true;
            this.cmb_SerchStationNo.Location = new System.Drawing.Point(133, 143);
            this.cmb_SerchStationNo.Name = "cmb_SerchStationNo";
            this.cmb_SerchStationNo.Size = new System.Drawing.Size(202, 29);
            this.cmb_SerchStationNo.TabIndex = 48;
            this.cmb_SerchStationNo.SelectedIndexChanged += new System.EventHandler(this.cmb_SerchStationNo_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(33, 143);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 21);
            this.label6.TabIndex = 47;
            this.label6.Text = "站别序号";
            // 
            // btn_Download
            // 
            this.btn_Download.Enabled = false;
            this.btn_Download.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Download.Font = new System.Drawing.Font("新細明體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Download.Location = new System.Drawing.Point(213, 236);
            this.btn_Download.Name = "btn_Download";
            this.btn_Download.Size = new System.Drawing.Size(122, 55);
            this.btn_Download.TabIndex = 46;
            this.btn_Download.Text = "选择站别";
            this.btn_Download.UseVisualStyleBackColor = true;
            this.btn_Download.Click += new System.EventHandler(this.btn_Download_Click);
            // 
            // cmb_SerachPN
            // 
            this.cmb_SerachPN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_SerachPN.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SerachPN.FormattingEnabled = true;
            this.cmb_SerachPN.Location = new System.Drawing.Point(133, 93);
            this.cmb_SerachPN.Name = "cmb_SerachPN";
            this.cmb_SerachPN.Size = new System.Drawing.Size(202, 29);
            this.cmb_SerachPN.TabIndex = 45;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(75, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 21);
            this.label2.TabIndex = 44;
            this.label2.Text = "料号";
            // 
            // cmb_SearchModel
            // 
            this.cmb_SearchModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_SearchModel.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cmb_SearchModel.FormattingEnabled = true;
            this.cmb_SearchModel.Location = new System.Drawing.Point(133, 48);
            this.cmb_SearchModel.Name = "cmb_SearchModel";
            this.cmb_SearchModel.Size = new System.Drawing.Size(202, 29);
            this.cmb_SearchModel.TabIndex = 43;
            this.cmb_SearchModel.SelectedIndexChanged += new System.EventHandler(this.cmb_SearchModel_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(75, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 21);
            this.label1.TabIndex = 42;
            this.label1.Text = "机种";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.txt_SN2);
            this.panel1.Controls.Add(this.txtPSNFirstWord2);
            this.panel1.Controls.Add(this.txtPSNLength2);
            this.panel1.Controls.Add(this.txtPSNLength1);
            this.panel1.Controls.Add(this.txtPSNFirstWord1);
            this.panel1.Controls.Add(this.txt_SN1);
            this.panel1.Controls.Add(this.txt_PSN);
            this.panel1.Controls.Add(this.txtPSNFirstWord);
            this.panel1.Controls.Add(this.txtPSNLength);
            this.panel1.Controls.Add(this.txt_CartonID);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.txt_CartonIDQty);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.ch_SN2);
            this.panel1.Controls.Add(this.ch_SN1);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.btn_SetCartonID);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(374, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(562, 293);
            this.panel1.TabIndex = 52;
            this.panel1.Visible = false;
            // 
            // txt_SN2
            // 
            this.txt_SN2.ButtonWidth = 100;
            this.txt_SN2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_SN2.Enabled = false;
            this.txt_SN2.Font = new System.Drawing.Font("新細明體", 15F);
            this.txt_SN2.Location = new System.Drawing.Point(303, 157);
            this.txt_SN2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_SN2.MinimumSize = new System.Drawing.Size(1, 1);
            this.txt_SN2.Name = "txt_SN2";
            this.txt_SN2.Padding = new System.Windows.Forms.Padding(5);
            this.txt_SN2.ShowText = false;
            this.txt_SN2.Size = new System.Drawing.Size(220, 29);
            this.txt_SN2.TabIndex = 78;
            this.txt_SN2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_SN2.Watermark = "請刷入SN1";
            this.txt_SN2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_SN2_KeyPress);
            // 
            // txtPSNFirstWord2
            // 
            this.txtPSNFirstWord2.ButtonWidth = 100;
            this.txtPSNFirstWord2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPSNFirstWord2.Enabled = false;
            this.txtPSNFirstWord2.Font = new System.Drawing.Font("新細明體", 15F);
            this.txtPSNFirstWord2.Location = new System.Drawing.Point(203, 157);
            this.txtPSNFirstWord2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPSNFirstWord2.MinimumSize = new System.Drawing.Size(1, 1);
            this.txtPSNFirstWord2.Name = "txtPSNFirstWord2";
            this.txtPSNFirstWord2.Padding = new System.Windows.Forms.Padding(5);
            this.txtPSNFirstWord2.ShowText = false;
            this.txtPSNFirstWord2.Size = new System.Drawing.Size(101, 29);
            this.txtPSNFirstWord2.TabIndex = 77;
            this.txtPSNFirstWord2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPSNFirstWord2.Watermark = "FirstWord";
            // 
            // txtPSNLength2
            // 
            this.txtPSNLength2.ButtonWidth = 100;
            this.txtPSNLength2.Controls.Add(this.uiTextBox2);
            this.txtPSNLength2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPSNLength2.Enabled = false;
            this.txtPSNLength2.Font = new System.Drawing.Font("新細明體", 15F);
            this.txtPSNLength2.Location = new System.Drawing.Point(105, 157);
            this.txtPSNLength2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPSNLength2.MinimumSize = new System.Drawing.Size(1, 1);
            this.txtPSNLength2.Name = "txtPSNLength2";
            this.txtPSNLength2.Padding = new System.Windows.Forms.Padding(5);
            this.txtPSNLength2.ShowText = false;
            this.txtPSNLength2.Size = new System.Drawing.Size(98, 29);
            this.txtPSNLength2.TabIndex = 76;
            this.txtPSNLength2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPSNLength2.Watermark = "SN2長度";
            // 
            // uiTextBox2
            // 
            this.uiTextBox2.ButtonWidth = 100;
            this.uiTextBox2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiTextBox2.Font = new System.Drawing.Font("新細明體", 15F);
            this.uiTextBox2.Location = new System.Drawing.Point(98, 0);
            this.uiTextBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiTextBox2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiTextBox2.Name = "uiTextBox2";
            this.uiTextBox2.Padding = new System.Windows.Forms.Padding(5);
            this.uiTextBox2.ShowText = false;
            this.uiTextBox2.Size = new System.Drawing.Size(101, 29);
            this.uiTextBox2.TabIndex = 77;
            this.uiTextBox2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox2.Watermark = "FirstWord";
            // 
            // txtPSNLength1
            // 
            this.txtPSNLength1.ButtonWidth = 100;
            this.txtPSNLength1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPSNLength1.Enabled = false;
            this.txtPSNLength1.Font = new System.Drawing.Font("新細明體", 15F);
            this.txtPSNLength1.Location = new System.Drawing.Point(105, 125);
            this.txtPSNLength1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPSNLength1.MinimumSize = new System.Drawing.Size(1, 1);
            this.txtPSNLength1.Name = "txtPSNLength1";
            this.txtPSNLength1.Padding = new System.Windows.Forms.Padding(5);
            this.txtPSNLength1.ShowText = false;
            this.txtPSNLength1.Size = new System.Drawing.Size(98, 29);
            this.txtPSNLength1.TabIndex = 75;
            this.txtPSNLength1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPSNLength1.Watermark = "SN1長度";
            // 
            // txtPSNFirstWord1
            // 
            this.txtPSNFirstWord1.ButtonWidth = 100;
            this.txtPSNFirstWord1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPSNFirstWord1.Enabled = false;
            this.txtPSNFirstWord1.Font = new System.Drawing.Font("新細明體", 15F);
            this.txtPSNFirstWord1.Location = new System.Drawing.Point(203, 125);
            this.txtPSNFirstWord1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPSNFirstWord1.MinimumSize = new System.Drawing.Size(1, 1);
            this.txtPSNFirstWord1.Name = "txtPSNFirstWord1";
            this.txtPSNFirstWord1.Padding = new System.Windows.Forms.Padding(5);
            this.txtPSNFirstWord1.ShowText = false;
            this.txtPSNFirstWord1.Size = new System.Drawing.Size(101, 29);
            this.txtPSNFirstWord1.TabIndex = 73;
            this.txtPSNFirstWord1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPSNFirstWord1.Watermark = "FirstWord";
            // 
            // txt_SN1
            // 
            this.txt_SN1.ButtonWidth = 100;
            this.txt_SN1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_SN1.Enabled = false;
            this.txt_SN1.Font = new System.Drawing.Font("新細明體", 15F);
            this.txt_SN1.Location = new System.Drawing.Point(303, 125);
            this.txt_SN1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_SN1.MinimumSize = new System.Drawing.Size(1, 1);
            this.txt_SN1.Name = "txt_SN1";
            this.txt_SN1.Padding = new System.Windows.Forms.Padding(5);
            this.txt_SN1.ShowText = false;
            this.txt_SN1.Size = new System.Drawing.Size(220, 29);
            this.txt_SN1.TabIndex = 72;
            this.txt_SN1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_SN1.Watermark = "請刷入SN1";
            this.txt_SN1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_SN1_KeyPress);
            // 
            // txt_PSN
            // 
            this.txt_PSN.ButtonWidth = 100;
            this.txt_PSN.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_PSN.Font = new System.Drawing.Font("新細明體", 15F);
            this.txt_PSN.Location = new System.Drawing.Point(303, 90);
            this.txt_PSN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_PSN.MinimumSize = new System.Drawing.Size(1, 1);
            this.txt_PSN.Name = "txt_PSN";
            this.txt_PSN.Padding = new System.Windows.Forms.Padding(5);
            this.txt_PSN.ShowText = false;
            this.txt_PSN.Size = new System.Drawing.Size(220, 29);
            this.txt_PSN.TabIndex = 71;
            this.txt_PSN.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_PSN.Watermark = "請刷入PSN";
            this.txt_PSN.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_PSN_KeyPress);
            // 
            // txtPSNFirstWord
            // 
            this.txtPSNFirstWord.ButtonWidth = 100;
            this.txtPSNFirstWord.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPSNFirstWord.Font = new System.Drawing.Font("新細明體", 15F);
            this.txtPSNFirstWord.Location = new System.Drawing.Point(203, 90);
            this.txtPSNFirstWord.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPSNFirstWord.MinimumSize = new System.Drawing.Size(1, 1);
            this.txtPSNFirstWord.Name = "txtPSNFirstWord";
            this.txtPSNFirstWord.Padding = new System.Windows.Forms.Padding(5);
            this.txtPSNFirstWord.ShowText = false;
            this.txtPSNFirstWord.Size = new System.Drawing.Size(101, 29);
            this.txtPSNFirstWord.TabIndex = 70;
            this.txtPSNFirstWord.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPSNFirstWord.Watermark = "FirstWord";
            // 
            // txtPSNLength
            // 
            this.txtPSNLength.ButtonWidth = 100;
            this.txtPSNLength.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPSNLength.Font = new System.Drawing.Font("新細明體", 15F);
            this.txtPSNLength.Location = new System.Drawing.Point(105, 90);
            this.txtPSNLength.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPSNLength.MinimumSize = new System.Drawing.Size(1, 1);
            this.txtPSNLength.Name = "txtPSNLength";
            this.txtPSNLength.Padding = new System.Windows.Forms.Padding(5);
            this.txtPSNLength.ShowText = false;
            this.txtPSNLength.Size = new System.Drawing.Size(98, 29);
            this.txtPSNLength.TabIndex = 69;
            this.txtPSNLength.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPSNLength.Watermark = "PSN長度";
            // 
            // txt_CartonID
            // 
            this.txt_CartonID.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_CartonID.Location = new System.Drawing.Point(104, 11);
            this.txt_CartonID.Name = "txt_CartonID";
            this.txt_CartonID.Size = new System.Drawing.Size(353, 33);
            this.txt_CartonID.TabIndex = 68;
            this.txt_CartonID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_CartonID_KeyPress);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label11.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.Location = new System.Drawing.Point(320, 205);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(20, 21);
            this.label11.TabIndex = 67;
            this.label11.Text = "0";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label12.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label12.Location = new System.Drawing.Point(236, 205);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(78, 21);
            this.label12.TabIndex = 66;
            this.label12.Text = "待包装:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label10.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(130, 205);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(20, 21);
            this.label10.TabIndex = 65;
            this.label10.Text = "0";
            // 
            // txt_CartonIDQty
            // 
            this.txt_CartonIDQty.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt_CartonIDQty.Location = new System.Drawing.Point(104, 49);
            this.txt_CartonIDQty.Name = "txt_CartonIDQty";
            this.txt_CartonIDQty.Size = new System.Drawing.Size(353, 33);
            this.txt_CartonIDQty.TabIndex = 64;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.Location = new System.Drawing.Point(4, 56);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 21);
            this.label9.TabIndex = 63;
            this.label9.Text = "满箱数量";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ch_SN2
            // 
            this.ch_SN2.AutoSize = true;
            this.ch_SN2.Font = new System.Drawing.Font("新細明體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.ch_SN2.Location = new System.Drawing.Point(3, 169);
            this.ch_SN2.Name = "ch_SN2";
            this.ch_SN2.Size = new System.Drawing.Size(15, 14);
            this.ch_SN2.TabIndex = 62;
            this.ch_SN2.UseVisualStyleBackColor = true;
            this.ch_SN2.CheckedChanged += new System.EventHandler(this.ch_SN2_CheckedChanged);
            // 
            // ch_SN1
            // 
            this.ch_SN1.AutoSize = true;
            this.ch_SN1.Font = new System.Drawing.Font("新細明體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.ch_SN1.Location = new System.Drawing.Point(3, 131);
            this.ch_SN1.Name = "ch_SN1";
            this.ch_SN1.Size = new System.Drawing.Size(15, 14);
            this.ch_SN1.TabIndex = 61;
            this.ch_SN1.UseVisualStyleBackColor = true;
            this.ch_SN1.CheckedChanged += new System.EventHandler(this.ch_SN1_CheckedChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label8.Location = new System.Drawing.Point(19, 165);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 21);
            this.label8.TabIndex = 59;
            this.label8.Text = "串号SN2";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(19, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 21);
            this.label5.TabIndex = 57;
            this.label5.Text = "串号SN1";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_SetCartonID
            // 
            this.btn_SetCartonID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SetCartonID.Font = new System.Drawing.Font("新細明體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_SetCartonID.Location = new System.Drawing.Point(463, 14);
            this.btn_SetCartonID.Name = "btn_SetCartonID";
            this.btn_SetCartonID.Size = new System.Drawing.Size(60, 49);
            this.btn_SetCartonID.TabIndex = 53;
            this.btn_SetCartonID.Text = "设定";
            this.btn_SetCartonID.UseVisualStyleBackColor = true;
            this.btn_SetCartonID.Click += new System.EventHandler(this.btn_SetCartonID_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(52, 94);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 21);
            this.label4.TabIndex = 55;
            this.label4.Text = "PSN";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(46, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 21);
            this.label3.TabIndex = 53;
            this.label3.Text = "箱号";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // OthersCompanyPackingForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(936, 546);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_SearchRouting);
            this.Controls.Add(this.cmb_SearchStationName);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmb_SerchStationNo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btn_Download);
            this.Controls.Add(this.cmb_SerachPN);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmb_SearchModel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rth_LogShow);
            this.MaximizeBox = false;
            this.Name = "OthersCompanyPackingForm";
            this.Text = "Packing";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 870, 546);
            this.Load += new System.EventHandler(this.OthersCompanyPackingForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.txtPSNLength2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rth_LogShow;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btn_SearchRouting;
        private System.Windows.Forms.ComboBox cmb_SearchStationName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmb_SerchStationNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btn_Download;
        private System.Windows.Forms.ComboBox cmb_SerachPN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_SearchModel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox ch_SN2;
        private System.Windows.Forms.CheckBox ch_SN1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_SetCartonID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_CartonIDQty;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_CartonID;
        private Sunny.UI.UITextBox txtPSNLength;
        private Sunny.UI.UITextBox txt_PSN;
        private Sunny.UI.UITextBox txtPSNFirstWord;
        private Sunny.UI.UITextBox txtPSNFirstWord1;
        private Sunny.UI.UITextBox txt_SN1;
        private Sunny.UI.UITextBox txtPSNLength1;
        private Sunny.UI.UITextBox txt_SN2;
        private Sunny.UI.UITextBox txtPSNFirstWord2;
        private Sunny.UI.UITextBox txtPSNLength2;
        private Sunny.UI.UITextBox uiTextBox2;
    }
}