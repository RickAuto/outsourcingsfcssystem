using Dapper;
using FluentFTP.Helpers;
using MySql.Data.MySqlClient;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem.V4
{
	public partial class frmUpdate : UIForm
	{
		public frmUpdate()
		{
			InitializeComponent();
		}

		private void frmUpdate_Load(object sender, EventArgs e)
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = "select WarningValueSet from warningdetailssettingtable where FormControl='LoginForm' and WarningItem='OutCompany'";
				var outCompanyString = connection.Query<string>(sql).FirstOrDefault();
				uiCbkG.Items.AddRange(outCompanyString.Split(','));
				uiCbkG.SelectAll();
			}
			txtVer.Text = Assembly.GetExecutingAssembly().GetName().Version.ToString();
			LoadDgv();
		}

		private void LoadDgv()
		{
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = "select * from versioncheck order by Time desc";
				var listVersion = connection.Query<versioncheck>(sql).ToList();
				dgvTable.DataSource = listVersion;
			}
		}

		private void btnSelectDir_Click(object sender, EventArgs e)
		{
			string dir = "";
			if (DirEx.SelectDirEx("打开文件夹", ref dir))
			{
				string[] files = Directory.GetFiles(dir);
				foreach (string file in files)
				{
					uiListBox1.Items.Add(file);
				}
			}
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (uiListBox1.Items.Count == 0)
			{
				this.ShowErrorDialog("必須選擇上傳的文件夾");
				return;
			}
			string ver = txtVer.Text.Trim();
			if (string.IsNullOrEmpty(ver))
			{
				this.ShowErrorTip("版本號必須填寫");
				return;
			}
			versioncheck versioncheck = new versioncheck();
			versioncheck.Marks = txtMask.Text.Trim();
			versioncheck.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			versioncheck.VersionStatus = "Approved";
			versioncheck.VersionNumber = ver;
			var selectedItems = uiCbkG.SelectedItems;
			this.ShowWaitForm("準備開始");
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				foreach (var item in selectedItems)
				{
					try
					{
						string sql = "select WarningValueSet from warningdetailssettingtable where FormControl='FtpConnection2' and WarningItem=@WarningItem";
						var setting = connection.Query<warningdetailssettingtable>(sql, new { WarningItem = item }).FirstOrDefault();
						if (setting != null)
						{
							FtpHelper ftp = new FtpHelper(setting.WarningValueSet, @"Program/Client", Program.FTPLoginUser, Program.FTPLoginPasswd);
							this.ShowWaitForm(item + "準備開始");
							for (int i = 0; i < uiListBox1.Items.Count; i++)
							{
								var arr = uiListBox1.Items;
								ftp.Upload(arr[i].ToString());
								this.SetWaitFormDescription(UIStyles.CurrentResources.SystemProcessing + ((i + 1) / uiListBox1.Items.Count).ToString("0.00%"));
							}
							sql = "select WarningValueSet from warningdetailssettingtable where FormControl='DbConnection' and WarningItem=@WarningItem";
							var dbSetting = connection.Query<warningdetailssettingtable>(sql, new { WarningItem = item }).FirstOrDefault();

							using (var db = new MySqlConnection(dbSetting.WarningValueSet))
							{
								sql = "select max(time) from versioncheck";
								string maxTime = db.Query<string>(sql).First();
								if (db.ExecuteScalar<int>(sql, versioncheck) == 0)
								{
									sql = "update versioncheck set VersionStatus='Hold' where time !=@Time";
									db.Execute(sql, new { Time = maxTime });
									sql = "insert into versioncheck(VersionStatus,VersionNumber,Time,Marks)values(@VersionStatus,@VersionNumber,@Time,@Marks)";
									db.Execute(sql, versioncheck);
								}
							}
							this.HideWaitForm();
						}
					}
					catch
					{
						continue;
					}
				}
				string sqlQuery = "select count(1) from versioncheck where VersionNumber=@VersionNumber";
				if (connection.ExecuteScalar<int>(sqlQuery, versioncheck) == 0)
				{
					string sqlInsert = "insert into versioncheck(VersionStatus,VersionNumber,Time,Marks)values(@VersionStatus,@VersionNumber,@Time,@Marks)";
					connection.Execute(sqlInsert, versioncheck);
				}
				this.HideWaitForm();
				this.ShowSuccessTip("上線成功!");
			}
		}

		private void btnDownLine_Click(object sender, EventArgs e)
		{
			if (dgvTable.CurrentRow == null) return;
			var selectedData = (versioncheck)dgvTable.CurrentRow.DataBoundItem;

			var selectedItems = uiCbkG.SelectedItems;
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				foreach (var item in selectedItems)
				{
					try
					{
						string sql = "select WarningValueSet from warningdetailssettingtable where FormControl='DbConnection' and WarningItem=@WarningItem";
						var dbSetting = connection.Query<warningdetailssettingtable>(sql, new { WarningItem = item }).FirstOrDefault();
						if (dbSetting != null)
						{
							using (var db = new MySqlConnection(dbSetting.WarningValueSet))
							{
								sql = "update versioncheck set VersionStatus='Hold' where VersionNumber=@VersionNumber";
								db.Execute(sql, new { VersionNumber = selectedData.VersionNumber });
							}
						}
					}
					catch (Exception ex) {
						continue;
					}
				}
				string sqlUpdate = "update versioncheck set VersionStatus='Hold' where VersionNumber=@VersionNumber";
				connection.Execute(sqlUpdate, new { VersionNumber = selectedData.VersionNumber });
			}
			this.ShowSuccessTip("下線成功!");

		}
	}
}
