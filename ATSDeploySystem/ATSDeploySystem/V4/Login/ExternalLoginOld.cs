using Dapper;
using MySql.Data.MySqlClient;
using Sunny.UI;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem
{
	public partial class ExternalLoginOld : UILoginForm
	{
		public ExternalLoginOld()
		{
			InitializeComponent();
		}

		private void ExternalLogin_ButtonLoginClick(object sender, EventArgs e)
		{

			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				var sql = $"SELECT * FROM userpermission WHERE ID='{UserName}' and PassWd='{Password}' and OutCompany='{Program.CompanyCode}'";
				var userInfo = connection.Query<userpermission>(sql).FirstOrDefault();
				if (userInfo != null)
				{
					Program.LoginUser = UserName;
					Program.Permission = userInfo.Permission;
					Program.UserForm = userInfo.UserForm;
					this.ShowSuccessDialog("登錄成功", false, 1000);
					this.DialogResult = DialogResult.OK;
				}
				else
				{
					this.ShowErrorDialog("賬號或者密碼不正確", false, 1000);
				}
			}
		}

		private void ExternalLogin_Load(object sender, EventArgs e)
		{
			lblSubText.Text = "WNC NYC " + Assembly.GetExecutingAssembly().GetName().Version.ToString();
			if (string.IsNullOrEmpty(Program.CompanyCode))
			{
				ServerIPSetting ServerSettingForm = new ServerIPSetting();
				ServerSettingForm.ShowDialog();
				ServerSettingForm.Dispose();
			}
			else if (!SafeMonitorBaseBLL.TestConnection(Program.ServerName, 3306, 1000))
			{
				ServerIPSetting ServerSettingForm = new ServerIPSetting();
				ServerSettingForm.ShowDialog();
				ServerSettingForm.Dispose();
			}
		}
	}
}
