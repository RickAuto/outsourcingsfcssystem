using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using MySql.Data.MySqlClient;

namespace ATSDeploySystem
{
    public partial class OthersCompanyReworkForm : Form
    {
        string SettingFileLocation = "D:\\SFCSSortingSystemIni\\Setting.ini";
        public OthersCompanyReworkForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //查询序号是否存在、查询料号制程信息、检查当前序号测试PASS信息、检查当前序号是否已投入PASS且未入包装
            string _sInputMAC = textBox1.Text.Trim();
            if (_sInputMAC == "")
            {
                MessageBox.Show("请输入维修SN！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Focus();
                return;
            }
            else
            { }

            string SearchModel = "";
            string SearchPN = "";
            string SearchMO = "";
            List<string> SerchPNStationNo = new List<string>();
            List<string> SerchPNStationName = new List<string>();
            List<string> SerchSNStationPassTime = new List<string>();

            #region #. 查询序号是否存在
            MySqlConnection TempConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(TempConn);
            string ReadSqlString = string.Format("select OutCompanyCode,MO, Model,PN  from {0} where PPID='{1}' ", SQLTableList.TableOthersCompanySFCSSorting, _sInputMAC);
            MySqlCommand ReadCmd = new MySqlCommand(ReadSqlString, TempConn);
            MySqlDataReader ReadData = ReadCmd.ExecuteReader();
            if (ReadData.Read())
            {
                SearchPN = ReadData.GetString("PN");
                SearchModel = ReadData.GetString("Model");
                SearchMO = ReadData.GetString("MO");
            }
            ReadData.Close();
            ReadCmd.Dispose();
            ReadCmd.Cancel();
            SQLCommunicationFunction.CloseSqlConn(TempConn);
            if (SearchModel == "")
            {
                MessageBox.Show("当前SN不存在，请确认！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Focus();
                return;
            }
            else
            {

            }
            #endregion

            #region #. 查询料号制程信息
            string SerchString = string.Format("select StationNo,StationStyle,StationName from {0} where model='{1}' and PN='{2}' and TerminalStatus='{3}'", SQLTableList.TableOthersCompanyPNRouting, SearchModel, SearchPN, "Approved");
            SQLCommunicationFunction.OpenSqlConn(TempConn);
            DataTable Searchtable = SQLCommunicationFunction.GetTables(TempConn, SerchString);
            SQLCommunicationFunction.CloseSqlConn(TempConn);
            for (int i = 0; i < Searchtable.Rows.Count; i++)
            {
                SerchPNStationNo.Add(Searchtable.Rows[i][0].ToString());
                SerchPNStationName.Add(Searchtable.Rows[i][2].ToString());
                SerchSNStationPassTime.Add("");
            }
            #endregion

            #region #. 查询各站过站时间
            SQLCommunicationFunction.OpenSqlConn(TempConn);
            ReadSqlString = string.Format("select OutCompanyCode,MO, Model,PN,StationID,StationName,TestTime from {0} where SN='{1}' and TestResult='PASS' order by No desc", SQLTableList.TableOthersCompanyATSTestResults, _sInputMAC);
            ReadCmd = new MySqlCommand(ReadSqlString, TempConn);
            ReadData = ReadCmd.ExecuteReader();
            while (ReadData.Read())
            {
                string CheckSFCSTestStationNo = ReadData.GetString("StationID");
                SerchSNStationPassTime[SerchPNStationNo.IndexOf(CheckSFCSTestStationNo)] = ReadData.GetString("TestTime");
            }
            ReadData.Close();
            ReadCmd.Dispose();
            ReadCmd.Cancel();
            SQLCommunicationFunction.CloseSqlConn(TempConn);
            #endregion

            #region #. 检查当前序号是否已投入PASS且未入包装
            dataGridView1.Rows.Clear();
            for (int i = 0; i < SerchPNStationNo.Count; i++)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[0].Value = SearchMO;
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[1].Value = SearchPN;
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[2].Value = SerchPNStationNo[i].ToString();
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[3].Value = SerchPNStationName[i].ToString();
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[4].Value = SerchSNStationPassTime[i].ToString();
            }
            if (SerchPNStationNo.Count <= 1)
            {
                MessageBox.Show("当前料号只有一个测试站别，不具备维修流程条件！\n维修流程条件:料号制程站别需要大于一战，且第一站测试PASS，最后一战未测试", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Focus();
                return;
            }
            else if (SerchSNStationPassTime[0] != "" && SerchSNStationPassTime[SerchSNStationPassTime.Count - 1] == "")
            {
                //维修流程，之前PASS的数据全部更改状态为Rework状态
                SQLCommunicationFunction.OpenSqlConn(TempConn);
                ReadSqlString = string.Format("update {0} set TestResult='Rework'  where SN='{1}' and TestResult='PASS' ", SQLTableList.TableOthersCompanyATSTestResults, _sInputMAC);
                ReadCmd = new MySqlCommand(ReadSqlString, TempConn);
                ReadCmd.ExecuteNonQuery();
                ReadCmd.Dispose();
                SQLCommunicationFunction.CloseSqlConn(TempConn);
                MessageBox.Show("操作成功！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear();
                return;
            }
            else
            {
                MessageBox.Show("当前SN不具备维修流程条件！\n维修流程条件:料号制程站别需要大于一战，且第一站测试PASS，最后一战未测试", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Focus();
                return;
            }
            #endregion
            
        }

        private void OthersCompanyReworkForm_Load(object sender, EventArgs e)
        {
            if (!Directory.Exists("D:\\SFCSSortingSystemIni"))
            {
                Directory.CreateDirectory("D:\\SFCSSortingSystemIni");
            }
            else if (File.Exists(SettingFileLocation))//存在配置档案，说明当前PC之前有设置过服务器相关信息
            {
                SQLCommunicationFunction.ServerName = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerIPAddress", "");
                SQLCommunicationFunction.UserName = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerLoginAccount", "");
                SQLCommunicationFunction.Password = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerLoginPasswd", "");
            }
            else
            {
            }

            try
            {
                MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
                SQLCommunicationFunction.OpenSqlConn(PublicConn);
                SQLCommunicationFunction.CloseSqlConn(PublicConn);
            }
            catch
            {
                ServerIPSetting ServerSettingForm = new ServerIPSetting();
                ServerSettingForm.ShowDialog();
                ServerSettingForm.Dispose();
                //检查外包商本地服务器是否连接成功
                try
                {
                    MySqlConnection PublicConn = SQLCommunicationFunction.BuildQueryConnection();
                    SQLCommunicationFunction.OpenSqlConn(PublicConn);
                    SQLCommunicationFunction.CloseSqlConn(PublicConn);
                }
                catch
                {
                    MessageBox.Show("服务器设定异常，请确认！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                    return;
                }
            }

            //检查是否可以连接SFTP
            sftpHelper sftp = new sftpHelper(Program.SFTPAddress, Program.SFTPLoginUser, Program.SFTPLoginPasswd, Program.SFTPPort);
            if (sftp.Connect())
            {
                sftp.Disconnect();
            }
            else
            {
                MessageBox.Show("NYC SFTP连接异常，请确认網絡是否異常！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            button1.Enabled = true;
        }
    }
}
