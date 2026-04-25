using AntdUI;
using Dapper;
using LabelManager2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ICSharpCode.SharpZipLib.Zip.ExtendedUnixData;

namespace ATSDeploySystem.V4.SFCS
{
    public partial class frmPackingPrinter : WncForm
    {
        private List<pnroutingdetails> listPnRouting = null;
        private otherscompany_pn pnInfo = null;
        public List<string> dataSource = new List<string>();
        private static ApplicationClass labApp = null;
        private string Mo = string.Empty;
        private string carton = string.Empty;
        private string box = string.Empty;
        public frmPackingPrinter(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void frmPackingPrinter_Load(object sender, EventArgs e)
        {
            try
            {
                labApp = new ApplicationClass();
            }
            catch
            {
                AntdUI.Message.error(this, "該功能必須安裝CodeSolft", Font);
                return;
            }
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                listPnRouting = connection.Query<pnroutingdetails>("select A.* from pnroutingdetails A,otherscompany_pn B where A.PN=B.PN and A.TerminalStatus='Approved' and B.PackingType!='Default' and StationName='Packing'").ToList();
                select_model.Items.Clear();
                select_model.Items.AddRange(listPnRouting.Select(p => p.Model).Distinct().ToArray());
            }

            tabs1.SelectedTab = tabPage1;
        }

        private void select_model_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            if (select_model.Text.IsEmpty())
            {
                select_pn.Text = input_stationNo.Text = input_stationNo.Text = "";
                select_pn.Items.Clear();
            }
            else
            {
                select_pn.Items.AddRange(listPnRouting.Where(x => x.Model == select_model.Text).Select(p => p.PN).Distinct().ToArray());
            }
        }

        private void button_sure_Click(object sender, EventArgs e)
        {
            button_sure.Enabled = false;
            if (select_model.Text.IsEmpty())
            {
                AntdUI.Message.error(this, "機種必須選擇！", Font);
                return;
            }
            if (select_model.Text!= select_model.SelectedValue.ToString())
            {
                AntdUI.Message.error(this, "機種必須選擇,不能手輸！", Font);
                return;
            }
            if (select_pn.Text != select_pn.SelectedValue.ToString())
            {
                AntdUI.Message.error(this, "料號必須選擇,不能手輸！", Font);
                return;
            }
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                pnInfo = connection.Query<otherscompany_pn>("select * from otherscompany_pn  where PN=@PN", new { PN = select_pn.Text }).FirstOrDefault();
                if (pnInfo.PackingType == "CartonPn")
                {
                    tabs1.SelectedTab = tabPage1;
                    input_sn1.Enabled = true;
                    InitCartonPacking1();
                    input_sn1.Focus();

                }
                else if(pnInfo.PackingType == "BoxPn")
                {
                    tabs1.SelectedTab = tabPage2;
                    input_sn2.Enabled = true;
                    InitBoxPacking2();
                    input_sn2.Focus();
                }
                else
                {
                    AntdUI.Message.error(this, "該料號不能使用此頁面包裝！", Font);
                    return;
                }
            }
        }

        private void InitCartonPacking1()
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                string sqlSearch = "select * from otherscompany_printer_setting where Pn=@Pn and Status='Y'";
                var listCartonPrintInfo = connection.Query<otherscompany_printer_setting>(sqlSearch, new { Pn = select_pn.Text }).ToList();
                if (listCartonPrintInfo.Count() == 0)
                {
                    AntdUI.Message.error(this, "未配置當前料號的箱子的打印機，请确认！", Font);
                    return;
                }
                sqlSearch = "select * from otherscompanycartonidtracking where FullQty>InQty and (UseIp=@UseIp or UseIp is null or UseIp ='') and Pn=@Pn and Model=@Model and IsClosed=0 order by UseIp desc";
                var cartonidtracking = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { UseIp = ToolHelper.DisplayLocalIP(), Pn = select_pn.Text.Trim(), Model = select_model.Text.Trim() }).FirstOrDefault();
                if (cartonidtracking == null)
                {
                    AntdUI.Message.error(this, "沒有可用的箱號，請先確認是否有可生產的工單！", Font);
                    return;
                }
                input_carton1.Text = cartonidtracking.CartonID;
                input_fullqty1.Text = cartonidtracking.FullQty.ToString();
                shield1.Text = cartonidtracking.InQty.ToString();
                shield2.Text = (cartonidtracking.FullQty - cartonidtracking.InQty).ToString();

                string sqlUpdate = "update otherscompanycartonidtracking set UseIp=@UseIp where No=@No";
                connection.Execute(sqlUpdate, new { UseIp = ToolHelper.DisplayLocalIP(), No = cartonidtracking.No });

            }
        }

        private void InitBoxPacking2()
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                string sqlSearch = "select * from otherscompany_printer_setting where Pn=@Pn and Status='Y'";
                var listCartonPrintInfo = connection.Query<otherscompany_printer_setting>(sqlSearch, new { Pn = select_pn.Text }).ToList();
                if (listCartonPrintInfo.Count() == 0)
                {
                    AntdUI.Message.error(this, "未配置當前料號的箱子的打印機，请确认！", Font);
                    return;
                }
                sqlSearch = "select * from otherscompanycartonidtracking where FullQty>InQty and (UseIp=@UseIp or UseIp is null or UseIp ='') and Pn=@Pn and Model=@Model and IsClosed=0 order by UseIp desc";
                var cartonidtracking = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { UseIp = ToolHelper.DisplayLocalIP(), Pn = select_pn.Text.Trim(), Model = select_model.Text.Trim() }).FirstOrDefault();
                if (cartonidtracking == null)
                {
                    AntdUI.Message.error(this, "沒有可用的箱號，請先確認是否有可生產的工單！", Font);
                    return;
                }
                input_carton2.Text = cartonidtracking.CartonID;
                input_fullqty2.Text = cartonidtracking.FullQty.ToString();
                shield3.Text = cartonidtracking.InQty.ToString();
                shield5.Text = (cartonidtracking.FullQty - cartonidtracking.InQty).ToString();

                string sqlUpdate = "update otherscompanycartonidtracking set UseIp=@UseIp where No=@No";
                connection.Execute(sqlUpdate, new { UseIp = ToolHelper.DisplayLocalIP(), No = cartonidtracking.No });

                sqlSearch = "select * from otherscompany_cartonbox where CartonId=@CartonId and FullQty>InBoxQty and (UseIp is null or UseIp=@UseIp or UseIp ='') order by UseIp  desc";
                var cartonBox = connection.Query<otherscompany_cartonbox>(sqlSearch, new { CartonId = input_carton2.Text.Trim(), UseIp = ToolHelper.DisplayLocalIP() }).FirstOrDefault();
                if (cartonBox == null)
                {
                    AntdUI.Message.error(this, "沒有可用的盒號，請先確認是否有可生產的工單！", Font);
                    return;
                }
                input_box2.Text = cartonBox.BoxNo;
                input_boxqty.Text= cartonBox.FullQty.ToString();
                shield4.Text = (cartonBox.FullQty - cartonBox.InBoxQty).ToString();
                sqlUpdate = "update otherscompany_cartonbox set UseIp=@UseIp where Id=@Id";
                connection.Execute(sqlUpdate, new { UseIp = ToolHelper.DisplayLocalIP(), Id = cartonBox.Id });
            }
        }

        private void input_sn1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                string sn = input_sn1.Text.Trim();
                string model = select_model.Text.Trim();
                string pn = select_pn.Text.Trim();
                int stationNo = input_stationNo.Text.Trim().ToInt();
                string cartonId = input_carton1.Text.Trim();

                if (cartonId.IsEmpty())
                {
					alert1.Text = "箱號不能為空，請更換箱號";
					alert1.Icon = AntdUI.TType.Error;
					alert1.TextAlign = ContentAlignment.MiddleCenter;
					Reset1();
                    return;
				}

                carton = input_carton1.Text.Trim();
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    var tran = connection.BeginTransaction();
                    bool flag = true;
                    try
                    {

                        #region 检测资料是否符合要求

                        string ReadSqlString = "select OutCompanyCode,MO, Model,PN,DateCode from otherscompanysfcssorting where PPID=@PPID";
                        var sfcssorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(ReadSqlString, new { PPID = sn }, tran);
                        if (sfcssorting == null)
                        {
                            alert1.Text = "當前SN不存在，請檢查";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset1();
                            return;
                        }
                        if (sfcssorting.Model != model || sfcssorting.PN != pn)
                        {
                            alert1.Text = "料号不匹配:当前包裝料号与SFCS系统中料号不匹配，请确认！！！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset1();
                            return;
                        }

                        //新增工單routing 檢測
                        ReadSqlString = "select * from otherscompanypnrouting where Mo=@Mo and TerminalStatus='Approved' order by StationNo";
                        var moList = connection.Query<otherscompanypnrouting>(ReadSqlString, new { Mo = sfcssorting.MO }).ToList();
                        if (moList.Count() > 0) //存在工單routing，檢測工單routing
                        {
                            if (!moList.Any(x => x.StationName.ToUpper() == "PACKING"))
                            {
                                alert1.Text = "該SN對應的工單沒有包裝站，請檢查！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset1();
                                return;
                            }
                            stationNo = moList.FirstOrDefault(x => x.StationName.ToUpper() == "PACKING").StationNo.Value;
                        }


                        ReadSqlString = "select OutCompanyCode,MO, Model,PN,StationID,StationName from otherscompanyatstestdetails where SN=@SN and TestResult='PASS' order by TestTime desc";
                        var ReadData = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(ReadSqlString, new { SN = sn }, tran);
                        if (ReadData == null)
                        {
                            if (stationNo != 1)
                            {
                                alert1.Text = "流程错误:包裝流程错误，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset1();
                                return;
                            }
                        }
                        else if (stationNo != ReadData.StationID.ToInt() + 1)
                        {
                            alert1.Text = "流程错误:包裝流程错误，请确认！！！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset1();
                            return;
                        }

                        ReadSqlString = "select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                        if (connection.ExecuteScalar<int>(ReadSqlString, new { Sn = sn }, tran) > 0)
                        {
                            alert1.Text = "當前前SN已被HOLD,請確認！！！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset1();
                            return;
                        }
                        #endregion
                        Mo = sfcssorting.MO;

                        #region 开始包装
                        if (shield2.Text == "1")
                        {
                            string sqlUpdate = "update otherscompanycartonidtracking set InQty=InQty+1,IsClosed=1 where CartonID=@CartonID";
                            connection.Execute(sqlUpdate, new { CartonID = cartonId }, tran);
                        }
                        else
                        {
                            string sqlUpdate = "update otherscompanycartonidtracking set InQty=InQty+1 where CartonID=@CartonID";
                            connection.Execute(sqlUpdate, new { CartonID = cartonId }, tran);
                        }

                        shield1.Text = (shield1.Text.ToInt() + 1).ToString();
                        shield2.Text = (shield2.Text.ToInt() - 1).ToString();

                        string sqlInsert = "insert into otherscompanyatstestdetails (No,OutCompanyCode,Mo,Model,PN,SN,SN1,SN2,CartonID,StationID,StationName,TestTime,TestResult,CreateBy,CreateTime,Stage,Line) value (@No,@OutCompanyCode,@Mo,@Model,@PN,@SN,@SN1,@SN2,@CartonID,@StationID,@StationName,@TestTime,@TestResult,@CreateBy,@CreateTime,@Stage,@Line)";
                        connection.Execute(sqlInsert, new { No = SnowflakeIDcreator.nextId(), OutCompanyCode = Program.CompanyCode, Mo = sfcssorting.MO, Model = model, PN = pn, SN = sn, SN1 = "", SN2 = "", CartonID = cartonId, StationID = stationNo, StationName = input_stationName.Text, TestTime = System.DateTime.Now, TestResult = "PASS", CreateBy = Program.LoginUser, CreateTime = System.DateTime.Now, Stage = "NPACK", Line = Program.CompanyCode + "Line" }, tran);

                        if (shield2.Text == "0")
                        {
                            alert1.Text = cartonId + "已全部包裝完成，如繼續包裝請更換箱號！！！";
                        }
                        else
                        {
                            alert1.Text = sn + "已包装完成！！！";
                        }
                        alert1.Icon = AntdUI.TType.Success;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset1();

                        tran.Commit();
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        alert1.Text = "包裝異常，異常原因：" + ex.Message;
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset1();

                        flag = false;
                    }
                    if (flag)
                    {
                        alert1.Refresh();
                        if (shield2.Text == "0")
                        {
                            try
                            {
                                CartonPrinter();
                            }
                            catch (Exception ex)
                            {
                                alert1.Text = "包裝打印，異常原因：" + ex.Message;
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                            }
                        }
                    }
                }
            }
        }


        private object BindCartonPrinterValue1(string key)
        {
            if (key == "[[CARTONID]]1")
            {
                return carton;
            }
            else if (key.Contains("VPAF_SN"))
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sqlSearch = "select * from otherscompanyatstestdetails where CartonId=@CartonId and TestResult='PASS'";
                    var cartonInfo = connection.Query<otherscompanyatstestdetails>(sqlSearch, new { CartonId = carton }).OrderBy(p => p.No).ToList();
                    if (key.Replace("[[VPAF_SN]]", "").ToInt() - 1 >= cartonInfo.Count())
                    {
                        return "";
                    }
                    else
                    {
                        return cartonInfo[key.Replace("[[VPAF_SN]]", "").ToInt() - 1].SN;
                    }
                }
            }
            else if (key == "[[VPAF_SN_GROUP]]1")
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sqlSearch = "select distinct BoxNo from otherscompanyatstestdetails where CartonID=@CartonID and TestResult='PASS'";
                    var cartonInfo = connection.Query<otherscompanyatstestdetails>(sqlSearch, new { CartonID = carton }).ToList();
                    return string.Join(",", cartonInfo.Select(p => p.SN));
                }
            }
            else if (key == "[[PO_NO]]1")
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sqlSearch = "select * from otherscompany_mo where Mo=@Mo";
                    var moInfo = connection.Query<otherscompany_mo>(sqlSearch, new { Mo = Mo }).FirstOrDefault();
                    return moInfo?.PO;
                }
            }
            else if (key == "[[DATE_CODE]]1")
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sqlSearch = "select * from otherscompany_mo where Mo=@Mo";
                    var moInfo = connection.Query<otherscompany_mo>(sqlSearch, new { Mo = Mo }).FirstOrDefault();
                    return moInfo?.DateCode;
                }
            }
            else if (key == "[[QTY]]1")
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    string sqlSearch = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
                    var cartonInfo = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { CartonID = carton }).FirstOrDefault();
                    return cartonInfo.InQty;
                }
            }
            else
            {
                return "";
            }
        }

        private object BindBoxPrinterValue2(string key)
        {
            if (key == "[[BOXID]]1")
            {
                return box;
            }
            else if (key.Contains("VPAF_SN"))
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    string sqlSearch = "select * from otherscompanyatstestdetails where BoxNo=@BoxNo and TestResult='PASS'";
                    var cartonInfo = connection.Query<otherscompanyatstestdetails>(sqlSearch, new { BoxNo = box }).OrderBy(p => p.No).ToList();
                    if (key.Replace("[[VPAF_SN]]", "").ToInt() - 1 >= cartonInfo.Count())
                    {
                        return "";
                    }
                    else
                    {
                        return cartonInfo[key.Replace("[[VPAF_SN]]", "").ToInt() - 1].SN;
                    }
                }
            }
            else if (key == "[[QTY]]1")
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    string sqlSearch = "select * from otherscompany_cartonbox where BoxNo=@BoxNo";
                    var boxInfo = connection.Query<otherscompany_cartonbox>(sqlSearch, new { BoxNo = box }).FirstOrDefault();
                    return boxInfo.InBoxQty;
                }
            }
            else
            {
                return "";
            }
        }

        private void Reset1()
        {
            input_sn1.Text = "";
            input_sn1.Focus();
            dataSource.Add(alert1.Text);
        }

        private void Reset2()
        {
            input_sn2.Text = "";
            input_sn2.Focus();
            dataSource.Add(alert1.Text);
        }

        private void Reset3()
        {
            input_xz.Text = "";
            input_xz.Focus();
            dataSource.Add(alert1.Text);
        }

        private void button_change_Click(object sender, EventArgs e)
        {
            if (shield2.Text != "0")
            {
                AntdUI.Message.error(this, "箱子未包裝完成，不能更換箱號！", Font);
                return;
            }
            InitCartonPacking1();
        }

        private void CartonPrinter()
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                string sqlSearch = "select * from otherscompany_printer_setting where Pn=@Pn and Status='Y' and PrinterType like 'Carton%'";
                var listCartonPrintInfo = connection.Query<otherscompany_printer_setting>(sqlSearch, new { Pn = select_pn.Text }).ToList();

                foreach (var printerInfo in listCartonPrintInfo)
                {
                    string Printer = INIHelper.Read("Printer", printerInfo.PrinterType, Program.SettingIni);
                    labApp = new ApplicationClass();
                    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    string strDocName = $"{baseDirectory}Lab\\{printerInfo.LabName}";
                    labApp.Documents.Open(strDocName);
                    Document activeDocument = labApp.ActiveDocument;
                    List<string> jsonArr = new List<string>();
                    for (int i = 1; i <= activeDocument.Variables.FormVariables.Count; i++)
                    {
                        var varName = activeDocument.Variables.FormVariables.Item(i).Name;
                        jsonArr.Add(varName);
                    }
                    Dictionary<string, object> PrinterParameterDict = new Dictionary<string, object>();
                    foreach (var key in jsonArr)
                    {
                        PrinterParameterDict.Add(key, BindCartonPrinterValue1(key).ToString());
                    }
                    #region 打印記錄
                    string sqlInsert = "insert into otherscompany_printer_record (Id,No,OutCompany,Num,PrinterTemplate,PrinterParameter,PrinterType,CreateBy,CreateTime) values (@Id,@No,@OutCompany,@Num,@PrinterTemplate,@PrinterParameter,@PrinterType,@CreateBy,@CreateTime)";
                    otherscompany_printer_record printerRecord = new otherscompany_printer_record();
                    printerRecord.Id = SnowflakeIDcreator.nextId();
                    printerRecord.No = input_carton1.Text;
                    printerRecord.Num = 1;
                    printerRecord.CreateBy = Program.LoginUser;
                    printerRecord.CreateTime = System.DateTime.Now;
                    printerRecord.PrinterType = printerInfo.PrinterType;
                    printerRecord.PrinterTemplate = printerInfo.LabName;
                    printerRecord.PrinterParameter = Newtonsoft.Json.JsonConvert.SerializeObject(PrinterParameterDict);
                    printerRecord.OutCompany = Program.CompanyCode;
                    connection.Execute(sqlInsert, printerRecord);

                    #endregion
                    activeDocument.Printer.SwitchTo(Printer);

                    foreach (var key in jsonArr)
                    {
                        if (!string.IsNullOrEmpty(PrinterParameterDict[key].ToString()))
                        {
                            activeDocument.Variables.FormVariables.Item(key).Value = PrinterParameterDict[key].ToString();
                        }
                    }

                    var r = activeDocument.PrintDocument(1);
                }
            }
        }

        private void BoxPrinter()
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                var Pn = select_pn.Text.Trim();

                string sqlSearch = "select * from otherscompany_printer_setting where Pn=@Pn and Status='Y' and PrinterType like 'Box%'";
                var printerInfos = connection.Query<otherscompany_printer_setting>(sqlSearch, new { Pn = Pn }).ToList();
                foreach (var printerInfo in printerInfos)
                {
                    string Printer = INIHelper.Read("Printer", printerInfo.PrinterType, Program.SettingIni);
                    labApp = new ApplicationClass();
                    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    string strDocName = $"{baseDirectory}Lab\\{printerInfo.LabName}";
                    labApp.Documents.Open(strDocName);
                    Document activeDocument = labApp.ActiveDocument;
                    List<string> jsonArr = new List<string>();
                    for (int i = 1; i <= activeDocument.Variables.FormVariables.Count; i++)
                    {
                        var varName = activeDocument.Variables.FormVariables.Item(i).Name;
                        jsonArr.Add(varName);
                    }
                    Dictionary<string, object> PrinterParameterDict = new Dictionary<string, object>();
                    foreach (var key in jsonArr)
                    {
                        PrinterParameterDict.Add(key, BindCartonPrinterValue1(key).ToString());
                    }
                    #region 打印記錄
                    string sqlInsert = "insert into otherscompany_printer_record (Id,No,OutCompany,Num,PrinterTemplate,PrinterParameter,PrinterType,CreateBy,CreateTime) values (@Id,@No,@OutCompany,@Num,@PrinterTemplate,@PrinterParameter,@PrinterType,@CreateBy,@CreateTime)";
                    otherscompany_printer_record printerRecord = new otherscompany_printer_record();
                    printerRecord.Id = SnowflakeIDcreator.nextId();
                    printerRecord.No = input_box2.Text;
                    printerRecord.Num = 1;
                    printerRecord.CreateBy = Program.LoginUser;
                    printerRecord.CreateTime = System.DateTime.Now;
                    printerRecord.PrinterType = printerInfo.PrinterType;
                    printerRecord.PrinterTemplate = printerInfo.LabName;
                    printerRecord.PrinterParameter = Newtonsoft.Json.JsonConvert.SerializeObject(PrinterParameterDict);
                    printerRecord.OutCompany = Program.CompanyCode;
                    connection.Execute(sqlInsert, printerRecord);
                    #endregion

                    activeDocument.Printer.SwitchTo(Printer);
                    foreach (var key in jsonArr)
                    {
                        if (!string.IsNullOrEmpty(PrinterParameterDict[key].ToString()))
                        {
                            activeDocument.Variables.FormVariables.Item(key).Value = PrinterParameterDict[key].ToString();
                        }
                    }

                    var r = activeDocument.PrintDocument(1);
                }
            }
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string strCartonOrBox = input_xz.Text.Trim().ToUpper();
                if (select_pn.Text == "")
                {
                    alert1.Text = "請先選擇料號！";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset3();
                    return;
                }
                string sqlSearch = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
                var model = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { CartonID = input_xz.Text }).FirstOrDefault();
                if (model != null)
                {
                    if (model.IsClosed)
                    {
                        alert1.Text = "該箱子已關閉，不能重複關閉！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset3();
                        return;
                    }
                    Mo = model.Mo;
                    string sqlUpdate = "update otherscompanycartonidtracking set IsClosed=1 where CartonId=@CartonId";
                    connection.Execute(sqlUpdate, new { CartonId = input_xz.Text });
                    carton = strCartonOrBox;
                    CartonPrinter();

                    alert1.Text = "關閉成功！";
                    alert1.Icon = AntdUI.TType.Success;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset3();
                }
                else
                {
                    sqlSearch = "select * from otherscompany_cartonbox where BoxNo=@BoxNo";
                    var modelBox = connection.Query<otherscompany_cartonbox>(sqlSearch, new { BoxNo = input_xz.Text }).FirstOrDefault();
                    if (modelBox == null) 
                    {
                        alert1.Text = input_xz.Text+ "不存在包裝記錄，請檢查！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset3();
                        return;
                    }
                    if (model.IsClosed)
                    {
                        alert1.Text = "該盒子已關閉，不能重複關閉！";
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset3();
                        return;
                    }
                    Mo = modelBox.Mo;
                    box = strCartonOrBox;
                    string sqlUpdate = "update otherscompany_cartonbox set IsClosed=1 where BoxNo=@BoxNo";
                    connection.Execute(sqlUpdate, new { BoxNo = strCartonOrBox });
                    alert1.Text = "關閉成功！";
                    alert1.Icon = AntdUI.TType.Success;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    Reset3();

                    BoxPrinter();
                }
            }
        }

        private void input_sn2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                string sn = input_sn2.Text.Trim(); ;
                int stationNo = input_stationNo.Text.Trim().ToInt();
                string model = select_model.Text.Trim();
                string pn = select_pn.Text.Trim();
                carton = input_carton2.Text.Trim();

                if (input_carton2.Text.IsEmpty())
                {
					alert1.Text = "箱號不能為空，請確認！！！";
					alert1.Icon = AntdUI.TType.Error;
					alert1.TextAlign = ContentAlignment.MiddleCenter;
					Reset2();
					return;
				}
                box = input_box2.Text.Trim();
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    bool flag = true;
                    connection.Open();
                    var tran = connection.BeginTransaction();
                    try
                    {

                        #region 检测资料是否符合要求

                        string ReadSqlString = "select * from otherscompanysfcssorting where PPID=@PPID";
                        var sfcssorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(ReadSqlString, new { PPID = sn },tran);
                        if (sfcssorting == null)
                        {
                            alert1.Text = "序号不存在:当前测试序号SFCS系统中不存在，请确认！！！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset2();
                            return;
                        }
                        Mo = sfcssorting.MO;
                        if (sfcssorting.Model != model || sfcssorting.PN != pn)
                        {
                            alert1.Text = "料号不匹配:当前包裝料号与SFCS系统中料号不匹配，请确认！！！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset2();
                            return;
                        }

                        //新增工單routing 檢測
                        ReadSqlString = "select * from otherscompanypnrouting where Mo=@Mo and TerminalStatus='Approved' order by StationNo";
                        var moList = connection.Query<otherscompanypnrouting>(ReadSqlString, new { Mo = sfcssorting.MO }).ToList();
                        if (moList.Count() > 0) //存在工單routing，檢測工單routing
                        {
                            if (!moList.Any(x => x.StationName.ToUpper() == "PACKING"))
                            {
                                alert1.Text = "該SN對應的工單沒有包裝站，請檢查！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset1();
                                return;
                            }
                            stationNo = moList.FirstOrDefault(x => x.StationName.ToUpper() == "PACKING").StationNo.Value;
                        }



                        ReadSqlString = "select OutCompanyCode,MO, Model,PN,StationID,StationName from otherscompanyatstestdetails where SN=@SN and TestResult='PASS' order by No desc";
                        var ReadData = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(ReadSqlString, new { SN = sn ,tran});
                        if (stationNo > 1)
                        {
                            if (ReadData == null)
                            {
                                alert1.Text = "流程错误:包裝流程错误，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset2();
                                return;
                            }
                            if (stationNo != ReadData.StationID.ToInt() + 1)
                            {
                                alert1.Text = "流程错误:包裝流程错误，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset2();
                                return;
                            }
                        }
                        else
                        {
                            if (ReadData != null && stationNo != ReadData.StationID.ToInt() + 1)
                            {
                                alert1.Text = "流程错误:包裝流程错误，请确认！！！";
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                                Reset2();
                                return;
                            }
                        }
                        ReadSqlString = "select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                        if (connection.ExecuteScalar<int>(ReadSqlString, new { Sn = sn },tran) > 0)
                        {
                            alert1.Text = "當前SN已被HOLD,請確認！！！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset2();
                            return;
                        }
                        int NoBoxPack = shield4.Text.ToInt();
                        int NoPack = shield5.Text.ToInt();
                        if (NoBoxPack <= 0)
                        {
                            alert1.Text = "當前盒子已滿箱，請重新選擇站別！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset2();
                            return;
                        }
                        if (NoPack <= 0)
                        {
                            alert1.Text = "當前箱子已滿箱，請重新選擇站別！";
                            alert1.Icon = AntdUI.TType.Error;
                            alert1.TextAlign = ContentAlignment.MiddleCenter;
                            Reset2();
                            return;
                        }
                        #endregion

                        #region 开始包装

                        string sqlUpdate = "update otherscompany_cartonbox set InBoxQty=InBoxQty+1 where BoxNo=@BoxNo";
                        connection.Execute(sqlUpdate, new { BoxNo = input_box2.Text },tran);
                        if (NoBoxPack == 1)
                        {
                            sqlUpdate = "update otherscompanycartonidtracking set InQty=InQty+1,InBoxQty=InBoxQty+1 where CartonID=@CartonID";
                        }
                        else
                        {
                            sqlUpdate = "update otherscompanycartonidtracking set InQty=InQty+1 where CartonID=@CartonID";
                        }
                        connection.Execute(sqlUpdate, new { CartonID = input_carton2.Text }, tran);

                        string sqlInsert = "insert into otherscompanyatstestdetails (No,OutCompanyCode,Mo,Model,PN,SN,SN1,SN2,CartonID,StationID,StationName,TestTime,TestResult,CreateBy,CreateTime,Stage,Line,BoxNo) value (@No,@OutCompanyCode,@Mo,@Model,@PN,@SN,@SN1,@SN2,@CartonID,@StationID,@StationName,@TestTime,@TestResult,@CreateBy,@CreateTime,@Stage,@Line,@BoxNo)";
                        connection.Execute(sqlInsert, new { No = SnowflakeIDcreator.nextId(), OutCompanyCode = Program.CompanyCode, Mo = Mo, Model = model, PN = pn, SN = sn, SN1 = "", SN2 = "", CartonID = input_carton2.Text.Trim(), StationID = stationNo, StationName = input_stationName.Text, TestTime = System.DateTime.Now, TestResult = "PASS", CreateBy = Program.LoginUser, CreateTime = System.DateTime.Now, Stage = "NPACK", Line = Program.CompanyCode + "Line", BoxNo = input_box2.Text });

                        if (NoPack == 1 && NoBoxPack == 1)
                        {
                            sqlUpdate = "update otherscompanycartonidtracking set IsClosed=1 where CartonID=@CartonID";
                            connection.Execute(sqlUpdate, new { CartonID = input_carton2.Text },tran);

                            sqlUpdate = "update otherscompany_cartonbox set IsClosed=1 where BoxNo=@BoxNo";
                            connection.Execute(sqlUpdate, new { BoxNo = input_box2.Text }, tran);
                            shield3.Text = (shield3.Text.ToInt() + 1).ToString();
                            shield4.Text = (shield4.Text.ToInt() - 1).ToString();
                            shield5.Text = (shield5.Text.ToInt() - 1).ToString();
                        }
                        else if (NoBoxPack == 1)
                        {
                            sqlUpdate = "update otherscompany_cartonbox set IsClosed=1 where BoxNo=@BoxNo";
                            connection.Execute(sqlUpdate, new { BoxNo = input_box2.Text }, tran);
                            shield3.Text = (shield3.Text.ToInt() + 1).ToString();
                            shield5.Text = (shield5.Text.ToInt() - 1).ToString();
                        }
                        else
                        {
                            shield3.Text = (shield3.Text.ToInt() + 1).ToString();
                            shield5.Text = (shield5.Text.ToInt() - 1).ToString();
                            shield4.Text = (shield4.Text.ToInt() - 1).ToString();
                        }
                        tran.Commit();
                        if (NoBoxPack == 1)  //更換盒號
                        {
                            InitBoxPacking2();
						}
                        alert1.Text = $"箱子：{input_carton2.Text},盒子：{input_box2.Text},SN:{sn}包裝成功！";
                        alert1.Icon = AntdUI.TType.Success;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;

                        Reset2();
                        #endregion


                    }
                    catch (Exception ex) 
                    {
                        tran.Rollback();
                        alert1.Text = "包裝異常，異常原因：" + ex.Message;
                        alert1.Icon = AntdUI.TType.Error;
                        alert1.TextAlign = ContentAlignment.MiddleCenter;
                        Reset2();
                        flag = false;
                    }
                    if (flag)
                    {
                        if (shield5.Text == "0")
                        {
                            try
                            {
                                alert1.Refresh();
                                BoxPrinter();
                                CartonPrinter();
                                alert1.Text = $"箱子：{input_carton2.Text},打印完成，並已全部包裝，請點擊更換箱號繼續包裝！";
                                alert1.Icon = AntdUI.TType.Success;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                            }
                            catch (Exception ex)
                            {
                                alert1.Text = "打印異常，異常原因：" + ex.Message;
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;

                            }
                        }
                        else if (shield4.Text == "0")
                        {
                            try
                            {
                                alert1.Refresh();
                                BoxPrinter();
                                button_changeBox_Click(null, null); //此段需要在列印之後
                                alert1.Text = $"盒子：{input_box2.Text},打印完成，請繼續包裝！";
                            }
                            catch (Exception ex)
                            {
                                alert1.Text = "打印異常，異常原因：" + ex.Message;
                                alert1.Icon = AntdUI.TType.Error;
                                alert1.TextAlign = ContentAlignment.MiddleCenter;
                            }
                        }
                    }
                }
            }
        }

        private void button_changeBox_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                string sqlSearch = "select * from otherscompany_cartonbox where CartonId=@CartonId and FullQty>InBoxQty and (UseIp is null or UseIp=@UseIp or UseIp ='') order by UseIp desc";
                var cartonBox = connection.Query<otherscompany_cartonbox>(sqlSearch, new { CartonId = input_carton2.Text.Trim(), UseIp = ToolHelper.DisplayLocalIP() }).FirstOrDefault();
                if (cartonBox == null)
                {
                    AntdUI.Message.error(this, "沒有可用的盒號，請先確認是否有可生產的工單！！！", Font);
                    return;
                }
                input_box2.Text = cartonBox.BoxNo;
                input_boxqty.Text = cartonBox.FullQty.ToString();
                shield4.Text = "0";
                string sqlUpdate = "update otherscompany_cartonbox set UseIp=@UseIp where Id=@Id";
                connection.Execute(sqlUpdate, new { UseIp = ToolHelper.DisplayLocalIP(), Id = cartonBox.Id });

                
            }
        }

        private void button_changeCarton2_Click(object sender, EventArgs e)
        {
            if (shield5.Text != "0")
            {
                AntdUI.Message.error(this, "箱子未包裝完成，不能更換箱號！", Font);
                return;
            }
            button_sure_Click(null, null);
        }

        private void button_query_Click(object sender, EventArgs e)
        {
            string strCarton = input_carton1.Text;
            if (tabs1.SelectedTab == tabPage2)
            {
                strCarton = input_carton2.Text;
            }
            else if (tabs1.SelectedTab == tabPage3)
            {
                strCarton = input_xz.Text;
            }
            AntdUI.Drawer.open(this, new PackingQuery(2, strCarton, dataSource)
            {
                Size = new Size(300, 300)
            }, AntdUI.TAlignMini.Right);
        }

        private void button_carton_Click(object sender, EventArgs e)
        {
            string strCarton = input_carton1.Text;
            if (tabs1.SelectedTab == tabPage2)
            {
                strCarton = input_carton2.Text;
            }
            else if (tabs1.SelectedTab == tabPage3)
            {
                strCarton = input_xz.Text;
            }
            if (strCarton.Length == 0)
            {
                AntdUI.Message.error(this, "箱號不能為空！", Font);
                return;
            }
            AntdUI.Drawer.open(this, new PackingQuery(1, strCarton, new List<string>())
            {
                Size = new Size(300, 300)
            }, AntdUI.TAlignMini.Right);
        }

        private void input_xz_KeyPress(object sender, KeyPressEventArgs e)
        {
            button_close_Click(null, null);
        }

        private void select_pn_SelectedIndexChanged(object sender, IntEventArgs e)
        {
            if (select_pn.Text.Length > 0)
            {
                input_stationNo.Text = listPnRouting.FirstOrDefault(x => x.Model == select_model.Text && x.PN == select_pn.Text).StationNo.ToString();
                input_stationName.Text = listPnRouting.FirstOrDefault(x => x.Model == select_model.Text && x.PN == select_pn.Text).StationName;
                button_sure.Enabled = true;
            }
        }
    }
}
