using Dapper;
using MySql.Data.MySqlClient;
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
using System.Xml.Linq;

namespace ATSDeploySystem
{
	public partial class MasterData : UIForm
	{
		List<sys_dictionaryinfo> dictionaryinfoErr = null;
		List<sys_dictionaryinfo> dictionaryinfoRea = null;
		private List<warningdetailssettingtable> listsettings = new List<warningdetailssettingtable>();
		public MasterData()
		{
			InitializeComponent();
			RefreshDataGridErrCode();
			RefreshDataGridReasonCode();
		}

		private void btnSubmit_Click(object sender, EventArgs e)
		{
			string dictLabel = txtDictLabel.Text.Trim();
			string dictValue = txtDictValue.Text.Trim();
			if (dictionaryinfoRea.Any(p => p.DictValue == dictValue))
			{
				this.ShowErrorTip("該code已經存在，請檢查");
				reset();
				return;
			}
			long Id = SnowFlakeId.Instance().Next();
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				var sql = $"insert into sys_dictionaryinfo(Id,DictType,DictLabel,DictValue) values('{Id}','ErrorCode','{dictLabel}','{dictValue}')";
				connection.Execute(sql);
				RefreshDataGridErrCode();
			}
			foreach(var itemSetting in listsettings)
			{
				using (var connection = new MySqlConnection(itemSetting.WarningValueSet))
				{
					connection.Open();
					var sql = $"insert into sys_dictionaryinfo(Id,DictType,DictLabel,DictValue) values('{Id}','ErrorCode','{dictLabel}','{dictValue}')";
					connection.Execute(sql);
				}
			}
			reset();
		}

		private void RefreshDataGridErrCode()
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				var sql = $"select * from sys_dictionaryinfo where DictType='ErrorCode'";
				dictionaryinfoErr = connection.Query<sys_dictionaryinfo>(sql).ToList();
				dgvMainTable.AutoGenerateColumns = false;
				dgvMainTable.DataSource = new BindingList<sys_dictionaryinfo>(dictionaryinfoErr);
			}
		}

		private void uiSymbolButton3_Click(object sender, EventArgs e)
		{
			if (dgvMainTable.CurrentRow == null) return;

			if (this.ShowAskDialog("确认删除", "确定要删除这條記錄吗？"))
			{
				var dictionaryinfo = (sys_dictionaryinfo)dgvMainTable.CurrentRow.DataBoundItem;
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					var sql = $"delete from sys_dictionaryinfo where ID='{dictionaryinfo.Id}'";
					var rowsAffected = connection.Execute(sql);
					connection.Close();
				}
				foreach (var itemSetting in listsettings)
				{
					using (var connection = new MySqlConnection(itemSetting.WarningValueSet))
					{
						connection.Open();
						var sql = $"delete from sys_dictionaryinfo where ID='{dictionaryinfo.Id}'"; 
						connection.Execute(sql);
					}
				}
				this.ShowSuccessTip("刪除成功");
				RefreshDataGridErrCode();
				reset();
			}
		}

		private void RefreshDataGridReasonCode()
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				var sql = $"select * from sys_dictionaryinfo where DictType='ReasonCode'";
				dictionaryinfoRea = connection.Query<sys_dictionaryinfo>(sql).ToList();
				dgvReasonCode.AutoGenerateColumns = false;
				dgvReasonCode.DataSource = new BindingList<sys_dictionaryinfo>(dictionaryinfoRea);
			}
		}

		private void uiSymbolButton1_Click(object sender, EventArgs e)
		{
			string dictLabel = uiTextBox2.Text.Trim();
			string dictValue = uiTextBox1.Text.Trim();
			if(dictionaryinfoRea.Any(p=>p.DictValue== dictValue))
			{
				this.ShowErrorTip("該code已經存在，請檢查");
				reset();
				return;
			}
			long Id = SnowFlakeId.Instance().Next();
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				var sql = $"insert into sys_dictionaryinfo(Id,DictType,DictLabel,DictValue) values({Id},'ReasonCode','{dictLabel}','{dictValue}')";
				connection.Execute(sql);
				RefreshDataGridReasonCode();
			}
			foreach (var itemSetting in listsettings)
			{
				using (var connection = new MySqlConnection(itemSetting.WarningValueSet))
				{
					connection.Open();
					var sql = $"insert into sys_dictionaryinfo(Id,DictType,DictLabel,DictValue) values({Id},'ReasonCode','{dictLabel}','{dictValue}')";
					connection.Execute(sql);
				}
			}
			reset();
		}

		private void uiSymbolButton2_Click(object sender, EventArgs e)
		{
			if (dgvReasonCode.CurrentRow == null) return;

			if (this.ShowAskDialog("确认删除", "确定要删除这條記錄吗？"))
			{
				var dictionaryinfo = (sys_dictionaryinfo)dgvReasonCode.CurrentRow.DataBoundItem;
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					var sql = $"delete from sys_dictionaryinfo where ID='{dictionaryinfo.Id}'";
					var rowsAffected = connection.Execute(sql);
					connection.Close();
				}
				foreach (var itemSetting in listsettings)
				{
					using (var connection = new MySqlConnection(itemSetting.WarningValueSet))
					{
						connection.Open();
						var sql = $"delete from sys_dictionaryinfo where ID='{dictionaryinfo.Id}'"; 
						connection.Execute(sql);
					}
				}
				this.ShowSuccessTip("刪除成功");
				RefreshDataGridReasonCode();
				reset();
			}
		}

		public void reset()
		{
			txtDictLabel.Text = string.Empty;
			txtDictValue.Text = string.Empty;
			uiTextBox1.Text = string.Empty;
			uiTextBox2.Text = string.Empty;
		}

		private void MasterData_Load(object sender, EventArgs e)
		{
			using (var PublicConn = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = "select * from warningdetailssettingtable where FormControl='DbConnection'";
				listsettings = PublicConn.Query<warningdetailssettingtable>(sql).ToList();
			}
		}
	}
}
