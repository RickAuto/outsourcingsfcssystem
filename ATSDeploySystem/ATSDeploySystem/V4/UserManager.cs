using Dapper;
using Microsoft.Office.Core;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ATSDeploySystem.V4
{
	public partial class UserManager : UIForm
	{
		private static List<userpermission> users = null;
		private int currentId = 1;
		private string outCompany = string.Empty;
		public UserManager()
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
			LoadSampleData();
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
				var sql = $"select * from userpermission where 1=1 ";
				if (!string.IsNullOrEmpty(txtId.Text))
				{
					sql += $" and ID='{txtId.Text}'";
				}
				if (!string.IsNullOrEmpty(txtName.Text))
				{
					sql += $" and Name like '%{txtName.Text}%'";
				}
				if (!string.IsNullOrEmpty(cobUserForm.Text))
				{
					sql += $" and UserForm = '{cobUserForm.Text}'";
				}
				users = connection.Query<userpermission>(sql).ToList();
				uiDataGridView1.AutoGenerateColumns = false;
				uiDataGridView1.DataSource = new BindingList<userpermission>(users);
			}

		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			string UserForm = cobUserForm.Text.Trim();
			if (string.IsNullOrWhiteSpace(txtId.Text))
			{
				this.ShowWarningTip("工號不能为空");
				return;
			}
			if (string.IsNullOrWhiteSpace(txtName.Text))
			{
				this.ShowWarningTip("姓名不能为空");
				return;
			}
			if (txtId.Text.Length!=8)
			{
				this.ShowWarningTip("工號必須是8位");
				return;
			}
			if (users.Exists(u => u.ID == txtId.Text.Trim()&&u.UserForm== UserForm))
			{
				this.ShowErrorTip("工號已存在");
				return;
			}
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				var tran = connection.BeginTransaction();
				try
				{
					var sql = $"insert into userpermission (NO,ID,NAME,PASSWD,PERMISSION,USERFORM,OUTCOMPANY) VALUES(@NO,@ID,@NAME,@PASSWD,@PERMISSION,@USERFORM,@OUTCOMPANY)";
					var rowsAffected = connection.Execute(sql, new { NO = SnowFlakeId.Instance().Next(), ID = txtId.Text.Trim(), NAME = txtName.Text.Trim(), PASSWD = txtPassword.Text.Trim(), PERMISSION = "Admin", USERFORM = UserForm, OUTCOMPANY = outCompany }, tran);
					sys_task_todo todo = new sys_task_todo();
					todo.Id = SnowFlakeId.Instance().Next();
					todo.SqlText = sql;
					todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(new { NO = SnowFlakeId.Instance().Next(), ID = txtId.Text.Trim(), NAME = txtName.Text.Trim(), PASSWD = txtPassword.Text.Trim(), PERMISSION = "Admin", USERFORM = UserForm, OUTCOMPANY = outCompany });
					todo.Type = "insert";
					todo.OutCompany = Program.CompanyCode;
					todo.CreateBy = Program.LoginUser;
					todo.CreateTime = DateTime.Now;
					string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
					connection.Execute(todoSql, todo, tran);

					tran.Commit();
				}
				catch(Exception ex)
				{
					tran.Rollback();
					this.ShowErrorTip("用户添加失敗！" + ex.Message);
					return;
				}
			}
			this.ShowSuccessTip("用户添加成功");
			Reset();
			RefreshDataGrid();
		}

		private void txtSearch_Click(object sender, EventArgs e)
		{
			RefreshDataGrid();
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			this.ShowWarningTip("不支持編輯，你可以刪除該用戶，重新添加");
		}

		private void uiButton1_Click(object sender, EventArgs e)
		{
			if (uiDataGridView1.CurrentRow == null) return;

			if (this.ShowAskDialog("确认删除", "确定要删除这个用户吗？"))
			{
				var selectedUser = (userpermission)uiDataGridView1.CurrentRow.DataBoundItem;
				using (var connection = SQLCommunicationFunction.BuildQueryConnection())
				{
					connection.Open();
					var tran = connection.BeginTransaction();
					try
					{
						var sql = $"delete from userpermission where ID=@ID";
						var rowsAffected = connection.Execute(sql, new { ID = selectedUser.ID }, tran);

						sys_task_todo todo = new sys_task_todo();
						todo.Id = SnowFlakeId.Instance().Next();
						todo.SqlText = sql;
						todo.SqlParm = Newtonsoft.Json.JsonConvert.SerializeObject(new { ID = selectedUser.ID });
						todo.Type = "delete";
						todo.OutCompany = Program.CompanyCode;
						todo.CreateBy = Program.LoginUser;
						todo.CreateTime = DateTime.Now;
						string todoSql = "insert into sys_task_todo(Id,SqlText,SqlParm,Type,OutCompany,CreateBy,CreateTime) VALUES(@Id,@SqlText,@SqlParm,@Type,@OutCompany,@CreateBy,@CreateTime)";
						connection.Execute(todoSql, todo, tran);

						tran.Commit();
					}
					catch(Exception ex)
					{
						tran.Rollback();
						this.ShowSuccessTip("刪除失敗!" + ex.Message);
						return;
					}
				}
				Reset();
				this.ShowSuccessTip("刪除成功");
				RefreshDataGrid();
			}
		}

		private void LoadSampleData()
		{
			List<string> UserFormList = new List<string>();
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				connection.Open();
				var sql = $"SELECT WarningValueSet FROM warningdetailssettingtable WHERE WARNINGITEM='UserForm'";
				var WarningValueSet = connection.QueryFirstOrDefault<string>(sql);
				if (WarningValueSet != null) 
				{
					UserFormList.AddRange(WarningValueSet.Split(new char[] {',' },StringSplitOptions.RemoveEmptyEntries));
				}
				else
				{
					UserFormList.Add("外包程式");
				}
				cobUserForm.DataSource= UserFormList;
				connection.Close();
			}
		}



		private void Reset()
		{
			txtId.Text = "";
			txtName.Text = "";
			txtPassword.Text = "";
		}

		private void UserManager_Load(object sender, EventArgs e)
		{
			this.Text = "用戶管理(" + outCompany + ")";
		}
	}
}
