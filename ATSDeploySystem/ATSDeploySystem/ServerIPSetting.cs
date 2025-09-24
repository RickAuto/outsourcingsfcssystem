using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dapper;
using MySql.Data.MySqlClient;


namespace ATSDeploySystem
{
    public partial class ServerIPSetting : Form
    {
		LabelManager2.ApplicationClass labApp = new LabelManager2.ApplicationClass();
		public ServerIPSetting()
        {
            InitializeComponent();
        }

        private void ServerIPSetting_Load(object sender, EventArgs e)
        {
            using (var con = SQLCommunicationFunction.BuildQueryConnection())
            {
				var strValue = con.Query<string>("select WarningValueSet from warningdetailssettingtable where FormControl='LoginForm' and WarningItem='OutCompany'").FirstOrDefault();
				comboBox1.DataSource = strValue.Split(',');
			}
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string IPAddress = txt_ServerIPAddress.Text.Trim();
            string UserAccount = txt_UserAccount.Text.Trim();
            string PassWd = txt_PassWd.Text.Trim();
			string CompanyCode = comboBox1.Text.Trim();
			if (IPAddress == "")
            {
                MessageBox.Show("请输入服务器IP地址！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_ServerIPAddress.Focus();
                return;
            }
            else if (UserAccount == "")
            {
                MessageBox.Show("请输入服务器数据库账户！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_UserAccount.Focus();
                return;
            }
            else if (PassWd == "")
            {
                MessageBox.Show("请输入服务器数据库账户密码！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_PassWd.Focus();
                return;
            }
            else
            {
				Program.ServerName = IPAddress;
				Program.UserName = UserAccount;
				Program.Password = PassWd;
                try
                {
                    MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
                    SQLCommunicationFunction.OpenSqlConn(PublicConn);
                    SQLCommunicationFunction.CloseSqlConn(PublicConn);
                    //写入信息

                    //写入服务器配置档案
                    FunctionPublicUse.inifile(OtherCompanyServerForm.SettingFileLocation);
                    FunctionPublicUse.WriteIniString(OtherCompanyServerForm.SettingFileLocation, "ServerSetting", "ServerIPAddress", IPAddress);
                    FunctionPublicUse.WriteIniString(OtherCompanyServerForm.SettingFileLocation, "ServerSetting", "ServerLoginAccount", UserAccount);
                    FunctionPublicUse.WriteIniString(OtherCompanyServerForm.SettingFileLocation, "ServerSetting", "ServerLoginPasswd", PassWd);
					FunctionPublicUse.WriteIniString(OtherCompanyServerForm.SettingFileLocation, "ServerSetting", "ServerCompanyCode", CompanyCode);

					//读取服务器配置档案
					Program.ServerName = FunctionPublicUse.ReadIniString(OtherCompanyServerForm.SettingFileLocation, "ServerSetting", "ServerIPAddress", "");
					Program.UserName = FunctionPublicUse.ReadIniString(OtherCompanyServerForm.SettingFileLocation, "ServerSetting", "ServerLoginAccount", "");
					Program.Password = FunctionPublicUse.ReadIniString(OtherCompanyServerForm.SettingFileLocation, "ServerSetting", "ServerLoginPasswd", "");

                    //检查服务器配置档案
                    PublicConn = SQLCommunicationFunction.BuildQueryConnection();
                    SQLCommunicationFunction.OpenSqlConn(PublicConn);
                    SQLCommunicationFunction.CloseSqlConn(PublicConn);
                    this.Close();

                }
                catch
                {
                    MessageBox.Show("服务器账号密码验证失败，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }
    }
}
