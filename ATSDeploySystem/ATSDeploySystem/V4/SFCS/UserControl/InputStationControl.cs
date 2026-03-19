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
using WNC.Equipment;

namespace ATSDeploySystem
{
    public partial class InputStationControl : UserControl
    {
        private string _mo;
        private int _type;
        private List<string> _dataSource = new List<string>();
        public InputStationControl(int Type, string Mo,List<string> dataSource)
        {
            InitializeComponent();
            _type= Type;
            _mo = Mo;
            _dataSource= dataSource;

            label1.Text = "當前工單：" + _mo;
        }

        private void InitTable()
        {
            if(_type == 1)
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sql = "select * from otherscompanysfcssorting where Mo=@Mo";
                    if (!string.IsNullOrEmpty(input_key.Text))
                    {
                        sql += "and PPID like @SN";
                    }
                    var list = connection.Query<otherscompanysfcssorting>(sql, new { Mo = _mo, SN = "%" + input_key.Text + "%" }).ToList();
                    table1.DataSource= list;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(input_key.Text))
                {
                    _dataSource = _dataSource.FindAll(x => x.Contains(input_key.Text));
                }
                table1.DataSource = _dataSource;
            }
        }

        private void input_key_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                InitTable();
            }
        }

        private void InputStationControl_Load(object sender, EventArgs e)
        {
            InitTable();
        }
    }
}
