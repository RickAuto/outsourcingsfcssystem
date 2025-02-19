using System;
using System.Net;
using System.IO;
using System.Text;

public class FtpClient
{
    private string ftpServer;
    private string ftpUser;
    private string ftpPassword;

    public FtpClient(string server, string user, string password)
    {
        ftpServer = server;
        ftpUser = user;
        ftpPassword = password;
    }

    public void Upload(string localFilePath)
    {
        // 创建FtpWebRequest对象
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create($"ftp://{ftpServer}/{Path.GetFileName(localFilePath)}");
        request.Method = WebRequestMethods.Ftp.UploadFile;
        request.Credentials = new NetworkCredential(ftpUser, ftpPassword);

        // Convert the file content to a byte array.
        byte[] fileContents = File.ReadAllBytes(localFilePath);

        request.ContentLength = fileContents.Length;

        // Buffer for reading data
        byte[] buffer = new byte[2048];

        // Stream to which the file to be upload is written
        Stream requestStream = request.GetRequestStream();

        // Write Buffer to the File Stream
        requestStream.Write(fileContents, 0, fileContents.Length);

        // Close the file stream
        requestStream.Close();

        FtpWebResponse response = (FtpWebResponse)request.GetResponse();

        Console.WriteLine("Upload Complete, status {0}", response.StatusDescription);

        // Close the response.
        response.Close();
    }
}