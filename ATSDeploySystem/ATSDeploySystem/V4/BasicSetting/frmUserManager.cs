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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ATSDeploySystem.V4.BasicSetting
{
    public partial class frmUserManager : WncForm
    {
        public frmUserManager(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }

        private void frmUserManager_Load(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var control = new UserOper();
            AntdUI.Drawer.Config config = new Drawer.Config(this, control);
            config.SetOnClose(() =>
            {
                GetPageData(1, 10);
            });
            config.SetAlign(AntdUI.TAlignMini.Right);
            AntdUI.Drawer.open(config);
        }

        private void table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "edit")
            {
                var data = (dynamic)e.Record;
                var control = new UserOper(data.NO);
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
                    try
                    {
                        var data = (dynamic)e.Record;
                        var sql = $"delete from userpermission where NO=@NO";
                        connection.Execute(sql, new { NO = data.NO });
                        AntdUI.Message.success(this, "刪除成功！", Font);
                        button1_Click(null, null);
                    }
                    catch (Exception ex)
                    {
                        AntdUI.Message.error(this, "刪除失敗,原因：" + ex.Message, Font);
                    }
                }
            }
        }

        private string pagination1_ShowTotalChanged(object sender, PagePageEventArgs e)
        {
            return $"{e.PageSize} / {e.Total}条 {e.PageTotal}页";
        }

        private void GetPageData(int current, int pageSize)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var sql = $"select * from userpermission";
                if (!string.IsNullOrEmpty(input_key.Text))
                {
                    sql += " where ID like @User Or Name like @User";
                }
                var dictionaryinfoRea = connection.Query<dynamic>(sql, new { User = "%" + input_key.Text + "%" }).ToList();
                table1.Columns = new ColumnCollection
                {
                    new AntdUI.Column("ID","賬號"),
                    new AntdUI.Column("Name","姓名"),
                    new AntdUI.Column("PassWd","密碼"),
                    new AntdUI.Column("Permission","權限"),
                    new AntdUI.Column("OutCompany","廠商"),
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                dictionaryinfoRea.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("edit", "", AntdUI.TTypeMini.Primary).SetIcon("EditOutlined"),
                        new AntdUI.CellButton("delete", "", AntdUI.TTypeMini.Error).SetIcon("DeleteOutlined"),
                    };
                });
                table1.DataSource = dictionaryinfoRea.Skip((current - 1) * pageSize).Take(pageSize).ToList();
                pagination1.Total = dictionaryinfoRea.Count;
                pagination1.PageSizeOptions = new int[] { 10, 20, 30, 50, 100 };
            }
        }

        private void pagination1_ValueChanged(object sender, PagePageEventArgs e)
        {
            GetPageData(e.Current, e.PageSize);
        }
    }
}
