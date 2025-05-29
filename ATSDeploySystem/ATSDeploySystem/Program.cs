using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem
{
    static class Program
    {
        //public static string SFTPAddress = "sftp.wnc.com.cn";
        public static string SFTPAddress = "222.92.97.67";
        public static string SFTPLoginUser = "ATS";
        //public static string SFTPLoginPasswd = "23qj7bLn";
        public static string SFTPLoginPasswd = "MS1P7Qxk748P";
        public static string SFTPPort = "8022";
        public static bool BlakeDebug = false;
		public static Dictionary<string, int> OrgDic = new Dictionary<string, int> { { "BN1", 118 }, { "BN2", 119 } };

		public static string Version = "V3.00.00.05";
		public static string LoginUser = "";
        public static bool IsWaiBao = false;
		public static string CompanyCode = string.Empty;
		/// <summary>
		/// 應用程式的主要進入點。
		/// </summary>
		[STAThread]
        static void Main()
        {
            bool IsSever = false;
            
            //定义服务器信息
            SQLCommunicationFunction.ServerName = "172.26.100.103";
            if (BlakeDebug)
                SQLCommunicationFunction.DatabaseName = "otherscompanyatsdeploy_debug";
            else
                SQLCommunicationFunction.DatabaseName = "otherscompanyatsdeploy";
            SQLCommunicationFunction.UserName = "root";
            SQLCommunicationFunction.Password = "18050060";

            //初始化所有SQL表格信息
            SQLTableList.SQLTableUserPermission = "UserPermission";
            SQLTableList.TableVersionCheck = "versioncheck";
            SQLTableList.TableATSPNDetails = "atspndetails";
            SQLTableList.TablePNRoutingDetails = "pnroutingdetails";
            SQLTableList.TableOthersCompanyPNRouting = "otherscompanypnrouting";//料号制程
            SQLTableList.TableOthersCompanySFCSSorting = "otherscompanysfcssorting";//PPID打印明细
            SQLTableList.TableOthersCompanyCartonIDTracking = "otherscompanycartonidtracking";//箱号追踪汇总表
            SQLTableList.TableOthersCompanyATSTestResults = "otherscompanyatstestdetails";//箱号 与SN 对应关系


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (IsSever)
            {
                Application.Run(new OtherCompanyServerForm());
            }
            else
            {
                if (SafeMonitorBaseBLL.TestConnection(SQLCommunicationFunction.ServerName, 3306, 1000)) //判斷是否為外包商
                {
                    Application.Run(new MainForm());
                }
                else
                {
                    IsWaiBao = true;
                    SafeMonitorBaseBLL.InitConfig();  //從配置文件中初始化參數
                    ExternalLogin externalLogin = new ExternalLogin();
                    externalLogin.ShowDialog();
                    if (externalLogin.DialogResult == DialogResult.OK)
                    {
                        Application.Run(new MainForm());
                    }
                    else
                    {
                        return;
                    }
                }
            }
        }
    }
}
