using Dapper;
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

namespace ATSDeploySystem.V4.BasicSetting
{
    public partial class frmPrinterSetting : WncForm
    {
        public frmPrinterSetting(string title)
        {
            InitializeComponent();
            this.Text = title;
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (select_printer.Text.IsNullOrEmpty() || select_printertype.Text.IsNullOrEmpty())
                {
                    alert1.Text = "打印機或類別不能為空";
                    alert1.Icon = AntdUI.TType.Error;
                    alert1.TextAlign = ContentAlignment.MiddleCenter;
                    return;
                }

                IniFile ini = new IniFile(Program.SettingIni);
                string printerType = select_printertype.Text;
                ini.Write("Printer", printerType, select_printer.Text);
                AntdUI.Message.success(this, "保存成功！", Font);
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, ex.Message, Font);
            }
        }

        private void BindPrinter()
        {
            List<string> PrintsList = new List<string>();
            try
            {
                foreach (string sPrint in System.Drawing.Printing.PrinterSettings.InstalledPrinters)//获取计算机安装所有打印机的名称
                {
                    PrintsList.Add(sPrint);
                }
            }
            catch (Exception ex)
            {
                alert1.Text = "無法獲取該計算機安裝的打印機，錯誤信息：" + ex.Message;
                alert1.Icon = AntdUI.TType.Error;
                alert1.TextAlign = ContentAlignment.MiddleCenter;
            }
            select_printer.Items.AddRange(PrintsList.ToArray());

            using (var connection = SQLCommunicationFunction.BuildQueryConnection())
            {
                connection.Open();

                string sqlSearch = "select PrinterType from otherscompany_printer_setting";
                var list = connection.Query<string>(sqlSearch).ToList();
                select_printertype.Items.AddRange(list.ToArray());
            }
        }

        private void frmPrinterSetting_Load(object sender, EventArgs e)
        {
            BindPrinter();
        }
    }
}
