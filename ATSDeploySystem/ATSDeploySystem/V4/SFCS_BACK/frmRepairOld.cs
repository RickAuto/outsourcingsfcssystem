using Dapper;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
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
using System.Xml.Linq;

namespace ATSDeploySystem.V4
{
	public partial class frmRepairOld : UIEditForm
	{
		public frmRepairOld()
		{
			InitializeComponent();
			InitializeUI();
		}

		private void InitializeUI()
		{
			dgvRepairGrid.HorizontalScrollingOffset = 0;
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = "SELECT * FROM sys_dictionaryinfo";
				var list = connection.Query<sys_dictionaryinfo>(sql).ToList();
				cobErrorCode.DisplayMember = "DictLabel";
				cobErrorCode.ValueMember = "DictValue";
				cobErrorCode.DataSource= list.FindAll(x=>x.DictType== "ErrorCode");
				cobReasonCode.DisplayMember = "DictLabel";
				cobReasonCode.ValueMember = "DictValue";
				cobReasonCode.DataSource= list.FindAll(x => x.DictType == "ReasonCode");
			}
		}

		private void AddRepair()
		{
			if (CheckData1())
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					var tran = connection.BeginTransaction();
					try
					{
						otherscompany_repair_record repair_Record = new otherscompany_repair_record();
						repair_Record.Ssn = txtSN.Text.Trim();
						repair_Record.CheckInTime = DateTime.Now;
						repair_Record.ErrorCode = cobErrorCode.SelectedValue.ToString();
						repair_Record.Status = StatusEnum.Open.ToString();
						repair_Record.CreatedTime = DateTime.Now;
						repair_Record.CreatedBy = Program.LoginUser;
						repair_Record.Id = SnowFlakeId.Instance().Next();
						repair_Record.OutCompany = Program.CompanyCode;

						string sql = "select * from otherscompanysfcssorting where PPID=@Ssn";
						var sfcsSorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(sql, repair_Record, tran);
						if (sfcsSorting == null)
						{
							this.ShowErrorTip("当前SN不存在，请确认！！");
							return;
						}

						//獲取製程最後一站
						sql = "select * from otherscompanyatstestdetails where SN=@Ssn order by TestTime desc";
						var atstestdetail = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, repair_Record, tran);
						if (atstestdetail == null)
						{
							this.ShowErrorTip("當前還沒過站，無法轉維修");
							return;
						}
						if (atstestdetail.TestResult != "NG")
						{
							this.ShowErrorTip("上一站沒有NG，無法轉維修");
							return;
						}
						repair_Record.Station = atstestdetail.StationName;
						repair_Record.Stage = atstestdetail.StationID;
						sql = $"insert into otherscompany_repair_record (Id,Ssn,CheckInTime,ErrorCode,ReasonCode,Status,CreatedTime,CreatedBy,Station,Stage,OutCompany) VALUES(@Id,@Ssn,@CheckInTime,@ErrorCode,@ReasonCode,@Status,@CreatedTime,@CreatedBy,@Station,@Stage,@OutCompany)";
						var rowsAffected = connection.Execute(sql, repair_Record, tran);

						sys_task_todo todo = new sys_task_todo();
						todo.Id = SnowFlakeId.Instance().Next();
						todo.SqlText = sql;
						todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(repair_Record);
						todo.Type = "insert";
						todo.OutCompany = Program.CompanyCode;
						todo.CreateBy = Program.LoginUser;
						todo.CreateTime = DateTime.Now;
						string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
						connection.Execute(todoSql, todo, tran);

						tran.Commit();
						Reset();
						this.ShowSuccessTip("添加成功");
					}
					catch (Exception ex) 
					{
						tran.Rollback();
						this.ShowErrorDialog("添加失敗！" + ex.Message);
					}

				}
			}
		}

		private void EditRepair()
		{
			if (CheckData2())
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					var tran = connection.BeginTransaction();
					try
					{
						otherscompany_repair_record repair_Record = new otherscompany_repair_record();
						repair_Record.Ssn = txtSsn2.Text.Trim();
						repair_Record.ReasonCode = cobReasonCode.SelectedValue.ToString();
						repair_Record.CheckOutTime = DateTime.Now;
						repair_Record.DefectParts = txtDefectParts.Text.Trim();
						repair_Record.Location = txtLocation.Text.Trim();
						repair_Record.Status = StatusEnum.Closed.ToString();
						repair_Record.IsSync = false;
						repair_Record.UpdatedBy = Program.LoginUser;
						var sql = $"update otherscompany_repair_record set DefectParts=@DefectParts,Location=@Location,Status=@Status, ReasonCode=@ReasonCode,CheckOutTime=@CheckOutTime,IsSync=@IsSync,UpdatedBy=@UpdatedBy where Ssn=@Ssn and Status='Open'";
						var rowsAffected = connection.Execute(sql, repair_Record, tran);
						if (rowsAffected == 0)
						{
							this.ShowWarningTip("該SN不需要解修，請檢查");
							return;
						}
						sys_task_todo todo = new sys_task_todo();
						todo.Id = SnowFlakeId.Instance().Next();
						todo.SqlText = sql;
						todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(repair_Record);
						todo.Type = "update";
						todo.OutCompany = Program.CompanyCode;
						todo.CreateBy = Program.LoginUser;
						todo.CreateTime = DateTime.Now;
						string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
						connection.Execute(todoSql, todo, tran);


						//更新測試結果重新投入
						sql = "update otherscompanyatstestdetails set TestResult='Rework'  where SN=@Ssn";
						connection.Execute(sql, repair_Record, tran);

						todo = new sys_task_todo();
						todo.Id = SnowFlakeId.Instance().Next();
						todo.SqlText = sql;
						todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(repair_Record);
						todo.Type = "update";
						todo.OutCompany = Program.CompanyCode;
						todo.CreateBy = Program.LoginUser;
						todo.CreateTime = DateTime.Now;
					    todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
						connection.Execute(todoSql, todo, tran);

						tran.Commit();
						this.ShowSuccessTip("解修成功");
						Reset();
					}
					catch (Exception ex) 
					{
						tran.Rollback();
						this.ShowErrorDialog("解修失敗！" + ex.Message);
					}


				}
			}
		}

		private void DelRepair()
		{
			if (CheckData3())
			{
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					var tran = connection.BeginTransaction();
					try
					{
						otherscompany_repair_record repair_Record = new otherscompany_repair_record();
						repair_Record.Ssn = txtSsn3.Text.Trim();
						repair_Record.ScrapTime = DateTime.Now;
						repair_Record.Status = StatusEnum.Scrap.ToString();
						repair_Record.CreatedTime = DateTime.Now;
						repair_Record.CreatedBy = Program.LoginUser;
						repair_Record.ScrapReason = txtScrapReason.Text.Trim();
						repair_Record.OutCompany = Program.CompanyCode;
						string sql = "select * from otherscompany_repair_record where Ssn=@Ssn";
						var list = connection.Query<otherscompany_repair_record>(sql, repair_Record, tran).ToList();
						if (list.Any(p => p.Status == repair_Record.Status))
						{
							this.ShowWarningTip("該SN已經報廢");
							return;
						}
						sql = $"insert into otherscompany_repair_record (ScrapTime,Ssn,Status,CreatedTime,CreatedBy,ScrapReason,OutCompany) VALUES(@ScrapTime,@Ssn,@Status,@CreatedTime,@CreatedBy,@ScrapReason,@OutCompany)";
						var rowsAffected = connection.Execute(sql, repair_Record, tran);

						sys_task_todo todo = new sys_task_todo();
						todo.Id = SnowFlakeId.Instance().Next();
						todo.SqlText = sql;
						todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(repair_Record);
						todo.Type = "insert";
						todo.OutCompany = Program.CompanyCode;
						todo.CreateBy = Program.LoginUser;
						todo.CreateTime = DateTime.Now;
						string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
						connection.Execute(todoSql, todo, tran);

						tran.Commit();
						this.ShowSuccessTip("報廢成功");
						Reset();
					}
					catch (Exception ex) 
					{
						tran.Rollback();
						this.ShowErrorDialog("報廢失敗！" + ex.Message);
					}
				}
			}
		}

		private void QueryRepair()
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = "select * from otherscompany_repair_record where 1=1";
				if (!string.IsNullOrEmpty(searchSn.Text)) 
				{
					sql += $" and Ssn like @Ssn";
				}
				var list = connection.Query<otherscompany_repair_record>(sql, new { Ssn = "%" + searchSn.Text + "%" }).ToList();
				dgvRepairGrid.AutoGenerateColumns = false;
				dgvRepairGrid.DataSource = new BindingList<otherscompany_repair_record>(list);
			}
		}

		private void Reset()
		{
			cobErrorCode.Text = string.Empty;
			txtLocation.Text = string.Empty;
			txtDefectParts.Text = string.Empty;
			txtSN.Text = string.Empty;
			cobReasonCode.Text = string.Empty;
			txtSsn2.Text = string.Empty;
			txtSsn3.Text = string.Empty;
		}

		protected bool CheckData1()
		{
			return CheckEmpty(cobErrorCode, "故障類型不能為空")
				   && CheckEmpty(txtSN, "SN不能為空");
		}

		protected bool CheckData2()
		{
			return CheckEmpty(cobReasonCode, "解修原因不能為空")
				   && CheckEmpty(txtSsn2, "SN不能為空");
		}

		protected bool CheckData3()
		{
			return CheckEmpty(txtSsn3, "SN不能為空") && CheckEmpty(txtScrapReason, "報廢原因不能為空");
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			int i = uiTabControl1.SelectedIndex;
			if (i == 0)
			{
				AddRepair();
			}
			else if(i == 1)
			{
				EditRepair();
			}
			else if (i == 2)
			{
				DelRepair();
			}
		}

		private void txtSN_KeyPress(object sender, KeyPressEventArgs e)
		{

			if (e.KeyChar == (char)Keys.Enter)
			{
				btnOK_Click(sender, e);
				e.Handled = true;
			}
		}

		private void uiSymbolButton4_Click(object sender, EventArgs e)
		{
			QueryRepair();
		}

		private void txtSsn2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == (char)Keys.Enter)
			{
				btnOK_Click(sender, e);
				e.Handled = true;
			}
		}

		private void txtSsn3_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == (char)Keys.Enter)
			{
				btnOK_Click(sender, e);
				e.Handled = true;
			}
		}

		private void frmRepair_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(Program.CompanyCode))
			{
				this.ShowErrorDialog("您沒有設定相應的廠別代碼");
				this.Close();
			}
		}
	}
}
