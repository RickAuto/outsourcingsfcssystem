using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.DirectoryServices;
using System.Threading;
using MySql.Data.MySqlClient;
using MySql.Data.Types;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.IO;
using Dapper;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Sunny.UI;
using System.Reflection;

namespace ATSDeploySystem
{
    public partial class ExternalLogin : AntdUI.Window
    {

        public ExternalLogin()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            CheckVersionWithServer();
            this.txtUserName.Select();
            this.txtUserName.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUserName.Text;
            var password = txtPassword.Text;
            if (Program.CompanyCode == "NYC")
            {
                bool flag1 = TryAuthenticate("wneweb.com.cn", username, password);
                bool flag2 = TryAuthenticate("wneweb.com.tw", username, password);
                if (!flag1 && !flag2)
                {
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.Text = "用户名或者密码错误！";
                }
                else
                {
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        var sql = $"SELECT * FROM userpermission WHERE ID='{username}' and OutCompany='{Program.CompanyCode}'";
                        var userInfo = connection.Query<userpermission>(sql).FirstOrDefault();
                        if (userInfo != null)
                        {
                            Program.LoginUser = username;
                            Program.Permission = userInfo.Permission;
                            Program.UserForm = userInfo.UserForm;
                            AntdUI.Message.open(new AntdUI.Message.Config(this, "登錄成功！", AntdUI.TType.Success).SetEnableSound());
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.Text = "您的賬號沒有權限訪問！";
                        }
                    }
                }
            }
            else
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    var sql = $"SELECT * FROM userpermission WHERE ID='{username}' and PassWd='{password}' and OutCompany='{Program.CompanyCode}'";
                    var userInfo = connection.Query<userpermission>(sql).FirstOrDefault();
                    if (userInfo != null)
                    {
                        Program.LoginUser = username;
                        Program.Permission = userInfo.Permission;
                        Program.UserForm = userInfo.UserForm;
                        alert1.Icon = AntdUI.TType.Success;
                        alert1.Text = "登錄成功！";
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.Text = "您的賬號沒有權限訪問！";
                    }
                }
            }
        }
        private static bool TryAuthenticate(string domain, string userName, string password)
        {
            bool isLogin = false;
            try
            {
                DirectoryEntry entry = new DirectoryEntry(string.Format("LDAP://{0}", domain), userName, password);
                entry.RefreshCache();
                isLogin = true;
            }
            catch
            {
                isLogin = false;
            }
            return isLogin;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ExternalLogin_Activated(object sender, EventArgs e)
        {
            this.txtUserName.Focus();
        }

        private void CheckVersionWithServer()
        {
            try
            {
                string ver = Assembly.GetExecutingAssembly().GetName().Version.ToString();
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sql = "select count(1) from versioncheck where VersionNumber=@VersionNumber and VersionStatus='Approved'";
                    var hasValue = connection.ExecuteScalar<int>(sql, new { VersionNumber = ver });
                    if (hasValue == 0)
                    {
                        sql = "select * from versioncheck where  VersionStatus='Approved' order by Time desc";
                        var version = connection.Query<versioncheck>(sql).FirstOrDefault();
                        var r = AntdUI.Modal.open(new AntdUI.Modal.Config(this, "提示信息", "發現新版本！當前版本: " + ver + "，服務器版本: " + version.VersionNumber + ",請重新啟動程式！", AntdUI.TType.Success)
                        {
                            OnButtonStyle = (id, btn) =>
                            {
                                btn.BackExtend = "135, #6253E1, #04BEFE";
                            },
                            CancelText = null,
                            OkText = "關閉"
                        });
                        if (r == System.Windows.Forms.DialogResult.OK)
                        {
                            this.Close();
                        }

                    }

                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
