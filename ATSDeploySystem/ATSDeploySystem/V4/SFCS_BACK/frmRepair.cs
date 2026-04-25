using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem.V4.SFCS_BACK
{
    public partial class frmRepair : WncForm
    {
        private List<sys_dictionaryinfo> list = null;
        public frmRepair(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void input_sn1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                button_save_Click(null, null);
            }
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            if (tabs1.SelectedTab == tabPage1)
            {
                AddRepair();
            }
            else if (tabs1.SelectedTab == tabPage2)
            {
                EditRepair();
            }
            else if (tabs1.SelectedTab == tabPage3)
            {
                DelRepair();
            }
        }

        private void AddRepair()
        {
            if (input_sn1.Text == "")
            {
                AntdUI.Message.error(this, "SN不能為空！", Font);
                return;
            }
            if (select_reason1.Text == "")
            {
                AntdUI.Message.error(this, "故障原因不能為空！", Font);
                return;
            }
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                var tran = connection.BeginTransaction();
                try
                {
                    otherscompany_repair_record repair_Record = new otherscompany_repair_record();
                    repair_Record.Ssn = input_sn1.Text.Trim();
                    repair_Record.CheckInTime = System.DateTime.Now;
                    repair_Record.ErrorCode = list.FirstOrDefault(x => x.DictLabel == select_reason1.Text).DictValue;
                    repair_Record.Status = StatusEnum.Open.ToString();
                    repair_Record.CreatedTime = DateTime.Now;
                    repair_Record.CreatedBy = Program.LoginUser;
                    repair_Record.Id = SnowflakeIDcreator.nextId();
                    repair_Record.OutCompany = Program.CompanyCode;

                    string sql = "select * from otherscompanysfcssorting where PPID=@Ssn";
                    var sfcsSorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(sql, repair_Record, tran);
                    if (sfcsSorting == null)
                    {
                        AntdUI.Message.error(this, "当前SN不存在，请确认！", Font);
                        return;
                    }

                    //獲取製程最後一站
                    sql = "select * from otherscompanyatstestdetails where SN=@Ssn order by TestTime desc";
                    var atstestdetail = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, repair_Record, tran);
                    if (atstestdetail == null)
                    {
                        AntdUI.Message.error(this, "當前還沒過站，無法轉維修！", Font);
                        return;
                    }
                    if (atstestdetail.TestResult != "NG")
                    {
                        AntdUI.Message.error(this, "上一站沒有NG，無法轉維修！", Font);
                        return;
                    }
					sql = "select count(1) from otherscompany_repair_record where Ssn=@Ssn and Status='Open'";
                    if(connection.ExecuteScalar<int>(sql,new { Ssn = repair_Record.Ssn }, tran) > 0)
                    {
						AntdUI.Message.error(this, "該SSN已經打不良，請忽重複操作！", Font);
						return;
					}

					repair_Record.Station = atstestdetail.StationName;
                    repair_Record.Stage = atstestdetail.StationID;
                    sql = $"insert into otherscompany_repair_record (Id,Ssn,CheckInTime,ErrorCode,ReasonCode,Status,CreatedTime,CreatedBy,Station,Stage,OutCompany) VALUES(@Id,@Ssn,@CheckInTime,@ErrorCode,@ReasonCode,@Status,@CreatedTime,@CreatedBy,@Station,@Stage,@OutCompany)";
                    var rowsAffected = connection.Execute(sql, repair_Record, tran);
                    tran.Commit();
                    input_sn1.Text = "";
                    select_reason1.Text = "";
                    AntdUI.Message.success(this, "添加成功！", Font);
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    AntdUI.Message.error(this, "添加失敗！", Font);
                }

            }

        }

        private void EditRepair()
        {
            if (input_sn2.Text == "")
            {
                AntdUI.Message.error(this, "SN不能為空！", Font);
                return;
            }
            if (select_reason2.Text == "")
            {
                AntdUI.Message.error(this, "解修原因不能為空！", Font);
                return;
            }
            if (input_defectparts.Text == "")
            {
                AntdUI.Message.error(this, "材料料號不能為空！", Font);
                return;
            }
            if (input_location.Text == "")
            {
                AntdUI.Message.error(this, "維修位置不能為空！", Font);
                return;
            }
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                var tran = connection.BeginTransaction();
                try
                {
                    otherscompany_repair_record repair_Record = new otherscompany_repair_record();
                    repair_Record.Ssn = input_sn2.Text.Trim();
                    repair_Record.ReasonCode = list.FirstOrDefault(x => x.DictLabel == select_reason2.Text).DictValue;
                    repair_Record.CheckOutTime = DateTime.Now;
                    repair_Record.DefectParts = input_defectparts.Text.Trim();
                    repair_Record.Location = input_location.Text.Trim();
                    repair_Record.Status = StatusEnum.Closed.ToString();
                    repair_Record.IsSync = false;
                    repair_Record.UpdatedBy = Program.LoginUser;
                    var sql = $"update otherscompany_repair_record set DefectParts=@DefectParts,Location=@Location,Status=@Status, ReasonCode=@ReasonCode,CheckOutTime=@CheckOutTime,IsSync=@IsSync,UpdatedBy=@UpdatedBy where Ssn=@Ssn and Status='Open'";
                    var rowsAffected = connection.Execute(sql, repair_Record, tran);
                    if (rowsAffected == 0)
                    {
                        AntdUI.Message.error(this, "該SN不需要解修，請檢查！", Font);
                        return;
                    }
					sql = "select * from otherscompanyatstestdetails where SN=@Ssn order by TestTime desc";
					var atstestdetail = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, repair_Record, tran);

					//更新測試結果重新投入
					sql = "update otherscompanyatstestdetails set TestResult='Rework' where No=@No";
                    connection.Execute(sql, new { NO = atstestdetail.No }, tran);

                    tran.Commit();
                    AntdUI.Message.success(this, "解修成功！", Font);
                    input_sn2.Text = "";
                    select_reason2.Text = "";
                    input_defectparts.Text = "";
                    input_location.Text = "";
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    AntdUI.Message.error(this, "解修失敗！", Font);
                }


            }

        }
        private void DelRepair()
        {
            if (input_sn3.Text == "")
            {
                AntdUI.Message.error(this, "SN不能為空！", Font);
                return;
            }
            if (input_reason3.Text == "")
            {
                AntdUI.Message.error(this, "報廢原因不能為空！", Font);
                return;
            }
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();
                var tran = connection.BeginTransaction();
                try
                {
                    otherscompany_repair_record repair_Record = new otherscompany_repair_record();
                    repair_Record.Ssn = input_sn3.Text.Trim();
                    repair_Record.ScrapTime = DateTime.Now;
                    repair_Record.Status = StatusEnum.Scrap.ToString();
                    repair_Record.CreatedTime = DateTime.Now;
                    repair_Record.CreatedBy = Program.LoginUser;
                    repair_Record.ScrapReason = input_reason3.Text.Trim();
                    repair_Record.OutCompany = Program.CompanyCode;
                    string sql = "select * from otherscompany_repair_record where Ssn=@Ssn";
                    var list = connection.Query<otherscompany_repair_record>(sql, repair_Record, tran).ToList();
                    if (list.Any(p => p.Status == repair_Record.Status))
                    {
                        AntdUI.Message.error(this, "該SN已經報廢！", Font);
                        return;
                    }
                    sql = $"insert into otherscompany_repair_record (ScrapTime,Ssn,Status,CreatedTime,CreatedBy,ScrapReason,OutCompany) VALUES(@ScrapTime,@Ssn,@Status,@CreatedTime,@CreatedBy,@ScrapReason,@OutCompany)";
                    var rowsAffected = connection.Execute(sql, repair_Record, tran);

                    tran.Commit();
                    AntdUI.Message.success(this, "報廢成功！", Font);
                    input_sn3.Text = "";
                    input_reason3.Text = "";
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    AntdUI.Message.error(this, "報廢失敗！", Font);
                }
            }
        }

        private void frmRepair_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sql = "SELECT * FROM sys_dictionaryinfo";
                list = connection.Query<sys_dictionaryinfo>(sql).ToList();
                select_reason1.Items.AddRange(list.Where(x => x.DictType == "ErrorCode").Select(p => p.DictLabel).ToArray());
                select_reason2.Items.AddRange(list.Where(y => y.DictType == "ReasonCode").Select(p => p.DictLabel).ToArray());
            }
        }
    }
}
