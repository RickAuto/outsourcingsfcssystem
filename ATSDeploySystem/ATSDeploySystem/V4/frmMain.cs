using AntdUI;
using ATSDeploySystem.V4.BasicSetting;
using ATSDeploySystem.V4.Other;
using ATSDeploySystem.V4.Report;
using ATSDeploySystem.V4.SFCS;
using ATSDeploySystem.V4.SFCS_BACK;
using ATSDeploySystem.V4.SFCS_PRE;
using Dapper;
using Sunny.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Button = AntdUI.Button;

namespace ATSDeploySystem.V4
{
    public partial class frmMain : AntdUI.Window
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            string ver = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            this.Text = "SFCS生产管控系统_" + ver;
            this.windowBar.Text = "SFCS生产管控系统_" + ver;
            InitMenu();
            var globals = new AntdUI.SelectItem[] {
                new AntdUI.SelectItem("繁體中文","zh-TW"),
                new AntdUI.SelectItem("Chữ Quốc Ngữ‌","vi")
            };
            btn_global.Items.Clear();
            btn_global.Items.AddRange(globals);

            var lang = AntdUI.Localization.CurrentLanguage;
            if (lang.StartsWith("zh")) btn_global.SelectedValue = globals[0].Tag;
            else btn_global.SelectedValue = globals[1].Tag;
            btn_global.Text = btn_global.SelectedValue.ToString();
            #region 線上更新內容
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                notifyIcon1.Icon = this.Icon;
                string sql = "SELECT * FROM versioncheck where versionStatus='Approved' order by versionnumber desc";
                var version = connection.Query<versioncheck>(sql).FirstOrDefault();

                sql = "SELECT count(1) FROM version_read where Ver=@Ver and UserIp=@UserIp";
                var read = connection.ExecuteScalar<int>(sql, new { Ver = version.VersionNumber, UserIp = ToolHelper.DisplayLocalIP() });
                if (read == 0) notifyIcon1.ShowBalloonTip(2000, "已更新最新版本：" + version.VersionNumber, version.Marks ?? "", ToolTipIcon.Info);

                sql = "insert into version_read(Ver,UserIp,CreateTime)value(@Ver,@UserIp,@CreateTime)";
                connection.Execute(sql, new { Ver = version.VersionNumber, UserIp = ToolHelper.DisplayLocalIP(), CreateTime = DateTime.Now });
            }
            #endregion

        }

        private void InitMenu()
        {
            flowLayoutPanel1.Controls.Clear();
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var listMenu = connection.Query<otherscompany_menu_button>("SELECT * FROM otherscompany_menu_button order by seq").ToList();
                foreach (var menu in listMenu)
                {
                    if (menu.Type == "LINE")
                    {
                        Divider line = new Divider();
                        line.Text = menu.Text;
                        line.Name = menu.Name;
                        line.LocalizationText = menu.Name;
                        line.Orientation = TOrientation.Left;
                        line.Location = new Point(menu.LocationX, menu.LocationY);
                        if (menu.Width > 0)
                        {
                            line.Size = new Size(menu.Width, menu.Height);
                        }
                        else
                        {
                            line.Size = new Size(this.Width - 30, menu.Height);
                        }
                        flowLayoutPanel1.Controls.Add(line);
                    }
                    else
                    {
                        TTypeMini tt = TTypeMini.Primary;
                        Button btn = new Button();
                        btn.Text = menu.Text;
                        btn.Name = menu.Name;
                        btn.LocalizationText = menu.Name;
                        btn.Location = new Point(menu.LocationX, menu.LocationY);
                        btn.Size = new Size(menu.Width, menu.Height);
                        if (Enum.TryParse(menu.Style, out tt)) 
                        {
                            btn.Type = tt;
                            if(btn.Type == TTypeMini.Default)
                            {
                                btn.BorderWidth = 2;
                            }
                            if (btn.Type == TTypeMini.Info)
                            {
                                btn.BackColor = Color.GreenYellow;
                                btn.BackHover = Color.LightGreen;
                                btn.BorderWidth = 2;
                            }
                        }
                        btn.Click += new EventHandler(btnAll_Click);
                        flowLayoutPanel1.Controls.Add(btn);
                    }

                }
            }
            flowLayoutPanel1.Update();

        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            switch (btn.Name)
            {
                case "SfcsMo":
                    frmInputStation frmInputStation = new frmInputStation(btn.Text);
                    frmInputStation.Show();
                    break;
                case "AtsDownLoad":
                    //OtherCompanyATSDownload AtsDownLoad = new OtherCompanyATSDownload();
                    frmAtsDownLoad AtsDownLoad = new frmAtsDownLoad(btn.Text);
                    AtsDownLoad.Show();
                    break;
                case "Packing":
                    //OthersCompanyPackingForm Packing = new OthersCompanyPackingForm();
                    frmPacking Packing = new frmPacking(btn.Text);
                    Packing.Show();
                    break;
                case "PackingPrinter":
                    //OthersCompanyPackingPrintForm PackingPrinter = new OthersCompanyPackingPrintForm();
                    frmPackingPrinter PackingPrinter = new frmPackingPrinter(btn.Text);
                    PackingPrinter.Show();
                    break;
                case "Routing":
                    //RoutingCreateForm Routing = new RoutingCreateForm();
                    frmRoutingCreate Routing = new frmRoutingCreate(btn.Text);
                    //Routing.LoginAccount = Program.LoginUser;
                    //Routing.CheckAdimn = Program.Permission;
                    Routing.Show();
                    break;
                case "MoUpload":
                    frmMoUpload FormShow = new frmMoUpload(btn.Text);
                    FormShow.Show();
                    break;
                case "AtsUpload":
                    //ATSDeployForm AtsUpload = new ATSDeployForm();
                    frmAtsAutoUpload AtsUpload = new frmAtsAutoUpload(btn.Text);
                    AtsUpload.Show();
                    break;
                case "Repair":
                    frmRepair repair = new frmRepair(btn.Text);
                    repair.Show();
                    break;
                case "Hold":
                    frmHold hold = new frmHold(btn.Text);
                    hold.Show();
                    break;
                case "User":
                    frmUserManager userManager = new frmUserManager(btn.Text);
                    userManager.Show();
                    break;
                case "PnSetting":
                    frmPnSetting masterData = new frmPnSetting(btn.Text);
                    masterData.Show();
                    masterData.StartPosition = FormStartPosition.CenterScreen;
                    break;
                case "Setting":
                    //frmSetting setting = new frmSetting();
                    frmConfig setting = new frmConfig(btn.Text);
                    setting.Show();
                    break;
                case "Update":
                    frmPublish update = new frmPublish(btn.Text);
                    //frmUpdate update = new frmUpdate();
                    update.Show();
                    break;
                case "DictData":
                    frmDict dict = new frmDict(btn.Text);
                    dict.Show();
                    break;
                case "DataReport":
                    //OthersCompanyProductionSerachForm AAATepm = new OthersCompanyProductionSerachForm();
                    frmReport report = new frmReport(btn.Text);
                    report.Show();
                    break;
                case "PrinterReport":
                    frmPrinterRecord PrinterReport = new frmPrinterRecord(btn.Text);
                    PrinterReport.Show();
                    break;
                case "PrinterSetting":
                    frmPrinterSetting PrinterSetting = new frmPrinterSetting(btn.Text);
                    PrinterSetting.Show();
                    break;
                case "RepairReport":
                    frmRepairRecord RepairReport = new frmRepairRecord(btn.Text);
                    RepairReport.Show();
                    break;
                case "AtsTest":
                    frmAtsTest AtsTest = new frmAtsTest(btn.Text);
                    AtsTest.Show();
                    break;
            }
        }

        private void frmMain_Resize(object sender, EventArgs e)
        {
            InitMenu();
        }

        private void btn_global_SelectedValueChanged(object sender, ObjectNEventArgs e)
        {
            if (e.Value is string lang)
            {
                btn_global.Loading = true;
                if (!lang.StartsWith("zh")) AntdUI.Localization.Provider = new Localizer();
                else AntdUI.Localization.Provider = null;
                AntdUI.Localization.SetLanguage(lang);
                Refresh();
                InitMenu();
                btn_global.Loading = false;

                btn_global.Text = lang;
            }
        }
    }
}
