using AntdUI;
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

namespace ATSDeploySystem
{
    public partial class RouteOper : UserControl
    {
        private List<pnroutingdetails> listPnRouting = null;
        private string _model = string.Empty;
        private string _pn = string.Empty;
        private string TerminalNo = DateTime.Now.ToString("ffffyyyyHHmmMMddss");
        public RouteOper(string model,string pn,string _TerminalNo)
        {
            InitializeComponent();
            _model = model;
            _pn= pn;
            if (!_TerminalNo.IsEmpty())
            {
                TerminalNo = _TerminalNo;
                button_save.Visible = false;
            }
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                pnroutingdetails routingInfo = new pnroutingdetails();
                routingInfo.No = SnowflakeIDcreator.nextId();
                routingInfo.TerminalNo = TerminalNo;
                routingInfo.TerminalStatus = "Create";
                routingInfo.Model = select_model.Text.Trim();
                routingInfo.PN = select_pn.Text.Trim();
                routingInfo.StationNo = select_stationNo.Text.ToInt();
                routingInfo.StationName = input_stationName.Text.Trim();
                routingInfo.StationStyle = select_stationStyle.Text.Trim();
                routingInfo.CreateAccount = Program.LoginUser;
                routingInfo.CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                connection.Execute("insert into pnroutingdetails (No,TerminalNo,TerminalStatus,Model,PN,StationNo,StationName,StationStyle,CreateAccount,CreateTime) values (@No,@TerminalNo,@TerminalStatus,@Model,@PN,@StationNo,@StationName,@StationStyle,@CreateAccount,@CreateTime)", routingInfo);
                BindData();
            }
        }

        private void RouteOper_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                listPnRouting = connection.Query<pnroutingdetails>("select distinct Model,PN from pnroutingdetails where TerminalStatus='Approved'").ToList();
                select_model.Items.Clear();
                select_model.Items.AddRange(listPnRouting.Select(p => p.Model).Distinct().ToArray());

                select_model.Text = _model;
                select_pn.Text = _pn;

                BindData();
            }
        }

        private void select_model_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            select_pn.Text = "";
            select_pn.Items.Clear();
            select_pn.Items.AddRange(listPnRouting.Where(p => p.Model == select_model.Text).Select(p => p.PN).ToArray());
        }

        private void BindData()
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var data = connection.Query<dynamic>("select * from pnroutingdetails where TerminalNo=@TerminalNo order by StationNo", new { TerminalNo = TerminalNo }).ToList();
                table1.Columns = new ColumnCollection
                {
                    new AntdUI.Column("Model","機種"),
                    new AntdUI.Column("PN","料號"),
                    new AntdUI.Column("StationNo","站別序號"),
                    new AntdUI.Column("StationStyle","站別類別"),
                    new AntdUI.Column("StationName","站別名稱"),
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                data.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("delete", "刪除", AntdUI.TTypeMini.Error),
                    };
                });
                table1.DataSource= data;
            }
        }

        private void table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "delete")
            {
                var data = (dynamic)e.Record;
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    if(data.TerminalStatus== "Approved")
                    {
                        AntdUI.Message.error(this.ParentForm, "Approved的Routing無法刪除！", Font);
                        return;
                    }
                    connection.Execute("delete from pnroutingdetails where NO=@NO", new { NO = data.No });
                    AntdUI.Message.error(this.ParentForm, "刪除成功！", Font);
                    BindData();
                }
            }
            else
            {
            }
        }

        private void select_stationStyle_SelectedIndexChanged(object sender, IntEventArgs e)
        {
            if (select_stationStyle.Text == "投入站")
            {
                input_stationName.Text = "INPUT";
                input_stationName.Enabled = false;
            }
            else if (select_stationStyle.Text == "包装站")
            {
                input_stationName.Text = "PACKING";
                input_stationName.Enabled = false;
            }
            else
            {
                input_stationName.Enabled = true;
            }
        }

        private void input_stationName_TextChanged(object sender, EventArgs e)
        {
            input_stationName.Text = input_stationName.Text.ToUpper();
        }
    }
}
