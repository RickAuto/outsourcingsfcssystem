using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;
using Dapper;
using Sunny.UI;
using WNC.Equipment;
using static WNC.IO.ParalletPort;
using slnWncReq.Models.DB;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;

namespace ATSDeploySystem
{
    public partial class RoutingCreateForm : UIForm
    {
        public string CheckAdimn = "";
        public string LoginAccount = "";
		private List<warningdetailssettingtable> listsettings = new List<warningdetailssettingtable>();

		public RoutingCreateForm()
        {
            InitializeComponent();
        }

        private void RoutingCreateForm_Load(object sender, EventArgs e)
        {
            if (CheckAdimn == "Admin")
                panel1.Visible = true;
            else
                panel1.Visible = false;

            txt_model.Items.Clear();
            cmb_SearchModel.Items.Clear();
            txt_pn.Items.Clear();
            cmb_SearchPN.Items.Clear();
            using (var PublicConn = SQLCommunicationFunction.BuildQueryConnection())
            {
				string searchstring = "select  DISTINCT  Model,PN from pnroutingdetails";
				var DRTemps2 = PublicConn.QueryFirstOrDefault<pnroutingdetails>(searchstring);
				var DRTemps = PublicConn.Query<pnroutingdetails>(searchstring);
                foreach (var DRTemp in DRTemps)
                {
                    if (!txt_model.Items.Contains(DRTemp.Model))
                    {
                        txt_model.Items.Add(DRTemp.Model);
                    }

                    if (!cmb_SearchModel.Items.Contains(DRTemp.Model))
                    {
                        cmb_SearchModel.Items.Add(DRTemp.Model);
                    }

                    if (!txt_pn.Items.Contains(DRTemp.PN))
                    {
                        txt_pn.Items.Add(DRTemp.PN);
                    }
                    if (!cmb_SearchPN.Items.Contains(DRTemp.PN))
                    {
                        cmb_SearchPN.Items.Add(DRTemp.PN);
                    }
                }

				string sql = "select * from warningdetailssettingtable where FormControl='DbConnection'";
				listsettings = PublicConn.Query<warningdetailssettingtable>(sql).ToList();

                var listOutCompany = listsettings.Select(p => p.WarningItem).ToList(); ;
                listOutCompany.Insert(0, "");
			}
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string AdddModel = txt_model.Text.Trim();
            string AddPN = txt_pn.Text.Trim();
            string AddStationNo = cmb_AddStationNo.Text.Trim();
            string AddStaionStyle = cmb_AddStationStyle.Text.Trim();
            string AddStationName = cmb_AddStationName.Text.Trim();
            if (AdddModel == "")
            {
                MessageBox.Show("请输入机种", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_model.Focus();
                return;
            }
            else if (AddPN == "")
            {
                MessageBox.Show("请输入料号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_pn.Focus();
                return;
            }
            else if (AddStationNo == "")
            {
                MessageBox.Show("请输入站别序号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_AddStationNo.Focus();
                return;
            }
            else if (AddStaionStyle == "")
            {
                MessageBox.Show("请输入站别类型", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_AddStationStyle.Focus();
                return;
            }
            else if (AddStationName == "")
            {
                MessageBox.Show("请输入站别名称", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_AddStationName.Focus();
                return;
            }
            else
            {
                List<string> DGAddStationNo = new List<string> { };
                List<string> DGAddStationStyle = new List<string> { };
                List<string> DGAddStationName = new List<string> { };

                for (int i = 0; i < dg_addstation.Rows.Count; i++)
                {
                    if (dg_addstation.Rows[i].Cells[0].Value.ToString() == AddStationNo)//当站序号已经添加
                    {
                        MessageBox.Show("当站序号已经存在，请确认", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmb_AddStationNo.Focus();
                        return;
                    }

                    if (dg_addstation.Rows[i].Cells[2].Value.ToString() == AddStationName)//当站站别名称已经添加
                    {
                        MessageBox.Show("当前站别名称已经存在，请确认", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmb_AddStationNo.Focus();
                        return;
                    }
                    DGAddStationNo.Add(dg_addstation.Rows[i].Cells[0].Value.ToString());
                    DGAddStationStyle.Add(dg_addstation.Rows[i].Cells[1].Value.ToString());
                    DGAddStationName.Add(dg_addstation.Rows[i].Cells[2].Value.ToString());
                }
                DGAddStationNo.Add(AddStationNo);
                DGAddStationStyle.Add(AddStaionStyle);
                DGAddStationName.Add(AddStationName);
                dg_addstation.Rows.Add();
                dg_addstation.Rows[dg_addstation.Rows.Count - 1].Cells[0].Value = AddStationNo;
                dg_addstation.Rows[dg_addstation.Rows.Count - 1].Cells[1].Value = AddStaionStyle;
                dg_addstation.Rows[dg_addstation.Rows.Count - 1].Cells[2].Value = AddStationName;

                for (int i = 0; i < dg_addstation.Rows.Count; i++)
                {
                    if (int.Parse(dg_addstation.Rows[i].Cells[0].Value.ToString()) > dg_addstation.Rows.Count)//站别序号不连续
                    {
                        MessageBox.Show("站别序号不连续，请确认", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmb_AddStationNo.Focus();
                        return;
                    }
                }
            }


        }

        private void txt_pn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_pn_KeyPress(object sender, KeyPressEventArgs e)
        {
            dg_addstation.Rows.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dg_addstation.SelectedRows.Count != 0)//判斷是否是選中事件查詢
            {
                for (int i = dg_addstation.SelectedRows.Count; i > 0; i--)
                {
                    dg_addstation.Rows.RemoveAt(dg_addstation.SelectedRows[i - 1].Index);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string AdddModel = txt_model.Text.Trim();
            string AddPN = txt_pn.Text.Trim();

            if (AdddModel == "")
            {
                MessageBox.Show("请输入机种", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_model.Focus();
                return;
            }
            else if (AddPN == "")
            {
                MessageBox.Show("请输入料号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_pn.Focus();
                return;
            }
            else if (dg_addstation.Rows.Count < 1)
            {
                MessageBox.Show("站别信息不存在,请确认", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_AddStationNo.Focus();
                return;
            }
            else
            {
                for (int i = 0; i < dg_addstation.Rows.Count; i++)
                {
                    if (int.Parse(dg_addstation.Rows[i].Cells[0].Value.ToString()) > dg_addstation.Rows.Count)//站别序号不连续
                    {
                        MessageBox.Show("站别序号不连续，请确认", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmb_AddStationNo.Focus();
                        return;
                    }
                }
            }
            string TerminalNo = DateTime.Now.ToString("ffffyyyyHHmmMMddss");
            string TerminalStatus = "Create";
            string Model = txt_model.Text.Trim();
            string PN = txt_pn.Text.Trim();
            string CreateAccount = LoginAccount;
            string CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string msg = string.Empty;
            foreach (var item in listsettings)
            {
				List<pnroutingdetails> list = new List<pnroutingdetails>();
				try
                {
                    using (var connectionSetting = new MySqlConnection(item.WarningValueSet))
                    {
                        for (int i = 0; i < dg_addstation.Rows.Count; i++)
                        {
                            string StationNo = dg_addstation.Rows[i].Cells[0].Value.ToString();
                            string StationStyle = dg_addstation.Rows[i].Cells[1].Value.ToString();
                            string StationName = dg_addstation.Rows[i].Cells[2].Value.ToString();
                            pnroutingdetails model = new pnroutingdetails();
                            model.TerminalNo = TerminalNo;
                            model.TerminalStatus = TerminalStatus;
                            model.No = SnowFlakeId.Instance().Next();
                            model.Model = Model;
                            model.PN = PN;
                            model.StationNo = Convert.ToInt32(StationNo);
                            model.StationName = StationName;
                            model.StationStyle = StationStyle;
                            model.CreateAccount = CreateAccount;
                            model.CreateTime = CreateTime;
                            list.Add(model);
                        }
                        string Instring = "insert into pnroutingdetails (No,TerminalNo,TerminalStatus,Model,PN,StationNo,StationName,StationStyle,CreateAccount,CreateTime) values (@No,@TerminalNo,@TerminalStatus,@Model,@PN,@StationNo,@StationName,@StationStyle,@CreateAccount,@CreateTime)";
                        connectionSetting.Execute(Instring, list);
                    }
                }
                catch
                {
                    msg += item.WarningItem + ",";

				}
            }
            if (string.IsNullOrEmpty(msg))
            {
                MessageBox.Show("Routing创建成功，请联系主管确认Approve！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
				MessageBox.Show($"Routing部分创建成功，不成功廠商為{msg}请联系主管确认Approve！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			dg_addstation.Rows.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string SerachModel = cmb_SearchModel.Text.Trim();
            string SerachdPN = cmb_SearchPN.Text.Trim();
            if (SerachModel == "")
            {
                MessageBox.Show("请输入机种", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_SearchModel.Focus();
                return;
            }
            else if (SerachdPN == "")
            {
                MessageBox.Show("请输入料号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_SearchPN.Focus();
                return;
            }
            else
            {
                dg_SerachPNDetails.Rows.Clear();
                MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                string SerchString = string.Format("select distinct TerminalNo,TerminalStatus,Model,PN,CreateAccount,CreateTime,ApproveAccount,ApproveTime from {0} where model='{1}' and PN='{2}'", SQLTableList.TablePNRoutingDetails, SerachModel, SerachdPN);
                SQLCommunicationFunction.OpenSqlConn(TempConn);
                DataTable Searchtable = SQLCommunicationFunction.GetTables(TempConn, SerchString);
                SQLCommunicationFunction.CloseSqlConn(TempConn);

                for (int i = 0; i < Searchtable.Rows.Count; i++)
                {
                    dg_SerachPNDetails.Rows.Add();
                    dg_SerachPNDetails.Rows[dg_SerachPNDetails.Rows.Count - 1].Cells[0].Value = Searchtable.Rows[i][2].ToString();
                    dg_SerachPNDetails.Rows[dg_SerachPNDetails.Rows.Count - 1].Cells[1].Value = Searchtable.Rows[i][3].ToString();
                    dg_SerachPNDetails.Rows[dg_SerachPNDetails.Rows.Count - 1].Cells[2].Value = Searchtable.Rows[i][0].ToString();
                    dg_SerachPNDetails.Rows[dg_SerachPNDetails.Rows.Count - 1].Cells[3].Value = Searchtable.Rows[i][1].ToString();
                    dg_SerachPNDetails.Rows[dg_SerachPNDetails.Rows.Count - 1].Cells[4].Value = Searchtable.Rows[i][4].ToString();
                    dg_SerachPNDetails.Rows[dg_SerachPNDetails.Rows.Count - 1].Cells[5].Value = Searchtable.Rows[i][5].ToString();
                    dg_SerachPNDetails.Rows[dg_SerachPNDetails.Rows.Count - 1].Cells[6].Value = Searchtable.Rows[i][6].ToString();
                    dg_SerachPNDetails.Rows[dg_SerachPNDetails.Rows.Count - 1].Cells[7].Value = Searchtable.Rows[i][7].ToString();
                }


            }



        }

        private void btn_SerachRouting_Click(object sender, EventArgs e)
        {
            if (dg_SerachPNDetails.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中需要查看的Routing版本", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                string SerachModel = dg_SerachPNDetails.SelectedRows[0].Cells[0].Value.ToString();
                string SerachPN = dg_SerachPNDetails.SelectedRows[0].Cells[1].Value.ToString();
                string SerachVer = dg_SerachPNDetails.SelectedRows[0].Cells[2].Value.ToString();

                dg_SearchStationDetails.Rows.Clear();
                MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                string SerchString = string.Format("select StationNo,StationStyle,StationName from {0} where model='{1}' and PN='{2}' and TerminalNo='{3}'", SQLTableList.TablePNRoutingDetails, SerachModel, SerachPN, SerachVer);
                SQLCommunicationFunction.OpenSqlConn(TempConn);
                DataTable Searchtable = SQLCommunicationFunction.GetTables(TempConn, SerchString);
                SQLCommunicationFunction.CloseSqlConn(TempConn);
                for (int i = 0; i < Searchtable.Rows.Count; i++)
                {
                    dg_SearchStationDetails.Rows.Add();
                    dg_SearchStationDetails.Rows[dg_SearchStationDetails.Rows.Count - 1].Cells[0].Value = Searchtable.Rows[i][0].ToString();
                    dg_SearchStationDetails.Rows[dg_SearchStationDetails.Rows.Count - 1].Cells[1].Value = SerachVer;
                    dg_SearchStationDetails.Rows[dg_SearchStationDetails.Rows.Count - 1].Cells[2].Value = Searchtable.Rows[i][1].ToString();
                    dg_SearchStationDetails.Rows[dg_SearchStationDetails.Rows.Count - 1].Cells[3].Value = Searchtable.Rows[i][2].ToString();
                }
            }

        }

        private void btn_Approve_Click(object sender, EventArgs e)
        {
            if (CheckAdimn != "Admin")
            {
                MessageBox.Show("非管理员权限无法执行此动作，请确认", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dg_SerachPNDetails.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中需要Approve的Routing版本", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (DialogResult.Yes == MessageBox.Show("Approve当前版本会同步禁用其他版本，请确认是否Approve当前版本？", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.Information))
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();


					string SerachModel = dg_SerachPNDetails.SelectedRows[0].Cells[0].Value.ToString();
                    string SerachPN = dg_SerachPNDetails.SelectedRows[0].Cells[1].Value.ToString();
                    string SerachVer = dg_SerachPNDetails.SelectedRows[0].Cells[2].Value.ToString();

                    string UpdateString = string.Format("update {0} set TerminalStatus='Frozen' where model='{1}' and PN='{2}' and TerminalStatus='Approved'", SQLTableList.TablePNRoutingDetails, SerachModel, SerachPN);
                    connection.Execute(UpdateString);

                    UpdateString = string.Format("update {0} set TerminalStatus='Approved',ApproveAccount='{1}',ApproveTime='{2}' where model='{3}' and PN='{4}' and TerminalNo='{5}'", SQLTableList.TablePNRoutingDetails, LoginAccount, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), SerachModel, SerachPN, SerachVer);
                    connection.Execute(UpdateString);

					string SerchString = "select * from pnroutingdetails where Model=@Model and PN=@PN and TerminalNo=@TerminalNo";
					var Searchtable = connection.Query<pnroutingdetails>(SerchString,new { Model= SerachModel, PN= SerachPN, TerminalNo= SerachVer }).ToList();

                    List<otherscompanypnrouting> listCompanypnrouting = new List<otherscompanypnrouting>();
					foreach (var row in Searchtable)
					{
                        otherscompanypnrouting pnrouting = new otherscompanypnrouting();
                        pnrouting.No = SnowFlakeId.Instance().Next();
                        pnrouting.TerminalNo = SerachVer;
                        pnrouting.TerminalStatus = "Approved";
                        pnrouting.Model = SerachModel;
						pnrouting.PN = SerachPN;
						pnrouting.StationNo = row.StationNo;
						pnrouting.StationName = row.StationName;
                        pnrouting.StationStyle = row.StationStyle;
                        listCompanypnrouting.Add(pnrouting);
					}
					string insertSql = "insert into otherscompanypnrouting (No,TerminalNo,TerminalStatus,Model,PN,StationNo,StationName,StationStyle) values (@No,@TerminalNo,@TerminalStatus,@Model,@PN,@StationNo,@StationName,@StationStyle)";
					connection.Execute(insertSql, listCompanypnrouting);
					string errMsg = string.Empty;
					foreach (var item in listsettings)
					{
						try
						{
							using (var connectionSetting = new MySqlConnection(item.WarningValueSet))
                            {
								string sql = "select count(1) as count from pnroutingdetails where Model=@Model and PN=@PN and TerminalNo=@TerminalNo and TerminalStatus=@TerminalStatus";
                                int ct = connectionSetting.ExecuteScalar<int>(sql,new {Model = SerachModel, PN= SerachPN, TerminalNo= SerachVer, TerminalStatus= "Approved" });
                                if (ct > 0)
                                {
                                    continue;
                                }
                                else
                                {
                                    sql = "update pnroutingdetails set TerminalStatus='Frozen' where Model=@Model and PN=@PN and TerminalStatus='Approved'";
									connectionSetting.Execute(sql, new { Model = SerachModel, PN = SerachPN });

									sql = "update otherscompanypnrouting set TerminalStatus='Frozen' where Model=@Model and PN=@PN and TerminalStatus='Approved'";
									connectionSetting.Execute(sql, new { Model = SerachModel, PN = SerachPN });

									connectionSetting.Execute(insertSql, listCompanypnrouting);
								}
							}
                        }
                        catch (Exception ex) 
                        {
                            errMsg += item.WarningItem + $"廠商創建異常({ex.Message})\r\n";
						}
                    }

					button6_Click(null, null);
                }
            }
            else
            {

            }
        }

        private void btn_Frozen_Click(object sender, EventArgs e)
        {
            if (dg_SerachPNDetails.SelectedRows.Count != 1)
            {
                MessageBox.Show("请选中需要禁用的Routing版本", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (DialogResult.Yes == MessageBox.Show("请确认是否A禁用当前版本？", "提示框", MessageBoxButtons.YesNo, MessageBoxIcon.Information))
            {
                string SerachModel = dg_SerachPNDetails.SelectedRows[0].Cells[0].Value.ToString();
                string SerachPN = dg_SerachPNDetails.SelectedRows[0].Cells[1].Value.ToString();
                string SerachVer = dg_SerachPNDetails.SelectedRows[0].Cells[2].Value.ToString();

                MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
                string UpdateString = string.Format("update {0} set TerminalStatus='Frozen' where model='{1}' and PN='{2}' and TerminalNo='{3}'", SQLTableList.TablePNRoutingDetails, SerachModel, SerachPN, SerachVer);
                SQLCommunicationFunction.OpenSqlConn(TempConn);
                MySqlCommand TempCmd = new MySqlCommand(UpdateString, TempConn);
                TempCmd.ExecuteNonQuery();
                TempCmd.Dispose();
                SQLCommunicationFunction.CloseSqlConn(TempConn);
                button6_Click(null, null);
            }
            else
            {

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
                string FormateForm = "Routing创建";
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
            string InsertCmd = string.Format("select ID,Name,Permission from {0} where UserForm='{1}'", SQLTableList.SQLTableUserPermission, "Routing创建");
            MySqlConnection SearchConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(SearchConn);
            DataTable dt = SQLCommunicationFunction.GetTables(SearchConn, InsertCmd);
            SQLCommunicationFunction.CloseSqlConn(SearchConn);
            this.dataGridView2.DataSource = dt;
        }

		private void btnSyncCompany_Click(object sender, EventArgs e)
		{
			if (dg_SerachPNDetails.SelectedRows.Count != 1)
			{
                this.ShowErrorDialog2("请选中需要Approve的Routing版本");
				return;
			}
			string errMsg = string.Empty;
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();


				string SerachModel = dg_SerachPNDetails.SelectedRows[0].Cells[0].Value.ToString();
				string SerachPN = dg_SerachPNDetails.SelectedRows[0].Cells[1].Value.ToString();
				string SerachVer = dg_SerachPNDetails.SelectedRows[0].Cells[2].Value.ToString();

				string SerchString = "select * from pnroutingdetails where Model=@Model and PN=@PN and TerminalNo=@TerminalNo";
				var Searchtable = connection.Query<pnroutingdetails>(SerchString, new { Model = SerachModel, PN = SerachPN, TerminalNo = SerachVer }).ToList();

                SerchString = "select * from otherscompanypnrouting  where Model=@Model and PN=@PN and TerminalStatus='Approved'";
				var pnRoutingList = connection.Query<otherscompanypnrouting>(SerchString, new { Model = SerachModel, PN = SerachPN }).ToList();
				foreach (var item in listsettings)
				{
					try
					{
						using (var connectionSetting = new MySqlConnection(item.WarningValueSet))
						{
							string sql = "select count(1) as count from pnroutingdetails where Model=@Model and PN=@PN and TerminalNo=@TerminalNo and TerminalStatus=@TerminalStatus";
							int ct = connectionSetting.ExecuteScalar<int>(sql, new { Model = SerachModel, PN = SerachPN, TerminalNo = SerachVer, TerminalStatus = "Approved" });
							if (ct > 0)
							{
								continue;
							}
							else
							{
								sql = "update pnroutingdetails set TerminalStatus='Frozen' where Model=@Model and PN=@PN and TerminalStatus='Approved'";
								connectionSetting.Execute(sql, new { Model = SerachModel, PN = SerachPN });

								sql = "update otherscompanypnrouting set TerminalStatus='Frozen' where Model=@Model and PN=@PN and TerminalStatus='Approved'";
								connectionSetting.Execute(sql, new { Model = SerachModel, PN = SerachPN });

                                if (pnRoutingList.Count() > 0)
                                {
									sql = "insert into otherscompanypnrouting (No,TerminalNo,TerminalStatus,Model,PN,StationNo,StationName,StationStyle) values (@No,@TerminalNo,@TerminalStatus,@Model,@PN,@StationNo,@StationName,@StationStyle)";
									connectionSetting.Execute(sql, pnRoutingList);

								}
								else
                                {
                                    foreach (var row in Searchtable)
                                    {
                                        sql = "insert into otherscompanypnrouting (No,TerminalNo,TerminalStatus,Model,PN,StationNo,StationName,StationStyle) values (@No,@TerminalNo,@TerminalStatus,@Model,@PN,@StationNo,@StationName,@StationStyle)";
                                        connectionSetting.Execute(sql, new { No = SnowFlakeId.Instance().Next(), TerminalNo = SerachVer, TerminalStatus = "Approved", Model = SerachModel, PN = SerachPN, StationNo = row.StationNo, StationName = row.StationName, StationStyle = row.StationStyle });
                                    }
                                }
							}
						}
					}
					catch (Exception ex)
					{
						errMsg += item.WarningItem + $"廠商創建異常({ex.Message})\r\n";
					}
				}
                if (string.IsNullOrEmpty(errMsg))
                {
                    this.ShowSuccessDialog2("同步成功");
                }
                else
                {
					this.ShowErrorDialog2("同步成功");
				}
			}
		}
	}
}
