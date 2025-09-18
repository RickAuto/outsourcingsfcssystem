using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using MySql.Data.Types;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.IO;
using System.Data;
using System.Threading;

namespace ATSDeploySystem
{
    public class FunctionPublicUse
    {
        /// <summary>
        /// 關閉進程任務
        /// </summary>
        /// <param name="sFileName"></param>
        public static void KillTaskProcess(string sFileName)
        {
            try
            {
                // Get all processes running on the local computer.
                Process[] localAll = Process.GetProcesses();

                //Start: find, list and kll Process  keyword code
                foreach (Process i in localAll)
                {
                    Regex r;
                    Match m;

                    // save the input string
                    string strEscape;

                    strEscape = Regex.Escape(sFileName);

                    r = new Regex(@strEscape,
                        RegexOptions.IgnoreCase | RegexOptions.Compiled);

                    m = r.Match(i.ProcessName.ToString());

                    if (m.Success)
                    {
                        Process[] killProcess = Process.GetProcessesByName(i.ProcessName.ToString());
                        killProcess[0].Kill();
                        m.NextMatch();
                    }
                }
                //End: find, list and kll Process  keyword code
            }
            catch (Exception ex)
            {
                //dbg.WriteLine("KillTaskProcess Exception: " + ex.Message);
            }
        }

        public static string ChangeStringFirstWordToUpper(string InputString)
        {
            string ReturnString = "";
            if (InputString.Length > 1)
                ReturnString = InputString[0].ToString().ToUpper() + InputString.Substring(1, (InputString.Length - 1));
            else
                ReturnString = InputString.ToUpper();
            return ReturnString;
        }


        public static DataTable ArrayToDataTable(object[,] DataSource)
        {
            DataTable dtSource = new DataTable();
            for (int i = 0; i < DataSource.GetLength(1); i++)
            {
                DataColumn dataColums = new DataColumn(i.ToString(), DataSource[0, 0].GetType());
                dtSource.Columns.Add(dataColums);
            }
            for (int i = 0; i < DataSource.GetLength(0); i++)
            {
                DataRow dtrows = dtSource.NewRow();
                for (int j = 0; j < DataSource.GetLength(1); j++)
                {
                    dtrows[j.ToString()] = DataSource[i, j];
                }
                dtSource.Rows.Add(dtrows);
            }
            return dtSource;
        }

        #region 生成本地Log

        /// <summary>
        /// 生成本地Log
        /// </summary>
        /// <param name="sContent">文本内容</param>
        public static void WriteDailyLog(string WarningLogFile, string sContent)
        {
            string Year = DateTime.Now.Year.ToString();
            string Month = DateTime.Now.Month.ToString().PadLeft(2, '0');
            string Day = DateTime.Now.Day.ToString().PadLeft(2, '0');
            if (!Directory.Exists("D:\\SFCSSortingSystem\\ServerDailyReport\\" + Year + "_" + Month))
            {
                Directory.CreateDirectory("D:\\SFCSSortingSystem\\ServerDailyReport\\" + Year + "_" + Month);
            }
            //写入日志UNDO,Exception has not been handle  
            string LogFile = "D:\\SFCSSortingSystem\\ServerDailyReport\\" + Year + "_" + Month + "\\" + WarningLogFile + "_" + Year + "_" + Month + "_" + Day + ".txt";
            if (!File.Exists(LogFile))
            {
                StreamWriter myFile;
                myFile = File.AppendText(LogFile);
                myFile.Close();
            }
            while (true)
            {
                try
                {
                    StreamWriter sr = File.AppendText(LogFile);
                    sr.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "  " + sContent);
                    sr.Close();
                    break;
                }
                catch
                {
                    System.Threading.Thread.Sleep(50);
                    continue;
                }
            }
        }
        #endregion


        #region #. ini Read And Set
        //public string FileName; 
        [DllImport("kernel32")]
        private static extern bool WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, byte[] retVal, int size, string filePath);

        public static void inifile(string AFileName)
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

        public static void WriteIniString(string FileName, string Section, string Ident, string Value)
        {
            if (!WritePrivateProfileString(Section, Ident, Value, FileName))
            {

                throw (new ApplicationException("写Ini文件出错"));
            }
        }

        public static string ReadIniString(string FileName, string Section, string Ident, string def)
        {
            Byte[] Buffer = new Byte[65535];
            int bufLen = GetPrivateProfileString(Section, Ident, def, Buffer, Buffer.GetUpperBound(0), FileName);
            string s = Encoding.GetEncoding(0).GetString(Buffer);
            s = s.Substring(0, bufLen);
            return s.Trim();
        }

        public static string ReadIniString(string FileName, string Section, string Ident)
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

        #endregion

        #region #. 打開Excel讀取數據至二維數組 //OpenExcel(string strFileName)
        /// <summary>
        /// 數據轉二維數組功能函數
        /// </summary>
        /// <param name="strFileName">Excel文檔名</param>
        /// <returns> object[,],返回二維數組</returns>
        public static object[,] OpenExcel(string strFileName, int SheetNo)
        {
            EPPlusExcelHelper epp = new EPPlusExcelHelper(strFileName);
            var sheet = epp.GetSheet(SheetNo);
            var objArray = (object[,])sheet.Cells.Value;
            return objArray;
        }
        #endregion

        /// <summary>
        /// 保存数据至Excel
        /// </summary>
        /// <param name="path"></param>
        /// <param name="SaveDataArray"></param>
        public static void SaveDataArrayToExcel(string path, string[,] SaveDataArray)
        {
            DataTable dt = new DataTable();
            dt.TableName = "Sheet1";
            for (int j = 0; j < SaveDataArray.GetLength(1); j++)
            {
                dt.Columns.Add(SaveDataArray[0, j].ToString());
            }
            for (int i = 1; i < SaveDataArray.GetUpperBound(0) + 1; i++)//填写列名 
            {
                dt.Rows.Add();
                for (int j = 0; j < SaveDataArray.GetLength(1); j++)//填入数据 
                {
                    dt.Rows[i - 1][j] = SaveDataArray[i, j].ToString();
                }
            }
            EPPlusExcelHelper epp = new EPPlusExcelHelper(path);
            epp.GetOrAddSheet("Sheet1");
            epp.AppendSheetToWorkBook(dt);
            epp.Save();
            epp.Dispose();
        }

    }
}
