using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using MySql.Data.MySqlClient;
using Dapper;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Sunny.UI;
using slnWncReq.Models.DB;

namespace ATSDeploySystem
{
    public partial class LRMOUpdateForm : UIForm
    {
        public string CheckAdimn = "";
        public string LoginAccount = "";
        public string woString = string.Empty;
		public string poString = string.Empty;
		public string dateCodeString = string.Empty;
		public decimal woLot = 0;
        private string sqlInsert1 = "insert into otherscompanycartonidtracking(No,CartonID,Model,PN,FullQty,InBoxQty,SN1Checked,SN2Checked,IsSync,OutCompany,Mo,CreateDate,InQty,FullBoxQty) values (@No,@CartonID,@Model,@PN,@FullQty,@InBoxQty,@SN1Checked,@SN2Checked,@IsSync,@OutCompany,@Mo,@CreateDate,@InQty,@FullBoxQty)";
		private string sqlInsert2 = "insert into otherscompany_cartonbox(Id,CartonId,BoxNo,CreateDate,FullQty,InBoxQty,OutCompany,MO) values (@Id,@CartonId,@BoxNo,@CreateDate,@FullQty,@InBoxQty,@OutCompany,@Mo)";
		private string sqlDelete1 = "delete from otherscompanycartonidtracking where Mo=@Mo";
		private string sqlDelete2 = "delete from otherscompany_cartonbox where Mo=@Mo";
		public LRMOUpdateForm()
        {
            InitializeComponent();
        }
        private void LRMOUpdateForm_Load(object sender, EventArgs e)
        {
            if (CheckAdimn == "Admin")
                panel1.Visible = true;
            else
                panel1.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dg_PPIDDetails.Rows.Clear();
            string SearchMO = txt_SearchMO.Text.ToUpper().Trim();
            string PreSearchMO = string.Empty;
            poString = string.Empty;
            button2.Enabled = true;

			if (SearchMO == "")
            {
                MessageBox.Show("请输入需要查询的工单信息", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_SearchMO.Focus();
                return;
            }
            if(!Program.OrgDic.ContainsKey(SearchMO.Substring(0, 3)))
            {
                MessageBox.Show("请输入正確的工单信息", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_SearchMO.Focus();
                return;
            }
            int orgId = Program.OrgDic[SearchMO.Substring(0, 3)];
            int UpdateMOQty = 0;
            if (SearchMO.Substring(4, 1) == "L") //第5碼為L SFCS虛擬工單
            {
                WoService.WO woClient = new WoService.WO();
                string errMsg = string.Empty;
                var ds = woClient.GetSFCS_virtual_WO_New(SearchMO, ref errMsg);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("虛擬工单信息不存在，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_SearchMO.Focus();
                    return;
                }
                PreSearchMO = ds.Tables[0].Rows[0]["OLD_MO"].ToString();
                UpdateMOQty = Convert.ToInt32(ds.Tables[0].Rows[0]["QTY"]);

                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    int value = connection.ExecuteScalar<int>("select count(1) from otherscompany_mo where Mo=@Mo", new { Mo = PreSearchMO });
                    if (value == 0)
                    {
                        MessageBox.Show("沒有找到虛擬工單對應的正常工單的上傳記錄，請檢查！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt_SearchMO.Focus();
                        return;
                    }
                }
            }
            this.dg_MODetails.DataSource = null;
            WebserverGetWipData.WS_WIP AAATemp = new WebserverGetWipData.WS_WIP();
            DataSet BBBTemp = null;
            if (string.IsNullOrEmpty(PreSearchMO))
            {
                 BBBTemp = AAATemp.GetMO(SearchMO, orgId.ToString());
            }
            else
            {
                BBBTemp = AAATemp.GetMO(PreSearchMO, orgId.ToString());
                DataColumn dc = new DataColumn("Old Mo",typeof(string));
                BBBTemp.Tables[0].Columns.Add(dc);
                BBBTemp.Tables[0].Rows[0]["MO"] = SearchMO;
                BBBTemp.Tables[0].Rows[0]["QTY"] = UpdateMOQty;
                BBBTemp.Tables[0].Rows[0]["Old Mo"] = PreSearchMO;
            }
            if (BBBTemp == null)
            {
                MessageBox.Show("工单信息不存在，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_SearchMO.Focus();
                return;
            }
            else if (BBBTemp.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("工单信息不存在，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_SearchMO.Focus();
                return;
            }
            else
            {
                DataTable BBBAAATemp = BBBTemp.Tables[0];
                string UpdateModel = BBBTemp.Tables[0].Rows[0][1].ToString();
                string UpdatePN = BBBTemp.Tables[0].Rows[0][3].ToString();
                string OutdoorCompanyCode = BBBTemp.Tables[0].Rows[0][10].ToString();
                string UpdateMOSattus = BBBTemp.Tables[0].Rows[0][11].ToString();
                string CompanyCode = OutdoorCompanyCode.Replace("-OSP", "");

				if (!OutdoorCompanyCode.Contains("OSP"))
                {
                    MessageBox.Show("当前查询工单不是外包工单，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else//获取PPID
                {
					this.dg_MODetails.DataSource = BBBTemp.Tables[0];
					PPIDMOTest.ATS AAA = new PPIDMOTest.ATS();
                    string errormessage = "";
                    if (string.IsNullOrEmpty(PreSearchMO))
                    {
                        UpdateMOQty = Int32.Parse(BBBTemp.Tables[0].Rows[0][4].ToString());
                    }
                    DataSet BBB = AAA.getWOSN(SearchMO, ref errormessage);
                    if (BBB == null)
                    {
                        MessageBox.Show("当前查询工单未LR未D/L，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    else
                    {
                        if (BBB.Tables[0].Rows.Count != UpdateMOQty)//工单没有D/L完全，
                        {
                            button3.Enabled = true;
                            //MessageBox.Show("当前查询工单未LR未D/L，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //return;
                        }
                        else
                        {
                            dg_PPIDDetails.Rows.Clear();
                            for (int i = 0; i < BBB.Tables[0].Rows.Count; i++)
                            {
                                    dg_PPIDDetails.Rows.Add();
                                dg_PPIDDetails.Rows[dg_PPIDDetails.Rows.Count - 1].Cells[0].Value = BBB.Tables[0].Rows[i][0].ToString().Trim().Replace(" ", "");
                            }

                        }
                    }

					WoService.WO wo =new WoService.WO();
                    var ds = wo.getMOFULL(SearchMO, ref errormessage);
					if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            woString = ds.Tables[0].Rows[0]["WO"].ToString();
                            woLot = decimal.Parse(ds.Tables[0].Rows[0]["LOT"].ToString());

                            SpnService.SPN spn = new SpnService.SPN();
                            var ds2 = spn.getPOBySPN(woString.Substring(0, 4), ref errormessage);
                            if (ds2.Tables[0].Rows.Count > 0)
                            {
                                poString = ds2.Tables[0].Rows[0]["PO"].ToString();
                                if (poString.IsNullOrEmpty())
                                {
                                    MessageBox.Show("当前查询工单沒有維護PO，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    button2.Enabled = false;
                                    return;
                                }
                            }
						}
					}

                    LabelService.Label label = new LabelService.Label();
                    dateCodeString = Convert.ToDateTime(label.getDateCodeYYYYMMDD(errormessage)).ToString("yyyy/MM/dd");
				}
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (dg_MODetails.Rows.Count == 0)
            {
                MessageBox.Show("未查詢到當前工單，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string SearchMO = dg_MODetails.Rows[0].Cells["MO"].Value.ToString();
            string UpdateModel = dg_MODetails.Rows[0].Cells["MODEL"].Value.ToString();
            string UpdatePN = dg_MODetails.Rows[0].Cells["PN"].Value.ToString();
            int UpdateMOQty = Convert.ToInt32(dg_MODetails.Rows[0].Cells["QTY"].Value);
            string OutdoorCompanyCode = dg_MODetails.Rows[0].Cells["LINE_CODE"].Value.ToString().Replace("-OSP", "");
			string UpdateMOSattus = dg_MODetails.Rows[0].Cells["STATUS_TYPE"].Value.ToString();

			int orgId = Program.OrgDic[SearchMO.Substring(0, 3)];

            using (var TempConn = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sqlSetting = "select * from warningdetailssettingtable where FormControl='BoxPn'";
				var itemBoxPn = TempConn.Query<warningdetailssettingtable>(sqlSetting).FirstOrDefault();
                string[] boxPnArr = new string[] { };
				string[] cartonPnArr = new string[] { };
                if (itemBoxPn != null)
                {
                    boxPnArr = itemBoxPn.WarningValueSet.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                }
                sqlSetting = "select * from warningdetailssettingtable where FormControl='CartonPn'";
                var itemCartonPn = TempConn.Query<warningdetailssettingtable>(sqlSetting).FirstOrDefault();
                if (itemCartonPn != null)
                {
                    cartonPnArr = itemCartonPn.WarningValueSet.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                }
				string SerchString = string.Format("select Model,PN,StationNo,StationStyle,StationName from {0} where model='{1}' and PN='{2}' and TerminalStatus='{3}'", SQLTableList.TablePNRoutingDetails, UpdateModel, UpdatePN, "Approved");
                var Searchtable =  TempConn.Query<pnroutingdetails>(SerchString).ToList();
                if (Searchtable.Count() == 0)
                {
                    MessageBox.Show("查询无此料号信息，请联系IE确认Routing是否建立", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

				if (dg_PPIDDetails.Rows.Count != UpdateMOQty)
                {
                    MessageBox.Show("当前查询工单PPID与工单数量不相等，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
					warningdetailssettingtable dbSetting = null;
					List<otherscompanysfcssorting> otherscompanysfcssortings = new List<otherscompanysfcssorting>();
					string UpdateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
					using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        string sql = $"select * from warningdetailssettingtable where FormControl='DbConnection' and WarningItem='{OutdoorCompanyCode}'";
                        dbSetting = connection.Query<warningdetailssettingtable>(sql).FirstOrDefault();
                    }
					List<otherscompanycartonidtracking> allCartonidtracking = new List<otherscompanycartonidtracking>();
					List<otherscompany_cartonbox> allCartonbox = new List<otherscompany_cartonbox>();
                    if(!boxPnArr.Contains(UpdatePN) && !cartonPnArr.Contains(UpdatePN))
                    {
						if (this.ShowAskDialog2("當前包裝將執行默認包裝（包裝廠牌將在廠內列印好）", true))
						{

						}
                        else
                        {
                            this.ShowInfoDialog2("取消上傳成功!");
                            return;
                        }
					}
                    if (boxPnArr.Contains(UpdatePN) || cartonPnArr.Contains(UpdatePN))
                    {
                        SerchString = "select * from otherscompany_printer_setting where PN=@PN";
                        var listSetting = TempConn.Query<otherscompany_printer_setting>(SerchString, new { PN = UpdatePN }).ToList();
                        if (listSetting.Count() == 0)
                        {
                            MessageBox.Show("查询无此料号的打印資料沒有維護，請檢查", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
					if (boxPnArr.Contains(UpdatePN))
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
                        if (fullBoxQty == 0)
                        {
                            fullBoxQty = 2;
                        }
                        var cartonQty = Math.Ceiling(woLot / fullQty);
                        var boxQty = Math.Ceiling((decimal)fullQty / (decimal)fullBoxQty);
                        TempConn.Execute(sqlDelete1, new { Mo = SearchMO });
                        TempConn.Execute(sqlDelete2, new { Mo = SearchMO });
                        for (int i = 0; i < cartonQty; i++)
                        {
                            otherscompanycartonidtracking cartonidtracking = new otherscompanycartonidtracking();
                            cartonidtracking.No = SnowFlakeId.Instance().Next();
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
                            TempConn.Execute(sqlInsert1, cartonidtracking);
                            List<otherscompany_cartonbox> cartonboxList = new List<otherscompany_cartonbox>();
                            for (int j = 0; j < boxQty; j++)
                            {
                                otherscompany_cartonbox cartonbox = new otherscompany_cartonbox();
                                cartonbox.Id = SnowFlakeId.Instance().Next();
                                cartonbox.CartonId = cartonidtracking.CartonID;
                                cartonbox.BoxNo = GetNewBox(woString);
                                cartonbox.CreateDate = DateTime.Now;
                                cartonbox.FullQty = fullBoxQty;
                                cartonbox.InBoxQty = 0;
                                cartonbox.OutCompany = OutdoorCompanyCode;
                                cartonbox.Mo = SearchMO;
                                cartonboxList.Add(cartonbox);
                            }
                            TempConn.Execute(sqlInsert2, cartonboxList);
                            allCartonidtracking.Add(cartonidtracking);
                            allCartonbox.AddRange(cartonboxList);
                        }
                    }
                    else if (cartonPnArr.Contains(UpdatePN))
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
						var cartonQty = Math.Ceiling(woLot / fullQty);
                        decimal boxQty = 0;
						if (fullBoxQty> 0)
                        {
							boxQty = Math.Ceiling((decimal)fullQty / (decimal)fullBoxQty);
						}
						TempConn.Execute(sqlDelete1, new { Mo = SearchMO });
						for (int i = 0; i < cartonQty; i++)
						{
							otherscompanycartonidtracking cartonidtracking = new otherscompanycartonidtracking();
							cartonidtracking.No = SnowFlakeId.Instance().Next();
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
							TempConn.Execute(sqlInsert1, cartonidtracking);
							allCartonidtracking.Add(cartonidtracking);
						}
					}
					this.ShowWaitForm("工單數據開始準備上傳");
					using (var connection = new MySqlConnection(dbSetting.WarningValueSet))
                    {
                        connection.Open();
                        var tran = connection.BeginTransaction();
                        try
                        {

                            var CheckResultCount = connection.ExecuteScalar<int>("select count(1) as count from otherscompanysfcssorting where MO=@MO", new { MO = SearchMO }, tran);
                            if (CheckResultCount > 0)//已经上传了,判斷是否有使用，沒有使用直接全部覆蓋
                            {
                                var ct = connection.ExecuteScalar<int>("select count(1) from otherscompanyatstestdetails where MO=@MO", new { MO = SearchMO }, tran);
                                if (ct > 0)
                                {
                                    this.ShowErrorDialog2(SearchMO + "已經存在過站記錄無法同步");
                                    this.HideProcessForm();
                                    return;
                                }
                            }
                            connection.Execute($"delete from otherscompanysfcssorting where MO='{SearchMO}'");

                            connection.Execute(sqlDelete1, new { Mo = SearchMO }, tran);
							connection.Execute(sqlDelete2, new { Mo = SearchMO }, tran);

							for (int i = 0; i < dg_PPIDDetails.Rows.Count; i++)
                            {
                                otherscompanysfcssorting otherscompanysfcssorting = new otherscompanysfcssorting();
                                otherscompanysfcssorting.No = SnowFlakeId.Instance().Next();
                                otherscompanysfcssorting.OutCompanyCode = OutdoorCompanyCode;
                                otherscompanysfcssorting.MO = SearchMO;
                                otherscompanysfcssorting.Model = UpdateModel;
                                otherscompanysfcssorting.PN = UpdatePN;
                                otherscompanysfcssorting.Moqty = UpdateMOQty;
                                otherscompanysfcssorting.MOUpdateTime = UpdateTime;
                                otherscompanysfcssorting.PPID = dg_PPIDDetails.Rows[i].Cells[0].Value.ToString();
                                otherscompanysfcssorting.PO = poString;
                                otherscompanysfcssorting.DateCode = dateCodeString;

								otherscompanysfcssortings.Add(otherscompanysfcssorting);
                            }
                            int pageSize = 200;
                            int pageTotal = otherscompanysfcssortings.Count / pageSize;
							for (int i = 0; i <= pageTotal; i++)
							{
                                var pageData = otherscompanysfcssortings.Skip(i * pageSize).Take(pageSize).ToList();
                                if (pageData.Count > 0) {
                                    connection.Execute("insert into otherscompanysfcssorting (No,OutCompanyCode,MO,Model,PN,Moqty,MOUpdateTime,PPID,PO) values (@No,@OutCompanyCode,@MO,@Model,@PN,@Moqty,@MOUpdateTime,@PPID,@PO)", pageData, tran);
                                    this.SetWaitFormDescription("工單正在上傳中,請稍後..." + ((i + 1) / (double)(pageTotal + 1)).ToString("0.0%"));
								}
                                else 
                                {
                                    this.SetWaitFormDescription("工單正在上傳中,請稍後...100%");
                                }
							}
                            //網絡延遲會卡
                            //connection.Execute("insert into otherscompanysfcssorting (No,OutCompanyCode,MO,Model,PN,Moqty,MOUpdateTime,PPID,PO) values (@No,@OutCompanyCode,@MO,@Model,@PN,@Moqty,@MOUpdateTime,@PPID,@PO)", otherscompanysfcssortings, tran);
                            if (allCartonbox.Count > 0)
                            {
                                connection.Execute(sqlInsert1, allCartonidtracking, tran);
                                connection.Execute(sqlInsert2, allCartonbox, tran);
                            }
                            else if (allCartonidtracking.Count > 0) 
                            {
								connection.Execute(sqlInsert1, allCartonidtracking, tran);
							}
                            tran.Commit();
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            this.ShowErrorDialog2(ex.ToString());
                            this.HideProcessForm();
                        }
                    }
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
						connection.Execute($"delete from otherscompanysfcssorting where MO='{SearchMO}'");
						connection.Execute("insert into otherscompanysfcssorting (No,OutCompanyCode,MO,Model,PN,Moqty,MOUpdateTime,PPID,PO) values (@No,@OutCompanyCode,@MO,@Model,@PN,@Moqty,@MOUpdateTime,@PPID,@PO)", otherscompanysfcssortings);
					}

                    TempConn.Execute("update otherscompany_mo set DelFlag=1 where Mo=@Mo and OutCompany=@OutCompany and DelFlag=0", new { Mo = SearchMO, OutCompany = OutdoorCompanyCode });
                    TempConn.Execute("insert into otherscompany_mo(Mo,OutCompany,UpdateBy,UpdateDate) value(@Mo,@OutCompany,@UpdateBy,@UpdateDate)", new { Mo = SearchMO, OutCompany = OutdoorCompanyCode, UpdateBy = LoginAccount, UpdateDate = DateTime.Now });
					this.HideWaitForm();
					this.ShowSuccessDialog2("工单上传成功");
                }
            }

        }


        private void button5_Click(object sender, EventArgs e)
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
                string FormateForm = "LR工单上传";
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
                button4_Click(null, null);
                return;
            }
            else
            {
                MessageBox.Show("人員權限修改失敗，請檢查相關設定！", "提示！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string InsertCmd = string.Format("select ID,Name,Permission from {0} where UserForm='{1}'", SQLTableList.SQLTableUserPermission, "LR工单上传");
            MySqlConnection SearchConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(SearchConn);
            DataTable dt = SQLCommunicationFunction.GetTables(SearchConn, InsertCmd);
            SQLCommunicationFunction.CloseSqlConn(SearchConn);
            this.dataGridView2.DataSource = dt;
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_Name_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void txt_ID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void txt_Function_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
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
            object [,]ReadFile = FunctionPublicUse.OpenExcel(Path,1);

            dg_PPIDDetails.Rows.Clear();
            //dg_PPIDDetails.DataSource = null;
            for (int i = 0; i < ReadFile.GetLength(0); i++)
            {
                if (ReadFile[i, 0] == null || ReadFile[i, 0] == "")
                    break;
                else
                {
                    dg_PPIDDetails.Rows.Add();
                    dg_PPIDDetails.Rows[dg_PPIDDetails.Rows.Count - 1].Cells[0].Value = ReadFile[i, 0].ToString().Trim().Replace(" ","");
                }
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
