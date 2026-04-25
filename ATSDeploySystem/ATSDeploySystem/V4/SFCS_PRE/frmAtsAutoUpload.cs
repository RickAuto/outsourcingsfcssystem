using AntdUI;
using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ATSDeploySystem.V4.SFCS_PRE
{
    public partial class frmAtsAutoUpload : WncForm
    {
        private List<pnroutingdetails> listPnRouting = null;
        private List<warningdetailssettingtable> listsettings = new List<warningdetailssettingtable>();
        private List<warningdetailssettingtable> listsettingDb = new List<warningdetailssettingtable>();
        public frmAtsAutoUpload(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void frmAtsAutoUpload_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                listPnRouting = connection.Query<pnroutingdetails>("select distinct Model,PN from pnroutingdetails where TerminalStatus='Approved'").ToList();
                select_model.Items.Clear();
                select_model.Items.AddRange(listPnRouting.Select(p => p.Model).Distinct().ToArray());

                string sql = "select * from warningdetailssettingtable where FormControl='FtpConnection2'";
                listsettings = connection.Query<warningdetailssettingtable>(sql).ToList();

                sql = "select * from warningdetailssettingtable where FormControl='DbConnection'";
                listsettingDb = connection.Query<warningdetailssettingtable>(sql).ToList();

                //int i = 1;
                //foreach (var db in listsettings)
                //{
                //    if (i <= 2)
                //    {
                //        AddProgressBar(db.WarningItem, 100, i-1, 1, 180 * (i - 1));
                //    }
                //    else if (i <= 4)
                //    {
                //        AddProgressBar(db.WarningItem, 100, (i - 3), 4, 180 * (i - 3));
                //    }
                //    else if (i <= 6)
                //    {
                //        AddProgressBar(db.WarningItem, 100, (i - 5), 7, 180 * (i - 5));
                //    }
                //    else if (i <= 8)
                //    {
                //        AddProgressBar(db.WarningItem, 100, (i - 7), 10, 180 * (i - 7));
                //    }
                //    i++;
                //}
            }
        }

        private void select_model_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            select_pn.Text = "";
            select_pn.Items.Clear();
            select_pn.Items.AddRange(listPnRouting.Where(p=>p.Model== select_model.Text).Select(p => p.PN).ToArray());
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            if (select_model.Text.IsEmpty() || select_pn.Text.IsEmpty())
            {
                AntdUI.Message.error(this, "料號或機種不能為空", Font);
                return;
            }
            table_ats.DataSource = null;
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var listpnroutingdetails = connection.Query<pnroutingdetails>("select * from pnroutingdetails where TerminalStatus='Approved' and Model=@Model  and PN=@PN",new { Model= select_model.Text,PN= select_pn.Text }).ToList();
                table_ats.Columns = new ColumnCollection
                {
                    new AntdUI.Column("Model","機種"),
                    new AntdUI.Column("PN","料號"),
                    new AntdUI.Column("StationNo","序號"),
                    new AntdUI.Column("StationName","站別名稱"),
                    new AntdUI.Column("StationStyle","站別類型"),
                };
                table_ats.DataSource = listpnroutingdetails;
            }
        }

        private void btn_application_Click(object sender, EventArgs e)
        {
            if (table_ats.SelectedIndex == -1)
            {
                AntdUI.Message.error(this, "请选中需要查看的站别信息", Font);
                return;
            }
            var listpnroutingdetails =(List<pnroutingdetails>)table_ats.DataSource;
            var SearchModel = listpnroutingdetails[table_ats.SelectedIndex - 1].Model;
            string SearchPN = listpnroutingdetails[table_ats.SelectedIndex - 1].PN;
            int? SerachStationNo = listpnroutingdetails[table_ats.SelectedIndex - 1].StationNo;
            string SerachStationName = listpnroutingdetails[table_ats.SelectedIndex - 1].StationName;


            table_app.DataSource = null;
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var listatspndetails= connection.Query<AtsPlus>("SELECT * FROM atspndetails where Model=@Model and PN=@PN and StationNo=@StationNo and  StationName=@StationName and OutCompany=@OutCompany order by item desc", new { Model= SearchModel,PN= SearchPN, StationNo= SerachStationNo, StationName= SerachStationName, OutCompany=Program.CompanyCode }).ToList();
                if (listatspndetails.Count == 0) 
                {
                    AntdUI.Message.error(this, "查询无此站别信息，请联系PE确认是否有上传ATS", Font);
                    return;
                }
                table_app.Columns = new ColumnCollection
                {
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                    new AntdUI.Column("model","機種"),
                    new AntdUI.Column("pn","料號"),
                    new AntdUI.Column("StationNo","序號"),
                    new AntdUI.Column("StationName","站別名稱"),
                    new AntdUI.Column("ver","版本"),
                    new AntdUI.Column("ver","備註"),
                    new AntdUI.Column("status","狀態"),
                    new AntdUI.Column("createaccount","創建人"),
                    new AntdUI.Column("createtime","創建時間"),
                };
                listatspndetails.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("approve", "Approve", AntdUI.TTypeMini.Primary),
                        new AntdUI.CellButton("download", "Download", AntdUI.TTypeMini.Success),
                    };
                });
                table_app.DataSource = listatspndetails;
            }
        }

        private void btn_uploadats_Click(object sender, EventArgs e)
        {
            if (table_ats.SelectedIndex < 1)
            {
                AntdUI.Message.error(this, "请选中需要查看的站别信息", Font);
                return;
            }
            else if (input_marks.Text.Trim() == "")
            {
                AntdUI.Message.error(this, "请输入上传程序版本说明", Font);
                return;
            }
            var listApp = (List<pnroutingdetails>)table_ats.DataSource;
            string SerachModel = listApp[table_ats.SelectedIndex - 1].Model;
            string SerachPN = listApp[table_ats.SelectedIndex - 1].PN;
            int? SearchStationNo = listApp[table_ats.SelectedIndex - 1].StationNo;
            string SearchStationName = listApp[table_ats.SelectedIndex - 1].StationName;
            string releaseremarks = input_marks.Text.Trim();
            openFileDialog1.Title = "选择zip文件";//设置对话框的标题
            openFileDialog1.FileName = "";//设置初始选择的文件名为空
            openFileDialog1.Multiselect = false;//设置对话框为单选
            openFileDialog1.Filter = "壓縮程式檔|*.zip";
            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                atspndetails TempUpdatePNDetails = new atspndetails { };
                TempUpdatePNDetails.model = SerachModel;
                TempUpdatePNDetails.pn = SerachPN;
                TempUpdatePNDetails.StationNo = SearchStationNo;
                TempUpdatePNDetails.StationName = SearchStationName;
                TempUpdatePNDetails.ver = DateTime.Now.ToString("ffffyyyyHHMMmmddss");
                TempUpdatePNDetails.status = "create";
                TempUpdatePNDetails.createaccount = Program.LoginUser;
                TempUpdatePNDetails.createtime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                TempUpdatePNDetails.approveaccount = "";
                TempUpdatePNDetails.approvetime = "";


                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    string sql = "insert into atspndetails (item,model,pn,StationNo,StationName,ver,releaseremarks,status,createaccount,createtime,outCompany) value (@item,@model,@pn,@StationNo,@StationName,@ver,@releaseremarks,@status,@createaccount,@createtime,@outCompany)";
                    connection.Execute(sql, new { item = SnowflakeIDcreator.nextId(), model = TempUpdatePNDetails.model, pn = TempUpdatePNDetails.pn, StationNo = TempUpdatePNDetails.StationNo, StationName = TempUpdatePNDetails.StationName, ver = TempUpdatePNDetails.ver, releaseremarks = releaseremarks, status = TempUpdatePNDetails.status, createaccount = TempUpdatePNDetails.createaccount, createtime = TempUpdatePNDetails.createtime, outCompany = Program.CompanyCode });
                }
                var arrTask = new Task[listsettings.Count()];
                List<warningdetailssettingtable> outCompanyList = listsettings;
                byte[] fileBytes = null;
                using (var fileStream = new FileStream(openFileDialog1.FileName, FileMode.Open))
                {
                    fileBytes = new byte[fileStream.Length];
                    fileStream.Read(fileBytes, 0, fileBytes.Length);
                }
                for (int i = 0; i < outCompanyList.Count; i++)
                {
                    int n = i;
                    arrTask[n] = Task.Run(() =>
                    {
                        string CompanyCode = outCompanyList[n].WarningItem;
                        try
                        {
                            var dbSetting = listsettingDb.FirstOrDefault(x => x.WarningItem == CompanyCode);
                            FtpHelper ftp = new FtpHelper(outCompanyList[n].WarningValueSet, "ATSDeploySystem", Program.FTPLoginUser, Program.FTPLoginPasswd);
                            string ATSDeploySaveLocation = $"ATSDeploySystem/" + TempUpdatePNDetails.model + "/" + TempUpdatePNDetails.pn + "/" + TempUpdatePNDetails.StationNo + "_" + TempUpdatePNDetails.StationName + "/" + TempUpdatePNDetails.ver;
                            ftp.MakeDir(ATSDeploySaveLocation);
                            ftp.UploadFile(fileBytes, openFileDialog1.FileName, ATSDeploySaveLocation);
                        }
                        catch (Exception ex)
                        {
                            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                            {
                                connection.Open();
                                string sql = "insert into sys_error_msg (OutCompany,Title,ErrorMsg,CreateDate) value (@OutCompany,@Title,@ErrorMsg,@CreateDate)";
                                connection.Execute(sql, new { OutCompany = CompanyCode, Title = @"ATS自动部署", ErrorMsg = ex.ToString(), CreateDate = DateTime.Now });
                            }
                        }
                    });
                }
                AntdUI.Spin.open(this, AntdUI.Localization.Get("loadingAts", "正在上傳請稍後..."), config => {
                    Task.WhenAll(arrTask).ContinueWith(t => { });

                }, () =>
                {
                    btn_application_Click(null, null);
                    AntdUI.Message.success(this, "上傳完成！", Font);
                });

            }
        }

        private void table_app_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "approve")
            {
               var dr =  AntdUI.Modal.open(this, "提示框", "Approve当前版本会同步禁用其他版本，请确认是否Approve当前版本？");
                if (dr == System.Windows.Forms.DialogResult.OK)
                {
                    var data = (dynamic)e.Record;
                    string SearchModel = data.model;
                    string SearchPN = data.pn;
                    int SerachStationNo = data.StationNo;
                    string SerachStationName = data.StationName;
                    string SerachVer = data.ver;
                    string status = data.status;
                    if(status!= "create")
                    {
						AntdUI.Message.error(this, "只能approve創建狀態的數據！", Font);
                        return;
					}

					long Item = data.item;
                    foreach (var settingDb in listsettingDb)
                    {
                        try
                        {
                            using (var connection = new MySqlConnection(settingDb.WarningValueSet))
                            {
                                connection.Open();
                                string UpdateString = "update atspndetails set status='Frozen' where model=@model and pn=@pn and StationNo=@StationNo and StationName=@StationName and status='Approved'";
                                connection.Execute(UpdateString, new { model = SearchModel, pn = SearchPN, StationNo = SerachStationNo, StationName = SerachStationName });

                                if (settingDb.WarningItem == "NYC")
                                {
                                    UpdateString = "update atspndetails set status='Approved',ApproveAccount=@ApproveAccount,ApproveTime=@ApproveTime where  model=@model and pn=@pn and StationNo=@StationNo and StationName=@StationName  and ver=@ver";
                                    connection.Execute(UpdateString, new { ApproveAccount = Program.LoginUser, ApproveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), model = SearchModel, pn = SearchPN, StationNo = SerachStationNo, StationName = SerachStationName, ver = SerachVer });
                                }
                                else
                                {
                                    string sql = "insert into atspndetails (item,model,pn,StationNo,StationName,ver,releaseremarks,status,createaccount,createtime,outCompany,ApproveAccount,ApproveTime) value (@item,@model,@pn,@StationNo,@StationName,@ver,@releaseremarks,@status,@createaccount,@createtime,@outCompany,@ApproveAccount,@ApproveTime)";
                                    connection.Execute(sql, new { item = Item, model = SearchModel, pn = SearchPN, StationNo = SerachStationNo, StationName = SerachStationName, ver = SerachVer, releaseremarks = data.releaseremarks, status = "Approved", createaccount = Program.LoginUser, createtime = DateTime.Now, outCompany = settingDb.WarningItem, ApproveAccount = Program.LoginUser, ApproveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                                }
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }
                    btn_application_Click(null, null);
                    AntdUI.Message.success(this, "操作成功！", Font);
                }
            }
            else
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    var data = (dynamic)e.Record;
                    string DirectionShow = "";
                    FolderBrowserDialog dialog = new FolderBrowserDialog();
                    System.Windows.Forms.DialogResult result = dialog.ShowDialog();
                    if (result == System.Windows.Forms.DialogResult.Cancel)
                    {
                        return;
                    }
                    DirectionShow = dialog.DirectoryPath.Trim();
                    string SearchModel = data.model;
                    string SearchPN = data.pn;
                    int SerachStationNo = data.StationNo;
                    string SerachStationName = data.StationName;
                    string SerachVer = data.ver;
                    var itemFtp = listsettings.FirstOrDefault().WarningValueSet;
                    string DSFTPDir = $"ATSDeploySystem/" + SearchModel + "/" + SearchPN + "/" + SerachStationNo + "_" + SerachStationName + "/" + SerachVer;
                    FtpHelper ftp = new FtpHelper(itemFtp, DSFTPDir, Program.FTPLoginUser, Program.FTPLoginPasswd);
                    ftp.DownloadAllFile(DirectionShow + "/" + SearchPN);
                    AntdUI.Message.success(this, "下載完成！", Font);
                }
            }
        }
    }

    public class AtsPlus : atspndetails
    {
        public AntdUI.CellLink[] btns
        {
            get; set;
        }
    }
}
