using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATSDeploySystem
{
	public class ToolHelper
	{
		public static string DisplayLocalIP()
		{
			// 获取本机的主机名
			string hostName = Dns.GetHostName();
			// 通过主机名获取IP地址列表
			IPAddress[] addresses = Dns.GetHostAddresses(hostName);
			foreach (IPAddress address in addresses)
			{
				if (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
				{
					return address.ToString();
				}
			}
			return string.Empty;
		}

		public static void ExtractZipFile(string zipFilePath, string outputDirectory)
		{
			using (ZipInputStream s = new ZipInputStream(File.OpenRead(zipFilePath)))
			{
				ZipEntry theEntry;
				while ((theEntry = s.GetNextEntry()) != null)
				{
					string entryFileName = theEntry.Name;
					string directoryName = Path.GetDirectoryName(entryFileName);
					string fullPath = Path.Combine(outputDirectory, entryFileName);
					string fullDirectory = Path.Combine(outputDirectory, directoryName);
					if (directoryName.Length > 0)
						Directory.CreateDirectory(fullDirectory); // 创建目录结构
					if (!theEntry.IsDirectory) // 如果是文件，则提取文件内容
					{
						using (FileStream streamWriter = File.Create(fullPath))
						{
							int size = 2048;
							byte[] data = new byte[2048];
							while (true)
							{
								size = s.Read(data, 0, data.Length);
								if (size > 0)
									streamWriter.Write(data, 0, size);
								else
									break;
							}
						}
					}
				}
			}
		}
	}
}
