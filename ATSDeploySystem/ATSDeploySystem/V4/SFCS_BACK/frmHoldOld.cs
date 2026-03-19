using ATSDeploySystem.SFCSService;
using Dapper;
using MySql.Data.MySqlClient;
using slnWncReq.Models.DB;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Imaging;

namespace ATSDeploySystem
{
	public partial class frmHoldOld : UIEditForm
	{
		private static long groupId = 0;
		public frmHoldOld()
		{
			InitializeComponent();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			int i = uiTabControl1.SelectedIndex;
			if (i == 0)
			{
				AddHold();
			}
			else if (i == 1)
			{
				EditHold();
			}
		}

		private void AddHold()
		{
            groupId = SnowFlakeId.Instance().Next();
            if (CheckData1())
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					var tran = connection.BeginTransaction();
					try
					{

                        string sqlHold = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                        int i = connection.ExecuteScalar<int>(sqlHold, new { Sn = txtSn1.Text.Trim() }, tran);
                        if (i > 0)
                        {
                            this.ShowErrorTip("不能重複Hold！");
                            return;
                        }

                        if (uiComboBox1.Text == "SN")
						{
							otherscompany_hold_record hold_Record = new otherscompany_hold_record();
							hold_Record.Sn = txtSn1.Text.Trim();
							hold_Record.Reason1 = txtReason1.Text.Trim();
							hold_Record.Status = StatusEnum.Open.ToString();
							hold_Record.CreateTime = DateTime.Now;
							hold_Record.CreateBy = Program.LoginUser;
							hold_Record.HoldType = uiComboBox1.Text;
							hold_Record.Id = SnowFlakeId.Instance().Next();
							hold_Record.OutCompany = Program.CompanyCode;

							string sql = "select * from otherscompanysfcssorting where PPID=@Sn";
							var sfcsSorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(sql, hold_Record, tran);
							if (sfcsSorting == null)
							{
								this.ShowErrorTip("当前SN不存在，请确认！！");
								return;
							}


							sql = "select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
							int num = connection.ExecuteScalar<int>(sql, hold_Record, tran);
							if (num > 0)
							{
								this.ShowErrorTip("当前SN已被Hold，不能重複Hold！！");
								return;
							}

							sql = $"insert into otherscompany_hold_record (Id,Sn,Reason1,Status,CreateTime,CreateBy,HoldType,OutCompany) VALUES(@Id,@Sn,@Reason1,@Status,@CreateTime,@CreateBy,@HoldType,@OutCompany)";
							var rowsAffected = connection.Execute(sql, hold_Record, tran);

							sys_task_todo todo = new sys_task_todo();
							todo.Id = SnowFlakeId.Instance().Next();
							todo.SqlText = sql;
							todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(hold_Record);
							todo.Type = "insert";
							todo.OutCompany = Program.CompanyCode;
							todo.CreateBy = Program.LoginUser;
							todo.CreateTime = DateTime.Now;
							string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
							connection.Execute(todoSql, todo, tran);
							Reset();
							this.ShowSuccessTip("Hold成功");
						}
						else if (uiComboBox1.Text == "盒號")
						{
							otherscompany_hold_record hold_Record = new otherscompany_hold_record();
							hold_Record.Sn = txtSn1.Text.Trim();
							hold_Record.Reason1 = txtReason1.Text.Trim();
							hold_Record.Status = StatusEnum.Open.ToString();
							hold_Record.CreateTime = DateTime.Now;
							hold_Record.CreateBy = Program.LoginUser;
							hold_Record.HoldType = uiComboBox1.Text;
							hold_Record.OutCompany = Program.CompanyCode;
							hold_Record.Id = SnowFlakeId.Instance().Next();


							string sql = "select * from otherscompany_cartonbox where BoxNo=@BoxNo";
							var sfcsSorting = connection.QueryFirstOrDefault<otherscompany_cartonbox>(sql, new { BoxNo = hold_Record.Sn }, tran);
							if (sfcsSorting == null)
							{
								this.ShowErrorTip("当前盒號不存在，请确认！！");
								return;
							}

							sql = $"insert into otherscompany_hold_record (Id,Sn,Reason1,Status,CreateTime,CreateBy,HoldType,OutCompany) VALUES(@Id,@Sn,@Reason1,@Status,@CreateTime,@CreateBy,@HoldType,@OutCompany)";
							var rowsAffected = connection.Execute(sql, hold_Record, tran);

							sys_task_todo todo = new sys_task_todo();
							todo.Id = SnowFlakeId.Instance().Next();
							todo.SqlText = sql;
							todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(hold_Record);
							todo.Type = "insert";
							todo.OutCompany = Program.CompanyCode;
							todo.CreateBy = Program.LoginUser;
							todo.CreateTime = DateTime.Now;
							string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
							connection.Execute(todoSql, todo, tran);

							Reset();
							this.ShowSuccessTip("Hold成功");
						}
						else if (uiComboBox1.Text == "箱號")
						{
							otherscompany_hold_record hold_Record = new otherscompany_hold_record();
							hold_Record.Sn = txtSn1.Text.Trim();
							hold_Record.Reason1 = txtReason1.Text.Trim();
							hold_Record.Status = StatusEnum.Open.ToString();
							hold_Record.CreateTime = DateTime.Now;
							hold_Record.CreateBy = Program.LoginUser;
							hold_Record.HoldType = uiComboBox1.Text;
							hold_Record.OutCompany= Program.CompanyCode;
							hold_Record.Id = SnowFlakeId.Instance().Next();


							string sql = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
							var sfcsSorting = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(sql, new { CartonID = hold_Record.Sn }, tran);
							if (sfcsSorting == null)
							{
								this.ShowErrorTip("当前箱號不存在，请确认！！");
								return;
							}

							sql = $"insert into otherscompany_hold_record (Id,Sn,Reason1,Status,CreateTime,CreateBy,HoldType,OutCompany) VALUES(@Id,@Sn,@Reason1,@Status,@CreateTime,@CreateBy,@HoldType,@OutCompany)";
							var rowsAffected = connection.Execute(sql, hold_Record, tran);

							sys_task_todo todo = new sys_task_todo();
							todo.Id = SnowFlakeId.Instance().Next();
							todo.SqlText = sql;
							todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(hold_Record);
							todo.Type = "insert";
							todo.OutCompany = Program.CompanyCode;
							todo.CreateBy = Program.LoginUser;
							todo.CreateTime = DateTime.Now;
							string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
							connection.Execute(todoSql, todo, tran);

							Reset();
							this.ShowSuccessTip("Hold成功");
						}

						tran.Commit();
					}
					catch(Exception ex)
					{
						tran.Rollback();
						this.ShowErrorDialog("HOLD失敗！" + ex.Message);
					}
				}
			}
		}

		private void EditHold()
		{
			groupId = SnowFlakeId.Instance().Next();

            if (CheckData2())
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
                    var tran = connection.BeginTransaction();
					try
					{
						var listStationDto = (List<StationDto>)cobStation.DataSource;
						if (uiComboBox2.Text == "SN")
						{
							string sql = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
							int i = connection.ExecuteScalar<int>(sql, new { Sn = txtSn2.Text.Trim() }, tran);
							if (i == 0)
							{
								this.ShowErrorTip("未查詢的Hold記錄！");
								return;
							}
							otherscompany_hold_record hold_Record = new otherscompany_hold_record();
							hold_Record.Sn = txtSn2.Text.Trim();
							hold_Record.Reason2 = txtReason2.Text.Trim();
							hold_Record.UpdateBy = Program.LoginUser;
							hold_Record.UpdateTime = DateTime.Now;
							hold_Record.HoldType = uiComboBox2.Text.Trim();
							hold_Record.ToStation = Convert.ToInt32(cobStation.SelectedValue);
							hold_Record.ToStationName = cobStation.SelectedText;
							hold_Record.Status = StatusEnum.Closed.ToString();
							hold_Record.IsSync = false;
							sql = "update otherscompany_hold_record set Reason2=@Reason2,UpdateBy=@UpdateBy,UpdateTime=@UpdateTime,Status=@Status,ToStation=@ToStation,ToStationName=@ToStationName,HoldType=@HoldType,IsSync=@IsSync where Sn=@Sn and Status='Open'";
							connection.Execute(sql, hold_Record, tran);

							sys_task_todo todo = new sys_task_todo();
							todo.Id = SnowFlakeId.Instance().Next();
							todo.SqlText = sql;
							todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(hold_Record);
							todo.Type = "update";
							todo.OutCompany = Program.CompanyCode;
							todo.CreateBy = Program.LoginUser;
							todo.CreateTime = DateTime.Now;
							string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
							connection.Execute(todoSql, todo, tran);

							sql = "select * from otherscompanyatstestdetails where SN=@Sn and StationName='PACKING' and TestResult!='Cancel' order by No desc limit 1";
							var detail = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, hold_Record, tran);

							sql = "update otherscompanyatstestdetails set TestResult='Cancel' where SN=@SN and StationId>=@StationID";
							connection.Execute(sql, new { SN = hold_Record.Sn, StationID = hold_Record.ToStation }, tran);
							InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { SN = hold_Record.Sn, StationID = hold_Record.ToStation }), "update", tran, connection);
							if (listStationDto.Any(x => x.StationId >= hold_Record.ToStation && x.StationName.ToUpper() == "PACKING")&& detail!=null)
							{
								sql = "select * from otherscompany_cartonbox where BoxNo=@BoxNo";
								var cartonboxInfo = connection.Query<otherscompany_cartonbox>(sql, new { BoxNo = detail.BoxNo }, tran).FirstOrDefault();
								if (cartonboxInfo == null)
								{
									sql = "update otherscompanycartonidtracking set InQty=InQty-1 where CartonID=@CartonID";
									connection.Execute(sql, new { CartonID = detail.CartonID }, tran);
								}
								else
								{
									if (cartonboxInfo.InBoxQty == 1)
									{
										sql = "update otherscompanycartonidtracking set InQty=InQty-1,InBoxQty=InBoxQty-1 where CartonID=@CartonID";
										connection.Execute(sql, new { CartonID = detail.CartonID }, tran);
									}
									else
									{
										sql = "update otherscompanycartonidtracking set InQty=InQty-1 where CartonID=@CartonID";
										connection.Execute(sql, new { CartonID = detail.CartonID }, tran);
									}
									InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = detail.CartonID }), "update", tran, connection);

									sql = "update otherscompany_cartonbox set InBoxQty=InBoxQty-1 where BoxNo=@BoxNo";
									connection.Execute(sql, new { BoxNo = detail.BoxNo }, tran);
									InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { BoxNo = detail.BoxNo }), "update", tran, connection);
								}

								sql = $"update otherscompanycartonidtracking set IsClosed=0 where CartonID=@CartonID";
								connection.Execute(sql, new { CartonID = detail.CartonID }, tran);
								InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = detail.CartonID }), "update", tran, connection);

							}
						}
						else if (uiComboBox2.Text == "盒號")
						{
							string sql = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
							int i = connection.ExecuteScalar<int>(sql, new { Sn = txtSn2.Text.Trim() }, tran);
							if (i == 0)
							{
								this.ShowErrorTip("未查詢的Hold記錄！");
								return;
							}
							otherscompany_hold_record hold_Record = new otherscompany_hold_record();
							hold_Record.Sn = txtSn2.Text.Trim();
							hold_Record.Reason2 = txtReason2.Text.Trim();
							hold_Record.UpdateBy = Program.LoginUser;
							hold_Record.UpdateTime = DateTime.Now;
							hold_Record.HoldType = uiComboBox2.Text.Trim();
							hold_Record.ToStation = Convert.ToInt32(cobStation.SelectedValue);
							hold_Record.ToStationName = cobStation.SelectedText;
							hold_Record.Status = StatusEnum.Closed.ToString();
							hold_Record.IsSync = false;
							sql = "update otherscompany_hold_record set Reason2=@Reason2,UpdateBy=@UpdateBy,UpdateTime=@UpdateTime,Status=@Status,ToStation=@ToStation,ToStationName=@ToStationName,HoldType=@HoldType where Sn=@Sn and Status='Open'";
							connection.Execute(sql, hold_Record, tran);

							sys_task_todo todo = new sys_task_todo();
							todo.Id = SnowFlakeId.Instance().Next();
							todo.SqlText = sql;
							todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(hold_Record);
							todo.Type = "update";
							todo.OutCompany = Program.CompanyCode;
							todo.CreateBy = Program.LoginUser;
							todo.CreateTime = DateTime.Now;
							string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
							connection.Execute(todoSql, todo, tran);

							sql = "select SN from otherscompanyatstestdetails where BoxNo=@BoxNo and TestResult='PASS'";
							var listSN = connection.Query<string>(sql, new { BoxNo = hold_Record.Sn }, tran).ToList();
							sql = "update otherscompanyatstestdetails set TestResult='Cancel' where SN IN @SN and StationId>=@StationID";
							if (listSN.Count() > 0)
							{
								connection.Execute(sql, new { SN = listSN, StationID = hold_Record.ToStation }, tran);
								todo = new sys_task_todo();
								todo.Id = SnowFlakeId.Instance().Next();
								todo.SqlText = sql;
								todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(new { SN = listSN, StationID = hold_Record.ToStation });
								todo.Type = "update";
								todo.OutCompany = Program.CompanyCode;
								todo.CreateBy = Program.LoginUser;
								todo.CreateTime = DateTime.Now;
								todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
								connection.Execute(todoSql, todo, tran);
							}

							if (listStationDto.Any(x => x.StationId >= hold_Record.ToStation && x.StationName == "PACKING"))
							{
								sql = "select * from otherscompany_cartonbox where BoxNo=@BoxNo";
								var cartonBoxInfo = connection.QueryFirstOrDefault<otherscompany_cartonbox>(sql, new { BoxNo = hold_Record.Sn }, tran);
								sql = $"update otherscompanycartonidtracking set InBoxQty=InBoxQty-1, InQty=InQty - {cartonBoxInfo.InBoxQty} where CartonID=@CartonID";
								connection.Execute(sql, new { CartonID = cartonBoxInfo.CartonId }, tran);
								InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = cartonBoxInfo.CartonId }), "update", tran, connection);
								sql = "update otherscompany_cartonbox set InBoxQty=0,UseIp=null,IsClosed=0 where  BoxNo=@BoxNo";
								connection.Execute(sql, new { BoxNo = hold_Record.Sn }, tran);
								InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { BoxNo = hold_Record.Sn }), "update", tran, connection);
								sql= "select * from otherscompanycartonidtracking where CartonID=@CartonID";
								var cartonInfo = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(sql, new { CartonID = cartonBoxInfo.CartonId }, tran);
								if (cartonInfo.InQty == 0)
								{
									sql = $"update otherscompanycartonidtracking set IsClosed=0,SN1Checked=0,SN2Checked=0 where CartonID=@CartonID";
									connection.Execute(sql, new { CartonID = cartonBoxInfo.CartonId }, tran);
									InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = cartonBoxInfo.CartonId }), "update", tran, connection);
								}

							}
						}
						else if (uiComboBox2.Text == "箱號")
						{
							string sql = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
							int i = connection.ExecuteScalar<int>(sql, new { Sn = txtSn2.Text.Trim() }, tran);
							if (i == 0)
							{
								this.ShowErrorTip("未查詢的Hold記錄！");
								return;
							}
							otherscompany_hold_record hold_Record = new otherscompany_hold_record();
							hold_Record.Sn = txtSn2.Text.Trim();
							hold_Record.Reason2 = txtReason2.Text.Trim();
							hold_Record.UpdateBy = Program.LoginUser;
							hold_Record.UpdateTime = DateTime.Now;
							hold_Record.HoldType = uiComboBox2.Text.Trim();
							hold_Record.ToStation = Convert.ToInt32(cobStation.SelectedValue);
							hold_Record.ToStationName = cobStation.SelectedText;
							hold_Record.Status = StatusEnum.Closed.ToString();
							hold_Record.IsSync = false;
							sql = "update otherscompany_hold_record set Reason2=@Reason2,UpdateBy=@UpdateBy,UpdateTime=@UpdateTime,Status=@Status,ToStation=@ToStation,ToStationName=@ToStationName,HoldType=@HoldType where Sn=@Sn and Status='Open'";
							connection.Execute(sql, hold_Record, tran);

							sys_task_todo todo = new sys_task_todo();
							todo.Id = SnowFlakeId.Instance().Next();
							todo.SqlText = sql;
							todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(hold_Record);
							todo.Type = "update";
							todo.OutCompany = Program.CompanyCode;
							todo.CreateBy = Program.LoginUser;
							todo.CreateTime = DateTime.Now;
							string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
							connection.Execute(todoSql, todo, tran);

							sql = "select SN from otherscompanyatstestdetails where CartonID=@CartonID and TestResult='PASS' and StationId>=@StationID";
							var listSN = connection.Query<string>(sql, new { CartonID = hold_Record.Sn, StationID = hold_Record.ToStation },tran).ToList();

							sql = "update otherscompanyatstestdetails set TestResult='Cancel' where  SN IN @SN and StationId>=@StationID";
							if (listSN.Count() > 0)
							{
								connection.Execute(sql, new { SN = listSN, StationID = hold_Record.ToStation }, tran);
								todo = new sys_task_todo();
								todo.Id = SnowFlakeId.Instance().Next();
								todo.SqlText = sql;
								todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(new { SN = listSN });
								todo.Type = "update";
								todo.OutCompany = Program.CompanyCode;
								todo.CreateBy = Program.LoginUser;
								todo.CreateTime = DateTime.Now;
								todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
								connection.Execute(todoSql, todo, tran);
							}
							if (listStationDto.Any(x => x.StationId >= hold_Record.ToStation && x.StationName.ToUpper() == "PACKING"))
							{
								sql = "update otherscompanycartonidtracking set InQty=0, InBoxQty=0,UseIp=null,IsClosed=0,SN1Checked=0,SN2Checked=0 where  CartonID=@CartonID";
								connection.Execute(sql, new { CartonID = hold_Record.Sn }, tran);
								InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = hold_Record.Sn }), "update",tran, connection);
								sql = "update otherscompany_cartonbox set InBoxQty=0,UseIp=null,IsClosed=0 where  CartonID=@CartonID";
								connection.Execute(sql, new { CartonID = hold_Record.Sn }, tran);
								InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = hold_Record.Sn }), "update", tran, connection);
							}

							sql = "update otherscompany_carton_setting set IsActive=0 where CartonId=@CartonId and IsActive=1";
                            connection.Execute(sql, new { CartonID = hold_Record.Sn }, tran);
                            InsertTask(sql, Newtonsoft.Json.JsonConvert.SerializeObject(new { CartonID = hold_Record.Sn }), "update", tran, connection);
                        }
						tran.Commit();
						Reset();
						this.ShowSuccessTip("解HOLD成功！");
					}
					catch(Exception ex)
					{
						tran.Rollback();
						this.ShowErrorDialog("解HOLD失敗！" + ex.Message);
					}
                }
			}
		}

		protected bool CheckData1()
		{
			return CheckEmpty(txtSn1, "SN不能為空")
				   && CheckEmpty(txtReason1, "HOLD原因不能為空");
		}

		protected bool CheckData2()
		{
			return CheckEmpty(txtSn2 , "SN不能為空")
				&& CheckEmpty(cobStation, "解HOLD站點不能為空")
				   && CheckEmpty(txtReason2, "HOLD原因不能為空");
		}

		private void Reset()
		{
			txtSn1.Text = string.Empty;
			txtReason1.Text = string.Empty;
			txtSn2.Text = string.Empty;
			txtReason2.Text = string.Empty;
			cobStation.DataSource = null;
		}

		private void uiSymbolButton4_Click(object sender, EventArgs e)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = $"select * from otherscompany_hold_record where 1=1";
				if (!string.IsNullOrEmpty(searchSn.Text))
				{
					sql += " and SN like @SN";
				}
				var list = connection.Query<otherscompany_hold_record>(sql, new { SN = "%" + searchSn.Text + "%" }).ToList();
				dgvHoldGrid.AutoGenerateColumns = false;
				dgvHoldGrid.DataSource = list;
			}
		}

		private void txtSn2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == (char)Keys.Enter)
			{
				cobStation.DataSource = null;
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					if (uiComboBox2.Text == "SN")
					{
						string sql = $"select B.StationName,B.StationNo as StationId from otherscompanysfcssorting A inner join pnroutingdetails B on A.Model=B.Model and A.PN=B.PN where PPID=@PPID  and B.TerminalStatus='Approved'";
						var StationList = connection.Query<StationDto>(sql, new { PPID = txtSn2.Text.Trim() }).ToList();
						if (StationList.Count() == 0)
						{
							this.ShowErrorTip("沒有可解Hold的站點！");
							return;
						}
						cobStation.ValueMember = "StationId";
						cobStation.DisplayMember = "StationName";
						cobStation.DataSource = StationList;

					}
					else if (uiComboBox2.Text == "盒號")
					{
						string sql = $"select * from otherscompanyatstestdetails where BoxNo=@BoxNo limit 1";
						var firstModel = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, new { BoxNo = txtSn2.Text.Trim() });
						sql = $"select B.StationName,B.StationNo as StationId from otherscompanysfcssorting A inner join pnroutingdetails B on A.Model=B.Model and A.PN=B.PN where PPID=@PPID and B.TerminalStatus='Approved'";
						var StationList = connection.Query<StationDto>(sql, new { PPID = firstModel.SN }).ToList();
						if (StationList.Count() == 0)
						{
							this.ShowErrorTip("沒有可解Hold的站點！");
							return;
						}
						cobStation.ValueMember = "StationId";
						cobStation.DisplayMember = "StationName";
						cobStation.DataSource = StationList;
					}
					else if(uiComboBox2.Text == "箱號")
					{
                        string sql = $"select * from otherscompanyatstestdetails where CartonID=@CartonID limit 1";
						var firstModel = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, new { CartonID = txtSn2.Text.Trim() });
                        sql = $"select B.StationName,B.StationNo as StationId from otherscompanysfcssorting A inner join pnroutingdetails B on A.Model=B.Model and A.PN=B.PN where PPID=@PPID and B.TerminalStatus='Approved'";
						var StationList = connection.Query<StationDto>(sql, new { PPID = firstModel.SN }).ToList();
						if (StationList.Count() == 0)
						{
							this.ShowErrorTip("沒有可解Hold的站點！");
							return;
						}
						cobStation.ValueMember = "StationId";
						cobStation.DisplayMember = "StationName";
						cobStation.DataSource = StationList;
                    }
				}
				e.Handled = true;
			}
		}

		private void frmHold_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(Program.CompanyCode))
			{
				this.ShowErrorDialog("您沒有設定相應的廠別代碼");
				this.Close();
			}
		}


		private void InsertTask(string sql, string param, string type, MySqlTransaction tran, MySqlConnection connection)
		{
			sys_task_todo todo = new sys_task_todo();
			todo.Id = SnowFlakeId.Instance().Next();
			todo.SqlText = sql;
			todo.SqlParm = param;
			todo.Type = type;
			todo.OutCompany = Program.CompanyCode;
			todo.CreateBy = Program.LoginUser;
			todo.CreateTime = DateTime.Now;
			todo.GroupId = groupId;
            string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime,GroupId) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime,@GroupId)";
			connection.Execute(todoSql, todo, tran);

		}
	}
}
