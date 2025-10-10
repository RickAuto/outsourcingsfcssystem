using Dapper;
using FluentFTP;
using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient.Memcached;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ATSDeploySystem.Component
{
	public partial class ProgressForm : UIForm
	{
		private string model;
		private string pn;
		private string stationNo;
		private string stationName;
		private string ver;
		private string dirPath = string.Empty;
		private warningdetailssettingtable localftpsettings = new warningdetailssettingtable();
		private List<warningdetailssettingtable> listsettings = new List<warningdetailssettingtable>();
		private List<warningdetailssettingtable> listsettingDb = new List<warningdetailssettingtable>();
		public ProgressForm(string model, string pn, string stationNo, string stationName, string ver, string dirPath)
		{
			InitializeComponent();
			this.model = model;
			this.pn = pn;
			this.stationNo = stationNo;
			this.stationName = stationName;
			this.ver = ver;
			this.dirPath = dirPath;
		}

		/// <summary>
		/// 执行操作事件
		/// </summary>
		public event Action OperateAction;

		private void ProgressForm_Load(object sender, EventArgs e)
		{
			atspndetails nycEntity = null;
			using (var connection = SQLCommunicationFunction.BuildQueryConnection())
			{
				string sql = "select * from warningdetailssettingtable where FormControl='FtpConnection2'";
				listsettings = connection.Query<warningdetailssettingtable>(sql).ToList();

				sql = "select * from warningdetailssettingtable where FormControl='DbConnection'";
				listsettingDb = connection.Query<warningdetailssettingtable>(sql).ToList();

				localftpsettings = listsettings.Find(x => x.WarningItem == "NYC");

				string searchSql = "select * from atspndetails where ver=@ver";
				nycEntity = connection.Query<atspndetails>(searchSql, new { ver = this.ver }).FirstOrDefault();
			}
			int j = 1;
			foreach (var settingDb in listsettingDb)
			{
				AddProgressBar(settingDb.WarningItem, 100, j);
				j++;
			}
			string localAdress = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
			string ATSDeploySaveLocation = $"ATSDeploySystem/" + this.model + "/" + this.pn + "/" + this.stationNo + "_" + this.stationName + "/" + this.ver;
			labInfo.BeginInvoke((Action)(() =>
			{
				if (string.IsNullOrEmpty(dirPath))
				{
					FtpHelper ftp = new FtpHelper(localftpsettings.WarningValueSet, "ATSDeploySystem", Program.FTPLoginUser, Program.FTPLoginPasswd);
					ftp.DownloadDirectory(localAdress, ATSDeploySaveLocation);
				}
				else
				{
					localAdress = dirPath;
				}
				labInfo.Text = "文件準備完畢,開始上傳文件到廠商";

				var arrTask = new Task[listsettingDb.Count()];
				int n = 0;
				foreach (var settingDb in listsettingDb)
				{
					arrTask[n] = Task.Run(() =>
					{
						var progressBar = this.Controls.Find(settingDb.WarningItem, true).FirstOrDefault() as UIProcessBar;
						var label2 = this.Controls.Find("lab2" + settingDb.WarningItem, true).FirstOrDefault() as UILabel;
						try
						{
							using (var connection = new MySqlConnection(settingDb.WarningValueSet))
							{
								string searchSql = "select * from atspndetails where ver=@ver";
								var entity = connection.Query<atspndetails>(searchSql, new { ver = this.ver }).FirstOrDefault();
								if (entity == null)
								{
									nycEntity.outCompany = settingDb.WarningItem;
									FtpHelper ftpRomote = new FtpHelper(listsettings.Find(x => x.WarningItem == nycEntity.outCompany).WarningValueSet, "ATSDeploySystem", Program.FTPLoginUser, Program.FTPLoginPasswd);
									ftpRomote.MakeDir(ATSDeploySaveLocation);
									IEnumerable<string> files = Directory.EnumerateFiles(localAdress, "*.*", SearchOption.AllDirectories);
									int i = 0;
									using (var client = new FluentFTP.FtpClient(listsettings.Find(x => x.WarningItem == nycEntity.outCompany).WarningValueSet, Program.FTPLoginUser, Program.FTPLoginPasswd))
									{
										client.Connect();
										foreach (var localFile in files)
										{
											i++;
											string localFileName = localFile.Substring(localFile.IndexOf(ver) + ver.Length + 1);
											var remoteFile = Path.Combine(ATSDeploySaveLocation, localFileName);
											client.UploadFile(localFile, remoteFile, FtpRemoteExists.Overwrite, true);
											this.Invoke((MethodInvoker)delegate { progressBar.Value = 100 * i / files.Count(); });
											if (100 * i / files.Count() != 100)
											{
												this.Invoke((MethodInvoker)delegate { label2.Text = 100 * i / files.Count() + "%"; });
											}
										}
									}
									string UpdateString = "update atspndetails set status='Frozen' where model=@model and pn=@pn and StationNo=@StationNo and StationName=@StationName and status='Approved'";
									connection.Execute(UpdateString, new { model = this.model, pn = this.pn, StationNo = this.stationNo, StationName = this.stationName });
									string insertSql = @"insert into atspndetails(item,model,pn,StationNo,StationName,ver,releaseremarks,status,createaccount,createtime,approveaccount,approvetime,outCompany)values(@item,@model,@pn,@StationNo,@StationName,@ver,@releaseremarks,@status,@createaccount,@createtime,@approveaccount,@approvetime,@outCompany)";
									connection.Execute(insertSql, nycEntity);
									this.Invoke((MethodInvoker)delegate { label2.Text = "上傳成功"; });
								}
								else
								{
									this.Invoke((MethodInvoker)delegate { progressBar.Value = 100; }); // 如果在非UI线程上更新UI，使用Invoke确保在UI线程上执行
									this.Invoke((MethodInvoker)delegate { label2.Text = "上傳成功"; });
								}
							}
						}
						catch (Exception ex)
						{
							this.Invoke((MethodInvoker)delegate { progressBar.Value = 0; }); // 如果在非UI线程上更新UI，使用Invoke确保在UI线程上执行
							this.Invoke((MethodInvoker)delegate { label2.Text = ex.Message; }); // 如果在非UI线程上更新UI，使用Invoke确保在UI线程上执行
						}
					});
					n++;
				}
				Task.WhenAll(arrTask).ContinueWith(t =>
				{
					this.Invoke((MethodInvoker)delegate { labInfo.Text = "文件上傳完成，現在可以關閉窗口！"; });
					if (string.IsNullOrEmpty(dirPath))
					{
						Directory.Delete(localAdress, true);
					}
				});
			}));
		}

		public void AddProgressBar(string name, int maximum = 100, int i = 1)
		{
			UILabel label = new UILabel();
			label.Name = "lab" + name;
			label.Location = new Point(20, i * 40 + 100);
			label.Size = new Size(50, 20); // 设置进度条的大小
			label.Text = name + ":";
			this.Controls.Add(label);


			UIProcessBar progressBar = new UIProcessBar();
			progressBar.Name = name;
			progressBar.Maximum = maximum;
			progressBar.Location = new Point(80, i * 40 + 100); // 假设每个进度条之间有10像素的间隔
			progressBar.Size = new Size(300, 20); // 设置进度条的大小
			progressBar.Value = 0;
			progressBar.Maximum = 100;
			progressBar.ShowValue = true;
			//progressBar.ShowPercent = true;
			this.Controls.Add(progressBar);


			UILabel label2 = new UILabel();
			label2.Name = "lab2" + name;
			label2.Location = new Point(400, i * 40 + 100);
			label2.Size = new Size(200, 20); // 设置进度条的大小
			label2.ForeColor = Color.Red;
			this.Controls.Add(label2);
		}

		/// <summary>
		/// 设置显示信息 (值为 null 时保持不变)
		/// </summary>
		/// <param name="rtfTitleContent"> 富文本格式的标题内容 </param>
		/// <param name="totalMessage"> 总体消息 </param>
		/// <param name="currentMessage"> 当前消息 </param>
		public void SetInfo(string rtfTitleContent = null, string totalMessage = null, string currentMessage = null)
		{
			//if (rtfTitleContent != null) rtb_Title.Rtf = rtfTitleContent;
			//if (totalMessage != null) lbl_Total.Text = totalMessage;
			//if (currentMessage != null) lbl_Current.Text = currentMessage;
		}

		/// <summary>
		/// 设置进度
		/// </summary>
		/// <param name="currentValue"> 当前数值 </param>
		/// <param name="totalValue"> 总数值 </param>
		public void SetProsess(double currentValue, double totalValue)
		{
			//try
			//{
			//	progressBar.Value = (int)(currentValue / totalValue * 100);
			//}
			//catch (Exception ex)
			//{
			//	Console.WriteLine(ex);
			//}
		}
	}
}
