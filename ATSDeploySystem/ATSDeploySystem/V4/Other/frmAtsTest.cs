using AntdUI;
using Dapper;
using MySql.Data.MySqlClient;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem.V4.Other
{
    public partial class frmAtsTest : WncForm
    {
        public frmAtsTest(string title)
        {
            InitializeComponent();
            this.Text = title;
        }


        private void GetPageData(int current, int pageSize)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sql = "select * from otherscompanyatssetting where 1=1";
                if (!input_key.Text.IsEmpty())
                {
                    sql += " and (Model like @Key or PN like @Key or ATSVersion like @Key)";
                }

                var configinfoRea = connection.Query<dynamic>(sql, new { Key = "%" + input_key.Text + "%" }).ToList();
                table_data.Columns = new ColumnCollection
                {
                    new AntdUI.Column("Model","機種"),
                    new AntdUI.Column("PN","料號"),
                    new AntdUI.Column("ATSVersion","ATS版本"),
                    new AntdUI.Column("SetAccount","創建人"),
                    new AntdUI.Column("SetTime","創建時間"),
					new AntdUI.Column("CompanyCode","廠商"),
					new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                configinfoRea.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("download", "", AntdUI.TTypeMini.Primary).SetIcon("DownloadOutlined"),
                        new AntdUI.CellButton("delete", "", AntdUI.TTypeMini.Error).SetIcon("DeleteOutlined"),
                    };
                });
                table_data.DataSource = configinfoRea.Skip((current - 1) * pageSize).Take(pageSize).ToList();
                pagination1.Total = configinfoRea.Count;
                pagination1.PageSizeOptions = new int[] { 10, 20, 30, 50, 100 };
            }
        }

        private void frmAtsTest_Load(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }

        private void pagination1_ValueChanged(object sender, PagePageEventArgs e)
        {
            GetPageData(e.Current, e.PageSize);
        }

        private string pagination1_ShowTotalChanged(object sender, PagePageEventArgs e)
        {
            return $"{e.PageSize} / {e.Total}条 {e.PageTotal}页";
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            var control = new AtsTestOper();
            AntdUI.Drawer.Config config = new Drawer.Config(this, control);
            config.SetOnClose(() =>
            {
                GetPageData(1, 10);
            });
            config.SetAlign(AntdUI.TAlignMini.Right);
            AntdUI.Drawer.open(config);
        }

        private void table_data_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "download")
            {

                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    var data = (dynamic)e.Record;
                    FunctionPublicUse.KillTaskProcess("Application.exe");
                    FunctionPublicUse.KillTaskProcess("Application");

                    string TestProgramSaveDirectory = "D:\\";

                    string workFtpFile = data.ApplicationOpenFloder;
                    string outDirectory = string.Empty;
                    var ftpSetting = connection.Query<warningdetailssettingtable>("select * from warningdetailssettingtable where FormControl='FtpConnection' and WarningItem=@WarningItem", new { WarningItem = data.CompanyCode }).FirstOrDefault();

                    if (!File.Exists(TestProgramSaveDirectory + workFtpFile + "\\Application.exe"))
                    {
                        outDirectory = TestProgramSaveDirectory + workFtpFile;
                        FtpHelper ftp = new FtpHelper(ftpSetting.WarningValueSet, workFtpFile , Program.FTPLoginUser, Program.FTPLoginPasswd);
                        ftp.DownloadDirectory(TestProgramSaveDirectory, workFtpFile);
                        var allFile = Directory.GetFiles(outDirectory);
                        if (allFile.Length == 1)
                        {
                            ToolHelper.ExtractZipFile(allFile[0], outDirectory);
                            File.Delete(allFile[0]);
                        }
                        else
                        {
                            AntdUI.Message.error(this, "找不到文件！", Font);
                            return;
                        }
                    }
                    #region #. 开启ATS
                    Directory.SetCurrentDirectory(TestProgramSaveDirectory + "\\" + workFtpFile);
                    System.Diagnostics.ProcessStartInfo info = new ProcessStartInfo(TestProgramSaveDirectory + workFtpFile  + "//Application.exe");
                    info.WorkingDirectory = Path.GetDirectoryName("Application.exe");
                    info.Arguments = Program.LoginUser;
                    System.Diagnostics.Process.Start(info);
                    #endregion

                }
            }
            else
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    var data = (dynamic)e.Record;
                    string sql = "delete from otherscompanyatssetting where ATSVersion=@ATSVersion and CompanyCode=@CompanyCode and PN=@PN";
                    connection.Execute(sql, new { ATSVersion = data.ATSVersion, CompanyCode = data.CompanyCode, PN = data.PN });

                    var dbSetting = connection.Query<warningdetailssettingtable>("select * from warningdetailssettingtable where FormControl='DbConnection' and WarningItem=@WarningItem", new { WarningItem = data.CompanyCode }).FirstOrDefault();
                    using (var dbCompany = new MySqlConnection(dbSetting.WarningValueSet))
                    {
                        dbCompany.Open();
                        dbCompany.Execute(sql, new { ATSVersion = data.ATSVersion, CompanyCode = data.CompanyCode, PN = data.PN });
                    }

                    var ftpSetting = connection.Query<warningdetailssettingtable>("select * from warningdetailssettingtable where FormControl='FtpConnection2' and WarningItem=@WarningItem", new { WarningItem = data.CompanyCode }).FirstOrDefault();
                    FtpHelper ftp = new FtpHelper(ftpSetting.WarningValueSet, "", Program.FTPLoginUser, Program.FTPLoginPasswd);
                    ftp.Delete(data.ApplicationOpenFloder);

                    AntdUI.Message.success(this, "刪除成功！", Font);
                    GetPageData(1, 10);
                }
            }
        }
    }
}
