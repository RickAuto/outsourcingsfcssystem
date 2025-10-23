using Dapper;
using MySql.Data.MySqlClient;
using Sunny.UI;
using Sunny.UI.Win32;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ATSDeploySystem.V4
{
	public partial class frmSetting : UIForm
	{
		private static List<warningdetailssettingtable> datalist = null;
		private int currentId = 1;
		private string outCompany = string.Empty;
		private List<warningdetailssettingtable> listsettings = new List<warningdetailssettingtable>();
		public frmSetting()
		{
			IniFile ini = new IniFile(Program.SettingIni);
			outCompany = ini.ReadString("ServerSetting", "ServerCompanyCode", "");
			if (string.IsNullOrEmpty(outCompany))
			{
				this.ShowErrorDialog("設定檔案內沒有廠別代碼請檢查", false, 1000);
				return;
			}
			InitializeComponent();
			InitializeUI();
			RefreshDataGrid();
		}
		private void InitializeUI()
		{

			uiDataGridView1.Dock = DockStyle.Fill;
			uiDataGridView1.ReadOnly = true;
			uiDataGridView1.AllowUserToAddRows = false;
		}

		private void RefreshDataGrid()
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				var sql = $"select * from warningdetailssettingtable where 1=1 ";
				if (!string.IsNullOrEmpty(txtFormControl.Text))
				{
					sql += $" and FormControl='{txtFormControl.Text}'";
				}
				if (!string.IsNullOrEmpty(txtWarningItem.Text))
				{
					sql += $" and WarningItem= '{txtWarningItem.Text}'";
				}
				datalist = connection.Query<warningdetailssettingtable>(sql).ToList();
				uiDataGridView1.AutoGenerateColumns = false;
				uiDataGridView1.DataSource = new BindingList<warningdetailssettingtable>(datalist);
			}

		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			var selectedItems = uiCbkG.SelectedItems;
			string FormControl = txtFormControl.Text.Trim();
			string WarningItem = txtWarningItem.Text.Trim();
			string WarningValueSet = txtWarningValueSet.Text.Trim();
			if (string.IsNullOrWhiteSpace(FormControl))
			{
				this.ShowWarningTip("類型不能为空");
				return;
			}
			if (string.IsNullOrWhiteSpace(WarningItem))
			{
				this.ShowWarningTip("設定項不能为空");
				return;
			}
			if (string.IsNullOrWhiteSpace(WarningValueSet))
			{
				this.ShowWarningTip("設定值不能为空");
				return;
			}
			long No = SnowFlakeId.Instance().Next();
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				var sql = "SELECT COUNT(1) FROM warningdetailssettingtable WHERE FormControl=@FormControl AND WarningItem=@WarningItem";
				var count = connection.ExecuteScalar<int>(sql, new { FormControl, WarningItem });
				if (count > 0)
				{
					this.ShowWarningTip("該設定項已經存在不能重複添加");
					return;
				}
				sql = $"insert into warningdetailssettingtable (No,FormControl,WarningItem,WarningValueSet) VALUES (@No,@FormControl,@WarningItem,@WarningValueSet)";
				var rowsAffected = connection.Execute(sql, new { No, FormControl, WarningItem, WarningValueSet });
			}
			foreach (var setting in listsettings.FindAll(p => selectedItems.Contains(p.WarningItem)))
			{
				using (var connection = new MySqlConnection(setting.WarningValueSet))
				{
					connection.Open();
					var sql = "SELECT COUNT(1) FROM warningdetailssettingtable WHERE FormControl=@FormControl AND WarningItem=@WarningItem";
					var count = connection.ExecuteScalar<int>(sql, new { FormControl, WarningItem });
					if (count > 0)
					{
						continue;
					}
					sql = $"insert into warningdetailssettingtable (NO,FormControl,WarningItem,WarningValueSet) VALUES (@No,@FormControl,@WarningItem,@WarningValueSet)";
					var rowsAffected = connection.Execute(sql, new { No, FormControl, WarningItem, WarningValueSet });
					connection.Close();
				}
			}
			this.ShowSuccessTip("添加成功");
			Reset();
			RefreshDataGrid();
		}

		private void txtSearch_Click(object sender, EventArgs e)
		{
			RefreshDataGrid();
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			var selectedItems = uiCbkG.SelectedItems;
			foreach (var setting in listsettings.FindAll(p=> selectedItems.Contains(p.WarningItem)))
			{
				using (var connection = new MySqlConnection(setting.WarningValueSet))
				{
					connection.Open();
					string sql = $"update warningdetailssettingtable set FormControl=@FormControl,WarningItem=@WarningItem,WarningValueSet=@WarningValueSet where NO=@NO";
					var rowsAffected = connection.Execute(sql,new { FormControl =txtFormControl.Text.Trim(), WarningItem =txtWarningItem.Text.Trim(), WarningValueSet =txtWarningValueSet.Text.Trim(), NO =txtId.Text.Trim()});
					Reset();
					this.ShowSuccessTip("編輯成功");
					RefreshDataGrid();
				}
			}
		}

		private void uiButton1_Click(object sender, EventArgs e)
		{
			if (uiDataGridView1.CurrentRow == null) return;

			if (this.ShowAskDialog("确认删除", "确定要删除这个數據吗？"))
			{
				var selectedItems = uiCbkG.SelectedItems;
				var selectedData = (warningdetailssettingtable)uiDataGridView1.CurrentRow.DataBoundItem;
				foreach (var setting in listsettings.FindAll(p => selectedItems.Contains(p.WarningItem)))
				{
					using (var connection = new MySqlConnection(setting.WarningValueSet))
					{
						connection.Open();
						string sql = $"delete from warningdetailssettingtable where NO='{selectedData.NO}'";
						var rowsAffected = connection.Execute(sql);
					}
				}
				Reset();
				this.ShowSuccessTip("刪除成功");
				RefreshDataGrid();
			}
		}



		private void Reset()
		{
			txtFormControl.Text = "";
			txtWarningItem.Text = "";
			txtWarningValueSet.Text = "";
		}

		private void uiButton2_Click(object sender, EventArgs e)
		{
			if (uiDataGridView1.CurrentRow == null) return;
			var selectedData = (warningdetailssettingtable)uiDataGridView1.CurrentRow.DataBoundItem;
			string value = string.Empty;
			if (this.ShowInputStringDialog(ref value, true, "請輸入外包商代碼，多個外包商，請逗號隔開", true))
			{
				List<warningdetailssettingtable> listQuerySetting = new List<warningdetailssettingtable>();
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					string sql = "select * from warningdetailssettingtable where FormControl='DbConnection' and WarningItem in @WarningItems";
					listQuerySetting = connection.Query<warningdetailssettingtable>(sql, new { WarningItems = value.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries) }).ToList();
					connection.Close();
				}
				foreach (var setting in listQuerySetting)
				{
					using (var connection = new MySqlConnection(setting.WarningValueSet))
					{
						connection.Open();
						var sql = "SELECT COUNT(1) FROM warningdetailssettingtable WHERE FormControl=@FormControl AND WarningItem=@WarningItem";
						var count = connection.ExecuteScalar<int>(sql, new { FormControl = selectedData.FormControl, WarningItem = selectedData.WarningItem });
						if (count > 0)
						{
							continue;
						}
						sql = $"insert into warningdetailssettingtable (NO,FormControl,WarningItem,WarningValueSet) VALUES (@No,@FormControl,@WarningItem,@WarningValueSet)";
						var rowsAffected = connection.Execute(sql, new { No = selectedData.NO, FormControl = selectedData.FormControl, WarningItem = selectedData.WarningItem, WarningValueSet = selectedData.WarningValueSet });
						connection.Close();
					}
				}
				this.ShowSuccessTip("同步成功");
				Reset();
			}


		}

		private void uiDataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (uiDataGridView1.CurrentRow == null) return;
			var selectedData = (warningdetailssettingtable)uiDataGridView1.CurrentRow.DataBoundItem;

			txtId.Text = selectedData.NO.ToString();
			txtFormControl.Text = selectedData.FormControl;
			txtWarningItem.Text = selectedData.WarningItem;
			txtWarningValueSet.Text = selectedData.WarningValueSet;
		}

		private void uiCbkG_ValueChanged(object sender, CheckBoxGroupEventArgs e)
		{
			var selectedItems = uiCbkG.SelectedItems;
			if (!selectedItems.Contains("NYC"))
			{
				this.ShowErrorTip("NYC選項不能取消！");
				var arr = e.SelectedIndexes.ToList();
				arr.Add(e.Index);
				uiCbkG.SelectedIndexes = arr;
			}
		}

		private void frmSetting_Load(object sender, EventArgs e)
		{
			this.Text = "設置資料(" + outCompany + ")";
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = "select * from warningdetailssettingtable where FormControl='DbConnection'";
				listsettings = connection.Query<warningdetailssettingtable>(sql).ToList();

				sql = "select WarningValueSet from warningdetailssettingtable where FormControl='LoginForm' and WarningItem='OutCompany'";
				var outCompanyString = connection.Query<string>(sql).FirstOrDefault();

				uiCbkG.Items.AddRange(outCompanyString.Split(','));
				uiCbkG.SelectAll();
			}
		}
	}
}
