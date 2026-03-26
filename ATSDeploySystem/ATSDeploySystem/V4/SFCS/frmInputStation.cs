using AntdUI;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using VBIDE;

namespace ATSDeploySystem.V4
{
    public partial class frmInputStation : WncForm
    {
        private readonly string sqlOtherscompanyMo = "select * from otherscompany_mo where mo=@Mo and DelFlag=0";
        private readonly string sqlOtherscompanySfcsSorting = "select count(1) from otherscompanysfcssorting where mo=@Mo";
        private readonly string sqlPnroutingDetails = "select * from pnroutingdetails where TerminalStatus='Approved' and PN=@PN and Model=@Model order by StationNo";
        private readonly string sqlMoroutingDetails = "select * from otherscompanypnrouting where TerminalStatus='Approved' and Mo=@Mo order by StationNo";

        private readonly string insertOtherscompanySfcsSorting = "insert into otherscompanysfcssorting (No,OutCompanyCode,MO,Model,PN,Moqty,MOUpdateTime,PPID,PO,DateCode) values (@No,@OutCompanyCode,@MO,@Model,@PN,@Moqty,@MOUpdateTime,@PPID,@PO,@DateCode)";
        private readonly string insertOtherscompanyatstestdetails = "insert into otherscompanyatstestdetails (No,OutCompanyCode,Mo,Model,PN,SN,SN1,SN2,CartonID,StationID,StationName,TestTime,TestResult,CreateBy,CreateTime,Stage,Line,BoxNo) value (@No,@OutCompanyCode,@Mo,@Model,@PN,@SN,@SN1,@SN2,@CartonID,@StationID,@StationName,@TestTime,@TestResult,@CreateBy,@CreateTime,@Stage,@Line,@BoxNo)";


        public List<string> dataSource = new List<string>();
        public frmInputStation(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void input_mo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13) 
            {
                string mo = input_mo.Text.Trim();
                if (string.IsNullOrEmpty(mo)) 
                {
                    input_mo.Focus();
                    alert1.Text = "工單不能為空";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    return;
                }
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    var moInfo = connection.QueryFirstOrDefault<otherscompany_mo>(sqlOtherscompanyMo, new { Mo = mo });
                    if (moInfo == null)
                    {
                        alert1.Text = "工單不存在，請檢查！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_mo.Text = "";
                        input_mo.Focus();
                        return;
                    }
                    if (moInfo.IsWG == false)
                    {
                        alert1.Text = "非外購SN工單暫時無法使用投入站！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_mo.Text = "";
                        input_mo.Focus();
                        return;
                    }
                    var RoutingInfo = connection.QueryFirstOrDefault<pnroutingdetails>(sqlPnroutingDetails, new { PN = moInfo.PN, Model = moInfo.Model });
                    var MoRountingInfo = connection.QueryFirstOrDefault<otherscompanypnrouting>(sqlMoroutingDetails, new { Mo = input_mo.Text.Trim() });
                    if (MoRountingInfo == null)
                    {
                        if (RoutingInfo == null)
                        {
                            alert1.Text = "該料號沒有配置Routing，請先聯繫WNC配置Routing！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            input_mo.Text = "";
                            input_mo.Focus();
                            return;
                        }
                        if (RoutingInfo.StationStyle != "投入站")
                        {
                            alert1.Text = "該站為投入站，實際料號的Routing為" + RoutingInfo.StationName;
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            input_mo.Text = "";
                            input_mo.Focus();
                            return;
                        }
                    }
                    else
                    {
                        if (MoRountingInfo.StationStyle!= "投入站")
                        {
                            alert1.Text = "該站為投入站，實際料號的Routing為" + RoutingInfo.StationName;
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            input_mo.Text = "";
                            input_mo.Focus();
                            return;
                        }
                    }

                    input_num.Text = moInfo.Qty.ToString();
                    input_pn.Text = moInfo.PN;
                    input_model.Text = moInfo.Model;

                    var moCount = connection.ExecuteScalar<int>(sqlOtherscompanySfcsSorting, new { Mo = mo });
                    input_rnum.Text = moCount.ToString();
                    input_sn.Focus();
                }
            }
        }

        private void frmInputStation_Load(object sender, EventArgs e)
        {
            this.input_mo.Select();
            this.input_mo.Focus();
        }

        private void input_sn_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                string mo = input_mo.Text.Trim();
                string num = input_num.Text.Trim();
                string rnum = input_rnum.Text.Trim();
                if (string.IsNullOrEmpty(mo))
                {
                    input_mo.Focus();
                    alert1.Text = "工單不能為空";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    return;
                }
                if (string.IsNullOrEmpty(num))
                {
                    input_mo.Focus();
                    alert1.Text = "工單總數不能為空";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    return;
                }
                if (rnum.ToInt() >= num.ToInt())
                {
                    alert1.Text = "該工單已經全部刷滿SN，請更換工單";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    input_mo.Focus();
                    input_mo.Text = "";
                    return;
                }
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    var snRuleInfo = connection.Query<otherscompany_sn_rule>("select * from otherscompany_sn_rule where pn=@pn", new { pn = input_pn.Text }).FirstOrDefault();
                    string pattern = CreatePattern(snRuleInfo.CPN, snRuleInfo.Format, snRuleInfo.Carry, snRuleInfo.MonthCode, snRuleInfo.YearCode, snRuleInfo.DateCode);
                    #region 檢測SN的編碼規則
                    if (string.IsNullOrWhiteSpace(pattern) || Regex.IsMatch(input_sn.Text, pattern) == false)
                    {
                        alert1.Text = "該SN不符合編碼規則，請檢查！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_sn.Focus();
                        input_sn.Text = "";
                        return;
                    }
                    var firstModel = connection.QueryFirstOrDefault<otherscompanysfcssorting>("select * from otherscompanysfcssorting where PPID=@PPID", new { PPID = input_sn.Text });
                    if (firstModel != null)
                    {
                        alert1.Text = "該SN已經存在，請忽重複刷入！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_sn.Focus();
                        input_sn.Text = "";
                        return;
                    }

                    var firstAtsModel = connection.QueryFirstOrDefault<otherscompanyatstestdetails>("select * from otherscompanyatstestdetails where SN=@SN and StationId=1", new { SN = input_sn.Text });
                    if (firstModel != null)
                    {
                        alert1.Text = "流程錯誤，請檢查！！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        input_sn.Focus();
                        input_sn.Text = "";
                        return;
                    }
                    #endregion

                    #region 寫入資料庫
                    otherscompanysfcssorting snInfo = new otherscompanysfcssorting();
                    snInfo.MO = mo;
                    snInfo.No = SnowflakeIDcreator.nextId();
                    snInfo.OutCompanyCode = Program.CompanyCode;
                    snInfo.PN = input_pn.Text;
                    snInfo.Model = input_model.Text;
                    snInfo.Moqty = input_num.Text.ToInt();
                    snInfo.MOUpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    snInfo.PPID = input_sn.Text;
                    snInfo.PO = "";
                    snInfo.DateCode = DateTime.Now.ToString("yyyy/MM/dd");
                    connection.Execute(insertOtherscompanySfcsSorting, snInfo);

                    otherscompanyatstestdetails testInfo = new otherscompanyatstestdetails();
                    testInfo.No = SnowflakeIDcreator.nextId();
                    testInfo.OutCompanyCode = Program.CompanyCode;
                    testInfo.Mo = mo;
                    testInfo.PN = input_pn.Text;
                    testInfo.Model = input_model.Text;
                    testInfo.CartonID = "";
                    testInfo.StationID = "1";  //投入站只能是1
                    testInfo.StationName = "INPUT";
                    testInfo.TestTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    testInfo.TestResult = "PASS";
                    testInfo.CreateBy = Program.LoginUser;
                    testInfo.CreateTime = DateTime.Now;
                    testInfo.IsSync = 0;
                    testInfo.Line = Program.CompanyCode + "Line";
                    testInfo.SN = input_sn.Text;
                    connection.Execute(insertOtherscompanyatstestdetails, testInfo);

                    alert1.Text = input_sn.Text + "過站成功，請繼續刷入";
                    alert1.Icon = AntdUI.TType.Success;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    input_sn.Focus();
                    input_sn.Text = "";
                    input_rnum.Text = (rnum.ToInt() + 1).ToString();

                    dataSource.Add(alert1.Text);
                    #endregion

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AntdUI.Drawer.open(this, new InputStationControl(1,input_mo.Text,new List<string>())
            {
                Size = new Size(300, 300)
            }, AntdUI.TAlignMini.Right);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AntdUI.Drawer.open(this, new InputStationControl(2,input_mo.Text,dataSource)
            {
                Size = new Size(300, 300)
            }, AntdUI.TAlignMini.Right);
        }

        /// <summary>
        /// 創建匹配的正則表達式
        /// </summary>
        /// <param name="cpn"></param>
        /// <param name="format"></param>
        /// <param name="carry"></param>
        /// <param name="monthCode"></param>
        /// <param name="yearCode"></param>
        /// <param name="dateCode"></param>
        /// <returns></returns>
        private string CreatePattern(string cpn, string format, decimal? carry, string monthCode, string yearCode, string dateCode)
        {
            string pattern = string.Empty;
            if (!carry.HasValue)
            {
                return pattern;
            }
            if (cpn.Length < format.LastIndexOf('p') + 1)
            {
                return pattern;
            }
            string snStr = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            for (int i = 0; i < format.Length; i++)
            {
                var k = format.NextDiffChar(i);
                switch (format[i])
                {
                    case 'p':
                        pattern += cpn[i];
                        break;

                    case '*':   //10進位數字
                    case 'w':   //週期
                    case 'v':   //版次
                        pattern += "[0-9]{" + (k - i) + "}";
                        if (k - i > 1) i = k - 1;
                        break;

                    case 'c':   //廠別(只能是大小寫字母)
                        pattern += "[a-zA-Z]{" + (k - i) + "}";
                        if (k - i > 1) i = k - 1;
                        break;

                    case 'y':   //年
                        pattern += string.IsNullOrWhiteSpace(yearCode) ? "[0-9]{1}" : "[" + yearCode + "]{1}";
                        break;

                    case 'm':   //月
                        pattern += string.IsNullOrWhiteSpace(monthCode) ? "[0-9]{1}" : "[" + monthCode + "]{1}";
                        break;

                    case 'd':   //日碼
                        pattern += string.IsNullOrWhiteSpace(dateCode) ? "[0-9]{1}" : "[" + dateCode + "]{1}";
                        break;

                    case 's':   //流水號
                        // pattern += "[" + snStr.Substring(0, (int)carry.Value) + "]{" + (k - i) + "}";
                        if (carry == 10)
                        {
                            pattern += "[" + snStr.Substring(0, 10) + "]{" + (k - i) + "}";
                        }
                        else
                        {
                            pattern += "[" + snStr.Substring(0, 36) + "]{" + (k - i) + "}";
                        }
                        if (k - i > 1) i = k - 1;
                        break;

                    case 'z':   //年碼從 10 進位變 36進位
                        pattern += "[0-9A-Z]{" + (k - i) + "}";
                        if (k - i > 1) i = k - 1;
                        break;

                    case '#':   //數字或大小寫字母
                        pattern += "[a-zA-Z0-9]{" + (k - i) + "}";
                        if (k - i > 1) i = k - 1;
                        break;

                    default:
                        pattern += format[i];
                        break;
                }
            }
            return "^" + pattern + "$";
        }
    }
}
