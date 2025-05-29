using Dapper;
using slnWncReq.Models.DB;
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
using System.Windows.Media.Imaging;

namespace ATSDeploySystem.V4
{
	public partial class frmHold : UIEditForm
	{
		public frmHold()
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
			if (CheckData1())
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					if (uiComboBox1.Text == "SN")
					{
						otherscompany_hold_record hold_Record = new otherscompany_hold_record();
						hold_Record.Sn = txtSn1.Text.Trim();
						hold_Record.Reason1 = txtReason1.Text.Trim();
						hold_Record.Status = StatusEnum.Open.ToString();
						hold_Record.CreateTime = DateTime.Now;
						hold_Record.CreateBy = Program.LoginUser;
						hold_Record.HoldType = uiComboBox1.Text;

						string sql = "select * from otherscompanysfcssorting where PPID=@Sn";
						var sfcsSorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(sql, hold_Record);
						if (sfcsSorting == null)
						{
							this.ShowErrorTip("当前SN不存在，请确认！！");
							return;
						}

						sql = $"insert into otherscompany_hold_record (Sn,Reason1,Status,CreateTime,CreateBy,HoldType) VALUES(@Sn,@Reason1,@Status,@CreateTime,@CreateBy,@HoldType)";
						var rowsAffected = connection.Execute(sql, hold_Record);
						connection.Close();
						Reset();
						this.ShowSuccessTip("Hold成功");
					}
					else if(uiComboBox1.Text == "箱號")
					{
                        otherscompany_hold_record hold_Record = new otherscompany_hold_record();
                        hold_Record.Sn = txtSn1.Text.Trim();
                        hold_Record.Reason1 = txtReason1.Text.Trim();
                        hold_Record.Status = StatusEnum.Open.ToString();
                        hold_Record.CreateTime = DateTime.Now;
                        hold_Record.CreateBy = Program.LoginUser;
                        hold_Record.HoldType = uiComboBox1.Text;

                        string sql = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
						var sfcsSorting = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(sql, new { CartonID = hold_Record.Sn });
                        if (sfcsSorting == null)
                        {
                            this.ShowErrorTip("当前箱號不存在，请确认！！");
                            return;
                        }

                        sql = $"insert into otherscompany_hold_record (Sn,Reason1,Status,CreateTime,CreateBy,HoldType) VALUES(@Sn,@Reason1,@Status,@CreateTime,@CreateBy,@HoldType)";
                        var rowsAffected = connection.Execute(sql, hold_Record);
                        connection.Close();
                        Reset();
                        this.ShowSuccessTip("Hold成功");
                    }
				}
			}
		}

		private void EditHold()
		{
			if (CheckData2())
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
                    var tran = connection.BeginTransaction();

                    if (uiComboBox2.Text == "SN")
					{
						string sql = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
						int i = connection.ExecuteScalar<int>(sql, new { Sn = txtSn2.Text.Trim() }, tran);
						if (i == 0)
						{
							this.ShowErrorTip("未查詢的Hold記錄！");
						}
						otherscompany_hold_record hold_Record = new otherscompany_hold_record();
						hold_Record.Sn = txtSn2.Text.Trim();
						hold_Record.Reason2 = txtReason2.Text.Trim();
						hold_Record.UpdateBy = Program.LoginUser;
						hold_Record.UpdateTime = DateTime.Now;
						hold_Record.HoldType = uiComboBox2.Text.Trim();
						hold_Record.ToStation =Convert.ToInt32(cobStation.SelectedValue);
						hold_Record.ToStationName= cobStation.SelectedText;
						hold_Record.Status = StatusEnum.Closed.ToString();
						hold_Record.IsSync = false;
						sql = "update otherscompany_hold_record set Reason2=@Reason2,UpdateBy=@UpdateBy,UpdateTime=@UpdateTime,Status=@Status,ToStation=@ToStation,ToStationName=@ToStationName,HoldType=@HoldType,IsSync=@IsSync where Sn=@Sn and Status='Open'";
						connection.Execute(sql, hold_Record, tran);

						if (hold_Record.ToStationName.ToUpper() == "PACKING")
						{
							sql = "update otherscompanyatstestdetails set TestResult='Cancel' where SN=@Sn and StationName='PACKING'";
							connection.Execute(sql, hold_Record, tran);
							sql = "select * from otherscompanyatstestdetails where SN=@Sn and StationName='PACKING' order by No desc limit 1";
							var detail = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, hold_Record, tran);
                            sql = "update otherscompanycartonidtracking set InBoxQty=InBoxQty-1 where CartonID=@CartonID";
							connection.Execute(sql, new { CartonID = detail.CartonID }, tran);
                        }
						else
						{
							sql = "update otherscompanyatstestdetails set TestResult='Cancel' where SN=@Sn";
							connection.Execute(sql, hold_Record, tran);
							if (hold_Record.ToStation == 1)  //回到第一站
							{
								sql = "select * from otherscompanyatstestdetails where SN=@Sn and StationName='PACKING' order by No desc limit 1";
							    var detail = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, hold_Record, tran);
								if (detail != null)
								{
									sql = "update otherscompanycartonidtracking set InBoxQty=InBoxQty-1 where CartonID=@CartonID";
									connection.Execute(sql, new { CartonID = detail.CartonID }, tran);
								}
							}
						}

						Reset();
						this.ShowSuccessTip("解HOLD成功！");
					}
					else if (uiComboBox2.Text == "箱號")
                    {
                        string sql = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                        int i = connection.ExecuteScalar<int>(sql, new { Sn = txtSn2.Text.Trim() }, tran);
                        if (i == 0)
                        {
                            this.ShowErrorTip("未查詢的Hold記錄！");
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
                        sql = "update otherscompany_hold_record set Reason2=@Reason2,UpdateBy=@UpdateBy,UpdateTime=@UpdateTime,Status=@Status,ToStation=@ToStation,ToStationName=@ToStationName,HoldType=@HoldType where Sn=@Sn and Status='Open'";
                        connection.Execute(sql, hold_Record,tran);
						sql = "select SN from otherscompanyatstestdetails where CartonID=@CartonID and TestResult='PASS'";
						var listSN = connection.Query<string>(sql, new { CartonID = hold_Record.Sn }).ToList();
						if (hold_Record.ToStation==2) //包裝站
                        {
							sql = "update otherscompanyatstestdetails set TestResult='Cancel' where SN IN @SN and StationId>=@StationID";
                            connection.Execute(sql, new { SN= listSN, StationID= hold_Record.ToStation }, tran);
							sql = "delete from otherscompanycartonidtracking where  CartonID=@CartonID";
                            connection.Execute(sql, new { CartonID = hold_Record.Sn }, tran);
                        }
                        else if (hold_Record.ToStation==1) //測試站
						{
                            sql = "update otherscompanyatstestdetails set TestResult='Cancel' where  SN IN @SN";
                            connection.Execute(sql, new { SN = listSN }, tran);
							sql = "delete from otherscompanycartonidtracking where CartonID=@CartonID";
							connection.Execute(sql, new { CartonID = hold_Record.Sn }, tran);
							
						}
						else
						{
							this.ShowErrorDialog("箱子解Hold只能解到第一站或第二站");
							return;
						}
                        Reset();
                        this.ShowSuccessTip("解HOLD成功！");
                    }
					tran.Commit();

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
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					if (uiComboBox2.Text == "SN")
					{
						string sql = $"select B.StationName,B.StationNo as StationId from otherscompanysfcssorting A inner join otherscompanypnrouting B on A.Model=B.Model and A.PN=B.PN where PPID=@PPID  and B.TerminalStatus='Approved'";
						var StationList = connection.Query<StationDto>(sql, new { PPID = txtSn2.Text.Trim() }).ToList();
						cobStation.ValueMember = "StationId";
						cobStation.DisplayMember = "StationName";
						cobStation.DataSource = StationList;

					}
					else if(uiComboBox2.Text == "箱號")
					{
                        string sql = $"select * from otherscompanyatstestdetails where CartonID=@CartonID limit 1";
						var firstModel = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, new { CartonID = txtSn2.Text.Trim() });
                        sql = $"select B.StationName,B.StationNo as StationId from otherscompanysfcssorting A inner join otherscompanypnrouting B on A.Model=B.Model and A.PN=B.PN where PPID=@PPID and B.TerminalStatus='Approved'";
						var StationList = connection.Query<StationDto>(sql, new { PPID = firstModel.SN }).ToList();
						cobStation.ValueMember = "StationId";
						cobStation.DisplayMember = "StationName";
						cobStation.DataSource = StationList;
                    }
				}
				e.Handled = true;
			}
		}
	}
}
