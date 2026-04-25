using AntdUI;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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
                        new AntdUI.Column("StationID","站別序號"),
                        new AntdUI.Column("StationName","站別名稱"),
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
                            sql += " where Mo like @Key or PPID like @Key";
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
                input_key.PlaceholderText = "請輸入你要查詢的工單或SN,並回傳查詢";
            }
            else if (segmented1.SelectIndex == 2)
            {
                input_key.Text = "";
                input_key.PlaceholderText = "請輸入你要查詢的箱號或盒號,並回傳查詢";
            }
        }

        private void button_export_Click(object sender, EventArgs e)
        {
            if (table_data.RowCount==0)
            {
                AntdUI.Message.error(this.ParentForm, "沒有可導出的數據", Font); 
                return;
            }
            string DirectionShow = "";
            AntdUI.FolderBrowserDialog dialog = new AntdUI.FolderBrowserDialog();
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.Cancel)
            {
                return;
            }
            else
            {
                DirectionShow = dialog.DirectoryPath;
                EPPlusExcelHelper epp = new EPPlusExcelHelper(DirectionShow + "/" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
                if (segmented1.SelectIndex == 0)
                {
                    var dt = epp.ListToDataTable<otherscompanyatstestdetails>((List<otherscompanyatstestdetails>)(table_data.DataSource));
                    dt.Columns["PN"].ColumnName = "料號";
                    dt.Columns["Model"].ColumnName = "機種";
                    dt.Columns["Mo"].ColumnName = "工單";
                    dt.Columns["CartonID"].ColumnName = "箱號";
                    dt.Columns["BoxNo"].ColumnName = "盒號";
                    dt.Columns["StationID"].ColumnName = "站別序號";
                    dt.Columns["StationName"].ColumnName = "站別名稱";
                    dt.Columns["TestTime"].ColumnName = "測試時間";
                    dt.Columns["TestResult"].ColumnName = "測試結果";
                    dt.Columns.Remove("No");
                    dt.Columns.Remove("OutCompanyCode");
                    dt.Columns.Remove("CreateBy");
                    dt.Columns.Remove("CreateTime");
                    dt.Columns.Remove("IsSync");
                    dt.Columns.Remove("Stage");
                    dt.Columns.Remove("Line");
                    dt.Columns.Remove("EquipId");
                    dt.Columns.Remove("AtsVer");
                    dt.TableName = input_key.Text;
                    epp.AppendSheetToWorkBook(dt);
                }
                else if (segmented1.SelectIndex == 1) 
                {
                    var dt = epp.ListToDataTable<otherscompanysfcssorting>((List<otherscompanysfcssorting>)(table_data.DataSource));
                    dt.Columns["Model"].ColumnName = "機種";
                    dt.Columns["Mo"].ColumnName = "工單";
                    dt.Columns["PN"].ColumnName = "料號";
                    dt.Columns["PPID"].ColumnName = "SN";
                    dt.Columns.Remove("No");
                    dt.Columns.Remove("Moqty");
                    dt.Columns.Remove("MOUpdateTime");
                    dt.Columns.Remove("PackingTime");
                    dt.Columns.Remove("OutCompanyCode");
                    dt.Columns.Remove("PO");
                    dt.Columns.Remove("DateCode");
                    dt.TableName = input_key.Text;
                    epp.AppendSheetToWorkBook(dt);
                }
                else if (segmented1.SelectIndex == 2)
                {
                    var dt = epp.ListToDataTable<otherscompanyatstestdetails>((List<otherscompanyatstestdetails>)(table_data.DataSource));
                    dt.Columns["PN"].ColumnName = "料號";
                    dt.Columns["Model"].ColumnName = "機種";
                    dt.Columns["Mo"].ColumnName = "工單";
                    dt.Columns["CartonID"].ColumnName = "箱號";
                    dt.Columns["BoxNo"].ColumnName = "盒號";

                    dt.Columns.Remove("No");
                    dt.Columns.Remove("OutCompanyCode");
                    dt.Columns.Remove("CreateBy");
                    dt.Columns.Remove("CreateTime");
                    dt.Columns.Remove("IsSync");
                    dt.Columns.Remove("Stage");
                    dt.Columns.Remove("Line");
                    dt.Columns.Remove("EquipId");
                    dt.Columns.Remove("AtsVer");
                    dt.Columns.Remove("StationID");
                    dt.Columns.Remove("StationName");
                    dt.Columns.Remove("TestTime");
                    dt.Columns.Remove("TestResult");
                    dt.TableName = input_key.Text;
                    epp.AppendSheetToWorkBook(dt);
                }
                epp.Save();
                epp.Dispose();
                AntdUI.Message.success(this, "Excel導出成功!!!", Font);
            }

        }
    }
}
