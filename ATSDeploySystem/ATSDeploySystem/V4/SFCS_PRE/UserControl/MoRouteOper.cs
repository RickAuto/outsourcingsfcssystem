using AntdUI;
using ATSDeploySystem.SFCSService;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem
{
    public partial class MoRouteOper : UserControl
    {
        private List<otherscompanypnrouting> listMoRouting = null;
        private string _mo = string.Empty;
        private string _pn = string.Empty;
        private string TerminalNo = DateTime.Now.ToString("ffffyyyyHHmmMMddss");
        public MoRouteOper(string mo,string _TerminalNo)
        {
            InitializeComponent();
            _mo = mo;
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
                string sql = "select * from otherscompanypnrouting where StationNo=@StationNo and TerminalNo=@TerminalNo";
                var moRouting = connection.Query<otherscompanypnrouting>(sql, new { StationNo = select_stationNo.Text.ToInt(), TerminalNo = TerminalNo }).FirstOrDefault();
                if (moRouting != null)
                {
                    AntdUI.Message.error(this.ParentForm, "不能重複添加，請檢查！", Font);
                    return;
                }

                otherscompanypnrouting routingInfo = new otherscompanypnrouting();
                routingInfo.No = SnowflakeIDcreator.nextId();
                routingInfo.TerminalNo = TerminalNo;
                routingInfo.TerminalStatus = "Create";
                routingInfo.Model = input_model.Text.Trim();
                routingInfo.PN = input_pn.Text.Trim();
                routingInfo.StationNo = select_stationNo.Text.ToInt();
                routingInfo.StationName = input_stationName.Text.Trim();
                routingInfo.StationStyle = select_stationStyle.Text.Trim();
                routingInfo.Mo = input_mo.Text.Trim();
                routingInfo.IsSync = false;
                connection.Execute("insert into otherscompanypnrouting (No,TerminalNo,TerminalStatus,Model,PN,StationNo,StationName,StationStyle,Mo,IsSync) values (@No,@TerminalNo,@TerminalStatus,@Model,@PN,@StationNo,@StationName,@StationStyle,@Mo,@IsSync)", routingInfo);
                BindData();
            }
        }

        private void BindData()
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var data = connection.Query<dynamic>("select * from otherscompanypnrouting where TerminalNo=@TerminalNo order by StationNo", new { TerminalNo = TerminalNo }).ToList();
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
                    connection.Execute("delete from otherscompanypnrouting where NO=@NO", new { NO = data.No });
                    AntdUI.Message.error(this.ParentForm, "刪除成功！", Font);
                    BindData();
                }
            }
            else
            {
            }
        }

        private void input_mo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sql = "select * from otherscompany_mo where Mo=@Mo and DelFlag=0";
                    var moInfo = connection.QueryFirstOrDefault<otherscompany_mo>(sql, new { Mo = input_mo.Text.Trim() });
                    if(moInfo == null)
                    {
                        AntdUI.Message.error(this.ParentForm, "工單不存在，請檢查！", Font);
                        return;
                    }
                    input_model.Text=moInfo.Model;
                    input_pn.Text = moInfo.PN;
                }
            }
        }

        private void MoRouteOper_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                BindData();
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
