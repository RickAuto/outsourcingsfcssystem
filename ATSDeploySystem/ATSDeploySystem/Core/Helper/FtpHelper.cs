using System.IO;
using System.Net;
using System.Text;
using System;
using System.Collections.Generic;
using FluentFTP;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Windows.Forms;
using System.Web.UI.WebControls;
using static System.Windows.Forms.LinkLabel;
public class FtpHelper
{
	string ftpServerIP;
	string ftpRemotePath;
	string ftpUserID;
	string ftpPassword;
	string ftpURI;

	/// <summary>
	/// 连接FTP
	/// </summary>
	/// <param name="FtpServerIP">FTP连接地址</param>
	/// <param name="FtpRemotePath">指定FTP连接成功后的当前目录, 如果不指定即默认为根目录</param>
	/// <param name="FtpUserID">用户名</param>
	/// <param name="FtpPassword">密码</param>
	public FtpHelper(string FtpServerIP, string FtpRemotePath, string FtpUserID, string FtpPassword)
	{
		ftpServerIP = FtpServerIP;
		ftpRemotePath = FtpRemotePath;
		ftpUserID = FtpUserID;
		ftpPassword = FtpPassword;
		ftpURI = ftpServerIP + "/" + ftpRemotePath + "/";
	}

	/// <summary>
	/// 上传
	/// </summary>
	/// <param name="filename"></param>
	public void Upload(string localFilePath)
	{
		try
		{
			// 创建FtpClient实例并连接到FTP服务器
			using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword))
			{
				client.Connect();
				// 上传文件到服务器，这里使用绝对路径或相对路径
				var remoteFile = Path.Combine(ftpRemotePath, Path.GetFileName(localFilePath));
				client.UploadFile(localFilePath, remoteFile);
			}
		}
		catch (Exception ex)
		{
			//MessageBox.Show(ftpServerIP + "上传文件时发生错误：" + ex.Message);
		}
	}

	public bool IsConnect()
	{
		try
		{
			// 创建FtpClient实例并连接到FTP服务器
			using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword))
			{
				client.Connect();
				return true;
			}
		}
		catch
		{
			return false;
		}
	}

	/// <summary>
	/// 下载ftp
	/// </summary>
	/// <param name="originalAddress"></param>
	/// <param name="destinationAddress"></param>
	/// <returns></returns>
	public void DownloadFile(string originalAddress, List<FluentFTP.FtpListItem> destinationAddress)
	{
		using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword))
		{
			client.Connect();
			foreach (var item in destinationAddress)
			{
				if (client.DownloadFile(originalAddress + "//" + item.Name, item.FullName) == FluentFTP.FtpStatus.Success)
				{
					Console.WriteLine(item.FullName + "下載成功");
				}
			}
			client.Disconnect();
		}
	}

	public void DownloadAllFile(string originalAddress)
	{
		using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword))
		{
			client.Connect();
			var destinationAddress = GetFileList();
			foreach (var item in destinationAddress)
			{
				if (client.DownloadFile(originalAddress + "//" + item.Name, item.FullName) == FluentFTP.FtpStatus.Success)
				{
					Console.WriteLine(item.FullName + "下載成功");
				}
				else
				{
					throw new Exception("下載異常，異常文件為：" + item.FullName);
				}
			}
			client.Disconnect();
		}
	}

	public void DownloadDirectory(string localAddress,string remoteAddress)
	{
		using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword))
		{
			client.Connect();
			client.ConnectTimeout = 300000;
            client.ReadTimeout = 300000;
            var r = client.DownloadDirectory(localAddress, remoteAddress, FtpFolderSyncMode.Update, FtpLocalExists.Overwrite);
			client.Disconnect();
		}
	}
	/// <summary>
	/// 删除文件
	/// </summary>
	/// <param name="fileName"></param>
	public void Delete(string directoryToDelete)
	{
        using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword))
        {
            try
            {
                // 连接到 FTP 服务器
                client.Connect();

                // 检查目录是否存在
                if (client.DirectoryExists(directoryToDelete))
                {
                    // 删除目录
                    client.DeleteDirectory(directoryToDelete);
                    Console.WriteLine("目录已成功删除。");
                }
                else
                {
                    Console.WriteLine("目录不存在。");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("发生错误：" + ex.Message);
            }
            finally
            {
                // 断开连接
                if (client.IsConnected)
                {
                    client.Disconnect();
                }
            }
        }
    }

    public void DeleteFile(string fileToDelete)
    {
        using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword))
        {
            try
            {
                // 连接到 FTP 服务器
                client.Connect();

                // 检查目录是否存在
                if (client.FileExists(fileToDelete))
                {
                    // 删除目录
                    client.DeleteFile(fileToDelete);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("发生错误：" + ex.Message);
            }
            finally
            {
                // 断开连接
                if (client.IsConnected)
                {
                    client.Disconnect();
                }
            }
        }
    }

    /// <summary>
    /// 删除文件夹
    /// </summary>
    /// <param name="folderName"></param>
    public void RemoveDirectory(string folderName)
	{
		try
		{
			string uri = ftpURI + folderName;
			FtpWebRequest reqFTP;
			reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(uri));

			reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
			reqFTP.KeepAlive = false;
			reqFTP.Method = WebRequestMethods.Ftp.RemoveDirectory;
			reqFTP.UsePassive = false;

			string result = String.Empty;
			FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
			long size = response.ContentLength;
			Stream datastream = response.GetResponseStream();
			StreamReader sr = new StreamReader(datastream);
			result = sr.ReadToEnd();
			sr.Close();
			datastream.Close();
			response.Close();
		}
		catch (Exception ex)
		{
			throw new Exception("FtpHelper Delete Error --> " + ex.Message + "  文件名:" + folderName);
		}
	}

	/// <summary>
	/// 获取当前目录下明细(包含文件和文件夹)
	/// </summary>
	/// <returns></returns>
	public string[] GetFilesDetailList()
	{
		string[] downloadFiles;
		try
		{
			StringBuilder result = new StringBuilder();
			FtpWebRequest ftp;
			ftp = (FtpWebRequest)FtpWebRequest.Create(new Uri(ftpURI));
			ftp.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
			ftp.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
			ftp.UsePassive = false;
			WebResponse response = ftp.GetResponse();
			StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.Default);

			//while (reader.Read() > 0)
			//{

			//}
			string line = reader.ReadLine();
			//line = reader.ReadLine();
			//line = reader.ReadLine();

			while (line != null)
			{
				result.Append(line);
				result.Append("\n");
				line = reader.ReadLine();
			}
			result.Remove(result.ToString().LastIndexOf("\n"), 1);
			reader.Close();
			response.Close();
			return result.ToString().Split('\n');
		}
		catch (Exception ex)
		{
			downloadFiles = null;
			throw new Exception("FtpHelper  Error --> " + ex.Message);
		}
	}

	/// <summary>
	/// 获取当前目录下文件列表(仅文件)
	/// </summary>
	/// <returns></returns>
	public List<FluentFTP.FtpListItem> GetFileList()
	{
		List<FluentFTP.FtpListItem> filteredFiles = new List<FluentFTP.FtpListItem>();
		using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword))
		{
			try
			{
				client.Connect();
				client.SetWorkingDirectory(ftpRemotePath);
				var files = client.GetListing();

				// 过滤出文件（排除目录）
				foreach (var file in files)
				{
					if (file.Type == FluentFTP.FtpObjectType.File) // 确保是文件类型
					{
						filteredFiles.Add(file);
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error: {ex.Message}");
			}
			finally
			{
				// 确保断开连接
				if (client.IsConnected) client.Disconnect();
			}

			return filteredFiles;
		}
	}

	/// <summary>
	/// 获取当前目录下所有的文件夹列表(仅文件夹)
	/// </summary>
	/// <returns></returns>
	public string[] GetDirectoryList()
	{
		string[] drectory = GetFilesDetailList();
		string m = string.Empty;
		foreach (string str in drectory)
		{
			int dirPos = str.IndexOf("<DIR>");
			if (dirPos > 0)
			{
				/*判断 Windows 风格*/
				m += str.Substring(dirPos + 5).Trim() + "\n";
			}
			else if (str.Trim().Substring(0, 1).ToUpper() == "D")
			{
				/*判断 Unix 风格*/
				string dir = str.Substring(54).Trim();
				if (dir != "." && dir != "..")
				{
					m += dir + "\n";
				}
			}
		}

		char[] n = new char[] { '\n' };
		return m.Split(n);
	}

	/// <summary>
	/// 判断当前目录下指定的子目录是否存在
	/// </summary>
	/// <param name="RemoteDirectoryName">指定的目录名</param>
	public bool DirectoryExist(string RemoteDirectoryName)
	{
		string[] dirList = GetDirectoryList();
		foreach (string str in dirList)
		{
			if (str.Trim() == RemoteDirectoryName.Trim())
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 创建文件夹
	/// </summary>
	/// <param name="dirName"></param>
	public void MakeDir(string dirName)
	{
		using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword) 
		{
			ConnectTimeout = 30000,
			ReadTimeout = 30000,
		})
		{
			client.Connect();
			if (!client.DirectoryExists(dirName))
			{
				client.CreateDirectory(dirName);
			}
			client.Disconnect();
		}
	}

	/// <summary>
	/// 获取指定文件大小
	/// </summary>
	/// <param name="filename"></param>
	/// <returns></returns>
	public long GetFileSize(string filename)
	{
		FtpWebRequest reqFTP;
		long fileSize = 0;
		try
		{
			reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(ftpURI + filename));
			reqFTP.Method = WebRequestMethods.Ftp.GetFileSize;
			reqFTP.UseBinary = true;
			reqFTP.UsePassive = false;
			reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
			FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
			Stream ftpStream = response.GetResponseStream();
			fileSize = response.ContentLength;

			ftpStream.Close();
			response.Close();
		}
		catch (Exception ex)
		{
			throw new Exception("FtpHelper GetFileSize Error --> " + ex.Message);
		}
		return fileSize;
	}

	/// <summary>
	/// 改名
	/// </summary>
	/// <param name="currentFilename"></param>
	/// <param name="newFilename"></param>
	public void ReName(string currentFilename, string newFilename)
	{
		FtpWebRequest reqFTP;
		try
		{
			reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri(ftpURI + currentFilename));
			reqFTP.Method = WebRequestMethods.Ftp.Rename;
			reqFTP.RenameTo = newFilename;
			reqFTP.UseBinary = true;
			reqFTP.UsePassive = false;
			reqFTP.Credentials = new NetworkCredential(ftpUserID, ftpPassword);
			FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
			Stream ftpStream = response.GetResponseStream();

			ftpStream.Close();
			response.Close();
		}
		catch (Exception ex)
		{
			throw new Exception("FtpHelper ReName Error --> " + ex.Message);
		}
	}

	/// <summary>
	/// 移动文件
	/// </summary>
	/// <param name="currentFilename"></param>
	/// <param name="newFilename"></param>
	public void MovieFile(string currentFilename, string newDirectory)
	{
		ReName(currentFilename, newDirectory);
	}

	/// <summary>
	/// 切换当前目录
	/// </summary>
	/// <param name="DirectoryName"></param>
	/// <param name="IsRoot">true 绝对路径   false 相对路径</param>
	public void GotoDirectory(string DirectoryName, bool IsRoot)
	{
		if (IsRoot)
		{
			ftpRemotePath = DirectoryName;
		}
		else
		{
			ftpRemotePath += DirectoryName + "/";
		}
		ftpURI = "ftp://" + ftpServerIP + "/" + ftpRemotePath + "/";
	}

	/// <summary>
	/// 上傳整個文件夾
	/// </summary>
	/// <param name="localDir"></param>
	/// <param name="remoteDir"></param>
	public void UploadDirectory(string localDir, string remoteDir)
	{
		using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword) 
		{
			ConnectTimeout = 300000,
			ReadTimeout = 300000,
		})
		{
			var localFiles = Directory.GetFiles(localDir);
			var localSubDirs = Directory.GetDirectories(localDir);

			// 上傳所有文件到FTP伺服器
			foreach (var localFile in localFiles)
			{
				var remoteFile = Path.Combine(remoteDir, Path.GetFileName(localFile));
				client.UploadFile(localFile, remoteFile);
			}

			// 遞歸地上傳所有子文件夾及其內容
			foreach (var localSubDir in localSubDirs)
			{
				var remoteSubDir = Path.Combine(remoteDir, Path.GetFileName(localSubDir));
				// 創建遠程目錄（如果還不存在）
				if (!client.DirectoryExists(remoteSubDir))
				{
					client.CreateDirectory(remoteSubDir);
				}
				// 遞歸地上傳子文件夾內容
				UploadDirectory(localSubDir, remoteSubDir);
			}
		}
	}

	public void UploadFile(string localFile, string remoteDir)
	{
		using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword)
		{
			ConnectTimeout = 300000,
			ReadTimeout = 300000,
		})
		{
			var remoteFile = Path.Combine(remoteDir, Path.GetFileName(localFile));
			client.UploadFile(localFile, remoteFile);
		}
	}

    public void UploadFile(byte[] fileBytes, string localFile, string remoteDir)
    {
        using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword)
        {
            ConnectTimeout = 300000,
            ReadTimeout = 300000,
        })
        {
            //var remoteFile = Path.Combine(remoteDir, Path.GetFileName(localFile));
            //client.UploadFile(localFile, remoteFile);
                var remoteFile = Path.Combine(remoteDir, Path.GetFileName(localFile));
                client.UploadBytes(fileBytes, remoteFile);
        }
    }

    public void UploadDirectory(string localDir, string remoteDir,Control control)
	{
		using (var client = new FluentFTP.FtpClient(ftpServerIP, ftpUserID, ftpPassword)
		{
			ConnectTimeout = 300000,
			ReadTimeout = 300000,
		})
		{
			var localFiles = Directory.GetFiles(localDir);
			var localSubDirs = Directory.GetDirectories(localDir);
			IEnumerable<string> files = Directory.EnumerateFiles(localDir, "*.*", SearchOption.AllDirectories); // 包括子目录中的文件和文件夹的搜索选项设置为AllDirectories以递归搜索所有子目录。 你可以根据需要更改搜索模式。例如，使用"*.txt"来只搜索文本文件。 默认是"*"搜索所有文件。 默认的搜索选项是TopDirectoryOnly，这意味着它只搜索顶层目录，不包括子目录。 设置为AllDirectories则会递归搜索所有子目录。 第三个参数是SearchOption枚举。 设置为SearchOption.AllDirectories以包括所有子目录。 设置为SearchOption.TopDirectoryOnly则不包括子目录。 默认值是TopDirectoryOnly。 如果你想包括所有子目录，你应该将其设置为AllDirectories。 如果你想排除某些特定的文件或文件夹，你可以使用LINQ进行过滤。例如，下面的代码排除了所有隐藏文件和系统文件。 如果你想排除特定类型的文件，如PDF文件，你可以添加一个额外的Where条件，如Where(f => !f.EndsWith(".pdf"))。 注意，这里的f代表FileInfo对象，你可以使用它的各种属性来过滤文件，例如Name, Extension等。 这里是如何排除隐藏文件和系统文件的示例：var allFiles = Directory.EnumerateFiles(rootDirectory, "*.*", SearchOption.AllDirectories).Where(f => !(new FileInfo(f).Attributes.HasFlag(FileAttributes.Hidden) || new FileInfo(f).Attributes.HasFlag(FileAttributes.System)));
			// 上傳所有文件到FTP伺服器
			foreach (var localFile in files)
			{
				var remoteFile = Path.Combine(remoteDir, Path.GetFileName(localFile));
				client.UploadFile(localFile, remoteFile);
			}

			//// 遞歸地上傳所有子文件夾及其內容
			//foreach (var localSubDir in localSubDirs)
			//{
			//	var remoteSubDir = Path.Combine(remoteDir, Path.GetFileName(localSubDir));
			//	// 創建遠程目錄（如果還不存在）
			//	if (!client.DirectoryExists(remoteSubDir))
			//	{
			//		client.CreateDirectory(remoteSubDir);
			//	}
			//	// 遞歸地上傳子文件夾內容
			//	UploadDirectory(localSubDir, remoteSubDir);
			//}
		}
	}

	public void CopyFtpDirectory(string sourceHost,string destinationHost,string path,string ver) 
	{
		// 使用 FtpClient 连接到源 FTP 服务器
		using (var sourceClient = new FluentFTP.FtpClient(sourceHost, "NYC", "123456"))
		{
			sourceClient.Connect();
			if (!sourceClient.DirectoryExists(path))
			{
				Console.WriteLine("Source directory does not exist.");
				return;
			}
			sourceClient.DownloadDirectory(path, Path.Combine(Path.GetTempPath(), ver));
		}

		// 使用 FtpClient 连接到目标 FTP 服务器
		using (var destinationClient = new FluentFTP.FtpClient(destinationHost, "NYC", "123456"))
		{
			destinationClient.Connect();
			if (!destinationClient.DirectoryExists(path))
			{
				destinationClient.CreateDirectory(path); // 如果目标目录不存在则创建它
			}
			// 上传从临时目录到目标目录
			string tempDirPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()); // 创建临时目录路径
			Directory.CreateDirectory(tempDirPath); // 创建临时目录
		    destinationClient.UploadDirectory(tempDirPath, path); // 从临时目录上传到目标目录
			Directory.Delete(tempDirPath, true); // 删除临时目录及其内容
		}

	}

}