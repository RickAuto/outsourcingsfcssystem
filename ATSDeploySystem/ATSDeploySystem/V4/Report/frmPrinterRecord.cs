using AntdUI;
using Dapper;
using LabelManager2;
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

namespace ATSDeploySystem.V4.Report
{
    public partial class frmPrinterRecord : WncForm
    {
        private ApplicationClass labApp = null;
        public frmPrinterRecord(string title)
        {
            InitializeComponent();
            this.Text= title;
        }

        private void frmPrinterRecord_Load(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }


        private void GetPageData(int current, int pageSize)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var sql = $"select * from otherscompany_printer_record";
                if (!string.IsNullOrEmpty(input_key.Text))
                {
                    sql += " where No like @Key Or PrinterTemplate like @Key Or PrinterType like @Key";
                }
                var dictionaryinfoRea = connection.Query<dynamic>(sql, new { Key = "%" + input_key.Text + "%" }).ToList();
                table_data.Columns = new ColumnCollection
                {
                    new AntdUI.Column("No","編號"),
                    new AntdUI.Column("Num","列印次數"),
                    new AntdUI.Column("PrinterTemplate","列印模板"),
                    new AntdUI.Column("PrinterParameter","列印參數"),
                    new AntdUI.Column("PrinterType","列印類型"),
                    new AntdUI.Column("CreateBy","列印人"),
                    new AntdUI.Column("CreateTime","列印時間"),
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                dictionaryinfoRea.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("printer", "補印", AntdUI.TTypeMini.Primary).SetIcon("PrinterOutlined"),
                    };
                });
                table_data.DataSource = dictionaryinfoRea.Skip((current - 1) * pageSize).Take(pageSize).ToList();
                pagination1.Total = dictionaryinfoRea.Count;
                pagination1.PageSizeOptions = new int[] { 10, 20, 30, 50, 100 };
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

        private void input_key_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                GetPageData(1, 10);
            }
        }

        private void table_data_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "printer")
            {
                var data = (dynamic)e.Record;
                if (data != null)
                {
                    IniFile ini = new IniFile(Program.SettingIni);
                    string Printer = ini.ReadString("Printer", data.PrinterType, "");
                    labApp = new ApplicationClass();
                    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    string strDocName = baseDirectory + "Lab\\" + data.PrinterTemplate;
                    labApp.Documents.Open(strDocName);
                    Document activeDocument = labApp.ActiveDocument;
                    var jsonObj = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(data.PrinterParameter);
                    activeDocument.Printer.SwitchTo(Printer);
                    foreach (var key in jsonObj.Keys)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(jsonObj[key]))
                            {
                                activeDocument.Variables.FormVariables.Item(key).Value = jsonObj[key].ToString();
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }
                    var i = activeDocument.PrintDocument(1);
                    if (i > 0)
                    {
                        using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                        {
                            connection.Open();
                            string sqlUpdate = "update otherscompany_printer_record set Num=Num+1 where Id=@Id";
                            connection.Execute(sqlUpdate, new { Id = data.Id });
                        }
                    }
                }
            }
        }
    }
}
