using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Description;

namespace ATSDeploySystem
{
	public class SafeMonitorBaseBLL
	{
		  /// <summary> 
         /// 采用Socket方式，测试服务器连接 
         /// </summary> 
         /// <param name="host">服务器主机名或IP</param> 
         /// <param name="port">端口号</param> 
         /// <param name="millisecondsTimeout">等待时间：毫秒</param> 
         /// <returns></returns> 
         public static bool TestConnection(string host, int port, int millisecondsTimeout)
         {
             TcpClient client = new TcpClient();
             try
             {
                 var ar = client.BeginConnect(host, port, null, null);
                 ar.AsyncWaitHandle.WaitOne(millisecondsTimeout);
                 return client.Connected;
             }
             catch (Exception e)
             {
                 return false;
             }
             finally
             {
                 client.Close();
             }
         }

        public static void InitConfig()
        {
			string SettingFileLocation = "D:\\SFCSSortingSystemIni\\Setting.ini";
			if (!Directory.Exists("D:\\SFCSSortingSystemIni"))
			{
				Directory.CreateDirectory("D:\\SFCSSortingSystemIni");
			}

			else if (File.Exists(SettingFileLocation))//存在配置档案，说明当前PC之前有设置过服务器相关信息
			{
				SQLCommunicationFunction.ServerName = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerIPAddress", "");
				SQLCommunicationFunction.UserName = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerLoginAccount", "");
				SQLCommunicationFunction.Password = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerLoginPasswd", "");
                Program.CompanyCode = FunctionPublicUse.ReadIniString(SettingFileLocation, "ServerSetting", "ServerCompanyCode", "");
			}
			else
			{
			}
		}
	}
}
