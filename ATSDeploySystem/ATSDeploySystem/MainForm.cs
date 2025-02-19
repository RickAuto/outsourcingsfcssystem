using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATSDeploySystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "SFCS生产管控系统_" + Program.Version;
            try
            {
                MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
                SQLCommunicationFunction.OpenSqlConn(PublicConn);
                SQLCommunicationFunction.CloseSqlConn(PublicConn);
                if (Program.BlakeDebug)
                //if(true)
                {
                    button4.Enabled = true;
                    button2.Enabled = true;
                    button1.Enabled = true;
                    button3.Enabled = true;
                    button6.Enabled = true;
                    button5.Enabled = true;
                    button7.Enabled = true;
                }
                else
                {
                    button4.Enabled = true;
                    button2.Enabled = true;
                    button1.Enabled = true;

                    button3.Enabled = false;
                    button6.Enabled = false;
                    button5.Enabled = false;
                    button7.Enabled = false;

                    //button3.Enabled = true;
                    //button6.Enabled = true;
                    //button5.Enabled = true;
                    //button7.Enabled = true;
                }

            }
            catch
            {
                button4.Enabled = false;
                button2.Enabled = false;
                button1.Enabled = false;
                //button4.Enabled = true;
                //button2.Enabled = true;
                //button1.Enabled = true;

                button3.Enabled = true;
                button6.Enabled = true;
                button5.Enabled = true;
                button7.Enabled = true;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoginForm AAATepm = new LoginForm();
            AAATepm.LoginUserForm = "Routing创建";
            AAATepm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoginForm AAATepm = new LoginForm();
            AAATepm.LoginUserForm = "LR工单上传";
            AAATepm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoginForm AAATepm = new LoginForm();
            AAATepm.LoginUserForm = "ATS自动部署";
            AAATepm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OtherCompanyATSDownload AAATepm = new OtherCompanyATSDownload();
            AAATepm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OthersCompanyProductionSerachForm AAATepm = new OthersCompanyProductionSerachForm();
            AAATepm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OthersCompanyPackingForm AAATepm = new OthersCompanyPackingForm();
            AAATepm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OthersCompanyReworkForm AAATepm = new OthersCompanyReworkForm();
            AAATepm.Show();
        }
    }
}
