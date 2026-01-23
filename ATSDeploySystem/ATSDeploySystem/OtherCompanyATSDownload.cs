using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using Dapper;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;


namespace ATSDeploySystem
{
    public partial class OtherCompanyATSDownload : Form
    {
        string SettingFileLocation = "D:\\SFCSSortingSystemIni\\Setting.ini";

		private warningdetailssettingtable ftpItem = new warningdetailssettingtable();

		public OtherCompanyATSDownload()
        {
            InitializeComponent();
        }

        private void OtherCompanyATSDownload_Load(object sender, EventArgs e)
        {
			Program.ServerName = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerIPAddress", "");
			Program.UserName = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerLoginAccount", "");
			Program.Password = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerLoginPasswd", "");
			comboBox1.Text = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerCompanyCode", "");


			using (var con = SQLCommunicationFunction.BuildQueryConnection())
			{
				var strValue = con.Query<string>("select WarningValueSet from warningdetailssettingtable where FormControl='LoginForm' and WarningItem='OutCompany'").FirstOrDefault();
				comboBox1.DataSource = strValue.Split(',');
			}
			comboBox1.Text = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerCompanyCode", "");

            btn_SearchRouting.Enabled = true;
            InitialModelItems();

			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = $"select * from warningdetailssettingtable where FormControl='FtpConnection' and WarningItem='{comboBox1.Text.Trim()}'";
				ftpItem = connection.Query<warningdetailssettingtable>(sql).FirstOrDefault();
			}
		}

        private void InitialModelItems()
        {
            cmb_SearchModel.Items.Clear();
            cmb_SerachPN.Items.Clear();
            MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(PublicConn);
            string searchstring = string.Format("select  DISTINCT  Model,PN from {0}", SQLTableList.TablePNRoutingDetails);
            MySqlCommand CMDTemp = new MySqlCommand(searchstring, PublicConn);
            MySqlDataReader DRTemp = CMDTemp.ExecuteReader();
            while (DRTemp.Read())
            {
                if (!cmb_SearchModel.Items.Contains(DRTemp.GetString("Model")))
                {
                    cmb_SearchModel.Items.Add(DRTemp.GetString("Model"));
                }
                if (!cmb_SerachPN.Items.Contains(DRTemp.GetString("PN")))
                {
                    cmb_SerachPN.Items.Add(DRTemp.GetString("PN"));
                }
            }
            DRTemp.Close();
            CMDTemp.Dispose();
            SQLCommunicationFunction.CloseSqlConn(PublicConn);
        }

        private delegate void setRichBox(RichTextBox rtb, string TextInfo, bool CheckWarning);
        private void ReadRichBox(RichTextBox rtb, string TextInfo, bool CheckWarning)
        {
            TextInfo = DateTime.Now.ToString("yyyyMMdd-HH:mm:ss   :") + TextInfo;
            if (rtb.InvokeRequired)
            {
                setRichBox srb = new setRichBox(ReadRichBox);
                rtb.Invoke(srb, new object[] { rtb, TextInfo, CheckWarning });
            }
            else
            {
                rtb.HideSelection = false;
                rtb.AppendText(TextInfo + "\r\n");
                AddTestLog(TextInfo);
                if (CheckWarning)
                {
                    rth_LogShow.BackColor = Color.Red;
                }
                else
                {
                    rth_LogShow.BackColor = SystemColors.Window;
                }
            }
        }

        private void AddTestLog(string ATSTestLog)
        {
            string DataTime = DateTime.Now.ToString("yyyy_MM_dd");
            string SaveRawDataLocationName = "D:\\SFCSSortingSystem\\SystemIni\\ATSDeployLog\\" + DataTime + "_TestLog.txt";

            if (!Directory.Exists("D:\\SFCSSortingSystem\\SystemIni\\ATSDeployLog"))
                Directory.CreateDirectory("D:\\SFCSSortingSystem\\SystemIni\\ATSDeployLog");

            if (File.Exists(SaveRawDataLocationName))
            {
                StreamWriter swWriter = File.AppendText(SaveRawDataLocationName);
                swWriter.WriteLine(ATSTestLog);
                swWriter.Close();
            }
            else
            {
                FileStream fs = new FileStream(SaveRawDataLocationName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                StreamWriter swWriter = new StreamWriter(fs);
                swWriter.WriteLine(ATSTestLog);
                swWriter.Close();
                fs.Close();
            }
        }
        private void btn_SearchRouting_Click(object sender, EventArgs e)
        {
            cmb_SerchStationNo.Items.Clear();
            cmb_SearchStationName.Items.Clear();

            string SearchModel = cmb_SearchModel.Text.Trim();
            string SearchPN = cmb_SerachPN.Text.Trim();
            if (SearchModel == "" || SearchPN == "")
            {
                ReadRichBox(rth_LogShow, "请输入机种料号", true);
                return;
            }
            else
            {
                using (var TempConn = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string SerchString = string.Format("select StationNo,StationStyle,StationName from {0} where model='{1}' and PN='{2}' and TerminalStatus='{3}'", SQLTableList.TablePNRoutingDetails, SearchModel, SearchPN, "Approved");
                    SQLCommunicationFunction.OpenSqlConn(TempConn);
                    var Searchtable = TempConn.Query<pnroutingdetails>(SerchString).ToList();
                    for (int i = 0; i < Searchtable.Count; i++)
                    {
                        cmb_SerchStationNo.Items.Add(Searchtable[i].StationNo);
                        cmb_SearchStationName.Items.Add(Searchtable[i].StationName);
                    }
                    if (cmb_SerchStationNo.Items.Count < 1)
                    {
                        ReadRichBox(rth_LogShow, "查询无此料号信息，请联系NYC IE确认Routing是否建立", true);
                        return;
                    }
                    else
                    {
                        ReadRichBox(rth_LogShow, "料号信息确认OK，请输入站别序号下载ATS", false);
                        btn_Download.Enabled = true;
                        return;
                    }
                }
            }
        }

        private void cmb_SerchStationNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string SearchStationNo = cmb_SerchStationNo.Text.Trim();
            int ItemNo = cmb_SerchStationNo.SelectedIndex;
            cmb_SearchStationName.SelectedIndex = ItemNo;
        }

        private void bto_Download_Click(object sender, EventArgs e)
        {
            string SearchModel = cmb_SearchModel.Text.Trim();
            string SearchPN = cmb_SerachPN.Text.Trim();
            string SearchStationNo = cmb_SerchStationNo.Text.Trim();
            string SearchStationName = cmb_SearchStationName.Text.Trim();
            string CompanyCode = comboBox1.Text.Trim();
            if (SearchModel == "" || SearchPN == "")
            {
                ReadRichBox(rth_LogShow, "请输入机种料号", true);
                return;
            }
            else if (SearchStationNo == "" || SearchStationName == "")
            {
                ReadRichBox(rth_LogShow, "请选择ATS测试站别", true);
                return;
            }
            else if (string.IsNullOrEmpty(CompanyCode))
            {
                ReadRichBox(rth_LogShow, "请选择所屬企業簡碼", true);
                return;
            }
            else
            {
                string outDirectory = string.Empty;

				try
                {
                    #region #. 检查制程是否异常
                    string CheckStationExit = string.Format("select count(1) as count from {0} where Model='{1}' and PN='{2}' and StationNo='{3}' and StationName='{4}'", SQLTableList.TablePNRoutingDetails, SearchModel, SearchPN, SearchStationNo, SearchStationName);
                    if (!SQLCommunicationFunction.CheckTableExit(CheckStationExit))//存在
                    {
                        ReadRichBox(rth_LogShow, "请确认机种料号输入是否有误！！！", true);
                        return;
                    }
                    else
                    {
                    }
                    #endregion
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        #region #. ATS下载
                        ReadRichBox(rth_LogShow, "ATS下载中，请稍等。。。。。。", false);
                        FunctionPublicUse.KillTaskProcess("Application.exe");
                        FunctionPublicUse.KillTaskProcess("Application");

                        string TestProgramSaveDirectory = "D:\\SFCSSortingSystem\\TestProgram";
                        if (!Directory.Exists(TestProgramSaveDirectory))
                            Directory.CreateDirectory(TestProgramSaveDirectory);


                        string workFtpFile = $"ATSDeploySystem/{SearchModel}/{SearchPN}/{SearchStationNo}_{SearchStationName}/";

                        string sql = "SELECT * FROM atspndetails WHERE pn =@pn AND model = @model AND StationNo = @StationNo AND StationName = @StationName AND status = 'Approved'";
                        var atspndetailItem = connection.Query<atspndetails>(sql, new { pn = SearchPN, model = SearchModel, StationNo = SearchStationNo, StationName = SearchStationName }).FirstOrDefault();
                        if (atspndetailItem == null)
                        {
                            ReadRichBox(rth_LogShow, "自动部署未发现此程序，请联系NYC确认ATS是否有自动部署！！！", true);
                            return;
                        }

                        //如果已經存在當前版本的測試程式，就不去ftp那邊下載了
                        if (!File.Exists(TestProgramSaveDirectory + "\\" + workFtpFile + atspndetailItem.ver + "\\Application.exe"))
                        {
							outDirectory = TestProgramSaveDirectory + "\\" + workFtpFile + atspndetailItem.ver;

							FtpHelper ftp = new FtpHelper(ftpItem.WarningValueSet, workFtpFile + atspndetailItem.ver, Program.FTPLoginUser, Program.FTPLoginPasswd);
                            ftp.DownloadDirectory(TestProgramSaveDirectory, workFtpFile + atspndetailItem.ver);
                            var allFile= Directory.GetFiles(outDirectory);
                            if (allFile.Length == 1)
                            {
                                ToolHelper.ExtractZipFile(allFile[0], outDirectory);
                                File.Delete(allFile[0]);
                            }
						}
                        #region #. 开启ATS
                        Directory.SetCurrentDirectory(TestProgramSaveDirectory + "\\" + workFtpFile + atspndetailItem.ver);
                        System.Diagnostics.ProcessStartInfo info = new ProcessStartInfo(TestProgramSaveDirectory + "\\" + workFtpFile + atspndetailItem.ver + "//Application.exe");
                        info.WorkingDirectory = Path.GetDirectoryName("Application.exe");
                        info.Arguments = Program.LoginUser;
                        System.Diagnostics.Process.Start(info);
                        ReadRichBox(rth_LogShow, "ATS下载成功，请开始测试", false);
                        btn_Download.Enabled = true;
                        #endregion

                        #region #. 写入ATS唯一标识符，自动部署与ATS同生共死，确保ATS开启是从自动部署打开的
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "Model", SearchModel);
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "PN", SearchPN);
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "StationNo", SearchStationNo);
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "StationName", SearchStationName);
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "DLTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        #endregion
                        btn_Download.Enabled = false;

                        #endregion
                    }
                }
                catch (Exception Ex)
                {
					ReadRichBox(rth_LogShow, "ATS下载异常：" + Ex.ToString(), true);
					DirectoryInfo dir = new DirectoryInfo(outDirectory);
					dir.Delete(true);

                    return;
                }
            }
        }

        private void cmb_SearchStationName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void cmb_SerachPN_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cmb_SearchModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string SearchModel = cmb_SearchModel.Text.Trim();
                string sql = "SELECT distinct Pn FROM atspndetails WHERE model = @model AND status = 'Approved'";
                var listPn = connection.Query<string>(sql, new {model = SearchModel }).ToList();
                cmb_SerachPN.DataSource = listPn;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    }
}
