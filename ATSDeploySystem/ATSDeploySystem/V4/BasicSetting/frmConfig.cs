using AntdUI;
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
using System.Web.UI;
using System.Windows.Forms;

namespace ATSDeploySystem.V4.BasicSetting
{
    public partial class frmConfig : WncForm
    {
        public frmConfig(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void button_query_Click(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }

        private void GetPageData(int current, int pageSize)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sql = "select * from warningdetailssettingtable where 1=1";
                if (!input_key.Text.IsEmpty())
                {
                    sql += " and (FormControl like @Key or WarningItem like @Key or WarningValueSet like @Key)";
                }

                var configinfoRea = connection.Query<dynamic>(sql, new { Key = "%"+ input_key.Text +"%" }).ToList();
                table1.Columns = new ColumnCollection
                {
                    new AntdUI.Column("FormControl","類型"),
                    new AntdUI.Column("WarningItem","設定項"),
                    new AntdUI.Column("WarningValueSet","設定值"),
                    new AntdUI.Column("Marks","備註"),
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                configinfoRea.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("edit", "", AntdUI.TTypeMini.Primary).SetIcon("EditOutlined"),
                        new AntdUI.CellButton("delete", "", AntdUI.TTypeMini.Error).SetIcon("DeleteOutlined"),
                    };
                });
                table1.DataSource = configinfoRea.Skip((current - 1) * pageSize).Take(pageSize).ToList();
                pagination1.Total = configinfoRea.Count;
                pagination1.PageSizeOptions = new int[] { 10, 20, 30, 50, 100 };
            }
        }

        private void frmConfig_Load(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }

        private string pagination1_ShowTotalChanged(object sender, PagePageEventArgs e)
        {
            return $"{e.PageSize} / {e.Total}条 {e.PageTotal}页";
        }

        private void pagination1_ValueChanged(object sender, PagePageEventArgs e)
        {
            GetPageData(e.Current, e.PageSize);
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            var control = new ConfigOper();
            AntdUI.Drawer.Config config = new Drawer.Config(this, control);
            config.SetOnClose(() =>
            {
                GetPageData(1, 10);
            });
            config.SetAlign (AntdUI.TAlignMini.Right);
            AntdUI.Drawer.open(config);
        }

        private void table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "edit")
            {
                var data = (dynamic)e.Record;
                var control = new ConfigOper(data.NO);
                AntdUI.Drawer.Config config = new Drawer.Config(this, control);
                config.SetOnClose(() =>
                {
                    GetPageData(1, 10);
                });
                config.SetAlign(AntdUI.TAlignMini.Right);
                AntdUI.Drawer.open(config);
            }
            else
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    var data = (dynamic)e.Record;
                    string sql = "delete from warningdetailssettingtable where NO=@NO";
                    connection.Execute(sql, new { NO = data.NO });
                    AntdUI.Message.success(this, "刪除成功！", Font);
                    GetPageData(1, 10);
                }
            }
        }
    }
}
