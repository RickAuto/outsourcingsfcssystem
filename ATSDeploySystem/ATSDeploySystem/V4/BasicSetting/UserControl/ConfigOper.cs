using AntdUI;
using ATSDeploySystem.V4.BasicSetting;
using Dapper;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WNC.Equipment;

namespace ATSDeploySystem
{
    public partial class ConfigOper : UserControl
    {
        private long _no = 0;
        public ConfigOper(long NO = 0)
        {
            InitializeComponent();
            _no = NO;
        }

        private void ConfigOper_Load(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sql = "select WarningValueSet from warningdetailssettingtable where FormControl='LoginForm' and WarningItem='OutCompany'";
                var outCompanyString = connection.Query<string>(sql).FirstOrDefault();
                select_to.Items.Add("All");
                select_to.Items.AddRange(outCompanyString.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries));

                if (_no > 0)
                {
                     sql = "select * from warningdetailssettingtable where NO=@NO";
                    var fiestModel = connection.Query<warningdetailssettingtable>(sql, new { NO = _no }).FirstOrDefault();
                    input_Marks.Text = fiestModel.Marks;
                    input_FormControl.Text = fiestModel.FormControl;
                    input_WarningItem.Text = fiestModel.WarningItem;
                    input_WarningValueSet.Text = fiestModel.WarningValueSet;
                    select_to.SelectedValue = "NYC";
                }
            }
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            this.FindPARENT().Close();
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                warningdetailssettingtable item = new warningdetailssettingtable();
                item.FormControl = input_FormControl.Text.Trim();
                item.WarningItem = input_WarningItem.Text.Trim();
                item.WarningValueSet=input_WarningValueSet.Text.Trim();
                item.Marks=input_Marks.Text.Trim();
                item.NO = _no;
                if (_no == 0)
                {
                    item.NO = SnowflakeIDcreator.nextId();
                }
                if (select_to.Text == "All")
                {
                    foreach(var outCompany in select_to.Items)
                    {
                        string sqlQuery = "select * from warningdetailssettingtable where FormControl='DbConnection' and WarningItem=@WarningItem";
                        var outCompanySetting = connection.QueryFirstOrDefault<warningdetailssettingtable>(sqlQuery, new { WarningItem = outCompany });
                        using (var connOutCompany = new MySqlConnection(outCompanySetting.WarningValueSet))
                        {
                            connOutCompany.Open();
                            if (_no == 0)
                            {
                                string sql = $"insert into warningdetailssettingtable (No,FormControl,WarningItem,WarningValueSet,Marks) VALUES (@No,@FormControl,@WarningItem,@WarningValueSet,@Marks)";
                                connection.Execute(sql, item);
                            }
                            else
                            {
                                string sql = $"update warningdetailssettingtable set FormControl=@FormControl,WarningItem=@WarningItem,WarningValueSet=@WarningValueSet where NO=@NO";
                                var rowsAffected = connection.Execute(sql, item);
                            }
                        }
                    }
                }
                else
                {
                    string sqlQuery = "select * from warningdetailssettingtable where FormControl='DbConnection' and WarningItem=@WarningItem";
                    var outCompanySetting = connection.QueryFirstOrDefault<warningdetailssettingtable>(sqlQuery, new { WarningItem = select_to.Text });
                    using (var connOutCompany = new MySqlConnection(outCompanySetting.WarningValueSet))
                    {
                        connOutCompany.Open();
                        if (_no == 0)
                        {
                            string sql = $"insert into warningdetailssettingtable (No,FormControl,WarningItem,WarningValueSet,Marks) VALUES (@No,@FormControl,@WarningItem,@WarningValueSet,@Marks)";
                            connOutCompany.Execute(sql, item);
                        }
                        else
                        {
                            string sql = $"update warningdetailssettingtable set FormControl=@FormControl,WarningItem=@WarningItem,WarningValueSet=@WarningValueSet where NO=@NO";
                            connOutCompany.Execute(sql, item);
                        }
                    }
                }
                AntdUI.Message.success(this.ParentForm, "保存成功！", Font);
                this.FindPARENT().Close();
            }
        }
    }
}
