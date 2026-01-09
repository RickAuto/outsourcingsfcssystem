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
using System.Diagnostics;
using MySql.Data.MySqlClient;
using Sunny.UI;
using Dapper;
using slnWncReq.Models.DB;
using Sunny.UI.Win32;
using ATSDeploySystem.SFCSService;
using LabelManager2;
using DateTime = System.DateTime;
using Renci.SshNet.Security;
using System.Windows.Media.Animation;

namespace ATSDeploySystem
{
	public partial class OthersCompanyPackingPrintForm : UIForm
	{
		private static ApplicationClass labApp = null;
		private static string CartonId = string.Empty;
		private static string BoxId = string.Empty;
		private static string Po = string.Empty;
		private static string DateCode = string.Empty;
		private static bool Lock = false;
		private static List<otherscompany_printer_setting> listCartonPrintInfo = null;
		private static List<otherscompany_printer_setting> listBoxPrintInfo = null;

		private IniFile ini = new IniFile(Program.SettingIni);
		public OthersCompanyPackingPrintForm()
		{
			InitializeComponent();
        }

		private void btnSearchRoute_Click(object sender, EventArgs e)
		{
			if (btnSearchRoute.Text == "重新设定")
			{
				cobModel.Text = "";
				cobPn.Text = "";
				cobModel.Enabled = true;
				cobPn.Enabled = true;
				cobStationNo.Enabled = true;
				uiPanel2.Visible = false;
				btnSearchRoute.Text = "查询制程";
			}
			cobStationNo.Items.Clear();
			cobStationName.Items.Clear();

			string SearchModel = cobModel.Text.Trim();
			string SearchPN = cobPn.Text.Trim();
			if (SearchModel == "" || SearchPN == "")
			{
				this.ShowErrorTip("请输入机种料号");
				return;
			}
			else
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					string SearchString = "select distinct StationNo,StationStyle,StationName from pnroutingdetails where model=@model and PN=@PN and TerminalStatus=@TerminalStatus";
					var Searchtable = connection.Query<pnroutingdetails>(SearchString, new { model = SearchModel, PN = SearchPN, TerminalStatus= "Approved" }).ToList();
					for (int i = 0; i < Searchtable.Count; i++)
					{
						cobStationNo.Items.Add(Searchtable[i].StationNo);
						cobStationName.Items.Add(Searchtable[i].StationName);
					}
					if (cobStationNo.Items.Count < 1)
					{
						this.ShowErrorTip("查询无此料号信息，请联系NYC IE确认Routing是否建立");
						return;
					}
					else
					{
						SearchString = "select * from warningdetailssettingtable where FormControl='BoxPn'";
						var itemBoxPn = connection.Query<warningdetailssettingtable>(SearchString).FirstOrDefault();
						SearchString = "select * from warningdetailssettingtable where FormControl='CartonPn'";
						var itemCartonPn = connection.Query<warningdetailssettingtable>(SearchString).FirstOrDefault();
						if (itemBoxPn == null && itemCartonPn == null)
						{
							this.ShowErrorTip("您没有合适的料号来操作包装列印功能");
							return;
						}
						var boxPnArr = itemBoxPn.WarningValueSet.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						var cartonPnArr = itemCartonPn.WarningValueSet.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						if (!boxPnArr.Contains(SearchPN) && !cartonPnArr.Contains(SearchPN))
						{
							this.ShowErrorTip("该料号不能用于包装列印功能,请确认!");
							return;
						}
						uiRichTextBox1.AppendText("料号信息确认OK，请输入站别序号開始包裝");
						btnSelStation.Enabled = true;
						return;
					}
				}
			}
		}

		private void btnSelStation_Click(object sender, EventArgs e)
		{
			Lock = false;
			uiRichTextBox1.Text = "";
			uiRichTextBox2.Text = "";
			string SearchModel = cobModel.Text.Trim();
			string SearchPN = cobPn.Text.Trim();
			string SearchStationNo = cobStationNo.Text.Trim();
			string SearchStationName = cobStationName.Text.Trim();
			if (SearchModel == "" || SearchPN == "")
			{
				this.ShowErrorTip("请输入机种料号");
				uiPanel2.Visible = false;
				return;
			}
			else if (SearchStationNo == "" || SearchStationName == "")
			{
				this.ShowErrorTip("请选择ATS测试站别");
				uiPanel2.Visible = false;
				return;
			}
			else if (SearchStationName.ToUpper() != "PACKING")
			{
				this.ShowErrorTip("当前选择的料号站别为非PACKING站别，请确认");
				uiPanel2.Visible = false;
				return;
			}
			else
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					string ReadSqlString = "select WarningValueSet from warningdetailssettingtable where FormControl='BoxPn'";
					var pnString = connection.Query<string>(ReadSqlString).FirstOrDefault() ?? "";
					if (pnString.Contains(SearchPN))
					{
						string sqlSearch = "select * from otherscompany_printer_setting where Pn=@Pn and Status='Y' and PrinterType like 'Carton%'";
						listCartonPrintInfo = connection.Query<otherscompany_printer_setting>(sqlSearch, new { Pn = SearchPN }).ToList();
						if (listCartonPrintInfo.Count() == 0)
						{
							this.ShowErrorTip("未配置當前料號的箱子的打印機，请确认");
							uiPanel2.Visible = false;
							return;
						}

						sqlSearch = "select * from otherscompany_printer_setting where Pn=@Pn and Status='Y' and PrinterType like 'Box%'";
						listBoxPrintInfo = connection.Query<otherscompany_printer_setting>(sqlSearch, new { Pn = SearchPN }).ToList();
						if (listBoxPrintInfo.Count() == 0)
						{
							this.ShowErrorTip("未配置當前料號的盒子的打印機，请确认");
							uiPanel2.Visible = false;
							return;
						}

						if (uiTabControl1.TabPages.Contains(tabPage2))
						{
							uiTabControl1.TabPages.Remove(tabPage2);
						}
						else if (!uiTabControl1.TabPages.Contains(tabPage1))
						{
							uiTabControl1.TabPages.Remove(tabPage1);
						}
						if (InitPackingPanel("Carton") == false)
						{
							return;
						}
						uiRichTextBox1.AppendText("机种料号设定成功开始包装 \r\n");
					}
					else
					{
						string sqlSearch = "select * from otherscompany_printer_setting where Pn=@Pn and Status='Y' and PrinterType like 'Carton%'";
						listCartonPrintInfo = connection.Query<otherscompany_printer_setting>(sqlSearch, new { Pn = SearchPN }).ToList();
						if (listCartonPrintInfo.Count() == 0)
						{
							this.ShowErrorTip("未配置當前料號的箱子的打印機，请确认");
							uiPanel2.Visible = false;
							return;
						}

						ReadSqlString = "select WarningValueSet from warningdetailssettingtable where FormControl='CartonPn'";
						var cartonString = connection.Query<string>(ReadSqlString).FirstOrDefault() ?? "";
						if (cartonString.Contains(SearchPN))
						{
							if (uiTabControl1.TabPages.Contains(tabPage1))
							{
								uiTabControl1.TabPages.Remove(tabPage1);
							}
							else if (!uiTabControl1.TabPages.Contains(tabPage2))
							{
								uiTabControl1.TabPages.Remove(tabPage2);
							}
							InitPackingPanel2("Carton");
							uiRichTextBox2.AppendText("机种料号设定成功开始包装 \r\n");
						}
					}
				}

				cobModel.Enabled = false;
				cobPn.Enabled = false;
				cobStationNo.Enabled = false;
				uiPanel2.Visible = true;
				btnSearchRoute.Text = "重新设定";
			}
			Reset1();
			Reset2();
		}

		private void txtSN_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == (char)13)
			{
				txtSN.Text = txtSN.Text.Trim().ToUpper();
				if (Lock)
				{
					this.ShowErrorTip("操作過快，请稍等一會兒或重新選擇站別");
				}
				else
				{
					Lock = true;
					MainFunction();
					Lock = false;
				}

			}
		}

		private void OthersCompanyPackingPrintForm_Load(object sender, EventArgs e)
		{
			btnSearchRoute.Enabled = true;
			InitialModelItems();
			try
			{
				labApp = new ApplicationClass();
			}
			catch
			{
				this.ShowErrorDialog2("該功能必須安裝CodeSolft");
			}
        }

		private void InitialModelItems()
		{
			cobModel.Items.Clear();
			cobPn.Items.Clear();
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				string searchstring = "select  DISTINCT  Model,PN from pnroutingdetails";
				var DRTemp = connection.Query<pnroutingdetails>(searchstring).ToList();
				foreach (var dr in DRTemp)
				{
					if (!cobModel.Items.Contains(dr.Model))
					{
						cobModel.Items.Add(dr.Model);
					}
					if (!cobPn.Items.Contains(dr.PN))
					{
						cobPn.Items.Add(dr.PN);
					}
				}
			}
		}

		private void MainFunction()
		{
			string sn = txtSN.Text.Trim();
			int stationNo = cobStationNo.Text.Trim().ToInt();
			string model = cobModel.Text.Trim();
			string pn = cobPn.Text.Trim();
			CartonId = txtCartonId.Text.Trim();
			BoxId = txtBoxId.Text.Trim();
			int NoPack = labNoPack.Text.Substring(4).ToInt();
			int Packed = labPacked.Text.Substring(4).ToInt();
			int NoBoxPack = labBoxQty.Text.Substring(3).ToInt();
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				#region 检测资料是否符合要求

				string ReadSqlString = "select * from otherscompanysfcssorting where PPID=@PPID";
				var sfcssorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(ReadSqlString, new { PPID = sn });
				string Mo = sfcssorting.MO;
				Po = sfcssorting.PO;
				DateCode = sfcssorting.DateCode;
				if (sfcssorting == null)
				{
					uiRichTextBox1.AppendText("序号不存在:当前测试序号SFCS系统中不存在，请确认！！！");
					uiRichTextBox1.BackColor = Color.Red;
					Reset1();
					return;
				}
				if (sfcssorting.Model != model || sfcssorting.PN != pn)
				{
					uiRichTextBox1.AppendText("料号不匹配:当前包裝料号与SFCS系统中料号不匹配，请确认！！！");
					uiRichTextBox1.BackColor = Color.Red;
					Reset1();
					return;
				}
				ReadSqlString = "select OutCompanyCode,MO, Model,PN,StationID,StationName from otherscompanyatstestdetails where SN=@SN and TestResult='PASS' order by No desc";
				var ReadData = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(ReadSqlString, new { SN = txtSN.Text.Trim() });
				if (stationNo > 1)
				{
					if (ReadData == null)
					{
						uiRichTextBox1.AppendText("流程错误:包裝流程错误，请确认！！！");
						uiRichTextBox1.BackColor = Color.Red;
						Reset1();
						return;
					}
					if (stationNo != ReadData.StationID.ToInt() + 1)
					{
						uiRichTextBox1.AppendText("流程错误:包裝流程错误，请确认！！！");
						uiRichTextBox1.BackColor = Color.Red;
						Reset1();
						return;
					}
				}
				else
				{
					if (ReadData != null && stationNo != ReadData.StationID.ToInt() + 1)
					{
						uiRichTextBox1.AppendText("流程错误:包裝流程错误，请确认！！！");
						uiRichTextBox1.BackColor = Color.Red;
						Reset1();
						return;
					}
				}
				ReadSqlString = "select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
				if (connection.ExecuteScalar<int>(ReadSqlString, new { Sn = sn }) > 0)
				{
					uiRichTextBox1.AppendText("當前SN已被HOLD,請確認！！！");
					uiRichTextBox1.BackColor = Color.Red;
					Reset1();
					return;
				}

				ReadSqlString = "select WarningValueSet from warningdetailssettingtable where FormControl='BoxPn'";
				var pnString = connection.Query<string>(ReadSqlString).FirstOrDefault() ?? "";
				if (!pnString.Contains(pn))
				{
					uiRichTextBox1.AppendText("當前SN不能使用箱盒包裝，請檢查！");
					uiRichTextBox1.BackColor = Color.Red;
					Reset1();
					return;
				}

				if (NoBoxPack <= 0)
				{
					uiRichTextBox1.AppendText("當前盒子已滿箱，請重新選擇站別！");
					uiRichTextBox1.BackColor = Color.Red;
					Reset1();
					return;
				}
				if (NoPack <= 0)
				{
					uiRichTextBox1.AppendText("當前箱子已滿箱，請重新選擇站別！");
					uiRichTextBox1.BackColor = Color.Red;
					Reset1();
					return;
				}
				#endregion

				#region 开始包装

				string sqlUpdate = "update otherscompany_cartonbox set InBoxQty=InBoxQty+1 where BoxNo=@BoxNo";
				connection.Execute(sqlUpdate, new { BoxNo = BoxId });
				InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { BoxNo = BoxId }), "update");
				if (NoBoxPack == 1)
				{
					sqlUpdate = "update otherscompanycartonidtracking set InQty=InQty+1,InBoxQty=InBoxQty+1 where CartonID=@CartonID";
				}
				else
				{
					sqlUpdate = "update otherscompanycartonidtracking set InQty=InQty+1 where CartonID=@CartonID";
				}
				connection.Execute(sqlUpdate, new { CartonID = CartonId });
				InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = CartonId }), "update");

				string sqlInsert = "insert into otherscompanyatstestdetails (No,OutCompanyCode,Mo,Model,PN,SN,SN1,SN2,CartonID,StationID,StationName,TestTime,TestResult,CreateBy,CreateTime,Stage,Line,BoxNo) value (@No,@OutCompanyCode,@Mo,@Model,@PN,@SN,@SN1,@SN2,@CartonID,@StationID,@StationName,@TestTime,@TestResult,@CreateBy,@CreateTime,@Stage,@Line,@BoxNo)";
				connection.Execute(sqlInsert, new { No = SnowFlakeId.Instance().Next(), OutCompanyCode = Program.CompanyCode, Mo = Mo, Model = model, PN = pn, SN = sn, SN1 = "", SN2 = "", CartonID = txtCartonId.Text.Trim(), StationID = cobStationNo.Text, StationName = cobStationName.Text, TestTime = DateTime.Now, TestResult = "PASS", CreateBy = Program.LoginUser, CreateTime = DateTime.Now, Stage = "NPACK", Line = Program.CompanyCode + "Line", BoxNo = BoxId });

				if (NoPack == 1 && NoBoxPack == 1)
				{
					sqlUpdate = "update otherscompanycartonidtracking set IsClosed=1 where CartonID=@CartonID";
					connection.Execute(sqlUpdate, new { CartonID = CartonId });
					InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = CartonId }), "update");

					sqlUpdate = "update otherscompany_cartonbox set IsClosed=1 where BoxNo=@BoxNo";
					connection.Execute(sqlUpdate, new { BoxNo = BoxId });
					Program.InsertTaskTodo(sqlUpdate, new { BoxNo = BoxId }, OperEnum.update.ToString());

					btnSelStation_Click(null, null);
					btnBoxPrinter_Click(null, null);
					btnCartonPrinter_Click(null, null);
				}
				else if (NoBoxPack == 1)
				{
					InitPackingPanel("Box");
					sqlUpdate = "update otherscompany_cartonbox set IsClosed=1 where BoxNo=@BoxNo";
					connection.Execute(sqlUpdate, new { BoxNo = BoxId });
					Program.InsertTaskTodo(sqlUpdate, new { BoxNo = BoxId }, OperEnum.update.ToString());

					btnBoxPrinter_Click(null, null);
				}
				else
				{
					InitPackingPanel("");
				}

				uiRichTextBox1.AppendText(BoxId + "|" + sn + "已包装完成 \r\n");
				uiRichTextBox1.BackColor = Color.Red;

				Reset1();
				#endregion

			}
		}

		private bool InitPackingPanel(string type)
		{
			if (type == "Carton")  //初始化整个包装
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					string sqlSearch = "select * from otherscompanycartonidtracking where FullQty>InQty and UseIp=@UseIp and Pn=@Pn and Model=@Model and IsClosed=0";
					var cartonidtracking = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { UseIp = ToolHelper.DisplayLocalIP(), Pn = cobPn.Text.Trim(), Model = cobModel.Text.Trim() }).FirstOrDefault();
					if (cartonidtracking != null)
					{
						txtCartonId.Text = cartonidtracking.CartonID;
						txtFullQty.Text = cartonidtracking.FullBoxQty.ToString();
						labPacked.Text = "已包装：" + cartonidtracking.InQty.ToString();
						labNoPack.Text = "待包装：" + (cartonidtracking.FullQty - cartonidtracking.InQty);

						sqlSearch = "select * from otherscompany_cartonbox where CartonId=@CartonId and FullQty>InBoxQty and UseIp=@UseIp and IsClosed=0";
						var cartonBox = connection.Query<otherscompany_cartonbox>(sqlSearch, new { CartonId = cartonidtracking.CartonID, UseIp = ToolHelper.DisplayLocalIP() }).FirstOrDefault();
						if (cartonBox != null)
						{
							txtBoxId.Text = cartonBox.BoxNo;
							txtFullBoxQty.Text = cartonBox.FullQty.ToString();
							labBoxQty.Text = "待装：" + (cartonBox.FullQty - cartonBox.InBoxQty);
						}
						else
						{
							sqlSearch = "select * from otherscompany_cartonbox where CartonId=@CartonId and FullQty>InBoxQty and (UseIp is null or UseIp=@UseIp or UseIp ='') and IsClosed=0";
							cartonBox = connection.Query<otherscompany_cartonbox>(sqlSearch, new { CartonId = cartonidtracking.CartonID, UseIp = ToolHelper.DisplayLocalIP() }).FirstOrDefault();
							txtBoxId.Text = cartonBox.BoxNo;
							txtFullBoxQty.Text = cartonBox.FullQty.ToString();
							labBoxQty.Text = "待装："+ (cartonBox.FullQty- cartonBox.InBoxQty);
						}
					}
					else
					{
						sqlSearch = "select * from otherscompanycartonidtracking where FullQty>InQty and (UseIp is null or UseIp ='') and Pn=@Pn and Model=@Model and Mo!='' and Mo is not null";
						cartonidtracking = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { Pn = cobPn.Text.Trim(), Model = cobModel.Text.Trim(), UseIp = ToolHelper.DisplayLocalIP() }).FirstOrDefault();
						if (cartonidtracking == null)
						{
							uiRichTextBox1.AppendText("沒有可用的箱號，請先確認是否有可生產的工單！！！");
							//this.ShowErrorDialog2("沒有可用的箱號，請先確認是否有可生產的工單");
							return false;
						}
						txtCartonId.Text = cartonidtracking.CartonID;
						txtFullQty.Text = cartonidtracking.FullBoxQty.ToString();
						labPacked.Text = "已包装：" + cartonidtracking.InQty.ToString();
						labNoPack.Text = "待包装：" + (cartonidtracking.FullQty - cartonidtracking.InQty);
						sqlSearch = "select * from otherscompany_cartonbox where CartonId=@CartonId and FullQty>InBoxQty and (UseIp is null or UseIp=@UseIp or UseIp ='')";
						var cartonBox = connection.Query<otherscompany_cartonbox>(sqlSearch, new { CartonId = cartonidtracking.CartonID, UseIp = ToolHelper.DisplayLocalIP() }).FirstOrDefault();
						txtBoxId.Text = cartonBox.BoxNo;
						txtFullBoxQty.Text = cartonBox.FullQty.ToString();
						labBoxQty.Text = "待装："+ cartonBox.FullQty;

						string sqlUpdate = "update otherscompanycartonidtracking set UseIp=@UseIp where No=@No";
						connection.Execute(sqlUpdate, new { UseIp = ToolHelper.DisplayLocalIP(), No = cartonidtracking.No });
						InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { UseIp = ToolHelper.DisplayLocalIP(), No = cartonidtracking.No }), "update");
						sqlUpdate = "update otherscompany_cartonbox set UseIp=@UseIp where Id=@Id";
						connection.Execute(sqlUpdate, new { UseIp = ToolHelper.DisplayLocalIP(), Id = cartonBox.Id });
						InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { UseIp = ToolHelper.DisplayLocalIP(), Id = cartonBox.Id }), "update");
					}
				}
			}
			else if (type == "Box")
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					string sqlSearch = "select * from otherscompany_cartonbox where CartonId=@CartonId and FullQty>InBoxQty and (UseIp is null or UseIp=@UseIp or UseIp ='')";
					var cartonBox = connection.Query<otherscompany_cartonbox>(sqlSearch, new { CartonId = txtCartonId.Text.Trim(), UseIp = ToolHelper.DisplayLocalIP() }).FirstOrDefault();
					if (cartonBox == null)
					{
						uiRichTextBox1.AppendText("沒有可用的盒號，請先確認是否有可生產的工單！！！");
						return false;
					}
					else
					{
						txtBoxId.Text = cartonBox.BoxNo;
						txtFullBoxQty.Text = cartonBox.FullQty.ToString();
						labBoxQty.Text = "待装："+ cartonBox.FullQty;
						int NoPack = labNoPack.Text.Substring(4).ToInt();
						int Packed = labPacked.Text.Substring(4).ToInt();
						labPacked.Text = "已包装：" + (Packed + 1);
						labNoPack.Text = "待包装：" + (NoPack - 1);
						string sqlUpdate = "update otherscompany_cartonbox set UseIp=@UseIp where Id=@Id";
						connection.Execute(sqlUpdate, new { UseIp = ToolHelper.DisplayLocalIP(), Id = cartonBox.Id });
						InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { UseIp = ToolHelper.DisplayLocalIP(), Id = cartonBox.Id }), "update");

					}
				}
			}
			else
			{
				int NoPack = labNoPack.Text.Substring(4).ToInt();
				int Packed = labPacked.Text.Substring(4).ToInt();
				int NoBoxPack = labBoxQty.Text.Substring(3).ToInt();
				labPacked.Text = "已包装：" + (Packed + 1);
				labNoPack.Text = "待包装：" + (NoPack - 1);
				labBoxQty.Text = "待裝：" + (NoBoxPack - 1);
			}
			return true;
		}

		private void InitPackingPanel2(string type)
		{
			if (type == "Carton")  //初始化整个包装
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					string sqlSearch = "select * from otherscompanycartonidtracking where FullQty>InQty and UseIp=@UseIp and Pn=@Pn and Model=@Model";
					var cartonidtracking = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { UseIp = ToolHelper.DisplayLocalIP(), Pn = cobPn.Text.Trim(), Model = cobModel.Text.Trim() }).FirstOrDefault();
					if (cartonidtracking != null)
					{
						txtCartonId2.Text = cartonidtracking.CartonID;
						txtFullQty2.Text = cartonidtracking.FullQty.ToString();
						labPacked2.Text = "已包装：" + cartonidtracking.InQty.ToString();
						labNoPack2.Text = "待包装：" + (cartonidtracking.FullQty - cartonidtracking.InQty);
					}
					else
					{
						sqlSearch = "select * from otherscompanycartonidtracking where FullQty>InQty and (UseIp is null or UseIp = '') and Pn=@Pn and Model=@Model and Mo!='' and Mo is not null";
						cartonidtracking = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { Pn = cobPn.Text.Trim(), Model = cobModel.Text.Trim() }).FirstOrDefault();
						txtCartonId2.Text = cartonidtracking.CartonID;
						txtFullQty2.Text = cartonidtracking.FullQty.ToString();
						labPacked2.Text = "已包装：" + cartonidtracking.InQty.ToString();
						labNoPack2.Text = "待包装：" + (cartonidtracking.FullQty - cartonidtracking.InQty);

						string sqlUpdate = "update otherscompanycartonidtracking set UseIp=@UseIp where No=@No";
						connection.Execute(sqlUpdate, new { UseIp = ToolHelper.DisplayLocalIP(), No = cartonidtracking.No });
						InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { UseIp = ToolHelper.DisplayLocalIP(), No = cartonidtracking.No }), "update");
					}
				}
			}
			else
			{
				int NoPack = labNoPack2.Text.Substring(4).ToInt();
				int Packed = labPacked2.Text.Substring(4).ToInt();
				labPacked2.Text = "已包装：" + (Packed + 1);
				labNoPack2.Text = "待包装：" + (NoPack - 1);
			}
		}

		private void txtSN2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == (char)13)
			{
				txtSN.Text = txtSN.Text.Trim().ToUpper();
				MainFunction2();

			}
		}

		private void MainFunction2()
		{
			string sn = txtSN2.Text.Trim();
			int stationNo = cobStationNo.Text.Trim().ToInt();
			string model = cobModel.Text.Trim();
			string pn = cobPn.Text.Trim();
		    CartonId = txtCartonId2.Text.Trim();
			int NoPack = labNoPack2.Text.Substring(4).ToInt();
			int Packed = labPacked2.Text.Substring(4).ToInt();
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				#region 检测资料是否符合要求

				string ReadSqlString = "select OutCompanyCode,MO, Model,PN,DateCode from otherscompanysfcssorting where PPID=@PPID";
				var sfcssorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(ReadSqlString, new { PPID = sn });
				string Mo = sfcssorting.MO;
				Po = sfcssorting.PO;
				DateCode = sfcssorting.DateCode;
				if (sfcssorting == null)
				{
					uiRichTextBox2.AppendText("序号不存在:当前测试序号SFCS系统中不存在，请确认！！！");
					uiRichTextBox2.BackColor = Color.Red;
					Reset2();
					return;
				}
				if (sfcssorting.Model != model || sfcssorting.PN != pn)
				{
					uiRichTextBox2.AppendText("料号不匹配:当前包裝料号与SFCS系统中料号不匹配，请确认！！！");
					uiRichTextBox2.BackColor = Color.Red;
					Reset2();
					return;
				}
				ReadSqlString = "select OutCompanyCode,MO, Model,PN,StationID,StationName from otherscompanyatstestdetails where SN=@SN and TestResult='PASS' order by TestTime desc";
				var ReadData = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(ReadSqlString, new { SN = txtSN2.Text.Trim() });
				if (stationNo > 1)
				{
					if (ReadData == null)
					{
						uiRichTextBox2.AppendText("流程错误:包裝流程错误，请确认！！！");
						uiRichTextBox2.BackColor = Color.Red;
						Reset2();
						return;
					}
					if (stationNo != ReadData.StationID.ToInt() + 1)
					{
						uiRichTextBox2.AppendText("流程错误:包裝流程错误，请确认！！！");
						uiRichTextBox2.BackColor = Color.Red;
						Reset2();
						return;
					}
				}
				else
				{
					if (ReadData != null && stationNo != ReadData.StationID.ToInt() + 1)
					{
						uiRichTextBox2.AppendText("流程错误:包裝流程错误，请确认！！！");
						uiRichTextBox2.BackColor = Color.Red;
						Reset2();
						return;
					}
				}

				ReadSqlString = "select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
				if (connection.ExecuteScalar<int>(ReadSqlString, new { Sn = sn }) > 0)
				{
					uiRichTextBox2.AppendText("當前前SN已被HOLD,請確認！！！");
					uiRichTextBox2.BackColor = Color.Red;
					Reset2();
					return;
				}

				ReadSqlString = "select WarningValueSet from warningdetailssettingtable where FormControl='CartonPn'";
				var pnString = connection.Query<string>(ReadSqlString).FirstOrDefault() ?? "";
				if (!pnString.Contains(pn))
				{
					uiRichTextBox1.AppendText("當前SN不能使用箱子包裝，請檢查！");
					uiRichTextBox1.BackColor = Color.Red;
					Reset2();
					return;
				}
				#endregion

				#region 开始包装
				string sqlUpdate = "update otherscompanycartonidtracking set InQty=InQty+1 where CartonID=@CartonID";
				connection.Execute(sqlUpdate, new { CartonID = CartonId });
                InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = CartonId }), "update");

                string sqlInsert = "insert into otherscompanyatstestdetails (No,OutCompanyCode,Mo,Model,PN,SN,SN1,SN2,CartonID,StationID,StationName,TestTime,TestResult,CreateBy,CreateTime,Stage,Line) value (@No,@OutCompanyCode,@Mo,@Model,@PN,@SN,@SN1,@SN2,@CartonID,@StationID,@StationName,@TestTime,@TestResult,@CreateBy,@CreateTime,@Stage,@Line)";
                connection.Execute(sqlInsert, new { No = SnowFlakeId.Instance().Next(), OutCompanyCode = Program.CompanyCode, Mo = Mo, Model = model, PN = pn, SN = sn, SN1 = "", SN2 = "", CartonID = txtCartonId2.Text.Trim(), StationID = cobStationNo.Text, StationName = cobStationName.Text, TestTime = DateTime.Now, TestResult = "PASS", CreateBy = Program.LoginUser, CreateTime = DateTime.Now, Stage = "NPACK", Line = Program.CompanyCode + "Line" });
                InsertTask(sqlInsert, Newtonsoft.Json.JsonConvert.SerializeObject(new { No = SnowFlakeId.Instance().Next(), OutCompanyCode = Program.CompanyCode, Mo = Mo, Model = model, PN = pn, SN = sn, SN1 = "", SN2 = "", CartonID = txtCartonId2.Text.Trim(), StationID = cobStationNo.Text, StationName = cobStationName.Text, TestTime = DateTime.Now, TestResult = "PASS", CreateBy = Program.LoginUser, CreateTime = DateTime.Now, Stage = "NPACK", Line = Program.CompanyCode + "Line" }), "insert");

                if (NoPack == 1)
				{
					InitPackingPanel2("Carton");
					sqlUpdate = "update otherscompanycartonidtracking set IsClosed=1 where CartonID=@CartonID";
					connection.Execute(sqlUpdate, new { CartonID = CartonId });
					InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = CartonId }), "update");

					btnCartonPrinter2_Click(null, null);
				}
				else
				{
					InitPackingPanel2("");
				}
				uiRichTextBox2.AppendText(sn + "已包装完成 \r\n");
				Reset2();
				#endregion

			}
		}

		private void Reset1()
		{
			txtSN.Text = "";
		}

		private void Reset2()
		{
			txtSN2.Text = "";
		}

		private void cobStationNo_SelectedIndexChanged(object sender, EventArgs e)
		{
			string SearchStationNo = cobStationNo.Text.Trim();
			int ItemNo = cobStationNo.SelectedIndex;
			cobStationName.SelectedIndex = ItemNo;
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string strCartonOrBox = txtCartonOrBox.Text.Trim().ToUpper();
				var Pn = cobPn.SelectedItem.ToString();
				if (Pn == null)
				{
					this.ShowErrorDialog2("請先選擇料號！");
					return;
				}
				if (strCartonOrBox.StartsWith("C"))
				{
					CartonId = strCartonOrBox;
					string sqlSearch = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
					var model = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { CartonID = CartonId }).FirstOrDefault();
					if (model.IsClosed)
					{
						this.ShowErrorDialog2("該箱子已關閉，不能重複關閉");
						return;
					}
					sqlSearch = "select *from otherscompanysfcssorting where MO=@MO limit 1";
					var sfcssorting = connection.Query<otherscompanysfcssorting>(sqlSearch, new { MO = model.Mo }).FirstOrDefault();
					Po = sfcssorting.PO;
					DateCode = sfcssorting.DateCode;
					string sqlUpdate = "update otherscompanycartonidtracking set IsClosed=1 where CartonId=@CartonId";
					connection.Execute(sqlUpdate, new { CartonId = strCartonOrBox });
					InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonId = strCartonOrBox }), "update");
					btnCartonPrinter_Click(null, null);
					this.ShowSuccessTip("關閉成功");


				}
				else
				{
					BoxId = strCartonOrBox;
					string sqlSearch = "select * from otherscompany_cartonbox where BoxNo=@BoxNo";
					var model = connection.Query<otherscompany_cartonbox>(sqlSearch, new { BoxNo = BoxId }).FirstOrDefault();
					if (model.IsClosed)
					{
						this.ShowErrorDialog2("該盒子已關閉，不能重複關閉");
						return;
					}
					string sqlUpdate = "update otherscompany_cartonbox set IsClosed=1 where BoxNo=@BoxNo";
					connection.Execute(sqlUpdate, new { BoxNo = strCartonOrBox });
					InsertTask(sqlUpdate, Newtonsoft.Json.JsonConvert.SerializeObject(new { BoxNo = strCartonOrBox }), "update");
					btnBoxPrinter_Click(null, null);
					this.ShowSuccessTip("關閉成功");
				}
			}
		}

		private void InsertTask(string sql, string param, string type)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				sys_task_todo todo = new sys_task_todo();
				todo.Id = SnowFlakeId.Instance().Next();
				todo.SqlText = sql;
				todo.SqlParm = param;
				todo.Type = type;
				todo.OutCompany = Program.CompanyCode;
				todo.CreateBy = Program.LoginUser;
				todo.CreateTime = DateTime.Now;
				string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
				connection.Execute(todoSql, todo);
			}
		}

		private void txtCartonOrBox_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == (char)13)
			{
				btnClose_Click(sender, e);
				txtCartonOrBox.Text = "";
			}
		}

		private void btnCartonPrinter_Click(object sender, EventArgs e)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				var Pn = cobPn.SelectedItem.ToString();
				if (Pn == null)
				{
					this.ShowErrorDialog2("請先選擇料號！");
					return;
				}
				foreach (var printerInfo in listCartonPrintInfo)
				{
					Dictionary<string, object> PrinterParameterDict = new Dictionary<string, object>();
					var jsonArr = printerInfo.LabParam.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (var key in jsonArr)
					{
						PrinterParameterDict.Add(key, BindCartonPrinterValue(key).ToString());
					}
					#region 打印記錄
					string sqlInsert = "insert into otherscompany_printer_record (Id,No,OutCompany,Num,PrinterTemplate,PrinterParameter,PrinterType,CreateBy,CreateTime) values (@Id,@No,@OutCompany,@Num,@PrinterTemplate,@PrinterParameter,@PrinterType,@CreateBy,@CreateTime)";
					otherscompany_printer_record printerRecord = new otherscompany_printer_record();
					printerRecord.Id = SnowFlakeId.Instance().Next();
					printerRecord.No = CartonId;
					printerRecord.Num = 1;
					printerRecord.CreateBy = Program.LoginUser;
					printerRecord.CreateTime = DateTime.Now;
					printerRecord.PrinterType = printerInfo.PrinterType;
					printerRecord.PrinterTemplate = printerInfo.LabName;
					printerRecord.PrinterParameter = Newtonsoft.Json.JsonConvert.SerializeObject(PrinterParameterDict);
					printerRecord.OutCompany = Program.CompanyCode;
					connection.Execute(sqlInsert, printerRecord);

					Program.InsertTaskTodo(sqlInsert, printerRecord, OperEnum.insert.ToString());
					#endregion

					string Printer = ini.ReadString("Printer", printerInfo.PrinterType, "");
					labApp = new ApplicationClass();
					string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
					string strDocName = $"{baseDirectory}Lab\\{printerInfo.LabName}";
					labApp.Documents.Open(strDocName);
					Document activeDocument = labApp.ActiveDocument;
					activeDocument.Printer.SwitchTo(Printer);

					foreach (var key in jsonArr)
					{
						activeDocument.Variables.FormVariables.Item(key).Value = PrinterParameterDict[key].ToString();
					}

					var r = activeDocument.PrintDocument(1);
				}
			}
		}

		private object BindCartonPrinterValue(string key)
		{
			if (key == "[[CARTONID]]1")
			{
				return CartonId;
			}
			else if (key.Contains("S_BOX_CARTON"))
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					string sqlSearch = "select distinct BoxNo from otherscompanyatstestdetails where CartonID=@CartonID and TestResult='PASS'";
					var cartonInfo = connection.Query<otherscompanyatstestdetails>(sqlSearch, new { CartonID = CartonId }).OrderBy(p => p.No).ToList();
					if(key.Replace("[[S_BOX_CARTON]]", "").ToInt() - 1>= cartonInfo.Count)
					{
						return "";
					}
					return cartonInfo[key.Replace("[[S_BOX_CARTON]]", "").ToInt() - 1].BoxNo;
				}
			}
			else if (key == "[[VPAF_BOXID_GROUP]]1")
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					string sqlSearch = "select distinct BoxNo from otherscompanyatstestdetails where CartonID=@CartonID and TestResult='PASS'";
					var cartonInfo = connection.Query<otherscompanyatstestdetails>(sqlSearch, new { CartonID = CartonId }).ToList();
					return string.Join(",", cartonInfo.Select(p => p.BoxNo));
				}
			}
			else if (key == "[[PO_NO]]1")
			{
				if (string.IsNullOrEmpty(Po))
				{
					return "";
				}
				return Po;
			}
			else if (key == "[[DATE_CODE]]1")
			{
				if (string.IsNullOrEmpty(DateCode))
				{
					return "";
				}
				return DateCode;
			}
			else if (key == "[[QTY]]1")
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					string sqlSearch = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
					var cartonInfo = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { CartonID = CartonId }).FirstOrDefault();
					return cartonInfo.InQty;
				}
			}
			else
			{
				return "";
			}
		}

		private object BindCartonPrinterValue2(string key)
		{
			if (key == "[[CARTONID]]1")
			{
				return CartonId;
			}
			else if (key.Contains("VPAF_SN"))
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					string sqlSearch = "select * from otherscompanyatstestdetails where CartonId=@CartonId and TestResult='PASS'";
					var cartonInfo = connection.Query<otherscompanyatstestdetails>(sqlSearch, new { CartonId = CartonId }).OrderBy(p => p.No).ToList();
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
					connection.Open();
					string sqlSearch = "select distinct BoxNo from otherscompanyatstestdetails where CartonID=@CartonID and TestResult='PASS'";
					var cartonInfo = connection.Query<otherscompanyatstestdetails>(sqlSearch, new { CartonID = CartonId }).ToList();
					return string.Join(",", cartonInfo.Select(p => p.SN));
				}
			}
			else if (key == "[[PO_NO]]1")
			{
				if (string.IsNullOrEmpty(Po))
				{
					return "";
				}
				return Po;
			}
			else if (key == "[[DATE_CODE]]1")
			{
				if (string.IsNullOrEmpty(DateCode))
				{
					return "";
				}
				return DateCode;
			}
			else if (key == "[[QTY]]1")
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					string sqlSearch = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
					var cartonInfo = connection.Query<otherscompanycartonidtracking>(sqlSearch, new { CartonID = CartonId }).FirstOrDefault();
					return cartonInfo.InQty;
				}
			}
			else
			{
				return "";
			}
		}

		private object BindBoxPrinterValue(string key)
		{
			if (key == "[[BOXID]]1")
			{
				return BoxId;
			}
			else if (key.Contains("VPAF_SN"))
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					string sqlSearch = "select * from otherscompanyatstestdetails where BoxNo=@BoxNo and TestResult='PASS'";
					var cartonInfo = connection.Query<otherscompanyatstestdetails>(sqlSearch, new { BoxNo = BoxId }).OrderBy(p => p.No).ToList();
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
					var boxInfo = connection.Query<otherscompany_cartonbox>(sqlSearch, new { BoxNo = BoxId }).FirstOrDefault();
					return boxInfo.InBoxQty;
				}
			}
			else
			{
				return "";
			}
		}

		private void btnBoxPrinter_Click(object sender, EventArgs e)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				var Pn = cobPn.SelectedItem.ToString();

				string sqlSearch = "select * from otherscompany_printer_setting where Pn=@Pn and Status='Y' and PrinterType like 'Box%'";
				var printerInfos = connection.Query<otherscompany_printer_setting>(sqlSearch, new { Pn = Pn }).ToList();
				foreach (var printerInfo in printerInfos)
				{
					var jsonArr = printerInfo.LabParam.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
					Dictionary<string, object> PrinterParameterDict = new Dictionary<string, object>();
					foreach (var key in jsonArr)
					{
						PrinterParameterDict.Add(key, BindBoxPrinterValue(key).ToString());
					}
					#region 打印記錄
					string sqlInsert = "insert into otherscompany_printer_record (Id,No,OutCompany,Num,PrinterTemplate,PrinterParameter,PrinterType,CreateBy,CreateTime) values (@Id,@No,@OutCompany,@Num,@PrinterTemplate,@PrinterParameter,@PrinterType,@CreateBy,@CreateTime)";
					otherscompany_printer_record printerRecord = new otherscompany_printer_record();
					printerRecord.Id = SnowFlakeId.Instance().Next();
					printerRecord.No = BoxId;
					printerRecord.Num = 1;
					printerRecord.CreateBy = Program.LoginUser;
					printerRecord.CreateTime = DateTime.Now;
					printerRecord.PrinterType = printerInfo.PrinterType;
					printerRecord.PrinterTemplate = printerInfo.LabName;
					printerRecord.PrinterParameter = Newtonsoft.Json.JsonConvert.SerializeObject(PrinterParameterDict);
					printerRecord.OutCompany = Program.CompanyCode;
					connection.Execute(sqlInsert, printerRecord);

					Program.InsertTaskTodo(sqlInsert, printerRecord, OperEnum.insert.ToString());
					#endregion

					string Printer = ini.ReadString("Printer", printerInfo.PrinterType, "");
					labApp = new ApplicationClass();
					string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
					string strDocName = $"{baseDirectory}Lab\\{printerInfo.LabName}";
					labApp.Documents.Open(strDocName);
					Document activeDocument = labApp.ActiveDocument;
					activeDocument.Printer.SwitchTo(Printer);
					foreach (var key in jsonArr)
					{
						activeDocument.Variables.FormVariables.Item(key).Value = PrinterParameterDict[key].ToString();
					}

					var r = activeDocument.PrintDocument(1);
				}
			}
		}

		private void btnCartonPrinter2_Click(object sender, EventArgs e)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				var Pn = cobPn.SelectedItem.ToString();
				if (Pn == null)
				{
					this.ShowErrorDialog2("請先選擇料號！");
					return;
				}
				foreach (var printerInfo in listCartonPrintInfo)
				{									
					string Printer = ini.ReadString("Printer", printerInfo.PrinterType, "");

					string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
					string strDocName = $"{baseDirectory}Lab\\{printerInfo.LabName}";
					//string strDocName = $"{baseDirectory}Lab\\81VPAF15.G06-BOX_EF.Lab";
					labApp.Documents.Open(strDocName);
					Document activeDocument = labApp.ActiveDocument;
					activeDocument.Printer.SwitchTo(Printer);
					var jsonArr = printerInfo.LabParam.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
					Dictionary<string, object> PrinterParameterDict = new Dictionary<string, object>();
					foreach (var key in jsonArr)
					{
						activeDocument.Variables.FormVariables.Item(key).Value = BindCartonPrinterValue2(key).ToString();
						PrinterParameterDict.Add(key, activeDocument.Variables.FormVariables.Item(key).Value);
					}

					#region 打印記錄
					string sqlInsert = "insert into otherscompany_printer_record (Id,No,OutCompany,Num,PrinterTemplate,PrinterParameter,PrinterType,CreateBy,CreateTime) values (@Id,@No,@OutCompany,@Num,@PrinterTemplate,@PrinterParameter,@PrinterType,@CreateBy,@CreateTime)";
					otherscompany_printer_record printerRecord = new otherscompany_printer_record();
					printerRecord.Id = SnowFlakeId.Instance().Next();
					printerRecord.No = CartonId;
					printerRecord.Num = 1;
					printerRecord.CreateBy = Program.LoginUser;
					printerRecord.CreateTime = DateTime.Now;
					printerRecord.PrinterType = printerInfo.PrinterType;
					printerRecord.PrinterTemplate = printerInfo.LabName;
					printerRecord.PrinterParameter = Newtonsoft.Json.JsonConvert.SerializeObject(PrinterParameterDict);
					printerRecord.OutCompany = Program.CompanyCode;
					connection.Execute(sqlInsert, printerRecord);
					Program.InsertTaskTodo(sqlInsert, printerRecord, OperEnum.insert.ToString());
					#endregion

					var r = activeDocument.PrintDocument(1);
				}
			}
		}
	}
}