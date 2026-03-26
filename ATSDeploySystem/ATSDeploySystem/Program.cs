using ATSDeploySystem.SFCSService;
using ATSDeploySystem.V4;
using Dapper;
using MySql.Data.MySqlClient;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.UI;
using System.Windows.Forms;
using WNC.Equipment;
using static System.Net.WebRequestMethods;

namespace ATSDeploySystem
{
    public static class Program
    {
        public static string SFTPAddress = "222.92.97.67";
        public static string SFTPLoginUser = "ATS";
        public static string SFTPLoginPasswd = "MS1P7Qxk748P";
        public static string SFTPPort = "8022";
        public static bool BlakeDebug = false;

        public static Dictionary<string, int> OrgDic = new Dictionary<string, int> { { "BN1", 118 }, { "BN2", 119 }, { "NN1", 551 } };

        public static string LoginUser = "";
		public static string Permission = "";
        public static long workId = 0;

        public static string SettingIni = "D:\\SFCSSortingSystemIni\\Setting.ini";

        public static string FTPLoginUser = "NYC";
        public static string FTPLoginPasswd = "123456";
        public static string ServerName = System.Configuration.ConfigurationManager.AppSettings["ServerName"];
        public static string UserName = "root";
        public static string Password = System.Configuration.ConfigurationManager.AppSettings["Password"];
		public static string CompanyCode = System.Configuration.ConfigurationManager.AppSettings["CompanyCode"];
		public static string DatabaseName = "otherscompanyatsdeploy";
        public static string Area = "KS";
        public static string UserForm = string.Empty;
        public static LangType langType = LangType.zh_Hant;

        public static string SyncApiUrl = "http://172.26.100.101:9950/OthersCompanyAtsDeploy/";

        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            //定义服务器信息
            Area = System.Configuration.ConfigurationManager.AppSettings["Area"];
            Localization.DefaultLanguage = "繁體中文";
            if (Area == "VN")
            {
                Properties.Settings.Default["ATSDeploySystem_WoService_WO"] = "http://v2haproxy_vip.wneweb.com.tw:100/sfcs_webservice/WO.asmx";
                Properties.Settings.Default["ATSDeploySystem_WebserverGetWipData_WS_WIP"] = "http://10.159.100.51/WebService_ERP/WS_WIP.asmx";
                Properties.Settings.Default["ATSDeploySystem_PPIDMOTest_ATS"] = "http://v2haproxy_vip.wneweb.com.tw:100/sfcs_webservice/ATS.asmx";
				Properties.Settings.Default["ATSDeploySystem_SFCSService_CSFCSService"] = "http://v2haproxy_vip.wneweb.com.tw:9999/Services/SFCSService.svc/SFCS";
				Properties.Settings.Default["ATSDeploySystem_SpnService_SPN"] = "http://v2haproxy_vip.wneweb.com.tw:100/sfcs_webservice/SPN.asmx";
				Properties.Settings.Default["ATSDeploySystem_LabelService_Label"] = "http://v2haproxy_vip.wneweb.com.tw:100/sfcs_webservice/Label.asmx";
				Properties.Settings.Default.Save();
                langType = LangType.vi;
                SyncApiUrl = "http://10.169.100.130:9950/OthersCompanyAtsDeploy/";


            }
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
            //廠內 讀取app.config文件
            if (SafeMonitorBaseBLL.TestConnection(Program.ServerName, 3306, 1000)) 
            {
                ExternalLogin externalLogin=new ExternalLogin();
                externalLogin.ShowDialog();
                if (externalLogin.DialogResult == DialogResult.OK)
                {
                    Application.Run(new frmMain());
                }
                else
                {
                    return;
                }
            }
			else  //是外包商 讀取Setting文件
			{
                SafeMonitorBaseBLL.InitConfig();  //從配置文件中初始化參數
                ExternalLogin externalLogin = new ExternalLogin();
                externalLogin.ShowDialog();
                if (externalLogin.DialogResult == DialogResult.OK)
                {
                    Application.Run(new frmMain());
                }
                else
                {
                    return;
                }
            }

        }

        /// <summary>
        /// sql履歷
        /// </summary>
        /// <param name="Sql"></param>
        /// <param name="SqlParm"></param>
        /// <param name="Type"></param>
        public static void InsertTaskTodo(string Sql, object SqlParm, string Type, long GroupId = 0)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                sys_task_todo todo = new sys_task_todo();
                todo.Id = SnowFlakeId.Instance().Next();
                todo.SqlText = Sql;
                todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(SqlParm);
                todo.Type = Type;
                todo.OutCompany = Program.CompanyCode;
                todo.CreateBy = Program.LoginUser;
                todo.CreateTime = DateTime.Now;
                todo.GroupId = GroupId;
                string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime,GroupId) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime,@GroupId)";
                connection.Execute(todoSql, todo);
            }
        }

		public static void InsertErrorLog(string Keyword, string Control, string ErrorMsg)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				//sys_task_todo todo = new sys_task_todo();
				//todo.Id = SnowFlakeId.Instance().Next();
				//todo.SqlText = Sql;
				//todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(SqlParm);
				//todo.Type = Type;
				//todo.OutCompany = Program.CompanyCode;
				//todo.CreateBy = Program.LoginUser;
				//todo.CreateTime = DateTime.Now;
				//string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
				//connection.Execute(todoSql, todo);
			}
		}
	}
}
