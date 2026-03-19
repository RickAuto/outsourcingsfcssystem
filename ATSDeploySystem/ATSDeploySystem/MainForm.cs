using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using ATSDeploySystem.V4;
using MySql.Data.MySqlClient;
using Dapper;
using System.Reflection;
using Sunny.UI;
using Sunny.UI.Win32;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace ATSDeploySystem
{
    public partial class MainForm : UIForm2
    {
		string ver = Assembly.GetExecutingAssembly().GetName().Version.ToString();
        List<otherscompany_menu_button> listMenu =new List<otherscompany_menu_button>();
		public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
			this.Text = "SFCS生产管控系统_" + ver;

            this.Text = this.Text + "|登陸者:" + Program.LoginUser;

            this.Text = this.Text + "(" + Program.CompanyCode + ")";
            CheckVersionWithServer();
            //InitializeTimer();
            InitPermission();
            //InitMenu();

        }

        private void button4_Click(object sender, EventArgs e)
        {
			RoutingCreateForm FormShow = new RoutingCreateForm();
			FormShow.LoginAccount = Program.LoginUser;
			FormShow.CheckAdimn = Program.Permission;
            FormShow.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
			LRMOUpdateForm FormShow = new LRMOUpdateForm();
			FormShow.LoginAccount = Program.LoginUser;
			FormShow.CheckAdimn = Program.Permission;
			FormShow.Show();
		}

        private void button1_Click(object sender, EventArgs e)
        {
			ATSDeployForm FormShow = new ATSDeployForm();
			FormShow.LoginAccount = Program.LoginUser;
			FormShow.CheckAdimn = Program.Permission;
            FormShow.Show();

		}

        private void button3_Click(object sender, EventArgs e)
        {
            OtherCompanyATSDownload AAATepm = new OtherCompanyATSDownload();
            AAATepm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OthersCompanyProductionSerachForm AAATepm = new OthersCompanyProductionSerachForm();
            AAATepm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OthersCompanyPackingForm AAATepm = new OthersCompanyPackingForm();
            AAATepm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OthersCompanyPackingPrintForm AAATepm = new OthersCompanyPackingPrintForm();
            AAATepm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            UserManager userManager = new UserManager();
            userManager.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MasterData masterData = new MasterData();
            masterData.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            frmRepairOld repair = new frmRepairOld();
            repair.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            frmHoldOld hold = new frmHoldOld();
            hold.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            frmSetting setting = new frmSetting();
            setting.Show();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            frmUpdate update = new frmUpdate();
            update.Show();
        }

        private System.Timers.Timer checkVersionTimer;
        private void InitializeTimer()
        {
			checkVersionTimer = new System.Timers.Timer(7200000); // 設置計時器間隔為半個小時
			//checkVersionTimer = new System.Timers.Timer(10000); // 設置計時器間隔為1小時
			checkVersionTimer.Elapsed += OnTimedEvent; // 註冊事件處理程序
            checkVersionTimer.AutoReset = true; // 設置為自動重複執行
            checkVersionTimer.Enabled = true; // 啟動計時器
        }

        private void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            CheckVersionWithServer(); // 調用檢查版本的函數
        }

        private void CheckVersionWithServer()
        {
            try
            {
                string ver = Assembly.GetExecutingAssembly().GetName().Version.ToString();
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sql = "select count(1) from versioncheck where VersionNumber=@VersionNumber and VersionStatus='Approved'";
                    var hasValue = connection.ExecuteScalar<int>(sql, new { VersionNumber = ver });
                    if (hasValue == 0)
                    {
                        sql = "select * from versioncheck where  VersionStatus='Approved' order by Time desc";
                        var version = connection.Query<versioncheck>(sql).FirstOrDefault();
                        this.ShowInfoDialog2("發現新版本！當前版本: " + ver + "，服務器版本: " + version.VersionNumber+",請重新啟動程式！");
                        Application.Exit();
                    }

                }
            }
            catch (Exception ex)
            {
            }
        }

        private void InitPermission()
        {
            button4.Enabled = false;
            button2.Enabled = false;
            button1.Enabled = false;
            button9.Enabled = false;
            btnUpdate.Enabled = false;
            btnSetting.Enabled = false;
            if (Program.CompanyCode == "NYC")
            {
                if (Program.UserForm.Contains("Routing创建"))
                {
                    button4.Enabled = true;
                }
                if (Program.UserForm.Contains("LR工单上传"))
                {
                    button2.Enabled = true;
                }
                if (Program.UserForm.Contains("ATS自动部署"))
                {
                    button1.Enabled = true;
                }
                if (Program.UserForm.Contains("程式更新"))
                {
                    btnUpdate.Enabled = true;
                }
                if (Program.UserForm.Contains("主數據維護"))
                {
                    button9.Enabled = true;
                }
                if (Program.UserForm.Contains("設定資料"))
                {
                    btnSetting.Enabled = true;
                }
            }
		}

		private void btnPrinter_Click(object sender, EventArgs e)
		{
			frmPrinter FormShow = new frmPrinter();
			FormShow.Show();
		}

        private void InitMenu()
        {
            uiFlowLayoutPanel1.Clear();
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                listMenu = connection.Query<otherscompany_menu_button>("SELECT * FROM otherscompany_menu_button order by seq").ToList();
                foreach (var menu in listMenu) 
                {
                    if (menu.Type == "LINE")
                    {
                        UILine line = new UILine();
                        line.Text = menu.Text;
                        line.Name = menu.Name;
                        line.TextAlign = ContentAlignment.MiddleLeft;
                        line.Location = new Point(menu.LocationX, menu.LocationY);
                        if (menu.Width > 0)
                        {
                            line.Size = new Size(menu.Width, menu.Height);
                        }
                        else
                        {
                            line.Size = new Size(this.Width - 30, menu.Height);
                        }
                        uiFlowLayoutPanel1.Controls.Add(line);
                    }
                    else
                    {
                        UIButton btn = new UIButton();
                        btn.Text = menu.Text;
                        btn.Name = menu.Name;
                        btn.Location = new Point(menu.LocationX, menu.LocationY);
                        btn.Size = new Size(menu.Width, menu.Height);
                        //btn.Style = (UIStyle)menu.Style;
                        btn.Click += new EventHandler(btnAll_Click);
                        uiFlowLayoutPanel1.Controls.Add(btn);
                    }

                }
            }
            uiFlowLayoutPanel1.Update();

        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            var btn = (UIButton)sender;
            switch (btn.Name)
            {
                case "SfcsMo":
                    frmInputStation frmInputStation = new frmInputStation(btn.Text);
                    frmInputStation.Show();
                    break;
                case "AtsDownLoad":
                    OtherCompanyATSDownload AtsDownLoad = new OtherCompanyATSDownload();
                    AtsDownLoad.Show();
                    break;
                case "Packing":
                    OthersCompanyPackingForm Packing = new OthersCompanyPackingForm();
                    Packing.Show();
                    break;
                case "PackingPrinter":
                    OthersCompanyPackingPrintForm PackingPrinter = new OthersCompanyPackingPrintForm();
                    PackingPrinter.Show();
                    break;
                case "Routing":
                    RoutingCreateForm Routing = new RoutingCreateForm();
                    Routing.LoginAccount = Program.LoginUser;
                    Routing.CheckAdimn = Program.Permission;
                    Routing.Show();
                    break;
                case "MoUpload":
                    LRMOUpdateForm FormShow = new LRMOUpdateForm();
                    FormShow.LoginAccount = Program.LoginUser;
                    FormShow.CheckAdimn = Program.Permission;
                    FormShow.Show();
                    break;
                case "AtsUpload":
                    ATSDeployForm AtsUpload = new ATSDeployForm();
                    AtsUpload.LoginAccount = Program.LoginUser;
                    AtsUpload.CheckAdimn = Program.Permission;
                    AtsUpload.Show();
                    break;
                case "Repair":
                    frmRepairOld repair = new frmRepairOld();
                    repair.Show();
                    break;
                case "Hold":
                    frmHoldOld hold = new frmHoldOld();
                    hold.Show();
                    break;
                case "Printer":
                    frmPrinter Printer = new frmPrinter();
                    Printer.Show();
                    break;
                case "User":
                    UserManager userManager = new UserManager();
                    userManager.Show();
                    break;
                case "BaseData":
                    MasterData masterData = new MasterData();
                    masterData.Show();
                    break;
                case "Setting":
                    frmSetting setting = new frmSetting();
                    setting.Show();
                    break;
                case "Update":
                    frmUpdate update = new frmUpdate();
                    update.Show();
                    break;
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            InitMenu();
        }
    }
}
