using Dapper;
using LabelManager2;
using MySql.Data.MySqlClient;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace ATSDeploySystem.V4
{
	public partial class frmPrinter : UIForm
	{
		private static ApplicationClass labApp = null;
		static List<otherscompany_printer_record> listRecord = new List<otherscompany_printer_record>();
		public frmPrinter()
		{
			InitializeComponent();

		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				string sqlSearch = "select * from otherscompany_printer_record where 1=1";
				if (!txtNo.IsEmpty)
				{
					sqlSearch += "and No like @No";
				}
				listRecord = connection.Query<otherscompany_printer_record>(sqlSearch, new { No = this.txtNo.Text.Trim() }).ToList();
				this.dgvTable.AutoGenerateColumns = false;
				dgvTable.DataSource = listRecord;

				//设置分页控件总数
				pageControl.TotalCount = listRecord.Count;

				//设置分页控件每页数量
				pageControl.PageSize = 20;

				pageControl.ActivePage = 1;

			}
		}

		private void frmPrinter_Load(object sender, EventArgs e)
		{
			pageControl.ActivePage = 1;
			btnSearch_Click(null, null);
		}

		private void pageControl_PageChanged(object sender, object pagingSource, int pageIndex, int count)
		{
			dgvTable.DataSource = listRecord.Skip((pageIndex - 1) * count).Take(pageControl.PageSize);
		}

		private List<otherscompany_printer_record> GetPagedData(int pageIndex, int pageSize)
		{
			return listRecord.Skip(pageIndex * pageSize).Take(pageSize).ToList();
		}

		private void dgvTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			// 检查点击的是否是按钮列的单元格
			if (e.ColumnIndex >= 0 && dgvTable.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
			{
				// 获取点击行的数据
				var row = dgvTable.Rows[e.RowIndex];
				var data = row.DataBoundItem as otherscompany_printer_record; // 假设数据项类型为 MyDataModel
				if (data != null)
				{
					IniFile ini = new IniFile(Program.SettingIni);
					string Printer = ini.ReadString("Printer", data.PrinterType, "");
					// 处理点击事件，例如显示消息框
					labApp = new ApplicationClass();
					string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
					string strDocName = $@"C:\Users\22001131\Documents\81VPAF15.G05-CARTON1_EF.Lab";
					strDocName = baseDirectory + "Lab\\" + data.PrinterTemplate;
					labApp.Documents.Open(strDocName);
					Document activeDocument = labApp.ActiveDocument;
					var jsonObj = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(data.PrinterParameter);
					activeDocument.Printer.SwitchTo(Printer);
					foreach (var key in jsonObj.Keys)
					{
						try
						{
							activeDocument.Variables.FormVariables.Item(key).Value = jsonObj[key].ToString();
						}
						catch
						{
							continue;
						}
					}
					var i = activeDocument.PrintDocument();
				}
			}
		}
	}
}
