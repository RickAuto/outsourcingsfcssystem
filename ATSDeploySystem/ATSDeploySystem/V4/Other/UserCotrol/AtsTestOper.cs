using AntdUI;
using Dapper;
using Microsoft.Office.Core;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem
{
    public partial class AtsTestOper : UserControl
    {
        private List<pnroutingdetails> listPnRouting = null;
        private string[] fileList = new string[] { };
        public AtsTestOper()
        {
            InitializeComponent();
        }

        private void AtsTestOper_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                listPnRouting = connection.Query<pnroutingdetails>("select distinct Model,PN from pnroutingdetails where TerminalStatus='Approved'").ToList();
                select_model.Items.Clear();
                select_model.Items.AddRange(listPnRouting.Select(p => p.Model).Distinct().ToArray());

                var companyItem = connection.Query<warningdetailssettingtable>("select * from warningdetailssettingtable where FormControl='LoginForm'").FirstOrDefault();
                select_company.Items.AddRange(companyItem.WarningValueSet.Split(','));
            }
        }

        private void select_model_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            if (select_model.Text.IsEmpty())
            {
                select_pn.Text = "";
                select_pn.Items.Clear();
            }
            else
            {
                select_pn.Items.AddRange(listPnRouting.Where(x => x.Model == select_model.Text).Select(p => p.PN).Distinct().ToArray());
            }
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            this.FindPARENT().Close();
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            button_save.Loading = true;
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                if (select_model.Text.IsEmpty())
                {
                    AntdUI.Message.error(this.ParentForm, "機種不能為空！", Font);
                    return;
                }
                if (select_pn.Text.IsEmpty())
                {
                    AntdUI.Message.error(this.ParentForm, "料號不能為空！", Font);
                    return;
                }
                if (select_company.Text.IsEmpty())
                {
                    AntdUI.Message.error(this.ParentForm, "外包商不能為空！", Font);
                    return;
                }
                if (input_ats_version.Text.IsEmpty())
                {
                    AntdUI.Message.error(this.ParentForm, "Ats版本不能為空！", Font);
                    return;
                }
                else
                {
                    var set = connection.Query<otherscompanyatssetting>("select * from otherscompanyatssetting where ATSVersion=@ATSVersion and CompanyCode=@CompanyCode and PN=@PN", new { ATSVersion = input_ats_version.Text, CompanyCode = select_company.Text, PN=select_pn.Text }).FirstOrDefault();
                    if (set != null)
                    {
                        AntdUI.Message.error(this.ParentForm, "該版本在此外包商已經存在，請更換版本號！", Font);
                        return;
                    }
                }
                if (fileList.Length == 0)
                {
                    AntdUI.Message.error(this.ParentForm, "請選擇上傳的文件！", Font);
                    return;
                }
                otherscompanyatssetting setting = new otherscompanyatssetting();
                setting.ATSVersion = input_ats_version.Text;
                setting.Model = select_model.Text;
                setting.PN = select_pn.Text;
                setting.SetAccount = Program.LoginUser;
                setting.SetTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                setting.CompanyCode = select_company.Text;
                setting.ApplicationOpenFloder = $"Test/{setting.Model}/{setting.PN}/" + setting.ATSVersion;
                setting.FixtureNo = Path.GetFileName(fileList[0]);

                connection.Execute("insert into otherscompanyatssetting(Model,PN,ATSVersion,CompanyCode,SetAccount,SetTime,FixtureNo,ApplicationOpenFloder)value(@Model,@PN,@ATSVersion,@CompanyCode,@SetAccount,@SetTime,@FixtureNo,@ApplicationOpenFloder)", setting);

                var dbSetting = connection.Query<warningdetailssettingtable>("select * from warningdetailssettingtable where FormControl='DbConnection' and WarningItem=@WarningItem", new { WarningItem = setting.CompanyCode }).FirstOrDefault();
                if (dbSetting.WarningItem != "NYC")
                {
                    using (var dbCompany = new MySqlConnection(dbSetting.WarningValueSet))
                    {
                        dbCompany.Open();
                        dbCompany.Execute("insert into otherscompanyatssetting(Model,PN,ATSVersion,CompanyCode,SetAccount,SetTime,FixtureNo,ApplicationOpenFloder)value(@Model,@PN,@ATSVersion,@CompanyCode,@SetAccount,@SetTime,@FixtureNo,@ApplicationOpenFloder)", setting);

                    }
                }
                var ftpSetting = connection.Query<warningdetailssettingtable>("select * from warningdetailssettingtable where FormControl='FtpConnection2' and WarningItem=@WarningItem", new { WarningItem = setting.CompanyCode }).FirstOrDefault();
                FtpHelper ftp = new FtpHelper(ftpSetting.WarningValueSet, "", Program.FTPLoginUser, Program.FTPLoginPasswd);
                ftp.MakeDir(setting.ApplicationOpenFloder);
                ftp.UploadFile(fileList[0], setting.ApplicationOpenFloder);

                AntdUI.Message.success(this.ParentForm, "保存成功", Font);
                this.FindPARENT().Close();
            }
            button_save.Loading = false;
        }

        private void uploadDragger1_DragChanged(object sender, StringsEventArgs e)
        {
            fileList = e.Value;
            uploadDragger1.TextDesc = "已選擇了" + e.Value.Length + "文件";
        }
    }
}
