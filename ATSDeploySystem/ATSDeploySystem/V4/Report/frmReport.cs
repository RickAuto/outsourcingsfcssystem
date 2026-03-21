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

namespace ATSDeploySystem.V4.Report
{
    public partial class frmReport : WncForm
    {
        public frmReport(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void input_key_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                if (segmented1.SelectIndex == 0)
                {
                    table_data.Columns = new ColumnCollection
                    {
                        new AntdUI.Column("SN","SN"),
                        new AntdUI.Column("PN","料號"),
                        new AntdUI.Column("Model","機種"),
                        new AntdUI.Column("Mo","工單"),
                        new AntdUI.Column("CartonID","箱號"),
                        new AntdUI.Column("BoxNo","盒號"),
                        new AntdUI.Column("SN1","SN1"),
                        new AntdUI.Column("SN2","SN2"),
                        new AntdUI.Column("TestTime","測試時間"),
                        new AntdUI.Column("TestResult","測試結果"),
                    };
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        var sql = $"select * from otherscompanyatstestdetails";
                        if (!string.IsNullOrEmpty(input_key.Text))
                        {
                            sql += " where SN like @Key Or SN1 like @Key Or SN2 like @Key";
                        }
                        var list = connection.Query<otherscompanyatstestdetails>(sql, new { Key = "%" + input_key.Text + "%" }).ToList();
                        table_data.DataSource = list;
                    }
                }
                else if (segmented1.SelectIndex == 1)
                {
                    table_data.Columns = new ColumnCollection
                    {
                        new AntdUI.Column("MO","工單"),
                        new AntdUI.Column("PN","料號"),
                        new AntdUI.Column("Model","機種"),
                        new AntdUI.Column("PPID","SN"),
                    };
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        var sql = $"select * from otherscompanysfcssorting";
                        if (!string.IsNullOrEmpty(input_key.Text))
                        {
                            sql += " where Mo like @Key";
                        }
                        var list = connection.Query<otherscompanysfcssorting>(sql, new { Key = "%" + input_key.Text + "%" }).ToList();
                        table_data.DataSource = list;
                    }
                }
                else if (segmented1.SelectIndex == 2)
                {
                    table_data.Columns = new ColumnCollection
                    {
                        new AntdUI.Column("SN","SN"),
                        new AntdUI.Column("PN","料號"),
                        new AntdUI.Column("Model","機種"),
                        new AntdUI.Column("Mo","工單"),
                        new AntdUI.Column("CartonID","箱號"),
                        new AntdUI.Column("BoxNo","盒號"),
                        new AntdUI.Column("SN1","SN1"),
                        new AntdUI.Column("SN2","SN2"),
                    };
                    using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                    {
                        var sql = $"select * from otherscompanyatstestdetails";
                        if (!string.IsNullOrEmpty(input_key.Text))
                        {
                            sql += " where CartonID like @Key Or BoxNo like @Key";
                        }
                        var list = connection.Query<otherscompanyatstestdetails>(sql, new { Key = "%" + input_key.Text + "%" }).ToList();
                        table_data.DataSource = list;
                    }
                }
            }
        }

        private void segmented1_SelectIndexChanged(object sender, IntEventArgs e)
        {
            if (segmented1.SelectIndex == 0)
            {
                input_key.Text = "";
                input_key.PlaceholderText = "請輸入你要查詢的SN,並回傳查詢";
            }
            else if (segmented1.SelectIndex == 1)
            {
                input_key.Text = "";
                input_key.PlaceholderText = "請輸入你要查詢的工單,並回傳查詢";
            }
            else if (segmented1.SelectIndex == 2)
            {
                input_key.Text = "";
                input_key.PlaceholderText = "請輸入你要查詢的箱號或盒號,並回傳查詢";
            }
        }
    }
}
