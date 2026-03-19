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
using System.Windows.Forms;

namespace ATSDeploySystem.V4.Report
{
    public partial class frmRepairRecord : WncForm
    {
        public frmRepairRecord(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void frmRepairRecord_Load(object sender, EventArgs e)
        {
            GetPageData(1, 10);
        }


        private void GetPageData(int current, int pageSize)
        {
            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                string sql = "select * from otherscompany_repair_record where 1=1";
                if (!string.IsNullOrEmpty(input_key.Text))
                {
                    sql += $" and Ssn like @Ssn";
                }
                var list = connection.Query<dynamic>(sql, new { Ssn = "%" + input_key.Text + "%" }).ToList();
                var dictionaryinfoRea = connection.Query<dynamic>(sql, new { Key = "%" + input_key.Text + "%" }).ToList();
                table_data.Columns = new ColumnCollection
                {
                    new AntdUI.Column("Ssn","SN"),
                    new AntdUI.Column("DefectParts","材料編碼"),
                    new AntdUI.Column("ErrorCode","不良代碼"),
                    new AntdUI.Column("ReasonCode","解修原因"),
                    new AntdUI.Column("Location","位置"),
                    new AntdUI.Column("Status","狀態"),
                    new AntdUI.Column("CheckInTime","送修時間"),
                    new AntdUI.Column("CheckOutTime","解修時間"),
                    new AntdUI.Column("ScrapTime","報廢時間"),
                };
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
    }
}
