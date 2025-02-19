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

/// <summary>
/// 2020/1/12 V1.0.0.1 :
///     1:自動機送驗系統卡控數量，超出產出無法送驗
///     2:12X庫存超期增加截至時間，超出截至時間報警庫存超期
///     3:每日報表增加錫絲在使用管控
///     4:插單bug維護，增加自動機信息
///  6/4:數據庫拆分 ATP自動機與前加工自動機拆分為兩個數據庫
/// </summary>
namespace ATSDeploySystem
{
    public partial class LoginForm : Form
    {

        public string LoginUserForm = "";//    检查登陆验证的用户界面

        public static string LoginUserPermission = "";//


        //檢查程序是否有更新
        private System.Windows.Forms.Timer getValueTimer = null;
        private bool bGo = true;
        private int nCountTime = 0;
        private int SetCountTime = 10;
        public static string MainForm = "C";
        private static string _sUserID = "";
        public static string UserName
        {
            get { return _sUserID; }
            set { _sUserID = value; }
        }




        public LoginForm()
        {
            InitializeComponent();
        }

        private void LDSAutoMachineATS_Load(object sender, EventArgs e)
        {
            string NowUserVersion = "";
            if (!CheckVersion(Program.Version, ref NowUserVersion))
            {
                DialogResult AAA = MessageBox.Show("當前版本不是最新版本，無法啓用，請下載最新版本使用!!!", "警告！！！", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }


        public static bool CheckVersion(string InputVersion, ref string ReturnVersion)
        {
            if (Program.BlakeDebug)
                return true;
            bool returnResult = false;
            MySqlConnection RemindSpanSQL = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(RemindSpanSQL);
            string SQLCheckTableExitString = string.Format("select count(0) as count from {0} where versionstatus=\'Approved\' and VersionNumber='{1}'", SQLTableList.TableVersionCheck, InputVersion);
            MySqlCommand SQLCheckTableExitCMD = new MySqlCommand(SQLCheckTableExitString, RemindSpanSQL);
            MySqlDataReader SQLCheckTableExitDataReader = SQLCheckTableExitCMD.ExecuteReader();
            SQLCheckTableExitDataReader.Read();
            if (SQLCheckTableExitDataReader.GetDouble("count") == 1)
            {
                returnResult = true;
            }
            else
            {
                returnResult = false;
            }
            SQLCommunicationFunction.CloseSqlConn(RemindSpanSQL);
            SQLCheckTableExitCMD.Dispose();
            SQLCheckTableExitDataReader.Close();
            return returnResult;
        }

        private void Warehouse10S_Click(object sender, EventArgs e)
        {
            string CheckAdmin = "";
            bool b1 = TryAuthenticate("wneweb.com.cn", LoginCount.Text.Trim(), LoginPasswd.Text.Trim());
            bool b2 = TryAuthenticate("wneweb.com.tw", LoginCount.Text.Trim(), LoginPasswd.Text.Trim());
            bool b3 = CheckPassWd(LoginCount.Text.Trim(), LoginUserForm, ref CheckAdmin);
            _sUserID = LoginCount.Text.Trim();

            //Program.Version = "/" + cobCompany.SelectedItem.ToString();
            if (cobCompany.SelectedItem.ToString() == "HXH")
            {
                Program.Version = "";
            }

            if (Program.BlakeDebug)
            {
                Program.Version = "";
                b1 = true;
                b3 = true;
                CheckAdmin = "Admin";
                _sUserID = "18050060";
            }

            if (!(b1 || b2))//没有邮箱账号密码
            {
                MessageBox.Show("認證錯誤！！！", "错误提示！", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoginPasswd.Clear();
                LoginPasswd.Focus();
                return;
            }
            else if (b3)
            {
                if (LoginUserForm == "Routing创建")
                {
                    RoutingCreateForm FormShow = new RoutingCreateForm();
                    FormShow.LoginAccount = _sUserID;
                    FormShow.CheckAdimn = CheckAdmin;
                    this.Hide();
                    FormShow.Show();
                    this.Close();
                }
                else if (LoginUserForm == "LR工单上传")
                {
                    LRMOUpdateForm FormShow = new LRMOUpdateForm();
                    FormShow.LoginAccount = _sUserID;
                    FormShow.CheckAdimn = CheckAdmin;
                    this.Hide();
                    FormShow.Show();
                    this.Close();
                }
                else if (LoginUserForm == "ATS自动部署")
                {
                    ATSDeployForm FormShow = new ATSDeployForm();
                    FormShow.LoginAccount = _sUserID;
                    FormShow.CheckAdimn = CheckAdmin;
                    this.Hide();
                    FormShow.Show();
                    this.Close();
                }
                else { }
            }
            else
            {
                MessageBox.Show("当前账户无登陆权限，请确认！！！", "错误提示！", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoginPasswd.Clear();
                LoginPasswd.Focus();
                return;
            }
        }


        #region #. 登陸函數        
        public static bool CheckPassWd(string LogName, string LoginUserForm, ref string CheckAdmin)
        {
            bool ResultReturn = false;
            MySqlConnection SQLMenuSelect = SQLCommunicationFunction.BuildQueryConnection();
            SQLMenuSelect.Open();
            string SQLMenuSelectString = string.Format("select * from {0} where ID='{1}' and UserForm='{2}'", SQLTableList.SQLTableUserPermission, LogName, LoginUserForm);
            MySqlCommand SQLMenuSelectCMD = new MySqlCommand(SQLMenuSelectString, SQLMenuSelect);
            MySqlDataReader SQLMenuSelectDataReader = SQLMenuSelectCMD.ExecuteReader();
            if (SQLMenuSelectDataReader.Read())
            {
                ResultReturn = true;
                CheckAdmin = SQLMenuSelectDataReader.GetString("Permission");
            }
            SQLMenuSelectDataReader.Close();
            SQLMenuSelectCMD.Cancel();
            SQLMenuSelectCMD.Dispose();
            SQLMenuSelect.Close();
            return ResultReturn;
        }

        public static bool CheckPassWd(string LogName, ref string CheckAdmin)
        {
            bool ResultReturn = false;
            MySqlConnection SQLMenuSelect = SQLCommunicationFunction.BuildQueryConnection();
            SQLMenuSelect.Open();
            string SQLMenuSelectString = string.Format("select * from {0} where ID='{1}' ", SQLTableList.SQLTableUserPermission, LogName);
            MySqlCommand SQLMenuSelectCMD = new MySqlCommand(SQLMenuSelectString, SQLMenuSelect);
            MySqlDataReader SQLMenuSelectDataReader = SQLMenuSelectCMD.ExecuteReader();
            if (SQLMenuSelectDataReader.Read())
            {
                ResultReturn = true;
                CheckAdmin = SQLMenuSelectDataReader.GetString("Permission");
            }
            SQLMenuSelectDataReader.Close();
            SQLMenuSelectCMD.Cancel();
            SQLMenuSelectCMD.Dispose();
            SQLMenuSelect.Close();
            return ResultReturn;
        }


        public static bool TryAuthenticate(string domain, string userName, string password)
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
        #endregion

        #region #. 登陸函數 //MenuSelect(string LoginName)
        /// <summary>
        /// 登陸函數
        /// </summary>
        /// <param name="LoginName">用戶賬號</param>
        /// <returns> 反饋權限等級</returns>    
        #endregion

        private void LoginPasswd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                Warehouse10S_Click(null, null);
            }
        }

        private void LoginCount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                LoginPasswd.Focus();
            }
        }


    }
}
