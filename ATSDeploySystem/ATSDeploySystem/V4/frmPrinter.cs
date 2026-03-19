using Dapper;
using LabelManager2;
using MySql.Data.MySqlClient;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Printing;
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
		private List<warningdetailssettingtable> listDbSetting = null;
		private List<warningdetailssettingtable> listFtpSetting = null;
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
					sqlSearch += " and No = @No";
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
			btnSearch_Click(null, null);

			BindPrinter();

			InitTab3();
		}

		private void pageControl_PageChanged(object sender, object pagingSource, int pageIndex, int count)
		{
			dgvTable.DataSource = listRecord.Skip((pageIndex - 1) * count).Take(pageControl.PageSize).ToList();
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
					var i = activeDocument.PrintDocument(1);
					if (i > 0)
					{
						using (var connection = SQLCommunicationFunction.BuildQueryConnection())
						{
							connection.Open();
							string sqlUpdate = "update otherscompany_printer_record set Num=Num+1 where Id=@Id";
							connection.Execute(sqlUpdate, new { Id = data.Id });
							Program.InsertTaskTodo(sqlUpdate, new object { }, OperEnum.update.ToString());
						}
					}
				}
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
			catch(Exception ex)
			{
				uiLabel9.Text = "無法獲取該計算機安裝的打印機，錯誤信息：" + ex.Message;
			}
			cobPrinter.DataSource = PrintsList;

			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();

				string sqlSearch = "select PrinterType from otherscompany_printer_setting";
				var list = connection.Query<string>(sqlSearch).ToList();
				cobPrinterType.DataSource = list;
			}
		}

		private void uiButton1_Click(object sender, EventArgs e)
		{
			try
			{
				IniFile ini = new IniFile(Program.SettingIni);
				string printerType = cobPrinterType.Text;
				ini.Write("Printer", printerType, cobPrinter.Text);
				this.ShowSuccessTip("保存成功!");
			}
			catch (Exception ex)
			{
				this.ShowErrorDialog2(ex.Message);
			}
		}

		private void txtLabParam_ButtonClick(object sender, EventArgs e)
		{
			string fileName = "";
			if (FileEx.OpenDialog(ref fileName, "打印目標|*.Lab"))
			{
				labApp = new ApplicationClass();
				labApp.Documents.Open(fileName, false);
				var doc = labApp.ActiveDocument;
				List<string> Variables = new List<string>();
				for (int i = 1; i <= doc.Variables.FormVariables.Count; i++)
				{
					var varName = doc.Variables.FormVariables.Item(i).Name;
					Variables.Add(varName);
				}
				txtLabParam.Text = string.Join(",", Variables);
				txtLabName.Text=Path.GetFileName(fileName);

				var selectedItems = cbgOutCompany.SelectedItems;
				string msg = string.Empty;
				foreach (var item in selectedItems)
				{
					var oneItem = listFtpSetting.Find(x => x.WarningItem == item.ToString());
					FtpHelper ftp = new FtpHelper(oneItem.WarningValueSet, @"Program/Client/Lab", Program.FTPLoginUser, Program.FTPLoginPasswd);
					ftp.Upload(fileName);
				}
			}
		}

		private void InitTab3()
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();

				string sqlSearch = "select distinct pn from pnroutingdetails";
				var listPn = connection.Query<string>(sqlSearch).ToList();
				listPn.Insert(0, "");
				cobPn.DataSource= listPn;

				sqlSearch = "select WarningValueSet from warningdetailssettingtable where FormControl='LoginForm' and WarningItem='OutCompany'";
				var arrOutCompany = connection.Query<string>(sqlSearch).FirstOrDefault().Split(',');
				cbgOutCompany.Items.AddRange(arrOutCompany);

				sqlSearch = "select * from warningdetailssettingtable where FormControl='DbConnection'";
				listDbSetting = connection.Query<warningdetailssettingtable>(sqlSearch).ToList();

				sqlSearch = "select * from warningdetailssettingtable where FormControl='FtpConnection2'";
				listFtpSetting = connection.Query<warningdetailssettingtable>(sqlSearch).ToList();
			}

			LoadGrid3();

		}

		private void LoadGrid3()
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				string sqlSearch = "select * from otherscompany_printer_setting";
				var list = connection.Query<otherscompany_printer_setting>(sqlSearch).ToList();
				uiDataGridView1.AutoGenerateColumns = false;
				uiDataGridView1.DataSource = list;
				cbgOutCompany.SelectAll();
			}
		}
		private void btnSave_Click(object sender, EventArgs e)
		{
			var selectedItems = cbgOutCompany.SelectedItems;
			string msg = string.Empty;
			foreach (var item in selectedItems)
			{
				var oneItem = listDbSetting.Find(x => x.WarningItem == item.ToString());
				try
				{
					using (var connection = new MySqlConnection(oneItem.WarningValueSet))
					{
						connection.Open();
						string sqlInsert = "insert into otherscompany_printer_setting(Id,Pn,LabName,LabParam,Status,CreateBy,CreateTime,PrinterType) VALUES(@Id,@Pn,@LabName,@LabParam,@Status,@CreateBy,@CreateTime,@PrinterType)";
						otherscompany_printer_setting printerSetting = new otherscompany_printer_setting();
						printerSetting.Id = SnowFlakeId.Instance().Next();
						printerSetting.Pn = cobPn.Text;
						printerSetting.Status = "Y";
						printerSetting.LabParam = txtLabParam.Text.Trim();
						printerSetting.LabName = txtLabName.Text.Trim();
						printerSetting.PrinterType = cobPrinterType3.Text;
						printerSetting.CreateBy = Program.LoginUser;
						printerSetting.CreateTime = System.DateTime.Now;

						string sqlUpdate = "update otherscompany_printer_setting set Status='N' where Pn=@Pn and Status='Y'";
						connection.Execute(sqlUpdate, new { Pn = cobPn.Text });

						connection.Execute(sqlInsert, printerSetting);
					}
				}
				catch
				{
					msg += item.ToString() + ",";
					continue;
				}
			}
			if (string.IsNullOrEmpty(msg))
			{
				this.ShowSuccessTip("保存成功");
			}
			else
			{
				this.ShowErrorDialog2(msg.TrimEnd(',') + "保存失敗");
			}

		}

		private void uiButton3_Click(object sender, EventArgs e)
		{
			if (uiDataGridView1.CurrentRow == null) return;
			var selectedItems = cbgOutCompany.SelectedItems;
			string msg = string.Empty;
			var selectedData = (otherscompany_printer_setting)uiDataGridView1.CurrentRow.DataBoundItem;
			foreach (var item in selectedItems)
			{
				var oneItem = listDbSetting.Find(x => x.WarningItem == item.ToString());
				try
				{
					using (var connection = new MySqlConnection(oneItem.WarningValueSet))
					{
						connection.Open();
						string sqlInsert = "update otherscompany_printer_setting set Status='N' where Id=@Id";
						connection.Execute(sqlInsert, new { Id= selectedData.Id });
					}
				}
				catch
				{
					msg += item.ToString() + ",";
					continue;
				}
			}
			if (string.IsNullOrEmpty(msg))
			{
				this.ShowSuccessTip("保存成功");
			}
			else
			{
				this.ShowErrorDialog2(msg.TrimEnd(',') + "保存失敗");
			}
		}

		private void uiDataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (uiDataGridView1.CurrentRow == null) return;
			var selectedData = (otherscompany_printer_setting)uiDataGridView1.CurrentRow.DataBoundItem;

			txtId.Text = selectedData.Id.ToString();
			cobPn.Text = selectedData.Pn;
			txtLabName.Text = selectedData.LabName;
			txtLabParam.Text = selectedData.LabParam;
			cobPrinterType3.Text = selectedData.PrinterType;
		}

		private void uiButton4_Click(object sender, EventArgs e)
		{
			txtId.Text = "";
			cobPn.Text = "";
			txtLabName.Text = "";
			txtLabParam.Text = "";
			cobPrinterType3.Text = "";
		}

		private void uiButton2_Click(object sender, EventArgs e)
		{
			if(txtId.Text.Trim().Length==0)
			{
				this.ShowErrorDialog2("請先雙擊要修改的項目");
				return;
			}
			var selectedItems = cbgOutCompany.SelectedItems;
			string msg = string.Empty;
			foreach (var item in selectedItems)
			{
				var oneItem = listDbSetting.Find(x => x.WarningItem == item.ToString());
				try
				{
					using (var connection = new MySqlConnection(oneItem.WarningValueSet))
					{
						connection.Open();
						string sqlUpdate = "update otherscompany_printer_setting set Pn=@Pn,LabName=@LabName,LabParam=@LabParam,PrinterType=@PrinterType where Id=@Id";
						connection.Execute(sqlUpdate, new { Id = txtId.Text.Trim(), Pn = cobPn.Text, LabName = txtLabName.Text, LabParam = txtLabParam.Text, PrinterType = cobPrinterType3.Text });
					}
				}
				catch
				{
					msg += item.ToString() + ",";
					continue;
				}
			}
			if (string.IsNullOrEmpty(msg))
			{
				this.ShowSuccessTip("保存成功");
			}
			else
			{
				this.ShowErrorDialog2(msg.TrimEnd(',') + "保存失敗");
			}
		}

		private void uiDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex >= 0 && uiDataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
			{
				var row = uiDataGridView1.Rows[e.RowIndex];
				var data = row.DataBoundItem as otherscompany_printer_setting; // 假设数据项类型为 MyDataModel
				if (data != null)
				{
					string fileName = "";
					if (FileEx.OpenDialog(ref fileName, "打印目標|*.Lab"))
					{
						if(Path.GetFileName(fileName)!= data.LabName)
						{
							this.ShowErrorDialog2("模板名稱與上傳檔案名稱不一致");
							return;
						}
						var selectedItems = cbgOutCompany.SelectedItems;
						string msg = string.Empty;
						foreach (var item in selectedItems)
						{
							var oneItem = listFtpSetting.Find(x => x.WarningItem == item.ToString());
							FtpHelper ftp = new FtpHelper(oneItem.WarningValueSet, @"Program/Client/Lab", Program.FTPLoginUser, Program.FTPLoginPasswd);
							ftp.Upload(fileName);
						}
						this.ShowSuccessTip("上傳成功！");
					}
				}
			}
		}

        private void uiLabel3_Click(object sender, EventArgs e)
        {

        }

        private void cobPrinterType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cobPrinter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void uiLabel2_Click(object sender, EventArgs e)
        {

        }
    }
}
