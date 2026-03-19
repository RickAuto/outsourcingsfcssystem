using AntdUI;
using Dapper;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ATSDeploySystem.V4.SFCS
{
    public partial class frmAtsDownLoad : WncForm
    {
        private List<pnroutingdetails> listPnRouting = null;

        string SettingFileLocation = "D:\\SFCSSortingSystemIni\\Setting.ini";
        public frmAtsDownLoad(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void frmAtsDownLoad_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                listPnRouting = connection.Query<pnroutingdetails>("select * from pnroutingdetails where TerminalStatus='Approved'").ToList();
                select_model.Items.Clear();
                select_model.Items.AddRange(listPnRouting.Select(p => p.Model).Distinct().ToArray());
            }
        }

        private void select_model_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            select_pn.Text = "";
            select_pn.Items.Clear();
            select_pn.Items.AddRange(listPnRouting.Where(p => p.Model == select_model.Text).Select(p => p.PN).Distinct().ToArray());

            select_stationNo.Text = "";
            select_stationNo.Items.Clear();

            select_stationName.Text = "";
            select_stationName.Items.Clear();

        }

        private void button_query_Click(object sender, EventArgs e)
        {
            select_stationNo.Text = "";
            select_stationName.Text = "";
            select_stationNo.Items.Clear();
            select_stationName.Items.Clear();

            alert1.Text = "";
            alert1.Icon = AntdUI.TType.None;

            string SearchModel = select_model.Text.Trim();
            string SearchPN = select_pn.Text.Trim();
            if (SearchModel == "" || SearchPN == "")
            {
                alert1.Text = "请输入机种料号";
                alert1.Icon = AntdUI.TType.Error;
                alert1.TextAlign = ContentAlignment.MiddleCenter;
                return;
            }
            else
            {
                select_stationNo.Items.AddRange(listPnRouting.Where(p => p.Model == SearchModel && p.PN == SearchPN).Select(p => p.StationNo.ToString()).Distinct().ToArray());
                select_stationNo.SelectedIndex = 0;
            }

            button_download.Enabled = true;
        }

        private void select_stationNo_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            select_stationName.Text = "";
            select_stationName.Items.Clear();
            string SearchModel = select_model.Text.Trim();
            string SearchPN = select_pn.Text.Trim();
            int SearchNo = select_stationNo.Text.Trim().ToInt();
            select_stationName.Items.AddRange(listPnRouting.Where(p => p.Model == SearchModel && p.PN == SearchPN && p.StationNo == SearchNo).Select(p => p.StationName.ToString()).Distinct().ToArray());
            select_stationName.SelectedIndex = 0;
        }

        private void button_download_Click(object sender, EventArgs e)
        {
            string SearchModel = select_model.Text.Trim();
            string SearchPN = select_pn.Text.Trim();
            string SearchStationNo = select_stationNo.Text.Trim();
            string SearchStationName = select_stationName.Text.Trim();
            alert1.Text = "";
            alert1.Icon = AntdUI.TType.None;
            if (SearchModel == "" || SearchPN == "")
            {
                alert1.Text = "请输入机种料号";
                alert1.Icon = AntdUI.TType.Error;
                alert1.TextAlign = ContentAlignment.MiddleCenter;
                return;
            }
            else if (SearchStationNo == "" || SearchStationName == "")
            {
                alert1.Text = "请选择ATS测试站别";
                alert1.Icon = AntdUI.TType.Error;
                alert1.TextAlign = ContentAlignment.MiddleCenter;
                return;
            }
            else
            {
                string outDirectory = string.Empty;

                try
                {
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        string sql = $"select * from warningdetailssettingtable where FormControl='FtpConnection' and WarningItem='{Program.CompanyCode}'";
                        var ftpItem = connection.Query<warningdetailssettingtable>(sql).FirstOrDefault();

                        #region #. ATS下载
                        alert1.Text = "ATS下载中，请稍等。。。。。。";
                        alert1.Icon = AntdUI.TType.Warn;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        alert1.Refresh();

                        FunctionPublicUse.KillTaskProcess("Application.exe");
                        FunctionPublicUse.KillTaskProcess("Application");

                        string TestProgramSaveDirectory = "D:\\SFCSSortingSystem\\TestProgram";
                        if (!Directory.Exists(TestProgramSaveDirectory))
                            Directory.CreateDirectory(TestProgramSaveDirectory);


                        string workFtpFile = $"ATSDeploySystem/{SearchModel}/{SearchPN}/{SearchStationNo}_{SearchStationName}/";

                        sql = "SELECT * FROM atspndetails WHERE pn =@pn AND model = @model AND StationNo = @StationNo AND StationName = @StationName AND status = 'Approved'";
                        var atspndetailItem = connection.Query<atspndetails>(sql, new { pn = SearchPN, model = SearchModel, StationNo = SearchStationNo, StationName = SearchStationName }).FirstOrDefault();
                        if (atspndetailItem == null)
                        {
                            alert1.Text = "自动部署未发现此程序，请联系NYC确认ATS是否有自动部署！！！";
                            alert1.Icon = AntdUI.TType.Warn;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            return;
                        }

                        //如果已經存在當前版本的測試程式，就不去ftp那邊下載了
                        if (!File.Exists(TestProgramSaveDirectory + "\\" + workFtpFile + atspndetailItem.ver + "\\Application.exe"))
                        {
                            outDirectory = TestProgramSaveDirectory + "\\" + workFtpFile + atspndetailItem.ver;

                            FtpHelper ftp = new FtpHelper(ftpItem.WarningValueSet, workFtpFile + atspndetailItem.ver, Program.FTPLoginUser, Program.FTPLoginPasswd);
                            ftp.DownloadDirectory(TestProgramSaveDirectory, workFtpFile + atspndetailItem.ver);
                            var allFile = Directory.GetFiles(outDirectory);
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
                        #endregion

                        //#region #. 写入ATS唯一标识符，自动部署与ATS同生共死，确保ATS开启是从自动部署打开的
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "Model", SearchModel);
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "PN", SearchPN);
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "StationNo", SearchStationNo);
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "StationName", SearchStationName);
                        FunctionPublicUse.WriteIniString(SettingFileLocation, "ATSSetting", "DLTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        //#endregion

                        alert1.Text = "ATS下载成功，请开始测试";
                        alert1.Icon = AntdUI.TType.Success;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;

                        button_download.Enabled = false;
                        #endregion
                    }
                }
                catch (Exception Ex)
                {
                    alert1.Text = "ATS下载异常：" + Ex.ToString();
                    alert1.Icon = AntdUI.TType.Success;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    DirectoryInfo dir = new DirectoryInfo(outDirectory);
                    dir.Delete(true);
                    return;
                }
            }
        }

        private void select_pn_SelectedIndexChanged(object sender, IntEventArgs e)
        {
            select_stationNo.Text = "";
            select_stationNo.Items.Clear();

            select_stationName.Text = "";
            select_stationName.Items.Clear();
        }
    }
}
