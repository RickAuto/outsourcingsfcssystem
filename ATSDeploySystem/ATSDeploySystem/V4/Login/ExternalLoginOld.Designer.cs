namespace ATSDeploySystem
{
	partial class ExternalLoginOld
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
			this.SuspendLayout();
			// 
			// lblTitle
			// 
			this.lblTitle.Text = "WNC NYC";
			// 
			// lblSubText
			// 
			this.lblSubText.Location = new System.Drawing.Point(376, 421);
			this.lblSubText.Text = "WNC NYC V4.0.0.0";
			// 
			// ExternalLogin
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(750, 450);
			this.Name = "ExternalLogin";
			this.SubText = "WNC NYC V4.0.0.0";
			this.Text = "ExternalLogin";
			this.Title = "WNC NYC";
			this.ButtonLoginClick += new System.EventHandler(this.ExternalLogin_ButtonLoginClick);
			this.Load += new System.EventHandler(this.ExternalLogin_Load);
			this.ResumeLayout(false);

		}

		#endregion
	}
}