using System;
using System.Collections.Generic;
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
	}
}
