using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data;
using System.Collections;
using Renci.SshNet;
using System.Web.Services.Description;


namespace ATSDeploySystem
{
    class sftpHelper
    {
        private SftpClient sftp;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="ip">sftp地址</param>
        /// <param name="user">sftp用户名</param>
        /// <param name="pwd">sftp密码</param>
        /// <param name="port">端口，默认20</param>
        public sftpHelper(string ip, string user, string pwd, string port)
        {
            sftp = new SftpClient(ip, int.Parse(port), user, pwd);
            sftp.ConnectionInfo.Timeout = TimeSpan.FromMinutes(30); // 增加连接超时时间
            sftp.KeepAliveInterval = TimeSpan.FromMinutes(30);
        }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool Connected { get { return sftp.IsConnected; } }

        /// <summary>
        /// 连接SFTP
        /// </summary>
        public bool Connect()
        {
            try
            {
                if (!Connected)
                {
                    sftp.Connect();
                }
                
                sftp.OperationTimeout = TimeSpan.FromMinutes(30);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("连接SFTP失败，原因：{0}", ex.InnerException != null ? ex.InnerException.Message : ex.Message));
            }
        }

        /// <summary>
        /// 断开SFTP
        /// </summary>
        public void Disconnect()
        {
            if (Connected)
            {
                sftp.Disconnect();
            }
        }

        /// <summary>
        /// SFTP存放文件
        /// </summary>
        /// <param name="localPath">本地文件路径</param>
        /// <param name="remotePath">sftp远程地址</param>
        public bool Put(string localPath, string remotePath)
        {
            using (var file = File.OpenRead(localPath))
            {
                if (!Connected)
                {
                    sftp.Connect();
                }
                sftp.OperationTimeout = TimeSpan.FromMinutes(30);
                sftp.UploadFile(file, remotePath);
            }
            return true;
        }

        /// <summary>
        /// SFTP获取文件
        /// </summary>
        /// <param name="remotePath">sftp远程文件地址</param>
        /// <param name="localPath">本地文件存放路径</param>
        public bool Get(string remotePath, string localPath)
        {
            if (!Connected)
            {
                sftp.Connect();
            }
            sftp.OperationTimeout = TimeSpan.FromMinutes(30);
            var byt = sftp.ReadAllBytes(remotePath);
            //创建写入流
            using (var fs = new FileStream(localPath, FileMode.Create))
            {
                var stream = new MemoryStream(byt);
                byte[] bytes = new byte[1024];
                int count = 0;
                int readCount = 0; //从相应流中读取到的文件大小
                while ((count = stream.Read(bytes, 0, bytes.Length)) > 0)
                {
                    //写入文件
                    fs.Write(bytes, 0, count);
                    //清空
                    fs.Flush();
                    readCount += count;
                }
                stream.Close();
                return true;
            }

        }

        /// <summary>
        /// 删除SFTP文件
        /// </summary>
        /// <param name="remoteFile">sftp远程文件地址</param>
        public bool Delete(string remoteFile)
        {
            if (!Connected)
            {
                sftp.Connect();
            }
            sftp.OperationTimeout = TimeSpan.FromMinutes(30);
            sftp.Delete(remoteFile);
            return true;
        }

        /// <summary>
        /// 检查SFTP文件夹是否存在
        /// </summary>
        /// <param name="CheckDirectionExit">检查SFTP文件夹路径</param>
        public bool CheckDirectionExit(string Direction)
        {
            if (!Connected)
            {
                sftp.Connect();
            }
            sftp.OperationTimeout = TimeSpan.FromMinutes(30);
            var flag = sftp.Exists(Direction);
            return flag;

        }


        /// <summary>
        /// 检查SFTP文件是否存在
        /// </summary>
        /// <param name="CheckFileExit">检查文件路径</param>
        public bool CheckFileExit(string SerachFile)
        {
            if (!Connected)
            {
                sftp.Connect();
            }
            sftp.OperationTimeout = TimeSpan.FromMinutes(30);
            var flag = sftp.Exists(SerachFile);
            return flag;
        }





        /// <summary>
        /// 创建SFTP文件夹
        /// </summary>
        /// <param name="CreateDirection">创建SFTP文件夹</param>
        public bool CreateDirection(string Direction)
        {
            if (!Connected)
            {
                sftp.Connect();
            }
            sftp.OperationTimeout = TimeSpan.FromMinutes(30);
            sftp.CreateDirectory(Direction);
            return true;
        }


        /// <summary>
        /// 移动SFTP文件
        /// </summary>
        /// <param name="currentFilename">sftp远程文件地址</param>
        /// <param name="newDirectory">sftp移动至文件地址</param>
        public bool Move(string currentFilename, string newDirectory)
        {
            if (!Connected)
            {
                sftp.Connect();
            }
            sftp.OperationTimeout = TimeSpan.FromMinutes(30);
            sftp.RenameFile(currentFilename, newDirectory);
            return true;
        }

        /// <summary>
        /// 获取SFTP文件列表
        /// </summary>
        /// <param name="remotePath">sftp远程文件目录</param>
        /// <param name="fileType">文件类型</param>
        public ArrayList GetFileList(string remotePath, string fileType)
        {
            if (!Connected)
            {
                sftp.Connect();
            }
            sftp.OperationTimeout = TimeSpan.FromMinutes(30);
            var files = sftp.ListDirectory(remotePath);
            ArrayList list = new ArrayList();
            foreach (var file in files.OrderByDescending(p=>p.LastWriteTime))
            {
                string name = file.Name;
                if (name.Length > (fileType.Length + 1) && fileType == name.Substring(name.Length - fileType.Length))
                {
                    list.Add(name);
                }
            }
            return list;
        }

        /// <summary>
        /// 摧毀連接
        /// </summary>
        public void Dispose()
        {
            sftp.Dispose();
        }
    }
}
