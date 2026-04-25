using AntdUI;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem.V4.SFCS_PRE
{
    public partial class frmRoutingCreate : WncForm
    {
        private List<pnroutingdetails> listPnRouting = null;
        public frmRoutingCreate(string title)
        {
            InitializeComponent();
            this.Text= title;
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            GetPageData(1, 20);
        }

        private void GetPageData(int current, int pageSize)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var sql = $"select distinct TerminalNo,TerminalStatus,Model,PN,CreateAccount,ApproveAccount,DATE_FORMAT(CreateTime, '%Y-%m-%d') AS CreateTime  from pnroutingdetails where 1=1";
                if (!select_model.Text.IsEmpty())
                {
                    sql += " and Model = @Model";

                }
                if (!select_pn.Text.IsEmpty())
                {
                    sql += " and PN = @PN";

                }
                if (!input_ver.Text.IsEmpty())
                {
                    sql += " and TerminalNo like @TerminalNo";

                }
                var routinginfoRea = connection.Query<dynamic>(sql, new { Model = select_model.Text, PN = select_pn.Text, TerminalNo = "%" + input_ver.Text + "%" }).ToList();
                table_routing.Columns = new ColumnCollection
                {
                    new AntdUI.Column("Model","機種"),
                    new AntdUI.Column("PN","料號"),
                    new AntdUI.Column("TerminalNo","版本"),
                    new AntdUI.Column("TerminalStatus","狀態"),
                    new AntdUI.Column("CreateAccount","創建人"),
                    new AntdUI.Column("ApproveAccount","審核人"),
                    new AntdUI.Column("CreateTime","創建時間"),
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                routinginfoRea.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("query", "查詢明細", AntdUI.TTypeMini.Success),
                        new AntdUI.CellButton("approve", "Approve", AntdUI.TTypeMini.Primary),
						new AntdUI.CellButton("freeze", "Frozen", AntdUI.TTypeMini.Error),
					};
                });
                table_routing.DataSource = routinginfoRea.Skip((current - 1) * pageSize).Take(pageSize).ToList();
                pagination1.Total = routinginfoRea.Count;
                pagination1.PageSizeOptions = new int[] { 10, 20, 30, 50, 100 };
            }
        }

        private void frmRoutingCreate_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                listPnRouting = connection.Query<pnroutingdetails>("select distinct Model,PN from pnroutingdetails where TerminalStatus='Approved'").ToList();
                select_model.Items.Clear();
                select_model.Items.AddRange(listPnRouting.Select(p => p.Model).Distinct().ToArray());
            }
            GetPageData(1, 20);
            tabs1.SelectedTab = tabPage1;
        }

        private void select_model_SelectedIndexChanged(object sender, IntEventArgs e)
        {
            select_pn.Text = "";
            select_pn.Items.Clear();
            select_pn.Items.AddRange(listPnRouting.Where(p => p.Model == select_model.Text).Select(p => p.PN).ToArray());

        }

        private void button_add_Click(object sender, EventArgs e)
        {
            AntdUI.Drawer.open(this, new RouteOper("","","")
            {
                Size = new Size(500, 300),
            }, AntdUI.TAlignMini.Right);
        }

        private void table_routing_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "query")
            {
                var data = (dynamic)e.Record;
                AntdUI.Drawer.open(this, new RouteOper(data.Model, data.PN, data.TerminalNo)
                {
                    Size = new Size(500, 300),
                }, AntdUI.TAlignMini.Right);
            }
            else if (e.Btn.Id == "approve")
            {
                var data = (dynamic)e.Record;
                if(data.TerminalStatus!= "Create")
                {
                    AntdUI.Message.error(this, "只有Create狀態的數據才能Approve！", Font);
                    return;
                }
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    connection.Execute("update pnroutingdetails set TerminalStatus='Frozen' where Model=@Model and PN=@PN  and TerminalStatus='Approved'", new { Model = data.Model, PN = data.PN });
                    connection.Execute("update pnroutingdetails set TerminalStatus='Approved' where TerminalNo=@TerminalNo and Model=@Model and PN=@PN", new { TerminalNo = data.TerminalNo, Model = data.Model, PN = data.PN });
                    HttpHelper.HttpGet(Program.SyncApiUrl + "SyncPnRouting?ver=" + data.TerminalNo);
                    AntdUI.Message.success(this, "Approve成功！", Font);
                    button_search_Click(null, null);


                }
            }
			else if (e.Btn.Id == "freeze")
			{
				var data = (dynamic)e.Record;
				if (data.TerminalStatus != "Approved")
				{
					AntdUI.Message.error(this, "只有Approved狀態的數據才能凍結！", Font);
					return;
				}
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					int i = connection.Execute("update pnroutingdetails set TerminalStatus='Frozen' where TerminalStatus='Approved' AND TerminalNo=@TerminalNo", new { TerminalNo = data.TerminalNo });
					//HttpHelper.HttpGet(Program.SyncApiUrl + "SyncPnRouting?ver=" + data.TerminalNo+ "&oper=freeze");
					AntdUI.Message.success(this, "凍結成功！", Font);
					button_search_Click(null, null);


				}
			}
		}

        private void pagination1_ValueChanged(object sender, PagePageEventArgs e)
        {
            GetPageData(e.Current, e.PageSize);
        }

        private string pagination1_ShowTotalChanged(object sender, PagePageEventArgs e)
        {
            return $"{e.PageSize} / {e.Total}条 {e.PageTotal}页";
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            AntdUI.Drawer.open(this, new MoRouteOper("", "")
            {
                Size = new Size(500, 300),
            }, AntdUI.TAlignMini.Right);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var sql = $"select distinct TerminalNo,TerminalStatus,Model,PN,Mo from otherscompanypnrouting where 1=1";
                if (!select_model.Text.IsEmpty())
                {
                    sql += " and Mo = @Mo";

                }
                var routinginfoRea = connection.Query<dynamic>(sql, new { Mo = input_mo.Text}).ToList();
                table1.Columns = new ColumnCollection
                {
                    new AntdUI.Column("Mo","工單"),
                    new AntdUI.Column("Model","機種"),
                    new AntdUI.Column("PN","料號"),
                    new AntdUI.Column("TerminalNo","版本"),
                    new AntdUI.Column("TerminalStatus","狀態"),
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                routinginfoRea.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("query", "查詢明細", AntdUI.TTypeMini.Success),
                        new AntdUI.CellButton("approve", "Approve", AntdUI.TTypeMini.Primary),
						new AntdUI.CellButton("freeze", "Freeze", AntdUI.TTypeMini.Error),
					};
                });
                table1.DataSource = routinginfoRea.ToList();
            }
        }

        private void table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "query")
            {
                var data = (dynamic)e.Record;
                AntdUI.Drawer.open(this, new MoRouteOper(data.Mo, data.TerminalNo)
                {
                    Size = new Size(500, 300),
                }, AntdUI.TAlignMini.Right);
            }
            else if (e.Btn.Id == "approve")
            {
                var data = (dynamic)e.Record;
                if (data.TerminalStatus != "Create")
                {
                    AntdUI.Message.error(this, "只有Create狀態的數據才能Approve！", Font);
                    return;
                }
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    connection.Execute("update otherscompanypnrouting set TerminalStatus='Frozen' where Mo=@Mo  and TerminalStatus='Approved'", new { Mo = data.Mo });
                    connection.Execute("update otherscompanypnrouting set TerminalStatus='Approved' where TerminalNo=@TerminalNo and Mo=@Mo", new { TerminalNo = data.TerminalNo, Mo = data.Mo });
                    HttpHelper.HttpGet(Program.SyncApiUrl + "SyncMoRouting?ver=" + data.TerminalNo);
                    AntdUI.Message.success(this, "Approve成功！", Font);
                    button1_Click(null, null);


                }
            }
		}
    }

    public class RoutingPlus : pnroutingdetails
    {
        public AntdUI.CellLink[] btns
        {
            get; set;
        }
    }
}
