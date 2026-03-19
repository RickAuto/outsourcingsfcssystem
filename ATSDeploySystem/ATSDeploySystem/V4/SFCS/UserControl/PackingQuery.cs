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

namespace ATSDeploySystem
{
    public partial class PackingQuery : UserControl
    {
        private string _carton;
        private int _type;
        private List<string> _dataSource = new List<string>();
        public PackingQuery(int type,string carton,List<string> datasource)
        {
            InitializeComponent();
            _type= type;
            _carton= carton;
            _dataSource = datasource;
            this.label1.Text = "當前箱號為：" + carton;
        }

        private void PackingQuery_Load(object sender, EventArgs e)
        {
            InitTable();
        }

        private void InitTable()
        {
            if (_type == 1)
            {
                using (var connection = SQLCommunicationFunction.BuildQueryConnection())
                {
                    string sql = "select  SN from otherscompanyatstestdetails where CartonID=@CartonID and TestResult='PASS'";
                    if (!string.IsNullOrEmpty(input_key.Text))
                    {
                        sql += "and SN like @SN";
                    }
                    var list = connection.Query<string>(sql, new { CartonID = _carton, SN = "%" + input_key.Text + "%" }).ToList();
                    int i = 1;
                    List<RecordModel> data = new List<RecordModel>();
                    list.ForEach(t => {
                        RecordModel model = new RecordModel { Id = i++, Sn = t };
                        data.Add(model);    
                    });
                    table1.DataSource = data;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(input_key.Text))
                {
                    _dataSource = _dataSource.FindAll(x => x.Contains(input_key.Text));
                }
                List<RecordModel> data = new List<RecordModel>();
                int i = 1;
                _dataSource.ForEach(t => {
                    RecordModel model = new RecordModel { Id = i++, Sn = t };
                    data.Add(model);
                });
                table1.DataSource = _dataSource;
            }
        }
    }

    public class RecordModel
    {
        public int Id { get; set; }
        public string Sn { get; set; }

    }
}
