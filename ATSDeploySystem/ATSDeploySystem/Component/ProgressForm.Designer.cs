namespace ATSDeploySystem.Component
{
	partial class ProgressForm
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
			this.labInfo = new Sunny.UI.UILabel();
			this.uiLine1 = new Sunny.UI.UILine();
			this.SuspendLayout();
			// 
			// labInfo
			// 
			this.labInfo.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.labInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.labInfo.Location = new System.Drawing.Point(131, 70);
			this.labInfo.Name = "labInfo";
			this.labInfo.Size = new System.Drawing.Size(401, 23);
			this.labInfo.Style = Sunny.UI.UIStyle.Custom;
			this.labInfo.TabIndex = 0;
			this.labInfo.Text = "上傳文件正在準備中...";
			// 
			// uiLine1
			// 
			this.uiLine1.BackColor = System.Drawing.Color.Transparent;
			this.uiLine1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
			this.uiLine1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
			this.uiLine1.Location = new System.Drawing.Point(21, 96);
			this.uiLine1.MinimumSize = new System.Drawing.Size(1, 1);
			this.uiLine1.Name = "uiLine1";
			this.uiLine1.Size = new System.Drawing.Size(590, 29);
			this.uiLine1.TabIndex = 1;
			this.uiLine1.Text = "廠商上傳區";
			// 
			// ProgressForm
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(638, 412);
			this.Controls.Add(this.uiLine1);
			this.Controls.Add(this.labInfo);
			this.Name = "ProgressForm";
			this.Text = "進度";
			this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
			this.Load += new System.EventHandler(this.ProgressForm_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private Sunny.UI.UILabel labInfo;
		private Sunny.UI.UILine uiLine1;
	}
}