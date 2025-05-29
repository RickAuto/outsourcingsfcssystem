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


namespace ATSDeploySystem
{
    public partial class OtherCompanyATSDownload : Form
    {
        string SettingFileLocation = "D:\\SFCSSortingSystemIni\\Setting.ini";
        public OtherCompanyATSDownload()
        {
            InitializeComponent();
        }

        private void OtherCompanyATSDownload_Load(object sender, EventArgs e)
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
				comboBox1.Text = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerCompanyCode", "");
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
                    this.Close();
                    return;
                }
            }
			comboBox1.Text = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerCompanyCode", "");
			//检查是否可以连接SFTP
			sftpHelper sftp = new sftpHelper(Program.SFTPAddress, Program.SFTPLoginUser, Program.SFTPLoginPasswd, Program.SFTPPort);
            if (sftp.Connect())
            {
                sftp.Disconnect();
            }
            else
            {
                MessageBox.Show("NYC SFTP连接异常，请确认網絡是否異常！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btn_SearchRouting.Enabled = true;
            InitialModelItems();
        }

        private void InitialModelItems()
        {
            cmb_SearchModel.Items.Clear();
            cmb_SerachPN.Items.Clear();
            MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(PublicConn);
            string searchstring = string.Format("select  DISTINCT  Model,PN from {0}", SQLTableList.TableOthersCompanyPNRouting);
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
                MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                string SerchString = string.Format("select StationNo,StationStyle,StationName from {0} where model='{1}' and PN='{2}' and TerminalStatus='{3}'", SQLTableList.TableOthersCompanyPNRouting, SearchModel, SearchPN, "Approved");
                SQLCommunicationFunction.OpenSqlConn(TempConn);
                DataTable Searchtable = SQLCommunicationFunction.GetTables(TempConn, SerchString);
                SQLCommunicationFunction.CloseSqlConn(TempConn);
                for (int i = 0; i < Searchtable.Rows.Count; i++)
                {
                    cmb_SerchStationNo.Items.Add(Searchtable.Rows[i][0].ToString());
                    cmb_SearchStationName.Items.Add(Searchtable.Rows[i][2].ToString());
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
                try
                {
                    #region #. 检查制程是否异常
                    string CheckStationExit = string.Format("select count(1) as count from {0} where Model='{1}' and PN='{2}' and StationNo='{3}' and StationName='{4}'", SQLTableList.TableOthersCompanyPNRouting, SearchModel, SearchPN, SearchStationNo, SearchStationName);
                    if (!SQLCommunicationFunction.CheckTableExit(CheckStationExit))//存在
                    {
                        ReadRichBox(rth_LogShow, "请确认机种料号输入是否有误！！！", true);
                        return;
                    }
                    else
                    {
                    }
                    #endregion

                    #region #. ATS下载
                    ReadRichBox(rth_LogShow, "ATS下载中，请稍等。。。。。。", false);
                    FunctionPublicUse.KillTaskProcess("Application.exe");
                    FunctionPublicUse.KillTaskProcess("Application");

                    string TestProgramSaveDirectory = "D:\\SFCSSortingSystem\\TestProgram\\" + SearchPN;
                    if (!Directory.Exists(TestProgramSaveDirectory))
                        Directory.CreateDirectory(TestProgramSaveDirectory);
                    string DSFTPPNApproveVerLocation = $"ATSDeploySystem/{CompanyCode}/{SearchModel}/{SearchPN}/{SearchStationNo}_{SearchStationName}/ApproveNote.txt";
                    string SaveLocalPNApproveVerLocation = "D:\\SFCSSortingSystem\\TestProgram\\" + SearchPN + "\\ApproveNote.txt";
                    string SerachVer = "";
                    if (SafeMonitorBaseBLL.TestConnection(Program.SFTPAddress, Convert.ToInt32(Program.SFTPPort), 1000)) //判斷是否為外包商
                    {

                        sftpHelper sftp = new sftpHelper(Program.SFTPAddress, Program.SFTPLoginUser, Program.SFTPLoginPasswd, Program.SFTPPort);
                        if (sftp.Connect())
                        {
                            if (!sftp.CheckFileExit(DSFTPPNApproveVerLocation))
                            {
                                ReadRichBox(rth_LogShow, "自动部署未发现此程序，请联系NYC确认ATS是否有自动部署！！！" + "\nDSFTPPNApproveVerLocation:" + DSFTPPNApproveVerLocation, true);
                                sftp.Disconnect();
                                return;
                            }
                            else
                            {
                                #region #.下载ATS  Approve 的版本
                                if (File.Exists(SaveLocalPNApproveVerLocation))
                                    File.Delete(SaveLocalPNApproveVerLocation);
                                if (!sftp.Get(DSFTPPNApproveVerLocation, SaveLocalPNApproveVerLocation))
                                {
                                    ReadRichBox(rth_LogShow, "自动部署下载程序失败，请确认网络是否异常！！！", true);
                                    sftp.Disconnect();
                                    return;
                                }
                                else
                                {
                                    string[] ReadVerFileAlllines = File.ReadAllLines(SaveLocalPNApproveVerLocation);
                                    SerachVer = ReadVerFileAlllines[0];
                                }
                                #endregion

                                #region #. 下载ATS程序包清单
                                string DSFTPTestProgramFolderFileList = $"ATSDeploySystem/{CompanyCode}/{SearchModel}/{SearchPN}/{SearchStationNo}_{SearchStationName}/{SerachVer}.txt";
                                string SaveLocalTestProgramFolderFileList = "D:\\SFCSSortingSystem\\TestProgram\\" + SearchPN + "\\" + SearchPN + ".txt";
                                if (!sftp.CheckFileExit(DSFTPTestProgramFolderFileList))
                                {
                                    ReadRichBox(rth_LogShow, "自动部署未发现此程序，请确认网络是否异常，若无异常请联系NYC确认ATS是否有自动部署！！！" + "\n DSFTPTestProgramFolderFileList:" + DSFTPTestProgramFolderFileList, true);
                                    sftp.Disconnect();
                                    return;
                                }
                                else if (!sftp.Get(DSFTPTestProgramFolderFileList, SaveLocalTestProgramFolderFileList))
                                {
                                    MessageBox.Show("自动部署程序清单下载失败，请确认！！！", "错误提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    ReadRichBox(rth_LogShow, "自动部署程序清单下载失败，请确认" + "\n DSFTPTestProgramFolderFileList:" + DSFTPTestProgramFolderFileList, true);
                                    sftp.Disconnect();
                                    return;
                                }
                                else
                                {
                                }
                                #endregion

                                #region #. 下载ATS                     
                                string[] ReceiveAlllines = File.ReadAllLines(SaveLocalTestProgramFolderFileList);
                                for (int i = 0; i < ReceiveAlllines.Length; i++)
                                {
                                    if (ReceiveAlllines[i].Contains("/"))//二阶目录
                                    {
                                        if (!Directory.Exists(TestProgramSaveDirectory + "/" + ReceiveAlllines[i].Split('/')[0]))
                                            Directory.CreateDirectory(TestProgramSaveDirectory + "/" + ReceiveAlllines[i].Split('/')[0]);
                                    }
                                    string DlownLoadSFTPFileName = $"ATSDeploySystem/{CompanyCode}/{SearchModel}/{SearchPN}/{SearchStationNo}_{SearchStationName}/{SerachVer}/{ReceiveAlllines[i]}";
                                    string SaveLocationFileName = TestProgramSaveDirectory + "/" + ReceiveAlllines[i];
                                    if (!sftp.Get(DlownLoadSFTPFileName, SaveLocationFileName))
                                    {
                                        MessageBox.Show("自动部署下载程序失败，请确认网络是否异常", "错误提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        sftp.Disconnect();
                                        return;
                                    }
                                    else
                                    {
                                    }

                                }
                                #endregion
                            }
                            sftp.Disconnect();

                            #region #. 开启ATS
                            Directory.SetCurrentDirectory(TestProgramSaveDirectory);
                            System.Diagnostics.ProcessStartInfo info = new ProcessStartInfo(TestProgramSaveDirectory + "//Application.exe");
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
                        }
                        else
                        {
                            ReadRichBox(rth_LogShow, "自动部署下载程序失败，请确认网络是否异常", true);
                            sftp.Disconnect();
                            return;
                        }
                        sftp.Dispose();
                        btn_Download.Enabled = false;
                    }
                    else
                    {
                        #region #. 开启ATS
                        Directory.SetCurrentDirectory(TestProgramSaveDirectory);
                        System.Diagnostics.ProcessStartInfo info = new ProcessStartInfo(TestProgramSaveDirectory + "//Application.exe");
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
                    }
                    #endregion
                }
                catch (Exception Ex)
                {
                    ReadRichBox(rth_LogShow, "ATS下载异常：" + Ex.ToString(), true);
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

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }








        //private delegate void setTextBox(TextBox txb, string TextInfo);
        //private void ReadTextBox(TextBox txb, string TextInfo)
        //{
        //    if (txb.InvokeRequired)
        //    {
        //        setTextBox stb = new setTextBox(ReadTextBox);
        //        txb.Invoke(stb, new object[] { txb, TextInfo });
        //    }
        //    else
        //    {
        //        txb.Text = TextInfo;
        //    }
        //}

    }
}
