using Dapper;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem
{
    public partial class frmHold : WncForm
    {
        public frmHold(string title)
        {
            InitializeComponent();
            this.Text = title;
            tabs1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sn = input_sn1.Text.Trim();
            string reason = input_reason1.Text.Trim();
            if (CheckData1())
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    var tran = connection.BeginTransaction();
                    try
                    {

                        if (select1.Text == "SN")
                        {
                            otherscompany_hold_record hold_Record = new otherscompany_hold_record();
                            hold_Record.Sn = sn;
                            hold_Record.Reason1 = reason;
                            hold_Record.Status = StatusEnum.Open.ToString();
                            hold_Record.CreateTime = DateTime.Now;
                            hold_Record.CreateBy = Program.LoginUser;
                            hold_Record.HoldType = select1.Text;
                            hold_Record.Id = SnowflakeIDcreator.nextId();
                            hold_Record.OutCompany = Program.CompanyCode;

                            string sql = "select * from otherscompanysfcssorting where PPID=@Sn";
                            var sfcsSorting = connection.QueryFirstOrDefault<otherscompanysfcssorting>(sql, hold_Record, tran);
                            if (sfcsSorting == null)
                            {
                                AntdUI.Message.error(this.ParentForm, "当前SN不存在，请确认！！", Font);
                                return;
                            }


                            sql = "select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                            int num = connection.ExecuteScalar<int>(sql, hold_Record, tran);
                            if (num > 0)
                            {
                                AntdUI.Message.error(this.ParentForm, "当前SN已被Hold，不能重複Hold！！", Font);
                                return;
                            }

                            sql = $"insert into otherscompany_hold_record (Id,Sn,Reason1,Status,CreateTime,CreateBy,HoldType,OutCompany) VALUES(@Id,@Sn,@Reason1,@Status,@CreateTime,@CreateBy,@HoldType,@OutCompany)";
                            var rowsAffected = connection.Execute(sql, hold_Record, tran);
                            Reset1();
                            AntdUI.Message.success(this.ParentForm, "Hold成功", Font);
                        }
                        else if (select1.Text == "盒號")
                        {
                            otherscompany_hold_record hold_Record = new otherscompany_hold_record();
                            hold_Record.Sn = sn;
                            hold_Record.Reason1 = reason;
                            hold_Record.Status = StatusEnum.Open.ToString();
                            hold_Record.CreateTime = DateTime.Now;
                            hold_Record.CreateBy = Program.LoginUser;
                            hold_Record.HoldType = select1.Text;
                            hold_Record.OutCompany = Program.CompanyCode;
                            hold_Record.Id = SnowflakeIDcreator.nextId();


                            string sql = "select * from otherscompany_cartonbox where BoxNo=@BoxNo";
                            var sfcsSorting = connection.QueryFirstOrDefault<otherscompany_cartonbox>(sql, new { BoxNo = hold_Record.Sn }, tran);
                            if (sfcsSorting == null)
                            {
                                AntdUI.Message.error(this.ParentForm, "当前盒號不存在，请确认！！", Font);
                                return;
                            }

                            sql = $"insert into otherscompany_hold_record (Id,Sn,Reason1,Status,CreateTime,CreateBy,HoldType,OutCompany) VALUES(@Id,@Sn,@Reason1,@Status,@CreateTime,@CreateBy,@HoldType,@OutCompany)";
                            var rowsAffected = connection.Execute(sql, hold_Record, tran);

                            Reset1();
                            AntdUI.Message.success(this.ParentForm, "Hold成功", Font);
                        }
                        else if (select1.Text == "箱號")
                        {
                            otherscompany_hold_record hold_Record = new otherscompany_hold_record();
                            hold_Record.Sn = sn;
                            hold_Record.Reason1 = reason;
                            hold_Record.Status = StatusEnum.Open.ToString();
                            hold_Record.CreateTime = DateTime.Now;
                            hold_Record.CreateBy = Program.LoginUser;
                            hold_Record.HoldType = select1.Text;
                            hold_Record.OutCompany = Program.CompanyCode;
                            hold_Record.Id = SnowflakeIDcreator.nextId();


                            string sql = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
                            var sfcsSorting = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(sql, new { CartonID = hold_Record.Sn }, tran);
                            if (sfcsSorting == null)
                            {
                                AntdUI.Message.error(this.ParentForm, "当前箱號不存在，请确认！！", Font);
                                return;
                            }

                            sql = $"insert into otherscompany_hold_record (Id,Sn,Reason1,Status,CreateTime,CreateBy,HoldType,OutCompany) VALUES(@Id,@Sn,@Reason1,@Status,@CreateTime,@CreateBy,@HoldType,@OutCompany)";
                            var rowsAffected = connection.Execute(sql, hold_Record, tran);

                            Reset1();
                            AntdUI.Message.success(this.ParentForm, "Hold成功", Font);
                        }

                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        AntdUI.Message.error(this.ParentForm, "HOLD失敗！！", Font);
                    }
                }
            }
        }

        private bool CheckData1()
        {
            if (input_sn1.Text == "")
            {
                AntdUI.Message.error(this.ParentForm, "Hold項必須填寫！！！", Font);
                return false;
            }
            else if (input_reason1.Text == "")
            {
                AntdUI.Message.error(this.ParentForm, "Hold理由必須填寫！！！", Font);
                return false;
            }
            return true;
        }

        private void Reset1()
        {
            select1.Text = "";
            input_sn1.Text = string.Empty;
            input_reason1.Text = string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (CheckData2())
            {
                string sn = input_sn2.Text;
                string reason = input_reason2.Text;
                string station = selStation.Text;
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    var tran = connection.BeginTransaction();
                    try
                    {
                        if (select2.Text == "SN")
                        {
                            string sql = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                            int i = connection.ExecuteScalar<int>(sql, new { Sn = sn }, tran);
                            if (i == 0)
                            {
                                AntdUI.Message.error(this.ParentForm, "未查詢的Hold記錄！！！", Font);
                                return;
                            }
                            otherscompany_hold_record hold_Record = new otherscompany_hold_record();
                            hold_Record.Sn = sn;
                            hold_Record.Reason2 = reason;
                            hold_Record.UpdateBy = Program.LoginUser;
                            hold_Record.UpdateTime = DateTime.Now;
                            hold_Record.HoldType = select2.Text.Trim();
                            hold_Record.ToStation = StationList.FirstOrDefault(x => x.StationName == selStation.Text).StationId;
                            hold_Record.ToStationName = selStation.Text;
                            hold_Record.Status = StatusEnum.Closed.ToString();
                            hold_Record.IsSync = false;
                            sql = "update otherscompany_hold_record set Reason2=@Reason2,UpdateBy=@UpdateBy,UpdateTime=@UpdateTime,Status=@Status,ToStation=@ToStation,ToStationName=@ToStationName,HoldType=@HoldType,IsSync=@IsSync where Sn=@Sn and Status='Open'";
                            connection.Execute(sql, hold_Record, tran);

                            sql = "select * from otherscompanyatstestdetails where SN=@Sn and StationName='PACKING' and TestResult!='Cancel' order by No desc limit 1";
                            var detail = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, hold_Record, tran);

                            sql = "update otherscompanyatstestdetails set TestResult='Cancel' where SN=@SN and StationId>=@StationID";
                            connection.Execute(sql, new { SN = hold_Record.Sn, StationID = hold_Record.ToStation }, tran);
                            if (StationList.Any(x => x.StationId >= hold_Record.ToStation && x.StationName.ToUpper() == "PACKING") && detail != null)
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

                                    sql = "update otherscompany_cartonbox set InBoxQty=InBoxQty-1 where BoxNo=@BoxNo";
                                    connection.Execute(sql, new { BoxNo = detail.BoxNo }, tran);
                                }

                                sql = $"update otherscompanycartonidtracking set IsClosed=0 where CartonID=@CartonID";
                                connection.Execute(sql, new { CartonID = detail.CartonID }, tran);
                            }
                        }
                        else if (select2.Text == "盒號")
                        {
                            string sql = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                            int i = connection.ExecuteScalar<int>(sql, new { Sn =sn }, tran);
                            if (i == 0)
                            {
                                AntdUI.Message.error(this.ParentForm, "未查詢的Hold記錄！！！", Font);
                                return;
                            }
                            otherscompany_hold_record hold_Record = new otherscompany_hold_record();
                            hold_Record.Sn = sn;
                            hold_Record.Reason2 = reason;
                            hold_Record.UpdateBy = Program.LoginUser;
                            hold_Record.UpdateTime = DateTime.Now;
                            hold_Record.HoldType = select2.Text.Trim();
                            hold_Record.ToStation = StationList.FirstOrDefault(x => x.StationName == selStation.Text).StationId;
                            hold_Record.ToStationName = selStation.Text;
                            hold_Record.Status = StatusEnum.Closed.ToString();
                            hold_Record.IsSync = false;
                            sql = "update otherscompany_hold_record set Reason2=@Reason2,UpdateBy=@UpdateBy,UpdateTime=@UpdateTime,Status=@Status,ToStation=@ToStation,ToStationName=@ToStationName,HoldType=@HoldType where Sn=@Sn and Status='Open'";
                            connection.Execute(sql, hold_Record, tran);

                            sql = "select SN from otherscompanyatstestdetails where BoxNo=@BoxNo and TestResult='PASS'";
                            var listSN = connection.Query<string>(sql, new { BoxNo = hold_Record.Sn }, tran).ToList();
                            sql = "update otherscompanyatstestdetails set TestResult='Cancel' where SN IN @SN and StationId>=@StationID";
                            if (listSN.Count() > 0)
                            {
                                connection.Execute(sql, new { SN = listSN, StationID = hold_Record.ToStation }, tran);
                            }

                            if (StationList.Any(x => x.StationId >= hold_Record.ToStation && x.StationName == "PACKING"))
                            {
                                sql = "select * from otherscompany_cartonbox where BoxNo=@BoxNo";
                                var cartonBoxInfo = connection.QueryFirstOrDefault<otherscompany_cartonbox>(sql, new { BoxNo = hold_Record.Sn }, tran);
                                sql = $"update otherscompanycartonidtracking set InBoxQty=InBoxQty-1, InQty=InQty - {cartonBoxInfo.InBoxQty} where CartonID=@CartonID";
                                connection.Execute(sql, new { CartonID = cartonBoxInfo.CartonId }, tran);
                                sql = "update otherscompany_cartonbox set InBoxQty=0,UseIp=null,IsClosed=0 where  BoxNo=@BoxNo";
                                connection.Execute(sql, new { BoxNo = hold_Record.Sn }, tran);
                                sql = "select * from otherscompanycartonidtracking where CartonID=@CartonID";
                                var cartonInfo = connection.QueryFirstOrDefault<otherscompanycartonidtracking>(sql, new { CartonID = cartonBoxInfo.CartonId }, tran);
                                if (cartonInfo.InQty == 0)
                                {
                                    sql = $"update otherscompanycartonidtracking set IsClosed=0,SN1Checked=0,SN2Checked=0 where CartonID=@CartonID";
                                    connection.Execute(sql, new { CartonID = cartonBoxInfo.CartonId }, tran);
                                }

                            }
                        }
                        else if (select2.Text == "箱號")
                        {
                            string sql = $"select count(1) from otherscompany_hold_record where Sn=@Sn and Status='Open'";
                            int i = connection.ExecuteScalar<int>(sql, new { Sn = sn }, tran);
                            if (i == 0)
                            {
                                AntdUI.Message.error(this.ParentForm, "未查詢的Hold記錄！！！", Font);
                                return;
                            }
                            otherscompany_hold_record hold_Record = new otherscompany_hold_record();
                            hold_Record.Sn = sn;
                            hold_Record.Reason2 = reason;
                            hold_Record.UpdateBy = Program.LoginUser;
                            hold_Record.UpdateTime = DateTime.Now;
                            hold_Record.HoldType = select2.Text.Trim();
                            hold_Record.ToStation = StationList.FirstOrDefault(x => x.StationName == selStation.Text).StationId;
                            hold_Record.ToStationName = selStation.Text;
                            hold_Record.Status = StatusEnum.Closed.ToString();
                            hold_Record.IsSync = false;
                            sql = "update otherscompany_hold_record set Reason2=@Reason2,UpdateBy=@UpdateBy,UpdateTime=@UpdateTime,Status=@Status,ToStation=@ToStation,ToStationName=@ToStationName,HoldType=@HoldType where Sn=@Sn and Status='Open'";
                            connection.Execute(sql, hold_Record, tran);

                            sql = "select SN from otherscompanyatstestdetails where CartonID=@CartonID and TestResult='PASS' and StationId>=@StationID";
                            var listSN = connection.Query<string>(sql, new { CartonID = hold_Record.Sn, StationID = hold_Record.ToStation }, tran).ToList();

                            sql = "update otherscompanyatstestdetails set TestResult='Cancel' where  SN IN @SN and StationId>=@StationID";
                            if (listSN.Count() > 0)
                            {
                                connection.Execute(sql, new { SN = listSN, StationID = hold_Record.ToStation }, tran);
                            }
                            if (StationList.Any(x => x.StationId >= hold_Record.ToStation && x.StationName.ToUpper() == "PACKING"))
                            {
                                sql = "update otherscompanycartonidtracking set InQty=0, InBoxQty=0,UseIp=null,IsClosed=0,SN1Checked=0,SN2Checked=0 where  CartonID=@CartonID";
                                connection.Execute(sql, new { CartonID = hold_Record.Sn }, tran);
                                sql = "update otherscompany_cartonbox set InBoxQty=0,UseIp=null,IsClosed=0 where  CartonID=@CartonID";
                                connection.Execute(sql, new { CartonID = hold_Record.Sn }, tran);
                            }

                            sql = "update otherscompany_carton_setting set IsActive=0 where CartonId=@CartonId and IsActive=1";
                            connection.Execute(sql, new { CartonID = hold_Record.Sn }, tran);
                        }
                        tran.Commit();
                        Reset2();
                        AntdUI.Message.error(this.ParentForm, "解HOLD成功！！！", Font);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        AntdUI.Message.error(this.ParentForm, "解HOLD失敗！！！", Font);
                    }
                }
            }
        }

        private bool CheckData2()
        {
            if (input_sn2.Text == "")
            {
                AntdUI.Message.error(this.ParentForm, "解Hold項必須填寫！！！", Font);
                return false;
            }
            else if (selStation.Text == "")
            {
                AntdUI.Message.error(this.ParentForm, "解Hold站點不能為空！！！", Font);
                return false;
            }
            else if (input_reason2.Text == "")
            {
                AntdUI.Message.error(this.ParentForm, "解Hold理由必須填寫！！！", Font);
                return false;
            }
            return true;
        }

        private void Reset2()
        {
            input_sn2.Text = string.Empty;
            input_reason2.Text = string.Empty;
            selStation.Text = "";
            selStation.Items.Clear();
        }

        public List<StationDto> StationList = null;
        private void input_sn2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                selStation.Items.Clear();
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    if (select2.Text == "SN")
                    {
                        string sql = $"select B.StationName,B.StationNo as StationId from otherscompanysfcssorting A inner join pnroutingdetails B on A.Model=B.Model and A.PN=B.PN where PPID=@PPID  and B.TerminalStatus='Approved'";
                        StationList = connection.Query<StationDto>(sql, new { PPID = input_sn2.Text.Trim() }).ToList();
                        if (StationList.Count() == 0)
                        {
                            AntdUI.Message.error(this.ParentForm, "沒有可解Hold的站點！！！", Font);
                            return;
                        }
                        StationList.ForEach(t =>
                        {
                            selStation.Items.Add(t.StationName);
                        });

                    }
                    else if (select2.Text == "盒號")
                    {
                        string sql = $"select * from otherscompanyatstestdetails where BoxNo=@BoxNo limit 1";
                        var firstModel = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, new { BoxNo = input_sn2.Text.Trim() });
                        sql = $"select B.StationName,B.StationNo as StationId from otherscompanysfcssorting A inner join pnroutingdetails B on A.Model=B.Model and A.PN=B.PN where PPID=@PPID and B.TerminalStatus='Approved'";
                        StationList = connection.Query<StationDto>(sql, new { PPID = firstModel.SN }).ToList();
                        if (StationList.Count() == 0)
                        {
                            AntdUI.Message.error(this.ParentForm, "沒有可解Hold的站點！！！", Font);
                            return;
                        }
                        StationList.ForEach(t =>
                        {
                            selStation.Items.Add(t.StationName);
                        });
                    }
                    else if (select2.Text == "箱號")
                    {
                        string sql = $"select * from otherscompanyatstestdetails where CartonID=@CartonID limit 1";
                        var firstModel = connection.QueryFirstOrDefault<otherscompanyatstestdetails>(sql, new { CartonID = input_sn2.Text.Trim() });
                        sql = $"select B.StationName,B.StationNo as StationId from otherscompanysfcssorting A inner join pnroutingdetails B on A.Model=B.Model and A.PN=B.PN where PPID=@PPID and B.TerminalStatus='Approved'";
                        StationList = connection.Query<StationDto>(sql, new { PPID = firstModel.SN }).ToList();
                        if (StationList.Count() == 0)
                        {
                            AntdUI.Message.error(this.ParentForm, "沒有可解Hold的站點！！！", Font);
                            return;
                        }
                        StationList.ForEach(t =>
                        {
                            selStation.Items.Add(t.StationName);
                        });
                    }
                }
                e.Handled = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sql = $"select * from otherscompany_hold_record where 1=1";
                if (!string.IsNullOrEmpty(input_sn3.Text))
                {
                    sql += " and SN like @SN";
                }
                var list = connection.Query<otherscompany_hold_record>(sql, new { SN = "%" + input_sn3.Text + "%" }).ToList();
                table1.DataSource = list;
            }
        }
    }
}
