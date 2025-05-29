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
    public partial class OthersCompanyProductionSerachForm : Form
    {
        string SettingFileLocation = "D:\\SFCSSortingSystemIni\\Setting.ini";
        public OthersCompanyProductionSerachForm()
        {
            InitializeComponent();
        }

        private void OthersCompanyProductionSerachForm_Load(object sender, EventArgs e)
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
        }




        private void 查询SN信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string SearchMO = CartonForm.Text.Trim();
            if (SearchMO == "")
            {
                MessageBox.Show("请输入箱号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string Serachstring = string.Format("select No,Model,PN,SN,SN1,SN2,CartonID,CreateBy from {0} where CartonID='{1}'", SQLTableList.TableOthersCompanyATSTestResults, SearchMO);
            string[] SearchCartonIDeColumnName = { "序號",  "機種", "料號", "PSN", "SN1", "SN2", "CartonID", "操作人" };
            SerchDetails(Serachstring, SearchCartonIDeColumnName);
        }

        private string SearchPPIDTableString = "select No,Mo,Model,PN,SN,SN1,SN2,CartonID, StationID,StationName,TestTime, TestResult,CreateBy ";
        private string[] SearchPPIDTableColumnName = { "序號", "工單", "機種", "料號", "PSN", "SN1", "SN2", "CartonID", "站别序号", "站别名称", "测试时间", "测试结果","操作人" };

        private void by工單查詢ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string SearchMO = MOForm.Text.Trim();
            if (SearchMO == "")
            {
                MessageBox.Show("请输入查询工单", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string Serachstring = SearchPPIDTableString + string.Format(" from {0} where mo='{1}'", SQLTableList.TableOthersCompanyATSTestResults, SearchMO);
            SerchDetails(Serachstring, SearchPPIDTableColumnName);
        }

        private void SerchDetails(string SearchString, string[] SearchTableColumnName)
        {
            this.dataGridView1.DataSource = null;
            MySqlConnection SearchConn = SQLCommunicationFunction.BuildQueryConnection();
            SQLCommunicationFunction.OpenSqlConn(SearchConn);
            DataTable AAAtempadsad = SQLCommunicationFunction.GetTables(SearchConn, SearchString);
            SQLCommunicationFunction.CloseSqlConn(SearchConn);
            if (AAAtempadsad == null || AAAtempadsad.Rows.Count == 0)
            {
                MessageBox.Show("查詢無此數據！！！", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            object[,] BBBBBBB = SQLCommunicationFunction.DataTableToArray(AAAtempadsad);
            string[,] CCCCCC = new string[BBBBBBB.GetLength(0), BBBBBBB.GetLength(1)];

            // double TotalCount = 0;
            for (int m = 0; m < BBBBBBB.GetLength(0); m++)
            {
                for (int jjj = 0; jjj < BBBBBBB.GetLength(1); jjj++)
                {
                    if (jjj == 0)
                        CCCCCC[m, 0] = (m + 1).ToString();
                    else
                        CCCCCC[m, jjj] = BBBBBBB[m, jjj] == null ? "" : BBBBBBB[m, jjj].ToString();
                }
            }
            DataTable BBBTemp = SQLCommunicationFunction.ArrayToDataTable(CCCCCC);
            this.dataGridView1.DataSource = BBBTemp;
            for (int i = 0; i < SearchTableColumnName.Length; i++)
            {
                this.dataGridView1.Columns[i].HeaderText = SearchTableColumnName[i];
            }
        }

        private void 查詢當前SNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string SearchMO = LabelString.Text.Trim();
            if (SearchMO == "")
            {
                MessageBox.Show("请输入SN", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string Serachstring = SearchPPIDTableString + string.Format(" from {0} where SN='{1}' or SN1='{1}' or SN2='{1}'", SQLTableList.TableOthersCompanyATSTestResults, SearchMO);
            SerchDetails(Serachstring, SearchPPIDTableColumnName);
        }

        private void by日期查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string SearchMO = dateTimePicker1.Text.Trim();
            string Serachstring = SearchPPIDTableString + string.Format(" from {0} where TestTime like '{1}%'", SQLTableList.TableOthersCompanyATSTestResults, SearchMO);
            SerchDetails(Serachstring, SearchPPIDTableColumnName);
        }

        private void 查询箱号信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string SearchMO = CartonForm.Text.Trim();
            if (SearchMO == "")
            {
                MessageBox.Show("请输入箱号", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string Serachstring = string.Format("select No,CartonID,Model,PN,FullQty,InBoxQty,SN1Checked,SN2Checked from {0} where CartonID='{1}'", SQLTableList.TableOthersCompanyCartonIDTracking, SearchMO);
            string[] SearchCartonIDeColumnName = { "序號", "箱号", "機種", "料號", "满箱数量", "已包装数量", "SN1是否串号", "SN2是否串号" };
            SerchDetails(Serachstring, SearchCartonIDeColumnName);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dataGridView1.Rows.Count <= 1)
                {
                    MessageBox.Show("請選擇需要導出的事項！！！", "錯誤提示！！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (dataGridView1.SelectedRows.Count != 0)//判斷是否是選中事件查詢
                {
                    string DirectionShow = "";
                    FolderBrowserDialog dialog = new FolderBrowserDialog();
                    dialog.Description = "请输入文件路径";
                    DialogResult result = dialog.ShowDialog();
                    if (result == System.Windows.Forms.DialogResult.Cancel)
                    {
                        return;
                    }
                    else
                    {
                        DirectionShow = dialog.SelectedPath.Trim();
                        string[,] SaveDataTemp = new string[dataGridView1.SelectedRows.Count + 1, dataGridView1.Columns.Count];
                        for (int j = 0; j < dataGridView1.Columns.Count; j++)
                        {
                            SaveDataTemp[0, j] = dataGridView1.Columns[j].HeaderText;
                        }
                        for (int i = 0; i < dataGridView1.SelectedRows.Count; i++)
                        {
                            for (int j = 0; j < dataGridView1.Columns.Count; j++)
                            {
                                SaveDataTemp[i + 1, j] = dataGridView1.SelectedRows[i].Cells[j].Value.ToString();
                            }
                        }
                        FunctionPublicUse.SaveDataArrayToExcel(DirectionShow + "\\" + DateTime.Now.ToString("yyyyMMdd_HHssmm") + "_OutPutFile", SaveDataTemp);
                        MessageBox.Show("Excel導出成功！！！", "作業提示！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    {
                        MessageBox.Show("請選擇需要導出的事項！！！", "錯誤提示！！", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("動作執行錯誤!!!" + ex);
                return;
            }
        }

        private void pPID清单查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string SearchMO = MOForm.Text.Trim();
            if (SearchMO == "")
            {
                MessageBox.Show("请输入需要查询的工单", "提示框", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string Serachstring = string.Format("select No,MO,Model,PN,PPID from {0} where MO='{1}'", SQLTableList.TableOthersCompanySFCSSorting, SearchMO);
            string[] SearchCartonIDeColumnName = { "序號", "工单", "機種", "料號", "PPID"};
            SerchDetails(Serachstring, SearchCartonIDeColumnName);
        }
    }
}
