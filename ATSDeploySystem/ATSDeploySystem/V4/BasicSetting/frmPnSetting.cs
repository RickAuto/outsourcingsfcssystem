using AntdUI;
using Dapper;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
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

namespace ATSDeploySystem
{
    public partial class frmPnSetting : WncForm
    {
        public frmPnSetting(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var control = new PnOper();
            AntdUI.Drawer.Config config = new Drawer.Config(this, control);
            config.SetOnClose(() =>
            {
                GetPageData(1, 10);
            });
            config.SetAlign(AntdUI.TAlignMini.Right);
            AntdUI.Drawer.open(config);    
        }

        private void GetPageData(int current, int pageSize)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var sql = $"select * from otherscompany_pn";
                if (!string.IsNullOrEmpty(input_pn.Text))
                {
                    sql += " where PN = @PN";

                }
                var dictionaryinfoRea = connection.Query<dynamic>(sql, new { PN = input_pn.Text }).ToList();
                table1.Columns = new ColumnCollection
                {
                    new AntdUI.Column("PN","料號"),
                    new AntdUI.Column("IsAutoUpload","是否自動上傳"),
                    new AntdUI.Column("IsPo","列印標籤是否包含PO"),
                    new AntdUI.Column("IsWg","是否外購SN"),
                    new AntdUI.Column("PackingType","包裝方式"),
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                dictionaryinfoRea.ForEach(item => { 
                    item.btns= new AntdUI.CellLink[] {
                        new AntdUI.CellButton("edit", "編輯", AntdUI.TTypeMini.Primary),
                        new AntdUI.CellButton("delete", "刪除", AntdUI.TTypeMini.Error),
                    };
                });
                table1.DataSource = dictionaryinfoRea.Skip((current - 1) * pageSize).Take(pageSize).ToList();
                pagination1.Total = dictionaryinfoRea.Count;
                pagination1.PageSizeOptions = new int[] { 10, 20, 30, 50, 100 };
            }
        }

        private void frmPnSetting_Load(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }

        private void table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "edit")
            {
                var control = new PnOper((dynamic)e.Record);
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
                    string sql = "delete from otherscompany_pn where Id=@Id";
                    connection.Execute(sql, new { Id = data.Id });
                    AntdUI.Message.success(this, "刪除成功！", Font);
                    GetPageData(1, 10);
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
    }

    public class PnPlus : otherscompany_pn
    {
        public AntdUI.CellLink[] btns
        {
            get;set;
        }
    }
}
