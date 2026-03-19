using AntdUI;
using Dapper;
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
    public partial class frmDict : WncForm
    {
        public frmDict(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void frmDict_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var sql = $"select * from sys_dictionary";
                var dictionaryRea = connection.Query<sys_dictionary>(sql).ToList();
                comboBox1.ValueMember = "DictType";
                comboBox1.DisplayMember = "DictName";
                comboBox1.DataSource = dictionaryRea;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue.ToString().Length > 0)
            {
                var control = new DictOper(comboBox1.SelectedValue.ToString(), 0);
                AntdUI.Drawer.Config config = new Drawer.Config(this, control);
                config.SetOnClose(() =>
                {
                    comboBox1_SelectedIndexChanged(null, null);
                });
                config.SetAlign(AntdUI.TAlignMini.Right);
                AntdUI.Drawer.open(config);
            }
            else
            {
                AntdUI.Message.error(this, "請先選擇字典類型！", Font);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(null,null);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                var sql = $"select * from sys_dictionaryinfo where DictType=@DictType";
                var dictionaryinfoRea = connection.Query<dynamic>(sql, new { DictType = comboBox1.SelectedValue }).ToList();
                table1.Columns = new ColumnCollection
                {
                    new AntdUI.Column("DictType","類別"),
                    new AntdUI.Column("DictLabel","標籤名稱"),
                    new AntdUI.Column("DictValue","標籤值"),
                    new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
                };
                dictionaryinfoRea.ForEach(item => {
                    item.btns = new AntdUI.CellLink[] {
                        new AntdUI.CellButton("edit", "編輯", AntdUI.TTypeMini.Primary),
                        new AntdUI.CellButton("delete", "刪除", AntdUI.TTypeMini.Error),
                    };
                });
                table1.DataSource = dictionaryinfoRea.ToList();
            }
        }

        private void table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            if (e.Btn.Id == "edit")
            {
                var data = (dynamic)e.Record;
                var control = new DictOper(data.DictType, data.Id);
                AntdUI.Drawer.Config config = new Drawer.Config(this, control);
                config.SetOnClose(() =>
                {
                    comboBox1_SelectedIndexChanged(null, null);
                });
                config.SetAlign(AntdUI.TAlignMini.Right);
                AntdUI.Drawer.open(config);
            }
            else
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    connection.Open();
                    var tran = connection.BeginTransaction();
                    try
                    {
                        var data = (dynamic)e.Record;
                        var sql = $"delete from sys_dictionaryinfo where Id=@Id";
                        connection.Execute(sql, new { Id = data.Id }, tran);

                        sql = "update sys_dictionary set IsSync=0 where DictType=@DictType";
                        connection.Execute(sql, new { DictType = data.DictType }, tran);
                        tran.Commit();
                        AntdUI.Message.success(this, "刪除成功！", Font);
                        button2_Click(null, null);
                    }
                    catch(Exception ex)
                    {
                        tran.Rollback();
                        AntdUI.Message.error(this, "刪除失敗,原因：" + ex.Message, Font);
                    }
                }
            }
        }
    }

    public class DictInfoPlus : sys_dictionaryinfo
    {
        public AntdUI.CellLink[] btns
        {
            get; set;
        }
    }
}
