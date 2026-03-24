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
using System.Windows.Media;

namespace ATSDeploySystem
{
    public partial class frmMoUpload : WncForm
    {
        private string poString = string.Empty;
        private string woString = string.Empty;
        public string dateCodeString = DateTime.Now.ToString("yyyy/MM/dd");
        public decimal woLot = 0;
        private string sqlInsert1 = "insert into otherscompanycartonidtracking(No,CartonID,Model,PN,FullQty,InBoxQty,SN1Checked,SN2Checked,IsSync,OutCompany,Mo,CreateDate,InQty,FullBoxQty) values (@No,@CartonID,@Model,@PN,@FullQty,@InBoxQty,@SN1Checked,@SN2Checked,@IsSync,@OutCompany,@Mo,@CreateDate,@InQty,@FullBoxQty)";
        private string sqlInsert2 = "insert into otherscompany_cartonbox(Id,CartonId,BoxNo,CreateDate,FullQty,InBoxQty,OutCompany,MO) values (@Id,@CartonId,@BoxNo,@CreateDate,@FullQty,@InBoxQty,@OutCompany,@Mo)";
        private string sqlDelete1 = "delete from otherscompanycartonidtracking where Mo=@Mo";
        private string sqlDelete2 = "delete from otherscompany_cartonbox where Mo=@Mo";
        private string sqlDelete4 = "delete from otherscompanysfcssorting where MO=@Mo";

        string sqlDelete3 = "delete from otherscompany_mo where Mo=@Mo";
        string sqlInsert3 = "insert into otherscompany_mo(Mo,OutCompany,UpdateBy,UpdateDate,Qty,Model,PN,PO,DateCode,IsWG,IsSync) value(@Mo,@OutCompany,@UpdateBy,@UpdateDate,@Qty,@Model,@PN,@PO,@DateCode,@IsWG,@IsSync)";
        public frmMoUpload(string title)
        {
            InitializeComponent();
            this.Text = title;

            btnExcel.Enabled = false;
            btnUpload.Enabled = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string mo = input_mo.Text;
            string PreSearchMO = string.Empty;
            poString = string.Empty;

            if (string.IsNullOrEmpty(mo))
            {
                AntdUI.Message.open(new AntdUI.Message.Config(this, "请输入需要查询的工单信息", AntdUI.TType.Error).SetEnableSound());
                return;
            }
            if (!Program.OrgDic.ContainsKey(mo.Substring(0, 3)))
            {
                AntdUI.Message.open(new AntdUI.Message.Config(this, "请输入正確的工单信息", AntdUI.TType.Error).SetEnableSound());
                input_mo.Focus();
                return;
            }
            int orgId = Program.OrgDic[mo.Substring(0, 3)];
            int UpdateMOQty = 0;
            if (mo.Substring(4, 1) == "L") //第5碼為L SFCS虛擬工單
            {
                WoService.WO woClient = new WoService.WO();
                string errMsg = string.Empty;
                var ds = woClient.GetSFCS_virtual_WO_New(mo, ref errMsg);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    AntdUI.Message.open(new AntdUI.Message.Config(this, "虛擬工单信息不存在，请确认！！！", AntdUI.TType.Error).SetEnableSound());
                    input_mo.Focus();
                    return;
                }
                PreSearchMO = ds.Tables[0].Rows[0]["OLD_MO"].ToString();
                UpdateMOQty = Convert.ToInt32(ds.Tables[0].Rows[0]["QTY"]);

                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    int value = connection.ExecuteScalar<int>("select count(1) from otherscompany_mo where Mo=@Mo", new { Mo = PreSearchMO });
                    if (value == 0)
                    {
                        AntdUI.Message.open(new AntdUI.Message.Config(this, "沒有找到虛擬工單對應的正常工單的上傳記錄，請檢查！！！", AntdUI.TType.Error).SetEnableSound());
                        input_mo.Focus();
                        return;
                    }
                }
            }
            this.table1.DataSource = null;
            WebserverGetWipData.WS_WIP AAATemp = new WebserverGetWipData.WS_WIP();
            DataSet BBBTemp = null;
            if (string.IsNullOrEmpty(PreSearchMO))
            {
                BBBTemp = AAATemp.GetMO(mo, orgId.ToString());
            }
            else
            {
                BBBTemp = AAATemp.GetMO(PreSearchMO, orgId.ToString());
                DataColumn dc = new DataColumn("Old Mo", typeof(string));
                BBBTemp.Tables[0].Columns.Add(dc);
                BBBTemp.Tables[0].Rows[0]["MO"] = mo;
                BBBTemp.Tables[0].Rows[0]["QTY"] = UpdateMOQty;
                BBBTemp.Tables[0].Rows[0]["Old Mo"] = PreSearchMO;
            }
            if (BBBTemp == null)
            {
                AntdUI.Message.open(new AntdUI.Message.Config(this, "工单信息不存在，请确认！！！", AntdUI.TType.Error).SetEnableSound());

                input_mo.Focus();
                return;
            }
            else if (BBBTemp.Tables[0].Rows.Count == 0)
            {
                AntdUI.Message.open(new AntdUI.Message.Config(this, "工单信息不存在，请确认！！！", AntdUI.TType.Error).SetEnableSound());
                input_mo.Focus();
                return;
            }
            else
            {
                DataTable BBBAAATemp = BBBTemp.Tables[0];
                string UpdateModel = BBBTemp.Tables[0].Rows[0]["MODEL"].ToString();
                string UpdatePN = BBBTemp.Tables[0].Rows[0]["PN"].ToString();
                string OutdoorCompanyCode = BBBTemp.Tables[0].Rows[0]["LINE_CODE"].ToString();
                string UpdateMOSattus = BBBTemp.Tables[0].Rows[0]["STATUS_TYPE"].ToString();
                string CompanyCode = OutdoorCompanyCode.Replace("-OSP", "");

                if (!OutdoorCompanyCode.Contains("OSP")&& mo.Substring(4, 1) != "L")
                {
                        AntdUI.Message.open(new AntdUI.Message.Config(this, "当前查询工单不是外包工单，请确认！！！", AntdUI.TType.Error).SetEnableSound());
                        return;
                }
                else//获取PPID
                {
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        var pnInfo = connection.QueryFirstOrDefault<otherscompany_pn>("select * from otherscompany_pn where PN=@PN",new { PN= UpdatePN });
                        if (pnInfo == null)
                        {
                            AntdUI.Message.open(new AntdUI.Message.Config(this, "請先維護料號！！！", AntdUI.TType.Error).SetEnableSound());
                            return;
                        }
                        this.table1.DataSource = BBBTemp.Tables[0];
                        PPIDMOTest.ATS AAA = new PPIDMOTest.ATS();
                        string errormessage = "";
                        if (string.IsNullOrEmpty(PreSearchMO))
                        {
                            UpdateMOQty = Int32.Parse(BBBTemp.Tables[0].Rows[0][4].ToString());
                        }
                        DataSet BBB = AAA.getWOSN(mo, ref errormessage);
                        if (pnInfo.IsWg == false)
                        {
                            if (BBB == null)
                            {
                                AntdUI.Message.open(new AntdUI.Message.Config(this, "当前查询工单未LR未D/L，请确认！！！", AntdUI.TType.Error).SetEnableSound());
                                return;
                            }
                            else
                            {
                                if (BBB.Tables[0].Rows.Count != UpdateMOQty)//工单没有D/L完全，
                                {
                                    btnExcel.Enabled = true;
                                    //MessageBox.Show("当前查询工单未LR未D/L，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    //return;
                                }
                                else
                                {
                                    BBB.Tables[0].Columns.RemoveAt(1);
                                    table2.DataSource = BBB.Tables[0];
                                }
                            }
                        }

                            WoService.WO wo = new WoService.WO();
                            var ds = wo.getMOFULL(mo, ref errormessage);
                        if (ds.Tables.Count > 0)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                woString = ds.Tables[0].Rows[0]["WO"].ToString();
                                woLot = decimal.Parse(ds.Tables[0].Rows[0]["LOT"].ToString());

                                if (pnInfo.IsPo == true)
                                {
                                    SpnService.SPN spn = new SpnService.SPN();
                                    var ds2 = spn.getPOBySPN(woString.Substring(0, 4), ref errormessage);
                                    if (ds2.Tables[0].Rows.Count > 0)
                                    {
                                        poString = ds2.Tables[0].Rows[0]["PO"].ToString();
                                        if (string.IsNullOrEmpty(poString))
                                        {
                                            AntdUI.Message.open(new AntdUI.Message.Config(this, "当前查询工单沒有維護PO，请确认！！！", AntdUI.TType.Error).SetEnableSound());
                                            btnUpload.Enabled = false;
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                        btnUpload.Enabled = true;
                    }

                }
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            string Path = "";
            string Name = "";
            OpenFileDialog lvse = new OpenFileDialog();
            lvse.Title = "选择文件";
            lvse.InitialDirectory = "";
            lvse.Filter = "文件格式|*.xls;*.xlsx;*.csv";
            lvse.FilterIndex = 1;
            if (lvse.ShowDialog() == DialogResult.OK)
            {
                Path = lvse.FileName.ToString();//获取文件目录
                Name = Path.Substring(Path.LastIndexOf("\\") + 1);//获取文件名
            }
            object[,] ReadFile = FunctionPublicUse.OpenExcel(Path, 1);

            table2.DataSource = null;
            DataTable dt =new DataTable();
            dt.Columns.Add(new DataColumn("CSN"));
            for (int i = 0; i < ReadFile.GetLength(0); i++)
            {
                if (ReadFile[i, 0] == null || ReadFile[i, 0] == "")
                    break;
                else
                {
                    dt.Rows.Add(ReadFile[i, 0].ToString().Trim().Replace(" ", ""));
                }
            }
            table2.DataSource = dt;
            btnUpload.Enabled = true;
        }

        private async void btnUpload_Click(object sender, EventArgs e)
        {
            if (table1.DataSource==null)
            {
                AntdUI.Message.open(new AntdUI.Message.Config(this, "未查詢到當前工單，请确认！！！", AntdUI.TType.Error).SetEnableSound());
                return;
            }
            
            string SearchMO = table1.GetRow(0).cells["MO"].ToString();
            string UpdateModel = table1.GetRow(0).cells["MODEL"].ToString();
            string UpdatePN = table1.GetRow(0).cells["PN"].ToString();
            int UpdateMOQty = Convert.ToInt32(table1.GetRow(0).cells["QTY"]);
            string OutdoorCompanyCode = table1.GetRow(0).cells["LINE_CODE"].ToString().Split('-')[0];
            string UpdateMOSattus = table1.GetRow(0).cells["STATUS_TYPE"].ToString();

            int orgId = Program.OrgDic[SearchMO.Substring(0, 3)];

            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                //Routing檢測
                string SerchString = $"select Model,PN,StationNo,StationStyle,StationName from pnroutingdetails where model='{UpdateModel}' and PN='{UpdatePN}' and TerminalStatus='Approved'";
                var Searchtable = connection.Query<pnroutingdetails>(SerchString).ToList();
                if (Searchtable.Count() == 0)
                {
                    AntdUI.Message.open(new AntdUI.Message.Config(this, "查询无此料号信息，请联系IE确认Routing是否建立", AntdUI.TType.Error).SetEnableSound());
                    return;
                }

                string sql = $"select * from warningdetailssettingtable where FormControl='DbConnection' and WarningItem='{OutdoorCompanyCode}'";
                var dbSetting = connection.Query<warningdetailssettingtable>(sql).FirstOrDefault();

                List<otherscompanycartonidtracking> allCartonidtracking = new List<otherscompanycartonidtracking>();
                List<otherscompany_cartonbox> allCartonbox = new List<otherscompany_cartonbox>();
                List<otherscompanysfcssorting> otherscompanysfcssortings = new List<otherscompanysfcssorting>();

                var pnInfo = connection.QueryFirstOrDefault<otherscompany_pn>("select * from otherscompany_pn where PN=@PN", new { PN = UpdatePN });
                if(table2.RowCount==0&& pnInfo.IsWg == false)
                {
                    AntdUI.Message.open(new AntdUI.Message.Config(this, "当前查询工单PPID与工单数量不相等，请确认！！！", AntdUI.TType.Error).SetEnableSound());
                    return;
                }
                
                if (pnInfo.PackingType == "BoxPn")
                {
                    SerchString = "select * from otherscompany_printer_setting where PN=@PN";
                    var listSetting = connection.Query<otherscompany_printer_setting>(SerchString, new { PN = UpdatePN }).ToList();
                    if (listSetting.Count() == 0)
                    {
                        AntdUI.Message.open(new AntdUI.Message.Config(this, "查询无此料号的打印資料沒有維護，請檢查", AntdUI.TType.Error).SetEnableSound());
                        return;
                    }
                    SFCSService.CSFCSService service = new SFCSService.CSFCSService();
                    var data = service.TxGetPackingLoadInfoInq(new SFCSService.CTGetPackingLoadInfoReqInParm
                    {
                        Spn = woString.Substring(0, 4),
                        ReqCode = new SFCSService.ReqCode()
                        {
                            AppName = "ATS",
                            LangType = Program.langType,
                            UserID = "TE",
                            UserPwd = "zHheIRhxPwFR9TAxgw7kYA=="
                        }
                    });
                    var packingStandard = data.PackingStandardInfo;
                    int fullQty = packingStandard.PerCartonQty.Value;
                    int fullBoxQty = packingStandard.PerBoxQty.Value;
                    var cartonQty = Math.Ceiling((decimal)UpdateMOQty / fullQty);
                    var boxQty = Math.Ceiling((decimal)fullQty / (decimal)fullBoxQty);
                    connection.Execute(sqlDelete1, new { Mo = SearchMO });
                    connection.Execute(sqlDelete2, new { Mo = SearchMO });
                    for (int i = 0; i < cartonQty; i++)
                    {
                        otherscompanycartonidtracking cartonidtracking = new otherscompanycartonidtracking();
                        cartonidtracking.No = SnowflakeIDcreator.nextId();
                        cartonidtracking.CartonID = GetNewCarton(woString);
                        cartonidtracking.Model = UpdateModel;
                        cartonidtracking.PN = UpdatePN;
                        cartonidtracking.FullQty = fullBoxQty * (int)boxQty;
                        cartonidtracking.InBoxQty = 0;
                        cartonidtracking.FullBoxQty = (int)boxQty;
                        cartonidtracking.InQty = 0;
                        cartonidtracking.SN1Checked = 0;
                        cartonidtracking.SN2Checked = 0;
                        cartonidtracking.IsSync = false;
                        cartonidtracking.OutCompany = OutdoorCompanyCode;
                        cartonidtracking.Mo = SearchMO;
                        cartonidtracking.CreateDate = DateTime.Now;
                        connection.Execute(sqlInsert1, cartonidtracking);
                        List<otherscompany_cartonbox> cartonboxList = new List<otherscompany_cartonbox>();
                        for (int j = 0; j < boxQty; j++)
                        {
                            otherscompany_cartonbox cartonbox = new otherscompany_cartonbox();
                            cartonbox.Id = SnowflakeIDcreator.nextId();
                            cartonbox.CartonId = cartonidtracking.CartonID;
                            cartonbox.BoxNo = GetNewBox(woString);
                            cartonbox.CreateDate = DateTime.Now;
                            cartonbox.FullQty = fullBoxQty;
                            cartonbox.InBoxQty = 0;
                            cartonbox.OutCompany = OutdoorCompanyCode;
                            cartonbox.Mo = SearchMO;
                            cartonboxList.Add(cartonbox);
                        }
                        connection.Execute(sqlInsert2, cartonboxList);
                        allCartonidtracking.Add(cartonidtracking);
                        allCartonbox.AddRange(cartonboxList);
                    }


                }
                if (pnInfo.PackingType == "CartonPn")
                {
                    SFCSService.CSFCSService service = new SFCSService.CSFCSService();
                    var data = service.TxGetPackingLoadInfoInq(new SFCSService.CTGetPackingLoadInfoReqInParm
                    {
                        Spn = woString.Substring(0, 4),
                        ReqCode = new SFCSService.ReqCode()
                        {
                            AppName = "ATS",
                            LangType = SFCSService.LangType.zh_Hant,
                            UserID = "TE",
                            UserPwd = "zHheIRhxPwFR9TAxgw7kYA=="
                        }
                    });
                    var packingStandard = data.PackingStandardInfo;
                    int fullQty = packingStandard.PerCartonQty.Value;
                    int fullBoxQty = packingStandard.PerBoxQty.Value;
                    var cartonQty = Math.Ceiling((decimal)UpdateMOQty / fullQty);
                    decimal boxQty = 0;
                    if (fullBoxQty > 0)
                    {
                        boxQty = Math.Ceiling((decimal)fullQty / (decimal)fullBoxQty);
                    }
                    connection.Execute(sqlDelete1, new { Mo = SearchMO });
                    for (int i = 0; i < cartonQty; i++)
                    {
                        otherscompanycartonidtracking cartonidtracking = new otherscompanycartonidtracking();
                        cartonidtracking.No = SnowflakeIDcreator.nextId();
                        cartonidtracking.CartonID = GetNewCarton(woString);
                        cartonidtracking.Model = UpdateModel;
                        cartonidtracking.PN = UpdatePN;
                        cartonidtracking.FullQty = fullQty;
                        cartonidtracking.InBoxQty = 0;
                        cartonidtracking.FullBoxQty = 0;
                        cartonidtracking.InQty = 0;
                        cartonidtracking.SN1Checked = 0;
                        cartonidtracking.SN2Checked = 0;
                        cartonidtracking.IsSync = false;
                        cartonidtracking.OutCompany = OutdoorCompanyCode;
                        cartonidtracking.Mo = SearchMO;
                        cartonidtracking.CreateDate = DateTime.Now;
                        connection.Execute(sqlInsert1, cartonidtracking);
                        allCartonidtracking.Add(cartonidtracking);
                    }
                }
                string UpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if (!pnInfo.IsWg)
                {
                    for (int i = 0; i < table2.RowCount; i++)
                    {
                        otherscompanysfcssorting otherscompanysfcssorting = new otherscompanysfcssorting();
                        otherscompanysfcssorting.No = SnowflakeIDcreator.nextId();
                        otherscompanysfcssorting.OutCompanyCode = OutdoorCompanyCode;
                        otherscompanysfcssorting.MO = SearchMO;
                        otherscompanysfcssorting.Model = UpdateModel;
                        otherscompanysfcssorting.PN = UpdatePN;
                        otherscompanysfcssorting.Moqty = UpdateMOQty;
                        otherscompanysfcssorting.MOUpdateTime = UpdateTime;
                        otherscompanysfcssorting.PPID = table2.GetRow(i).cells["CSN"].ToString();
                        otherscompanysfcssorting.PO = poString;
                        otherscompanysfcssorting.DateCode = dateCodeString;

                        otherscompanysfcssortings.Add(otherscompanysfcssorting);
                    }
                }
                otherscompany_mo moInfo = new otherscompany_mo();
                moInfo.Qty = UpdateMOQty;
                moInfo.Mo = SearchMO;
                moInfo.OutCompany = OutdoorCompanyCode;
                moInfo.DelFlag = false;
                moInfo.UpdateBy = Program.LoginUser;
                moInfo.UpdateDate = DateTime.Now;
                moInfo.Model = UpdateModel;
                moInfo.PN = UpdatePN;
                moInfo.PO = poString;
                moInfo.DateCode = dateCodeString;
                moInfo.IsWG = pnInfo.IsWg;
                moInfo.IsSync = true;
                if (pnInfo.IsWg)
                {
                    moInfo.IsSync = false;
                }

                using (var otherConn = new MySqlConnection(dbSetting.WarningValueSet))
                {
                    otherConn.Open();
                    var tran = otherConn.BeginTransaction();
                    try
                    {

                        var CheckResultCount = otherConn.ExecuteScalar<int>("select count(1) as count from otherscompanysfcssorting where MO=@MO", new { MO = SearchMO }, tran);
                        if (CheckResultCount > 0)//已经有過站記錄
                        {
                            AntdUI.Message.open(new AntdUI.Message.Config(this, "已經存在過站記錄無法同步", AntdUI.TType.Error).SetEnableSound());
                            return;
                        }

                        otherConn.Execute(sqlDelete1, new { Mo = SearchMO }, tran);
                        otherConn.Execute(sqlDelete2, new { Mo = SearchMO }, tran);
                        otherConn.Execute(sqlDelete3, new { Mo = SearchMO }, tran);
                        otherConn.Execute(sqlDelete4, new { Mo = SearchMO }, tran);

                        //網絡延遲會卡
                        if (allCartonbox.Count > 0)
                        {
                            otherConn.Execute(sqlInsert1, allCartonidtracking, tran);
                            otherConn.Execute(sqlInsert2, allCartonbox, tran);
                        }
                        else if (allCartonidtracking.Count > 0)
                        {
                            otherConn.Execute(sqlInsert1, allCartonidtracking, tran);
                        }

                        int pageSize = 200;
                        int pageTotal = otherscompanysfcssortings.Count / pageSize;
                        await AntdUI.Spin.open(this, AntdUI.Localization.Get("Loading2", "工單開始上傳..."), config =>
                        {
                            for (int i = 0; i <= pageTotal; i++)
                            {
                                var pageData = otherscompanysfcssortings.Skip(i * pageSize).Take(pageSize).ToList();
                                if (pageData.Count > 0)
                                {
                                    otherConn.Execute("insert into otherscompanysfcssorting (No,OutCompanyCode,MO,Model,PN,Moqty,MOUpdateTime,PPID,PO,DateCode) values (@No,@OutCompanyCode,@MO,@Model,@PN,@Moqty,@MOUpdateTime,@PPID,@PO,@DateCode)", pageData, tran);
                                    config.Value = (i + 1) / (float)(pageTotal + 1);
                                    config.Text = AntdUI.Localization.Get("Processing", "工單正在上傳中,請稍後...") + " " + ((i + 1) / (double)(pageTotal + 1)).ToString("0.0%");
                                }
                            }
                            config.Value = 1;
                            config.Text = AntdUI.Localization.Get("Finish", "工單上傳完成");

                        }, () =>
                        {

                        });

                        otherConn.Execute(sqlInsert3, moInfo, tran);
                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        AntdUI.Message.open(new AntdUI.Message.Config(this, ex.ToString(), AntdUI.TType.Error).SetEnableSound());
                        return;
                    }
                }

                connection.Execute(sqlDelete4, new { Mo = SearchMO });
                connection.Execute("insert into otherscompanysfcssorting (No,OutCompanyCode,MO,Model,PN,Moqty,MOUpdateTime,PPID,PO,DateCode) values (@No,@OutCompanyCode,@MO,@Model,@PN,@Moqty,@MOUpdateTime,@PPID,@PO,@DateCode)", otherscompanysfcssortings);


                connection.Execute("update otherscompany_mo set DelFlag=1 where Mo=@Mo and OutCompany=@OutCompany and DelFlag=0", new { Mo = SearchMO, OutCompany = OutdoorCompanyCode });
                connection.Execute(sqlInsert3, moInfo);

                AntdUI.Message.open(new AntdUI.Message.Config(this, "上傳成功！", AntdUI.TType.Success).SetEnableSound());
            }
        }

        private string GetNewCarton(string wo)
        {
            SFCSService.CSFCSService sfcsClinet = new SFCSService.CSFCSService();
            var response = sfcsClinet.TxGetNewBoxOrCartonIdInq(new SFCSService.CTGetNewBoxOrCartonParm
            {
                IsContinueCarton = false,
                Line = "A301",
                SnType = "CARTON",
                Spn = wo.Substring(0, 4),
                Ssn = wo,
                ReqCode = new SFCSService.ReqCode()
                {
                    AppName = "ATS",
                    LangType = Program.langType,
                    UserID = "TE",
                    UserPwd = "zHheIRhxPwFR9TAxgw7kYA=="
                }
            });
            return response.BoxOrCartonId;
        }

        public string GetNewBox(string wo)
        {
            SFCSService.CSFCSService sfcsClinet = new SFCSService.CSFCSService();
            var response = sfcsClinet.TxGetNewBoxOrCartonIdInq(new SFCSService.CTGetNewBoxOrCartonParm
            {
                IsContinueCarton = false,
                Line = "A301",
                SnType = "BOX",
                Spn = wo.Substring(0, 4),
                Ssn = wo,
                ReqCode = new SFCSService.ReqCode()
                {
                    AppName = "ATS",
                    LangType = Program.langType,
                    UserID = "TE",
                    UserPwd = "zHheIRhxPwFR9TAxgw7kYA=="
                }
            });
            return response.BoxOrCartonId;
        }
    }
}
