using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using MySql.Data.MySqlClient;
using System.IO;
using System.Collections;

using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using Dapper;
using slnWncReq.Models.DB;
using System.Net.Http;
using Newtonsoft.Json;
using MySql.Data.MySqlClient.Memcached;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using System.Security.Authentication;
using System.Text.RegularExpressions;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace ATSDeploySystem
{
    public partial class OtherCompanyServerForm : Form
    {
        public static string ServerIPCheckFileFolder = $"/OthersCompanyServerCheck/ServerIPCheckOutSource.txt";
        public static string SettingFileLocation = "D:\\SFCSSortingSystemIni\\Setting.ini";

        public static string OtherCompanyCode = "";

        public string token = string.Empty;

        HttpClientHandler handler = null;

		public OtherCompanyServerForm()
        {
            InitializeComponent();
		    handler = new HttpClientHandler() { UseCookies = false };//手动headers添加cookies.
		}

        private void OtherCompanyServerForm_Load(object sender, EventArgs e)
        {
            if (!Directory.Exists("D:\\SFCSSortingSystemIni"))
            {
                Directory.CreateDirectory("D:\\SFCSSortingSystemIni");
            }
            else if (File.Exists(SettingFileLocation))//存在配置档案，说明当前PC之前有设置过服务器相关信息
            {
                SQLCommunicationFunction.ServerName = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerIPAddress", "");
                SQLCommunicationFunction.UserName = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerLoginAccount", "");
                SQLCommunicationFunction.Password = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerLoginPasswd", "");
			}
			else
            {
            }

            try
            {
                MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
                SQLCommunicationFunction.OpenSqlConn(PublicConn);
                SQLCommunicationFunction.CloseSqlConn(PublicConn);
            }
            catch
            {
                ServerIPSetting ServerSettingForm = new ServerIPSetting();
                ServerSettingForm.ShowDialog();
                ServerSettingForm.Dispose();
                //检查外包商本地服务器是否连接成功
                try
                {
                    MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
                    SQLCommunicationFunction.OpenSqlConn(PublicConn);
                    SQLCommunicationFunction.CloseSqlConn(PublicConn);
                }
                catch
                {
                    MessageBox.Show("服务器设定异常，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

			OtherCompanyCode = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerCompanyCode", "");

			//检查是否可以连接SFTP
			sftpHelper sftp = new sftpHelper(Program.SFTPAddress, Program.SFTPLoginUser, Program.SFTPLoginPasswd, Program.SFTPPort);
            if (sftp.Connect())
            {
                sftp.Disconnect();
            }
            else
            {
                MessageBox.Show("NYC SFTP连接异常，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenServerFunction();
            //LocalDataBaseToServerDataBase();

        }
        private void ShowFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Show();
            HideFormToolStripMenuItem.Enabled = true;
            ShowFormToolStripMenuItem.Enabled = false;
        }

        private void HideFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            HideFormToolStripMenuItem.Enabled = false;
            ShowFormToolStripMenuItem.Enabled = true;
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void tsBtn_Min_Click(object sender, EventArgs e)
        {
            this.Hide();
            HideFormToolStripMenuItem.Enabled = false;
            ShowFormToolStripMenuItem.Enabled = true;
        }



        private void OpenServerFunction()
        {
            //獲取當前外包商名稱  IP識別
            #region #. 获取当前测试PC IP地址
            string LocalSFCSIPAddress = "";
            IPHostEntry Host;
            Host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in Host.AddressList)
            {
                if (ip.AddressFamily.ToString() == "InterNetwork")
                {
                    string TempLocalSFCSIPAddress = ip.ToString();
                    LocalSFCSIPAddress = TempLocalSFCSIPAddress;
                    break;
                }
            }
            FunctionPublicUse.WriteDailyLog("ServerWarninng", "LocalIP:"+ LocalSFCSIPAddress);
            sftpHelper sftp = new sftpHelper(Program.SFTPAddress, Program.SFTPLoginUser, Program.SFTPLoginPasswd, Program.SFTPPort);
            if (sftp.Connect())
            {
                if (!sftp.CheckFileExit(ServerIPCheckFileFolder))
                {
                    FunctionPublicUse.WriteDailyLog("ServerWarninng", "未查詢到外包商服務器識別IP文件");
                    sftp.Disconnect();
                    return;
                }
                else
                {
                    string SaveTempIPFileFolder = Directory.GetCurrentDirectory() + "\\ServerIPCheckOutSource.txt";
                    #region #.下载ATS  Approve 的版本
                    if (File.Exists(SaveTempIPFileFolder))
                        File.Delete(SaveTempIPFileFolder);
                    if (!sftp.Get(ServerIPCheckFileFolder, SaveTempIPFileFolder))
                    {
                        FunctionPublicUse.WriteDailyLog("ServerWarninng", "外包商服務器識別IP文件下載失敗");
                        sftp.Disconnect();
                        return;
                    }
                    else
                    {
                        string[] ReadVerFileAlllines = File.ReadAllLines(SaveTempIPFileFolder);
                        for (int i = 0; i < ReadVerFileAlllines.Length; i++)
                        {
                            FunctionPublicUse.WriteDailyLog("ServerWarninng", "ReadFileShow:" + ReadVerFileAlllines[i]);
                            if (ReadVerFileAlllines[i].Split(':')[1] == LocalSFCSIPAddress)
                            {
                                OtherCompanyCode = ReadVerFileAlllines[i].Split(':')[0];
                                FunctionPublicUse.WriteDailyLog("ServerWarninng", "OtherCompanyCode:"+ OtherCompanyCode);
                                break;
                            }
                            else
                            { }
                        }
                    }
                    #endregion
                }
            }
            #endregion


            //连接成功，相关进程开启
            //數據統計
            System.Windows.Forms.Timer getValueTimer = null;
            getValueTimer = new System.Windows.Forms.Timer();
            getValueTimer.Interval = 1000;
            getValueTimer.Tick += new EventHandler(getValueTimer1_Tick);
            getValueTimer.Enabled = true;

            //SFTP同生共灭机制，NYC Server自检外包商服务器是否已经开启
            System.Windows.Forms.Timer getValueTimer2 = null;
            getValueTimer2 = new System.Windows.Forms.Timer();
            getValueTimer2.Interval = 1000;
            getValueTimer2.Tick += new EventHandler(getValueTimer2_Tick);
            getValueTimer2.Enabled = true;


            //Server动态显示
            System.Windows.Forms.Timer getValueTimer3 = null;
            getValueTimer3 = new System.Windows.Forms.Timer();
            getValueTimer3.Interval = 1000;
            getValueTimer3.Tick += new EventHandler(getValueTimer3_Tick);
            getValueTimer3.Enabled = true;

            //同步HOLD 和Repair資料
			System.Windows.Forms.Timer getValueTimer4 = null;
			getValueTimer4 = new System.Windows.Forms.Timer();
			getValueTimer4.Interval = 1000;
			getValueTimer4.Tick += new EventHandler(getValueTimer4_Tick);
			getValueTimer4.Enabled = true;
		}

        private object getValueTimer1_Lock = new object();
        private int getValueTimer1_CountTime_Sorting = 0;
        private int getValueTimer1_SetCountTime_Sorting = 60 * 60;//一个小时统计一次
        private void getValueTimer1_Tick(object sender, EventArgs e)
        {
            lock (getValueTimer1_Lock)
            {
                try
                {
                    getValueTimer1_CountTime_Sorting++;
                    if (getValueTimer1_CountTime_Sorting == getValueTimer1_SetCountTime_Sorting)
                    {
                        getValueTimer1_CountTime_Sorting = 0;
                        SortingFunction();
                    }
                }
                catch (Exception Ex)
                {
                    string SendDebugMessage = "服務器更新報表數據異常,異常信息:" + Ex.ToString();
                    FunctionPublicUse.WriteDailyLog("ServerWarninng", SendDebugMessage);
                    return;
                }
            }
        }

        private void SortingFunction()
        {
            if (DateTime.Now.Hour < 5 || DateTime.Now.Hour > 22)//夜班时间段，NYC是不工作的，此时间段预留给NYC服务器清理SFTP预留文件
            {
                return;
            }
            //检查是否有建立Routing
            try
            {
                sftpHelper sftp = new sftpHelper(Program.SFTPAddress, Program.SFTPLoginUser, Program.SFTPLoginPasswd, Program.SFTPPort);
                if (sftp.Connect())
                {
                    #region #. Routing 统计
                    FunctionPublicUse.WriteDailyLog("ServerWarninng", "Routing 统计:");
                    string SFTPRoutingLocation = $"/IERoutingUpdate/";
                    ArrayList GetAllRoutingFileArray = sftp.GetFileList(SFTPRoutingLocation, ".txt");
                    if (GetAllRoutingFileArray.Count > 0)//有上传的Routing料号信息
                    {
                        using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                        {
                            connection.Open();
                            for (int GetFileItem = 0; GetFileItem < GetAllRoutingFileArray.Count; GetFileItem++)
                            {
                                string SFTPFileLocation = SFTPRoutingLocation + GetAllRoutingFileArray[GetFileItem];
                                string SaveLocalFileLocation = Directory.GetCurrentDirectory() + "/" + GetAllRoutingFileArray[GetFileItem];
                                if (!sftp.Get(SFTPFileLocation, SaveLocalFileLocation))
                                {
                                    string ShowErrorMessage = "服务器下载Routing失败，当前下载文件:" + SFTPFileLocation;
                                    FunctionPublicUse.WriteDailyLog("ServerWarninng", ShowErrorMessage);
                                    sftp.Disconnect();
                                    return;
                                }
                                else//文件下载成功，上传服务器
                                {
                                    string[] ReadStationFileAlllines = File.ReadAllLines(SaveLocalFileLocation);
                                    if (ReadStationFileAlllines.Length >= 1)
                                    {
                                        if (!ReadStationFileAlllines[0].Contains(","))
                                        {
                                            string ShowErrorMessage = "服务器下载Routing文档格式异常，当前下载文件:" + SFTPFileLocation + "   ReadFirstLine:" + ReadStationFileAlllines[0];
                                            FunctionPublicUse.WriteDailyLog("ServerWarninng", ShowErrorMessage);
                                        }
                                        else
                                        {
                                            string UpdateModel = ReadStationFileAlllines[0].Split(',')[1];
                                            string UpdatePN = ReadStationFileAlllines[0].Split(',')[2];
                                            string UpdateVer = ReadStationFileAlllines[0].Split(',')[3];

                                            //检查当前版本是否已经上传服务器，若上传则不再更新
                                            // MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                                            string CheckDataExitString = string.Format("select count(1) as count from {0} where Model='{1}' and PN='{2}' and TerminalNo='{3}' and TerminalStatus='{4}'", SQLTableList.TableOthersCompanyPNRouting, UpdateModel, UpdatePN, UpdateVer, "Approved");
                                            if (SQLCommunicationFunction.CheckTableExit(CheckDataExitString))
                                            {
                                                continue;
                                            }
                                            else
                                            {
                                                MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                                                string UpdateString = string.Format("update {0} set TerminalStatus='Frozen' where model='{1}' and PN='{2}' and TerminalStatus='Approved'", SQLTableList.TableOthersCompanyPNRouting, UpdateModel, UpdatePN);
                                                connection.Execute(UpdateString);

                                                for (int ReadLineItem = 0; ReadLineItem < ReadStationFileAlllines.Length; ReadLineItem++)
                                                {
                                                    string StationNo = ReadStationFileAlllines[ReadLineItem].Split(',')[4];
                                                    string StationStyle = ReadStationFileAlllines[ReadLineItem].Split(',')[5];
                                                    string StationName = ReadStationFileAlllines[ReadLineItem].Split(',')[6];
                                                    string Instring = string.Format("insert into {0} (TerminalNo,TerminalStatus,Model,PN,StationNo,StationName,StationStyle) value ('{1}','{2}','{3}','{4}','{5}','{6}','{7}')", SQLTableList.TableOthersCompanyPNRouting, UpdateVer, "Approved", UpdateModel, UpdatePN, StationNo, StationName, StationStyle);
                                                    connection.Execute(Instring);
                                                }
                                            }
                                        }
                                    }
                                    else//空文档，继续下一个Routing
                                    {
                                        string ShowErrorMessage = "服务器下载Routing文档格式异常，当前下载文件:" + SFTPFileLocation + "。文档为空文档";
                                        FunctionPublicUse.WriteDailyLog("ServerWarninng", ShowErrorMessage);
                                    }
                                    if (File.Exists(SaveLocalFileLocation))
                                        File.Delete(SaveLocalFileLocation);
                                }
                                string ShowDailyReportMessage = "Routing更新成功:" + SFTPFileLocation;
                                FunctionPublicUse.WriteDailyLog("DailyReport", ShowDailyReportMessage);
                            }
                        }
                    }
                    else//没有上传的Routing文档
                    {
                    }
                    #endregion

                    #region #. LR PPID 上传
                    FunctionPublicUse.WriteDailyLog("ServerWarninng", "Routing 统计:");
                    string SFTPPIDSortingLocation = $"/LRMOUpdate/" + OtherCompanyCode + "/";
                    ArrayList GetAllPPIDSortingFileArray = sftp.GetFileList(SFTPPIDSortingLocation, ".txt");
                    if (GetAllPPIDSortingFileArray.Count > 0)//有上传的Routing料号信息
                    {
                        using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                        {
                            connection.Open();
                            var tran = connection.BeginTransaction();
                            try
                            {
                                for (int GetFileItem = 0; GetFileItem < GetAllPPIDSortingFileArray.Count; GetFileItem++)
                                {
                                    string SFTPFileLocation = SFTPPIDSortingLocation + GetAllPPIDSortingFileArray[GetFileItem];
                                    string SaveLocalFileLocation = Directory.GetCurrentDirectory() + "/" + GetAllPPIDSortingFileArray[GetFileItem];
                                    if (!sftp.Get(SFTPFileLocation, SaveLocalFileLocation))
                                    {
                                        string ShowErrorMessage = "服务器下载工单信息失败，当前下载文件:" + SFTPFileLocation;
                                        FunctionPublicUse.WriteDailyLog("ServerWarninng", ShowErrorMessage);
                                        sftp.Disconnect();
                                        return;
                                    }
                                    else//文件下载成功，上传服务器
                                    {
                                        string[] ReadStationFileAlllines = File.ReadAllLines(SaveLocalFileLocation);
                                        if (ReadStationFileAlllines.Length >= 1)
                                        {
                                            if (!ReadStationFileAlllines[0].Contains(","))
                                            {
                                                string ShowErrorMessage = "服务器下载工单信息文档格式异常，当前下载文件:" + SFTPFileLocation + "   ReadFirstLine:" + ReadStationFileAlllines[0];
                                                FunctionPublicUse.WriteDailyLog("ServerWarninng", ShowErrorMessage);
                                            }
                                            else
                                            {
                                                string UpdateMO = ReadStationFileAlllines[0].Split(',')[0];
                                                string UpdateModel = ReadStationFileAlllines[0].Split(',')[1];
                                                string UpdatePN = ReadStationFileAlllines[0].Split(',')[2];
                                                string UpdateMOqty = ReadStationFileAlllines[0].Split(',')[3];
                                                string UpdateTime = ReadStationFileAlllines[0].Split(',')[4];
                                                //检查当前数据库书否已经上传此工单

                                                var CheckResultCount = connection.ExecuteScalar<int>("select count(1) as count from otherscompanysfcssorting where MO=@MO", new { MO = UpdateMO }, tran);
                                                if (CheckResultCount > 0)//已经上传了,判斷是否有使用，沒有使用直接全部覆蓋
                                                {
                                                    var ct = connection.ExecuteScalar<int>("select count(1) from otherscompanyatstestdetails where MO=@MO", new { MO = UpdateMO }, tran);
                                                    if (ct > 0)
                                                    {
                                                        FunctionPublicUse.WriteDailyLog("ServerWarninng", UpdateMO + "已經存在過站記錄無法同步");
														sftp.Delete(SFTPPIDSortingLocation + GetAllPPIDSortingFileArray[GetFileItem].ToString());

														continue;
                                                    }
                                                }
                                                connection.Execute("delete from otherscompanysfcssorting where MO=@MO", new { MO = UpdateMO }, tran);
                                                for (int ReadLineItem = 1; ReadLineItem < ReadStationFileAlllines.Length; ReadLineItem++)
                                                {
                                                    string UpdatePPID = ReadStationFileAlllines[ReadLineItem];
                                                    otherscompanysfcssorting otherscompanysfcssorting = new otherscompanysfcssorting();
                                                    otherscompanysfcssorting.OutCompanyCode = OtherCompanyCode;
                                                    otherscompanysfcssorting.MO = UpdateMO;
                                                    otherscompanysfcssorting.Model = UpdateModel;
                                                    otherscompanysfcssorting.PN = UpdatePN;
                                                    otherscompanysfcssorting.Moqty = Convert.ToInt32(UpdateMOqty);
                                                    otherscompanysfcssorting.MOUpdateTime = UpdateTime;
                                                    otherscompanysfcssorting.PPID = UpdatePPID;
                                                    connection.Execute("insert into otherscompanysfcssorting (OutCompanyCode,MO,Model,PN,Moqty,MOUpdateTime,PPID) values (@OutCompanyCode,@MO,@Model,@PN,@Moqty,@MOUpdateTime,@PPID)", otherscompanysfcssorting, tran);
                                                }
                                                string ShowDailyReportMessage = "PPID更新成功:" + SFTPFileLocation;
                                                FunctionPublicUse.WriteDailyLog("DailyReport", ShowDailyReportMessage);

                                                if (sftp.CheckFileExit(SFTPPIDSortingLocation + "BAK/" + GetAllPPIDSortingFileArray[GetFileItem].ToString()))
                                                {
                                                    sftp.Delete(SFTPPIDSortingLocation + "BAK/" + GetAllPPIDSortingFileArray[GetFileItem].ToString());
												}
												sftp.Move(SFTPPIDSortingLocation + GetAllPPIDSortingFileArray[GetFileItem].ToString(), SFTPPIDSortingLocation + "BAK/" + GetAllPPIDSortingFileArray[GetFileItem].ToString());
											}
										}
                                        else//空文档，继续下一个Routing
                                        {
                                            string ShowErrorMessage = "服务器下载Routing文档格式异常，当前下载文件:" + SFTPFileLocation + "。文档为空文档";
                                            FunctionPublicUse.WriteDailyLog("ServerWarninng", ShowErrorMessage);
                                        }
                                        if (File.Exists(SaveLocalFileLocation))
                                            File.Delete(SaveLocalFileLocation);
                                    }
                                }
                                tran.Commit();
                            }
                            catch(Exception ex)
                            {
                                string exString ="Dapper執行異常："+ ex.ToString();
								FunctionPublicUse.WriteDailyLog("ServerWarninng", exString);
								tran.Rollback();
                            }
                        }
                    }
                    else//没有上传的Routing文档
                    {
                    }
                    #endregion

                    sftp.Disconnect();
                }
                else
                {
                    string ShowErrorMessage = "服务器连接SFTP异常，请确认网络是否异常";
                    FunctionPublicUse.WriteDailyLog("ServerWarninng", ShowErrorMessage);
                    sftp.Disconnect();
                    return;
                }
                sftp.Dispose();
            }
            catch (Exception Ex)
            {
                string ShowErrorMessage = "服务器Sorting异常，异常信息:" + Ex.ToString();
                FunctionPublicUse.WriteDailyLog("ServerWarninng", ShowErrorMessage);
            }
        }


        private object getValueTimer2_Lock = new object();
        private int getValueTimer2_CountTime_Sorting = 0;
        private int getValueTimer2_SetCountTime_Sorting =60*10;
        private void getValueTimer2_Tick(object sender, EventArgs e)
        {
            lock (getValueTimer2_Lock)
            {
                try
                {
                    getValueTimer2_CountTime_Sorting++;
                    if (getValueTimer2_CountTime_Sorting == getValueTimer2_SetCountTime_Sorting)
                    {
                        getValueTimer2_CountTime_Sorting = 0;
                        NYCServerCheckFunction();
                    }
                }
                catch (Exception Ex)
                {
                    string SendDebugMessage = "服務器更新報表數據異常,異常信息:" + Ex.ToString();
                    FunctionPublicUse.WriteDailyLog("ServerWarninng", SendDebugMessage);
                    return;
                }
            }
        }

        private void NYCServerCheckFunction()//每10min向服務器更新一次服務器時間數據
        {
            sftpHelper sftp = new sftpHelper(Program.SFTPAddress, Program.SFTPLoginUser, Program.SFTPLoginPasswd, Program.SFTPPort);
            if (sftp.Connect())
            {
                string NYCServerCheckFile = Directory.GetCurrentDirectory() + $"\\{OtherCompanyCode}_CheckFile.txt";
                if (File.Exists(NYCServerCheckFile))
                {
                    File.Delete(NYCServerCheckFile);
                }
                if (!File.Exists(NYCServerCheckFile))
                {
                    StreamWriter myFile;
                    myFile = File.AppendText(NYCServerCheckFile);
                    myFile.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    myFile.Close();
                }

                //上传文档清单文件
                sftp.Put(NYCServerCheckFile, $"OthersCompanyServerCheck/{OtherCompanyCode}_CheckFile.txt");
                if (!sftp.CheckFileExit($"OthersCompanyServerCheck/{OtherCompanyCode}_CheckFile.txt"))
                {
                    MessageBox.Show("自动部署上传程序失败，请确认网络是否异常", "错误提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    sftp.Disconnect();
                    return;
                }
                sftp.Disconnect();

                if (File.Exists(NYCServerCheckFile))
                    File.Delete(NYCServerCheckFile);
            }
            sftp.Dispose();
        }

        private object getValueTimer3_Lock = new object();
        private int getValueTimer3_CountTime_Sorting = 0;
        private int getValueTimer3_SetCountTime_Sorting = 60 * 10;//一个小时统计一次
        private bool CheckColor = false;
        private void getValueTimer3_Tick(object sender, EventArgs e)
        {
            lock (getValueTimer3_Lock)
            {
                try
                {
                    if (CheckColor)
                    {
                        CheckColor = !CheckColor;
                        label1.BackColor = Color.Red;
                    }
                    else
                    {
                        CheckColor = !CheckColor;
                        label1.BackColor = Color.Yellow;
                    }
                    getValueTimer3_CountTime_Sorting++;
                    if (getValueTimer3_CountTime_Sorting == getValueTimer3_SetCountTime_Sorting)
                    {
                        getValueTimer3_CountTime_Sorting = 0;
                        LocalFtpToServerFtp();
                    }
                }
                catch (Exception Ex)
                {
                    string SendDebugMessage = "服務器更新報表數據異常,異常信息:" + Ex.ToString();
                    FunctionPublicUse.WriteDailyLog("ServerWarninng", SendDebugMessage);
                    return;
                }
            }
        }
        private void LocalFtpToServerFtp()
        {
            sftpHelper sftp = new sftpHelper(Program.SFTPAddress, Program.SFTPLoginUser, Program.SFTPLoginPasswd, Program.SFTPPort);
            if (sftp.Connect())
            {
                string FilePath = FunctionPublicUse.ReadIniString(SettingFileLocation, "FtpFile", "FilePath", "");
                DirectoryInfo root =new DirectoryInfo(FilePath);
                FileInfo[] files =root.GetFiles();
				foreach (var item in files)
                {
					if (!sftp.CheckFileExit("/SFCS_Back/" + item.Name))
                    {
                        sftp.Put(item.FullName, "/SFCS_Back/" + item.Name);
                    }
                    if (!Directory.Exists(@"C:\SFCS_Back\bak"))
                    { Directory.CreateDirectory(@"C:\SFCS_Back\bak"); }
                    if (!File.Exists(@"C:\SFCS_Back\bak\" + item.Name))
                    {
                        File.Move(item.FullName, @"C:\SFCS_Back\bak\" + item.Name);
                    }
                    if (File.Exists(item.FullName))
                    {
                        File.Delete(item.FullName);
                    }
                }

                FilePath = FunctionPublicUse.ReadIniString(SettingFileLocation, "FtpFile", "FilePath", "");
                string pathCHild = FilePath.Replace("SFCS_BAK", "Packing");
				if (Directory.Exists(pathCHild))
                {
                    root = new DirectoryInfo(pathCHild);
                    FileInfo[] arrPacking = root.GetFiles();
                    foreach (var item in arrPacking)
                    {
                        if (!sftp.CheckFileExit("/SFCS_Back/" + item.Name))
                        {
                            sftp.Put(item.FullName, "/SFCS_Back/" + item.Name);
                        }
                        if (!Directory.Exists(@"C:\SFCS_Back\bak"))
                        { Directory.CreateDirectory(@"C:\SFCS_Back\bak"); }
                        if (!File.Exists(@"C:\SFCS_Back\bak\" + item.Name))
                        {
                            File.Move(item.FullName, @"C:\SFCS_Back\bak\" + item.Name);
                        }
                        if (File.Exists(item.FullName))
                        {
                            File.Delete(item.FullName);
                        }
                    }
                }
            }
            sftp.Dispose();
        }


		private object getValueTimer4_Lock = new object();
		private int getValueTimer4_CountTime_Sorting = 0;
		private int getValueTimer4_SetCountTime_Sorting = 60 * 30;  //半小時執行一次
		private void getValueTimer4_Tick(object sender, EventArgs e)
        {
            getValueTimer4_CountTime_Sorting++;
            if (getValueTimer4_CountTime_Sorting == getValueTimer4_SetCountTime_Sorting)
            {
                getValueTimer4_CountTime_Sorting = 0;
                LocalDataBaseToServerDataBase();
            }
		}

        private string url = "https://cnwncweb.wnc.com.cn:19001";
        //private string url = "http://localhost:19001";

        private void LocalDataBaseToServerDataBase()
        {
            if (SafeMonitorBaseBLL.TestConnection("cnwncweb.wnc.com.cn", 19001, 1000))
            {
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => { return true; };
                List<otherscompany_hold_record> listHoldRecord = null;
                List<otherscompany_repair_record> listRepairRecord = null;
                List<otherscompanyatstestdetails> listAtsDetail = null;
                List<userpermission> listUserPermission = null;

                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    listHoldRecord = connection.Query<otherscompany_hold_record>("select * from otherscompany_hold_record where IsSync='0' and Status='Closed'").ToList();
                    listRepairRecord = connection.Query<otherscompany_repair_record>("select * from otherscompany_repair_record where IsSync='0' and STATUS!='Open'").ToList();
                    listAtsDetail = connection.Query<otherscompanyatstestdetails>("select * from otherscompanyatstestdetails where IsSync='0' limit 999").ToList();
                    listUserPermission = connection.Query<userpermission>("select * from userpermission where IsSync='0'").ToList();
                    if (listHoldRecord.Count() > 0 || listRepairRecord.Count() > 0 || listAtsDetail.Count() > 0 || listUserPermission.Count() > 0 || string.IsNullOrEmpty(token))
                    {
                        string jsonContent = "{\"UserName\":\"HXH\", \"Password\":\"L1OdWtZf\"}";
                        var responseBody = HttpPost($"{url}/WncNqxUser/OtherCompanyLogin", jsonContent);
                        var jsonResult = JsonConvert.DeserializeObject<dynamic>(responseBody);
                        token = jsonResult.data.token;
                    }
                    try
                    {
                        if (listHoldRecord.Count() > 0)
                        {
                            listHoldRecord.ForEach(p => p.OutCompany = OtherCompanyCode);
                            if (!string.IsNullOrEmpty(token))
                            {
                                //Hold 記錄上傳中間庫
                                string jsonContent = JsonConvert.SerializeObject(listHoldRecord);
                                string responseBody = HttpPost($"{url}/OthersCompany/SyncHoldRecord", jsonContent, token);
                                var response = JsonConvert.DeserializeObject<dynamic>(responseBody);
                                if (response.code == 200)
                                {
                                    foreach (var holdRecord in listHoldRecord)
                                    {
                                        holdRecord.IsSync = true;
                                        connection.Execute("update otherscompany_hold_record set IsSync=@IsSync where Id=@Id", holdRecord);
                                    }
                                }

                            }
                        }
                        if (listRepairRecord.Count() > 0)
                        {
                            listRepairRecord.ForEach(p => p.OutCompany = OtherCompanyCode);
                            if (!string.IsNullOrEmpty(token))
                            {
                                //Repair 記錄上傳中間庫
                                string jsonContent = JsonConvert.SerializeObject(listRepairRecord);
                                string responseBody = HttpPost($"{url}/OthersCompany/SyncRepairRecord", jsonContent, token);
                                var response = JsonConvert.DeserializeObject<dynamic>(responseBody);
                                if (response.code == 200)
                                {
                                    foreach (var repairRecord in listRepairRecord)
                                    {
                                        repairRecord.IsSync = true;
                                        connection.Execute("update otherscompany_repair_record set IsSync=@IsSync where Id=@Id", repairRecord);
                                    }
                                }
                            }
                        }
                        if (listAtsDetail.Count() > 0)
                        {
                            listAtsDetail.ForEach(p => p.OutCompanyCode = OtherCompanyCode);
                            if (!string.IsNullOrEmpty(token))
                            {
                                string jsonContent = JsonConvert.SerializeObject(listAtsDetail);
                                string responseBody = HttpPost($"{url}/OthersCompany/SyncAtsTestDetails", jsonContent, token);
                                var response = JsonConvert.DeserializeObject<dynamic>(responseBody);
                                if (response.code == 200)
                                {
                                    foreach (var atsTestDetail in listAtsDetail)
                                    {
                                        atsTestDetail.IsSync = true;
                                        connection.Execute("update otherscompanyatstestdetails set IsSync=@IsSync where No=@No", atsTestDetail);
                                    }
                                }
                            }
                        }
                        if (listUserPermission.Count() > 0)
                        {
                            listUserPermission.ForEach(p => p.OutCompany = OtherCompanyCode);
                            if (!string.IsNullOrEmpty(token))
                            {
                                string jsonContent = JsonConvert.SerializeObject(listUserPermission);
                                string responseBody = HttpPost($"{url}/OthersCompany/SyncUserPermission", jsonContent, token);
                                var response = JsonConvert.DeserializeObject<dynamic>(responseBody);
                                if (response.code == 200)
                                {
                                    foreach (var userPermission in listUserPermission)
                                    {
                                        userPermission.IsSync = true;
                                        connection.Execute("update userpermission set IsSync=@IsSync where No=@No", userPermission);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex) 
                    {
                        FunctionPublicUse.WriteDailyLog("ServerWarninng", ex.ToString());
                        token = string.Empty;
                    }
                }
            }
		}
		private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SortingFunction();
            NYCServerCheckFunction();
            LocalFtpToServerFtp();
            LocalDataBaseToServerDataBase();

			MessageBox.Show("success");
        }

        public string HttpPost(string url, string body, string token = "")
        {
            try
            {
                Encoding encoding = Encoding.UTF8;
                string jsonText = string.Empty;
                string dataText1 = string.Empty;
                if (string.IsNullOrEmpty(url.Trim()))
                {
                    return "";
                }
                //接收证书进行身份验证
                ServicePointManager.ServerCertificateValidationCallback =
                    new System.Net.Security.RemoteCertificateValidationCallback(CheckValidationResult);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.Accept = "text/plain, */*; q=0.01";
                request.ContentType = "application/json;charset=utf-8";
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Add("Authorization", $"Bearer {token}");
                }
                byte[] buffer = encoding.GetBytes(body);
                request.ContentLength = buffer.Length;
                request.GetRequestStream().Write(buffer, 0, buffer.Length);
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    jsonText = reader.ReadToEnd();
                    dataText1 = Regex.Replace(jsonText, @"\\", "");
                }
                return dataText1;
            }
            catch(Exception ex)
            {
                MessageBox.Show("錯誤地址為：" + url);
                throw ex;
            }
        }

		public bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
		{
			//直接确认，否则打不开
			return true;
		}

	}
}
