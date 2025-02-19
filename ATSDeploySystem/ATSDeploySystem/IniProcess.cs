using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Collections;
using System.Collections.Specialized;

namespace ATSDeploySystem
{
    public class IniProcess
    {
        //public string FileName; 
　　　　[DllImport("kernel32")]
　　　　private static extern bool WritePrivateProfileString(string section, string key, string val, string filePath);
　　　　[DllImport("kernel32")]
　　　　private static extern int GetPrivateProfileString(string section, string key, string def, byte[] retVal, int size, string filePath);

        public void inifile(string AFileName)
　　　　{
　　　　　　FileInfo fileInfo = new FileInfo(AFileName);
　　　　　　if ((!fileInfo.Exists))
　　　　　　{ 
　　　　　　　　System.IO.StreamWriter sw = new System.IO.StreamWriter(AFileName, false, System.Text.Encoding.Default);
　　　　　　　　try
　　　　　　　　{
　　　　　　　　　　sw.Write("");
　　　　　　　　　　sw.Close();
　　　　　　　　}
　　　　　　　　catch
　　　　　　　　{
　　　　　　　　　　throw (new ApplicationException("Ini文件不存在"));
　　　　　　　　}
　　　　　　}
　　　　}

　　　　public void WriteString(string FileName, string Section, string Ident, string Value)
　　　　{
　　　　　　if (!WritePrivateProfileString(Section, Ident, Value, FileName))
　　　　　　{
　
　　　　　　　　throw (new ApplicationException("写Ini文件出错"));
　　　　　　}
　　　　}

　　　　public string ReadString(string FileName, string Section, string Ident,string def)
　　　　{
　　　　　　Byte[] Buffer = new Byte[65535];
            int bufLen = GetPrivateProfileString(Section, Ident,def, Buffer, Buffer.GetUpperBound(0), FileName);
　　　　　　string s = Encoding.GetEncoding(0).GetString(Buffer);
　　　　　　s = s.Substring(0, bufLen);
　　　　　　return s.Trim();
　　　　}

        public string ReadString(string FileName, string Section, string Ident)
        {
            Byte[] Buffer = new Byte[65535];
            int bufLen = GetPrivateProfileString(Section, Ident, "", Buffer, Buffer.GetUpperBound(0), FileName);
            string s = Encoding.GetEncoding(0).GetString(Buffer);
            s = s.Substring(0, bufLen);
            return s.Trim();
        }

　　　　public void EraseSection(string FileName, string Section)
　　　　{
　　　　　　if (!WritePrivateProfileString(Section, null, null, FileName))
　　　　　　{
　　　　　　　　throw (new ApplicationException("无法清除Ini文件中的Section"));
　　　　　　}
　　　　}


    }
}
