using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using MySql.Data.MySqlClient;
using Dapper;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Sunny.UI;


namespace ATSDeploySystem
{
    struct ATSDeployUpdateSQLDetails
    {
        public string model;
        public string pn;
        public string stationno;
        public string stationname;
        public string ver;
        public string status;
        public string createaccount;
        public string createtime;
        public string approveaccount;
        public string approvetime;
    }
    public partial class ATSDeployForm : UIForm
    {
        public string CheckAdimn = "";
        public string LoginAccount = "";
		public string CompanyCode = "";

		List<string> UpdateListTemp;
        private float X;
        private float Y;
		private List<warningdetailssettingtable> listsettings = new List<warningdetailssettingtable>();
		private List<warningdetailssettingtable> listsettingDb = new List<warningdetailssettingtable>();

		private warningdetailssettingtable localftpsettings=new warningdetailssettingtable();

		public ATSDeployForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (CheckAdimn == "Admin")
                panel1.Visible = true;
            else
                panel1.Visible = false;
            txt_model.Items.Clear();
            txt_pn.Items.Clear();
            MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(PublicConn);
            string searchstring = string.Format("select  DISTINCT  Model,PN from {0}", SQLTableList.TablePNRoutingDetails);
            MySqlCommand CMDTemp = new MySqlCommand(searchstring, PublicConn);
            MySqlDataReader DRTemp = CMDTemp.ExecuteReader();
            while (DRTemp.Read())
            {
                if (!txt_model.Items.Contains(DRTemp.GetString("Model")))
                {
                    txt_model.Items.Add(DRTemp.GetString("Model"));
                }
                if (!txt_pn.Items.Contains(DRTemp.GetString("PN")))
                {
                    txt_pn.Items.Add(DRTemp.GetString("PN"));
                }
            }
            DRTemp.Close();
            CMDTemp.Dispose();
            SQLCommunicationFunction.CloseSqlConn(PublicConn);

			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = "select * from warningdetailssettingtable where FormControl='FtpConnection2'";
				listsettings = connection.Query<warningdetailssettingtable>(sql).ToList();

			    sql = "select * from warningdetailssettingtable where FormControl='DbConnection'";
				listsettingDb = connection.Query<warningdetailssettingtable>(sql).ToList();

                localftpsettings = listsettings.Find(x => x.WarningItem == "NYC");
			}
		}

        private void setTag(Control cons)
        {
            foreach (Control con in cons.Controls)
            {
                con.Tag = con.Width + ":" + con.Height + ":" + con.Left + ":" + con.Top + ":" + con.Font.Size;
                if (con.Controls.Count > 0)
                {
                    setTag(con);
                }
            }
        }

        private void setControls(float newx, float newy, Control cons)
        {
            foreach (Control con in cons.Controls)
            {
                if (con.Name == "dataGridView2" || con.Name == "dataGridView1" || con.Name == "dataGridView1")
                {
                    string[] mytag = con.Tag.ToString().Split(new char[] { ':' });
                    float a = Convert.ToSingle(mytag[0]) * newx;
                    con.Width = (int)a;
                    a = Convert.ToSingle(mytag[1]) * newy;
                    con.Height = (int)a;
                    a = Convert.ToSingle(mytag[2]) * newx;
                    con.Left = (int)a;
                    a = Convert.ToSingle(mytag[3]) * newy;
                    con.Top = (int)a;
                    //Single currentSize = Convert.ToSingle(mytag[4]) * Math.Min(newx, newy);
                    //con.Font = new Font(con.Font.Name, currentSize, con.Font.Style, con.Font.Unit);
                    if (con.Controls.Count > 1)
                    {
                        setControls(newx, newy, con);
                    }
                }
                else
                {
                    string[] mytag = con.Tag.ToString().Split(new char[] { ':' });
                    float a = Convert.ToSingle(mytag[0]) * newx;
                    con.Width = (int)a;
                    a = Convert.ToSingle(mytag[1]) * newy;
                    con.Height = (int)a;
                    a = Convert.ToSingle(mytag[2]) * newx;
                    con.Left = (int)a;
                    a = Convert.ToSingle(mytag[3]) * newy;
                    con.Top = (int)a;
                    Single currentSize = Convert.ToSingle(mytag[4]) * Math.Min(newx, newy);
                    if (currentSize != 0)
                        con.Font = new Font(con.Font.Name, currentSize, con.Font.Style, con.Font.Unit);
                    if (con.Controls.Count > 1)
                    {
                        setControls(newx, newy, con);
                    }
                }
            }
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            float newx = (this.Width) / X;
            float newy = (this.Height) / Y;
            setControls(newx, newy, this);
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btu_update_Click(object sender, EventArgs e)
        {
            if (dg_StationShow.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中需要查看的站别信息", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (txt_releaseremarks.Text.Trim() == "")
            {
                MessageBox.Show("请输入上传程序版本说明", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            { }

            string SerachModel = dg_StationShow.SelectedRows[0].Cells[0].Value.ToString();
            string SerachPN = dg_StationShow.SelectedRows[0].Cells[1].Value.ToString();
            string SearchStationNo = dg_StationShow.SelectedRows[0].Cells[2].Value.ToString();
            string SearchStationName = dg_StationShow.SelectedRows[0].Cells[4].Value.ToString();
            string releaseremarks = txt_releaseremarks.Text.Trim();

            string DirectionShow = "";
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "请选择需要上传的ATS文件夹";
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.Cancel)
            {
                return;
            }
            DirectionShow = dialog.SelectedPath.Trim();
            //所有文件路径
            string[] AllFileLocationSaveArray = Directory.GetFiles(@DirectionShow);
            string[] AllFileNameSaveArray = new string[AllFileLocationSaveArray.Length];
            for (int i = 0; i < AllFileLocationSaveArray.Length; i++)
            {
                AllFileNameSaveArray[i] = AllFileLocationSaveArray[i].Split(new string[] { "\\" }, StringSplitOptions.None)[AllFileLocationSaveArray[i].Split(new string[] { "\\" }, StringSplitOptions.None).Length - 1];
            }
            //所有文件夹路径
            string[] AllFolderSaveArray = Directory.GetDirectories(DirectionShow);
            List<string> AllFolderNameSaveArray = AllFolderSaveArray.Select(d => d.Substring(d.LastIndexOf("\\") + 1)).ToList();

            if (AllFileNameSaveArray.Contains("Application.exe") && AllFileNameSaveArray.Contains("Setting.ini") && AllFileNameSaveArray.Contains("spec.dat"))
            {
                ATSDeployUpdateSQLDetails TempUpdatePNDetails = new ATSDeployUpdateSQLDetails { };
                TempUpdatePNDetails.model = SerachModel;
                TempUpdatePNDetails.pn = SerachPN;
                TempUpdatePNDetails.stationno = SearchStationNo;
                TempUpdatePNDetails.stationname = SearchStationName;
                TempUpdatePNDetails.ver = DateTime.Now.ToString("ffffyyyyHHMMmmddss");
                TempUpdatePNDetails.status = "create";
                TempUpdatePNDetails.createaccount = this.LoginAccount;
                TempUpdatePNDetails.createtime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                TempUpdatePNDetails.approveaccount = "";
                TempUpdatePNDetails.approvetime = "";
                long Id = SnowFlakeId.Instance().Next();

				this.ShowStatusForm(100, "文檔開始上傳......", 0);
                decimal i = 0;
				int errorNum = 0;
				foreach (var setting in listsettings)
                {
                    i++;
					try
                    {
						CompanyCode = setting.WarningItem;
						this.SetStatusFormDescription(CompanyCode + "開始上傳...");
                        var dbSetting = listsettingDb.FirstOrDefault(x => x.WarningItem == CompanyCode);
                        FtpHelper ftp = new FtpHelper(setting.WarningValueSet, "ATSDeploySystem", Program.FTPLoginUser, Program.FTPLoginPasswd);
                        if (!ftp.IsConnect())
                        {
							this.SetStatusFormDescription(CompanyCode + "未開啟ftp連接");
							this.SetStatusFormStepIt((int)(i * 100 / listsettings.Count));
							errorNum++;
							continue;
                        }
                        string ATSDeploySaveLocation = $"ATSDeploySystem/" + TempUpdatePNDetails.model + "/" + TempUpdatePNDetails.pn + "/" + TempUpdatePNDetails.stationno + "_" + TempUpdatePNDetails.stationname + "/" + TempUpdatePNDetails.ver;

                        ftp.MakeDir(ATSDeploySaveLocation);
                        ftp.UploadDirectory(DirectionShow, ATSDeploySaveLocation);

                        using (var connection = new MySqlConnection(dbSetting.WarningValueSet))
                        {
                            string sql = "insert into atspndetails (item,model,pn,StationNo,StationName,ver,releaseremarks,status,createaccount,createtime,outCompany) value (@item,@model,@pn,@StationNo,@StationName,@ver,@releaseremarks,@status,@createaccount,@createtime,@outCompany)";
                            connection.Execute(sql, new { item = Id, model = TempUpdatePNDetails.model, pn = TempUpdatePNDetails.pn, StationNo = TempUpdatePNDetails.stationno, StationName = TempUpdatePNDetails.stationname, ver = TempUpdatePNDetails.ver, releaseremarks = releaseremarks, status = TempUpdatePNDetails.status, createaccount = TempUpdatePNDetails.createaccount, createtime = TempUpdatePNDetails.createtime, outCompany = CompanyCode });
                        }
                        this.SetStatusFormDescription(CompanyCode + "上傳完成");
                        this.SetStatusFormStepIt((int)(i * 100 / listsettings.Count));
					}
                    catch(Exception ex)
                    {
						this.SetStatusFormDescription(CompanyCode + ex.ToString());
						this.SetStatusFormStepIt();
                        errorNum++;
						continue;
                    }
				}
				this.HideStatusForm();
                if (errorNum == 0)
                {
                    this.ShowSuccessDialog2("ATS上传自动部署成功！！！");
                }
                else
                {
                    this.ShowErrorDialog2("ATS上传自动部署部分成功，失敗廠商數量為：" + errorNum);
				}
                button4_Click(null, null);
            }
            else
            {
                MessageBox.Show("当前文件夹中未包含ATS程序运行的必要文件，请确认！！！\n例如:\nApplication.exe\nSetting.ini\nspec.dat", "错误提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static void WriteLog(string FileName, string sContent)
        {
            if (!File.Exists(FileName))
            {
                StreamWriter myFile;
                myFile = File.AppendText(FileName);
                myFile.Close();
            }

            while (true)
            {
                try
                {
                    StreamWriter sr = File.AppendText(FileName);
                    sr.WriteLine(sContent);
                    sr.Close();
                    break;
                }
                catch
                {
                    System.Threading.Thread.Sleep(10);
                    continue;
                }
            }
        }

        private void btu_serach_Click(object sender, EventArgs e)
        {
            string SearchModel = txt_model.Text.Trim();
            string SearchPN = txt_pn.Text.Trim();
            if (SearchModel == "")
            {
                MessageBox.Show("请输入机种", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_model.Focus();
                return;
            }
            else if (SearchPN == "")
            {
                MessageBox.Show("请输入料号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_pn.Focus();
                return;
            }
            else
            {
                dg_StationShow.Rows.Clear();
                MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                string SerchString = string.Format("select Model,PN,StationNo,StationStyle,StationName from {0} where model='{1}' and PN='{2}' and TerminalStatus='{3}'", SQLTableList.TablePNRoutingDetails, SearchModel, SearchPN, "Approved");
                SQLCommunicationFunction.OpenSqlConn(TempConn);
                DataTable Searchtable = SQLCommunicationFunction.GetTables(TempConn, SerchString);
                SQLCommunicationFunction.CloseSqlConn(TempConn);
                for (int i = 0; i < Searchtable.Rows.Count; i++)
                {
                    dg_StationShow.Rows.Add();
                    dg_StationShow.Rows[dg_StationShow.Rows.Count - 1].Cells[0].Value = Searchtable.Rows[i][0].ToString();
                    dg_StationShow.Rows[dg_StationShow.Rows.Count - 1].Cells[1].Value = Searchtable.Rows[i][1].ToString();
                    dg_StationShow.Rows[dg_StationShow.Rows.Count - 1].Cells[2].Value = Searchtable.Rows[i][2].ToString();
                    dg_StationShow.Rows[dg_StationShow.Rows.Count - 1].Cells[3].Value = Searchtable.Rows[i][3].ToString();
                    dg_StationShow.Rows[dg_StationShow.Rows.Count - 1].Cells[4].Value = Searchtable.Rows[i][4].ToString();
                }
                if (dg_StationShow.Rows.Count < 1)
                {
                    MessageBox.Show("查询无此料号信息，请联系IE确认Routing是否建立", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dg_StationShow.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中需要查看的站别信息", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string SearchModel = dg_StationShow.SelectedRows[0].Cells[0].Value.ToString();
            string SearchPN = dg_StationShow.SelectedRows[0].Cells[1].Value.ToString();
            string SerachStationNo = dg_StationShow.SelectedRows[0].Cells[2].Value.ToString();
            string SerachStationName = dg_StationShow.SelectedRows[0].Cells[4].Value.ToString();


            dg_ShowATSdeployDetails.Rows.Clear();
            MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
            string SerchString = string.Format("select model,pn,StationNo,StationName,ver,status,createaccount,createtime,approveaccount,approvetime,releaseremarks from {0} where model='{1}' and PN='{2}' and StationNo='{3}' and  StationName='{4}'", SQLTableList.TableATSPNDetails, SearchModel, SearchPN, SerachStationNo, SerachStationName);
            SQLCommunicationFunction.OpenSqlConn(TempConn);
            DataTable Searchtable = SQLCommunicationFunction.GetTables(TempConn, SerchString);
            SQLCommunicationFunction.CloseSqlConn(TempConn);
            for (int i = 0; i < Searchtable.Rows.Count; i++)
            {
                dg_ShowATSdeployDetails.Rows.Add();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[0].Value = Searchtable.Rows[i][0].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[1].Value = Searchtable.Rows[i][1].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[2].Value = Searchtable.Rows[i][2].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[3].Value = Searchtable.Rows[i][3].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[4].Value = Searchtable.Rows[i][4].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[5].Value = Searchtable.Rows[i][5].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[6].Value = Searchtable.Rows[i][6].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[7].Value = Searchtable.Rows[i][7].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[8].Value = Searchtable.Rows[i][8].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[9].Value = Searchtable.Rows[i][9].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[10].Value = Searchtable.Rows[i][10].ToString();
            }
            if (dg_ShowATSdeployDetails.Rows.Count < 1)
            {
                MessageBox.Show("查询无此站别信息，请联系PE确认是否有上传ATS", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


        }

        private void btu_Approve_Click(object sender, EventArgs e)
        {
            if (CheckAdimn != "Admin")
            {
                MessageBox.Show("非管理员权限无法执行此动作，请确认", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dg_ShowATSdeployDetails.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中需要Approve的ATS版本信息", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (DialogResult.Yes == MessageBox.Show("Approve当前版本会同步禁用其他版本，请确认是否Approve当前版本？", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.Information))
            {
                string SearchModel = dg_ShowATSdeployDetails.SelectedRows[0].Cells[0].Value.ToString();
                string SearchPN = dg_ShowATSdeployDetails.SelectedRows[0].Cells[1].Value.ToString();
                string SerachStationNo = dg_ShowATSdeployDetails.SelectedRows[0].Cells[2].Value.ToString();
                string SerachStationName = dg_ShowATSdeployDetails.SelectedRows[0].Cells[3].Value.ToString();
                string SerachVer = dg_ShowATSdeployDetails.SelectedRows[0].Cells[4].Value.ToString();

                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string UpdateString = "update atspndetails set status='Frozen' where model=@model and pn=@pn and StationNo=@StationNo and StationName=@StationName and status='Approved'";
                    connection.Execute(UpdateString, new { model = SearchModel, pn = SearchPN, StationNo = SerachStationNo, StationName = SerachStationName });

                    UpdateString = "update atspndetails set status='Approved',ApproveAccount=@ApproveAccount,ApproveTime=@ApproveTime where  model=@model and pn=@pn and StationNo=@StationNo and StationName=@StationName  and ver=@ver";
                    connection.Execute(UpdateString, new { ApproveAccount = LoginAccount, ApproveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), model = SearchModel, pn = SearchPN, StationNo = SerachStationNo, StationName = SerachStationName, ver = SerachVer });
                }
                foreach (var settingDb in listsettingDb)
                {
                    try
                    {
                        using (var connection = new MySqlConnection(settingDb.WarningValueSet))
                        {
                            string UpdateString = "update atspndetails set status='Frozen' where model=@model and pn=@pn and StationNo=@StationNo and StationName=@StationName and status='Approved'";
                            connection.Execute(UpdateString, new { model = SearchModel, pn = SearchPN, StationNo = SerachStationNo, StationName = SerachStationName });

                            UpdateString = "update atspndetails set status='Approved',ApproveAccount=@ApproveAccount,ApproveTime=@ApproveTime where  model=@model and pn=@pn and StationNo=@StationNo and StationName=@StationName  and ver=@ver";
                            connection.Execute(UpdateString, new { ApproveAccount = LoginAccount, ApproveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), model = SearchModel, pn = SearchPN, StationNo = SerachStationNo, StationName = SerachStationName, ver = SerachVer });
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
                button4_Click(null, null);
            }
            else { }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string SearchModel = txt_model.Text.Trim();
            string SearchPN = txt_pn.Text.Trim();
            if (SearchModel == "")
            {
                MessageBox.Show("请输入机种", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_model.Focus();
                return;
            }
            else if (SearchPN == "")
            {
                MessageBox.Show("请输入料号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_pn.Focus();
                return;
            }
            else
            {
            }
            dg_ShowATSdeployDetails.Rows.Clear();
            MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
            string SerchString = string.Format("select model,pn,StationNo,StationName,ver,status,createaccount,createtime,approveaccount,approvetime,releaseremarks from {0} where model='{1}' and PN='{2}'", SQLTableList.TableATSPNDetails, SearchModel, SearchPN);
            SQLCommunicationFunction.OpenSqlConn(TempConn);
            DataTable Searchtable = SQLCommunicationFunction.GetTables(TempConn, SerchString);
            SQLCommunicationFunction.CloseSqlConn(TempConn);
            for (int i = 0; i < Searchtable.Rows.Count; i++)
            {
                dg_ShowATSdeployDetails.Rows.Add();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[0].Value = Searchtable.Rows[i][0].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[1].Value = Searchtable.Rows[i][1].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[2].Value = Searchtable.Rows[i][2].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[3].Value = Searchtable.Rows[i][3].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[4].Value = Searchtable.Rows[i][4].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[5].Value = Searchtable.Rows[i][5].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[6].Value = Searchtable.Rows[i][6].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[7].Value = Searchtable.Rows[i][7].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[8].Value = Searchtable.Rows[i][8].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[9].Value = Searchtable.Rows[i][9].ToString();
                dg_ShowATSdeployDetails.Rows[dg_ShowATSdeployDetails.Rows.Count - 1].Cells[10].Value = Searchtable.Rows[i][10].ToString();
            }
            if (dg_ShowATSdeployDetails.Rows.Count < 1)
            {
                MessageBox.Show("查询无此站别信息，请联系PE确认是否有上传ATS", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dg_ShowATSdeployDetails.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中需要Approve的ATS版本信息", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                string SearchModel = dg_ShowATSdeployDetails.SelectedRows[0].Cells[0].Value.ToString();
                string SearchPN = dg_ShowATSdeployDetails.SelectedRows[0].Cells[1].Value.ToString();
                string SerachStationNo = dg_ShowATSdeployDetails.SelectedRows[0].Cells[2].Value.ToString();
                string SerachStationName = dg_ShowATSdeployDetails.SelectedRows[0].Cells[3].Value.ToString();
                string SerachVer = dg_ShowATSdeployDetails.SelectedRows[0].Cells[4].Value.ToString();
                string SearchStatus = dg_ShowATSdeployDetails.SelectedRows[0].Cells[5].Value.ToString(); ;
                if (SearchStatus != "Approved")
                {
                    MessageBox.Show("当前选中ATS版本信息为非Approved的版本，无需禁用", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                }
                //新版本Approve
                string UpdateString = string.Format("update {0} set status='Frozen',ApproveAccount='{1}',ApproveTime='{2}' where  model='{3}' and pn='{4}' and StationNo='{5}' and StationName='{6}'  and ver='{7}'", SQLTableList.TableATSPNDetails, LoginAccount, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), SearchModel, SearchPN, SerachStationNo, SerachStationName, SerachVer);
                MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                SQLCommunicationFunction.OpenSqlConn(TempConn);
                MySqlCommand TempCmd = new MySqlCommand(UpdateString, TempConn);
                TempCmd.ExecuteNonQuery();
                TempCmd.Dispose();
                SQLCommunicationFunction.CloseSqlConn(TempConn);

                foreach (var dbString in listsettingDb)
                {
                    try
                    {
                        using (var connection = new MySqlConnection(dbString.WarningValueSet))
                        {
                            connection.Open();
                            connection.Execute(UpdateString);
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
                button4_Click(null, null);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dg_ShowATSdeployDetails.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中需要下载的ATS版本信息", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                string DirectionShow = "";
                FolderBrowserDialog dialog = new FolderBrowserDialog();
                dialog.Description = "请选择文件保存路径";
                DialogResult result = dialog.ShowDialog();
                if (result == System.Windows.Forms.DialogResult.Cancel)
                {
                    return;
                }
                DirectionShow = dialog.SelectedPath.Trim();
                string SearchModel = dg_ShowATSdeployDetails.SelectedRows[0].Cells[0].Value.ToString();
                string SearchPN = dg_ShowATSdeployDetails.SelectedRows[0].Cells[1].Value.ToString();
                string SerachStationNo = dg_ShowATSdeployDetails.SelectedRows[0].Cells[2].Value.ToString();
                string SerachStationName = dg_ShowATSdeployDetails.SelectedRows[0].Cells[3].Value.ToString();
                string SerachVer = dg_ShowATSdeployDetails.SelectedRows[0].Cells[4].Value.ToString();
                var itemFtp = listsettings.FirstOrDefault().WarningValueSet;
				string DSFTPDir = $"ATSDeploySystem/" + SearchModel + "/" + SearchPN + "/" + SerachStationNo + "_" + SerachStationName + "/" + SerachVer;
                this.ShowProcessForm(200);
				FtpHelper ftp = new FtpHelper(itemFtp, DSFTPDir, Program.FTPLoginUser, Program.FTPLoginPasswd);
                ftp.DownloadAllFile(DirectionShow + "/" + SearchPN);
				this.HideProcessForm();
                this.ShowSuccessDialog2("ATS下载成功");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string InsertCMD = "";
            if (txt_ID.Text == "")
            {
                MessageBox.Show("請輸入維護人員工號", "提示！", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_ID.Focus();
                return;
            }
            else if (txt_Name.Text == "")
            {
                MessageBox.Show("請輸入維護人員姓名", "提示！", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_ID.Focus();
                return;
            }
            else if (txt_Function.Text == "")
            {
                MessageBox.Show("請輸入執行動作", "提示！", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_ID.Focus();
                return;
            }
            else
            {
                string InsertID = txt_ID.Text.Trim();
                string InsertName = txt_Name.Text.Trim();
                string FormateForm = "ATS自动部署";
                //查詢系統中是否有此人信息
                string CheckPersionExit = "";
                CheckPersionExit = string.Format("select count(1) as count from {0} where ID='{1}' and Name='{2}' and UserForm= '{3}'", SQLTableList.SQLTableUserPermission, InsertID, InsertName, FormateForm);
                bool CheckResult = SQLCommunicationFunction.CheckTableExit(CheckPersionExit);
                if (txt_Function.Text == "刪除人員權限")
                {//系統中并無此人員信息
                    if (!CheckResult)
                    {
                        MessageBox.Show("動作執行錯誤，系統中并無此人員信息，請核實！！！", "錯誤提示！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    else
                    {
                        InsertCMD = string.Format("delete from {0} where ID='{1}' and Name='{2}' and UserForm= '{3}'", SQLTableList.SQLTableUserPermission, InsertID, InsertName, FormateForm);
                        DialogResult AAA = MessageBox.Show("請確認是否刪除此人員權限？", "刪除提示！！！", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (AAA == DialogResult.No)
                            return;
                    }
                }
                else if (CheckResult)
                {
                    MessageBox.Show("動作執行錯誤，此人員信息已經存在，無需添加，請核實！！！", "錯誤提示！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else if (txt_Function.Text == "增加管理員")
                {
                    InsertCMD = string.Format("insert into {0} (ID,Name ,Permission,UserForm) value ('{1}','{2}','{3}','{4}')", SQLTableList.SQLTableUserPermission, InsertID, InsertName, "Admin", FormateForm);
                }
                else if (txt_Function.Text == "增加作業員")
                {
                    InsertCMD = string.Format("insert into {0} (ID,Name ,Permission,UserForm) value ('{1}','{2}','{3}','{4}')", SQLTableList.SQLTableUserPermission, InsertID, InsertName, "Normal", FormateForm);
                }
                else
                {
                    MessageBox.Show("動作執行錯誤，您當前無權限執行此動作！！！", "錯誤提示！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(PublicConn);
            MySqlCommand UpdatePermissionCmd = new MySqlCommand(InsertCMD, PublicConn);
            int UpdatePermissionCheck = UpdatePermissionCmd.ExecuteNonQuery();
            SQLCommunicationFunction.CloseSqlConn(PublicConn);
            if (UpdatePermissionCheck == 1)
            {
                MessageBox.Show("人員權限修改成功！", "提示！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_ID.Text = "";
                txt_Name.Text = "";
                txt_Function.Text = "";
                button5_Click(null, null);
                return;
            }
            else
            {
                MessageBox.Show("人員權限修改失敗，請檢查相關設定！", "提示！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string InsertCmd = string.Format("select ID,Name,Permission from {0} where UserForm='{1}'", SQLTableList.SQLTableUserPermission, "ATS自动部署");
            MySqlConnection SearchConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(SearchConn);
            DataTable dt = SQLCommunicationFunction.GetTables(SearchConn, InsertCmd);
            SQLCommunicationFunction.CloseSqlConn(SearchConn);
            this.dataGridView2.DataSource = dt;
        }

		private void btnSync_Click(object sender, EventArgs e)
		{
			if (DialogResult.Yes == MessageBox.Show("同步外包商？", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.Information))
			{
				string SearchModel = dg_ShowATSdeployDetails.SelectedRows[0].Cells[0].Value.ToString();
				string SearchPN = dg_ShowATSdeployDetails.SelectedRows[0].Cells[1].Value.ToString();
				string SerachStationNo = dg_ShowATSdeployDetails.SelectedRows[0].Cells[2].Value.ToString();
				string SerachStationName = dg_ShowATSdeployDetails.SelectedRows[0].Cells[3].Value.ToString();
				string SerachVer = dg_ShowATSdeployDetails.SelectedRows[0].Cells[4].Value.ToString();


				FtpHelper ftp = new FtpHelper(localftpsettings.WarningValueSet, "ATSDeploySystem", Program.FTPLoginUser, Program.FTPLoginPasswd);
				string ATSDeploySaveLocation = $"ATSDeploySystem/" + SearchModel + "/" + SearchPN + "/" + SerachStationNo + "_" + SerachStationName + "/" + SerachVer;
                string localAdress = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                //string localAdress = @"C:\Users\22001131\AppData\Local\Temp\f9854329-b1bb-4479-87b4-33cbb2b18c59";
				ftp.DownloadDirectory(localAdress, ATSDeploySaveLocation);
				atspndetails nycEntity = null;
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					string searchSql = "select * from atspndetails where ver=@ver";
					nycEntity = connection.Query<atspndetails>(searchSql, new { ver = SerachVer }).FirstOrDefault();
				}
				foreach (var settingDb in listsettingDb)
				{
					try
					{
                        if (settingDb.WarningItem == "HHT")
                        {
                            string ss = "";
                        }
						using (var connection = new MySqlConnection(settingDb.WarningValueSet))
						{
                            string searchSql = "select * from atspndetails where ver=@ver";
                            var entity = connection.Query<atspndetails>(searchSql,new { ver= SerachVer }).FirstOrDefault();
                            if (entity == null)
                            {
                                nycEntity.outCompany = settingDb.WarningItem;
								string UpdateString = "update atspndetails set status='Frozen' where model=@model and pn=@pn and StationNo=@StationNo and StationName=@StationName and status='Approved'";
								connection.Execute(UpdateString, new { model = SearchModel, pn = SearchPN, StationNo = SerachStationNo, StationName = SerachStationName });
								string insertSql = @"insert into atspndetails(item,model,pn,StationNo,StationName,ver,releaseremarks,status,createaccount,createtime,approveaccount,approvetime,outCompany)values(@item,@model,@pn,@StationNo,@StationName,@ver,@releaseremarks,@status,@createaccount,@createtime,@approveaccount,@approvetime,@outCompany)";
                                connection.Execute(insertSql, nycEntity);

								FtpHelper ftpRomote = new FtpHelper(listsettings.Find(x=>x.WarningItem == nycEntity.outCompany).WarningValueSet, "ATSDeploySystem", Program.FTPLoginUser, Program.FTPLoginPasswd);
								ftpRomote.MakeDir(ATSDeploySaveLocation);
								ftpRomote.UploadDirectory(Path.Combine(localAdress, ATSDeploySaveLocation), ATSDeploySaveLocation);
							}
						}
					}
					catch
					{
						continue;
					}
				}
				Directory.Delete(localAdress, true); // 删除临时目录及其内容
                this.ShowSuccessDialog2("同步完成");
			}
			else { }
		}
	}
}
