using AntdUI;
using Dapper;
using MySql.Data.MySqlClient;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem.V4.BasicSetting
{
    public partial class frmPublish : WncForm
    {
        private string[] fileList = null; 
        public frmPublish(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void uploadDragger1_DragChanged(object sender, AntdUI.StringsEventArgs e)
        {
            fileList = e.Value;
            uploadDragger1.TextDesc = "已選擇了" + e.Value.Length + "文件";
        }

        private void frmPublish_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sql = "select VersionNumber,Time,VersionStatus,Marks from versioncheck order by Time desc limit 20";
                var listVersion = connection.Query<versioncheck>(sql).ToList();
                table1.Columns = new ColumnCollection
                {
                    new AntdUI.Column("VersionNumber","版本號"),
                    new AntdUI.Column("Time","發佈時間"),
                    new AntdUI.Column("VersionStatus","狀態"),
                    new AntdUI.Column("Marks","備註")
                };
                table1.DataSource = listVersion;
            }
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            if (fileList==null)
            {
                AntdUI.Message.error(this, "必須選擇上傳的文件夾！！！", Font);
                return;
            }
            string ver = input_ver.Text.Trim();
            if (string.IsNullOrEmpty(ver))
            {
                AntdUI.Message.error(this, "版本號必須填寫！！！", Font);
                return;
            }
            versioncheck versioncheck = new versioncheck();
            versioncheck.Marks = input_mask.Text.Trim();
            versioncheck.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            versioncheck.VersionStatus = "Approved";
            versioncheck.VersionNumber = ver;
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sql = "select * from warningdetailssettingtable where FormControl='FtpConnection2'";
                var ftpList = connection.Query<warningdetailssettingtable>(sql).ToList();
                foreach (var setting in ftpList)
                {
                    try
                    {
                            FtpHelper ftp = new FtpHelper(setting.WarningValueSet, @"Program/Client", Program.FTPLoginUser, Program.FTPLoginPasswd);
                            for (int i = 0; i < fileList.Length; i++)
                            {
                                ftp.Upload(fileList[i].ToString());
                            }
                            sql = "select WarningValueSet from warningdetailssettingtable where FormControl='DbConnection' and WarningItem=@WarningItem";
                            var dbSetting = connection.Query<warningdetailssettingtable>(sql, new { WarningItem = setting.WarningItem }).FirstOrDefault();
                            using (var db = new MySqlConnection(dbSetting.WarningValueSet))
                            {
                                sql = "update versioncheck set VersionStatus='Hold'";
                                db.Execute(sql);
                                sql = "insert into versioncheck(VersionStatus,VersionNumber,Time,Marks)values(@VersionStatus,@VersionNumber,@Time,@Marks)";
                                db.Execute(sql, versioncheck);
                            }
                    }
                    catch
                    {
                        continue;
                    }
                }

                fileList = null;
                uploadDragger1.TextDesc = "";
                input_mask.Text = "";
                input_ver.Text = "";
                AntdUI.Message.success(this, "發佈成功！！！", Font);
                frmPublish_Load(null,null);
            }
        }
    }
}
