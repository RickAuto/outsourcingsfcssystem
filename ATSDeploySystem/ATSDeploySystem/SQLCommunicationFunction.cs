using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using MySql.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Diagnostics;
using System.IO;

namespace ATSDeploySystem
{
    class SQLCommunicationFunction
    {
        #region 成员属性

        /// <summary>
        /// 服务器名称(IP)
        /// </summary>
        private static string sServerName;
        public static string ServerName
        {
            get { return sServerName; }
            set { sServerName = value; }
        }

        /// <summary>
        /// 数据库名称
        /// </summary>
        private static string sDatabaseName;
        public static string DatabaseName
        {
            get { return sDatabaseName; }
            set { sDatabaseName = value; }
        }

        /// <summary>
        /// 使用者名称
        /// </summary>
        private static string sUserName;
        public static string UserName
        {
            get { return sUserName; }
            set { sUserName = value; }
        }

        /// <summary>
        /// 使用者密码
        /// </summary>
        private static string sPasswrod;
        public static string Password
        {
            get { return sPasswrod; }
            set { sPasswrod = value; }
        }

        #endregion       

        #region 创建 MySqlConnection 对象//BuildQueryConnection()

        /// <summary>
        /// 数据库连接
        /// </summary>
        /// <returns>返回一个有效的数据连接</returns>
        public static MySqlConnection BuildQueryConnection()
        {
            return new MySqlConnection(string.Format("server={0};uid={1};pwd={2};database={3};Charset=utf8;Pooling=true;Max Pool Size=1024;Connect Timeout=5;",
                                    sServerName, sUserName, sPasswrod, sDatabaseName));
        }

        #endregion

        #region 打开/关闭数据库连接

        /// <summary>
        /// 打开数据库连接
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        public static void OpenSqlConn(MySqlConnection sqlConn)
        {
            if (sqlConn.State != ConnectionState.Open)
                sqlConn.Open();
        }

        /// <summary>
        /// 关闭数据库连接
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        public static void CloseSqlConn(MySqlConnection sqlConn)
        {
            if (sqlConn.State != ConnectionState.Closed)
                sqlConn.Close();
        }

        #endregion

        #region 创建 MySqlCommand 对象

        /// <summary>
        /// 创建 MySqlCommand 对象
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="sqlTrans">MySqlTransaction 事务对象</param>
        /// <param name="cmdType">MySqlCommand命令类型(存储过程 或者 MySql语句)</param>
        /// <param name="cmdText">MySqlCommand命令内容(存储过程名称 或 MySql语句内容)</param>
        /// <param name="list">命令参数</param>
        /// <returns>返回 MySqlCommand 对象</returns>
        public static MySqlCommand BuildQueryCommand(MySqlConnection sqlConn, MySqlTransaction sqlTrans, CommandType cmdType, string cmdText, List<MySqlParameter> list)
        {
            MySqlCommand _sqlCmd = new MySqlCommand();

            //判断数据库连接状态
            if (sqlConn.State != ConnectionState.Open)
                sqlConn.Open();

            _sqlCmd.Connection = sqlConn;
            _sqlCmd.CommandType = cmdType;
            _sqlCmd.CommandText = cmdText;

            //判断是否需要事务处理
            if (sqlTrans != null)
                _sqlCmd.Transaction = sqlTrans;
            //判断是否含有参数列表
            if (list != null)
            {
                foreach (MySqlParameter param in list)
                {
                    _sqlCmd.Parameters.Add(param);
                }
            }
            return _sqlCmd;
        }

        #endregion       

        #region ExecuteReader方法

        /// <summary>
        /// 执行 MySqlCommand 命令,MySqlDataReader对象
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdType">MySqlCommand命令类型(存储过程 或者 MySql语句)</param>
        /// <param name="cmdText">MySqlCommand命令内容(存储过程名称 或 MySql语句内容)</param>
        /// <param name="list">命令参数</param>
        /// <returns>返回MySqlDataReader对象</returns>
        public static MySqlDataReader ExcuteReader(MySqlConnection sqlConn, CommandType cmdType, string cmdText, List<MySqlParameter> list)
        {
            using (MySqlCommand _sqlCmd = BuildQueryCommand(sqlConn, null, cmdType, cmdText, list))
            {
                MySqlDataReader _sqlReader = _sqlCmd.ExecuteReader();
                _sqlCmd.Parameters.Clear();
                return _sqlReader;
            }
        }

        /// <summary>
        /// 执行存储过程 MySqlCommand 命令,MySqlDataReader对象
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="procName">存储过程名称</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回MySqlDataReader对象</returns>
        public static MySqlDataReader ExcuteReaderProcedure(MySqlConnection sqlConn, string procName, List<MySqlParameter> list)
        {
            return ExcuteReader(sqlConn, CommandType.StoredProcedure, procName, GetProcParas(sqlConn, procName, list));
        }

        /// <summary>
        /// 执行MySql文本 MySqlCommand 命令,MySqlDataReader对象
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdText">MySql语句内容</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回MySqlDataReader对象</returns>
        public static MySqlDataReader ExcuteReaderText(MySqlConnection sqlConn, string cmdText, List<MySqlParameter> list)
        {
            return ExcuteReader(sqlConn, CommandType.Text, cmdText, list);
        }

        #endregion        

        #region ExecteNonQuery方法

        /// <summary>
        /// 执行无返回值的 MySqlCommand (Insert/Update/Delete)命令
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="sqlTrans">MySqlTransaction 事务对象</param>
        /// <param name="cmdText">SqlCommand命令内容(存储过程名称或者MySql语句内容)</param>
        /// <param name="cmdType">SqlCommand命令类型(存储过程或者MySql语句)</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回受影响的行数</returns>
        public static int ExecteNonQuery(MySqlConnection sqlConn, MySqlTransaction sqlTrans, string cmdText, CommandType cmdType, List<MySqlParameter> list)
        {
            MySqlCommand _sqlCmd = BuildQueryCommand(sqlConn, sqlTrans, cmdType, cmdText, list);

            int val = _sqlCmd.ExecuteNonQuery();
            //清空SqlCommand中的参数列表
            _sqlCmd.Parameters.Clear();
            return val;
        }

        /// <summary>
        /// 执行存储过程的 MySqlCommand (Insert/Update/Delete)命令
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="sqlTrans">MySqlTransaction 事务对象</param>
        /// <param name="procName">存储过程名称</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回受影响的行数</returns>
        public static int ExecteNonQueryProcedure(MySqlConnection sqlConn, MySqlTransaction sqlTrans, string procName, List<MySqlParameter> list)
        {
            return ExecteNonQuery(sqlConn, sqlTrans, procName, CommandType.StoredProcedure, GetProcParas(sqlConn, procName, list));
        }

        /// <summary>
        /// 执行Mysql文本的 MySqlCommand (Insert/Update/Delete)命令
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="sqlTrans">MySqlTransaction 事务对象</param>
        /// <param name="cmdText">MySql语句</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回受影响行数</returns>
        public static int ExecteNonQueryText(MySqlConnection sqlConn, MySqlTransaction sqlTrans, string cmdText, List<MySqlParameter> list)
        {
            return ExecteNonQuery(sqlConn, sqlTrans, cmdText, CommandType.Text, list);
        }

        #endregion

        #region ExecuteScalar方法

        /// <summary>
        /// 执行MySqlCommand (Select)命令
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdText">SqlCommand命令内容(存储过程名称或者MySql语句内容)</param>
        /// <param name="cmdType">SqlCommand命令类型(存储过程或者MySql语句)</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回第一行第一列内容</returns>
        public static object ExecuteScalar(MySqlConnection sqlConn, string cmdText, CommandType cmdType, List<MySqlParameter> list)
        {
            MySqlCommand _sqlCmd = BuildQueryCommand(sqlConn, null, cmdType, cmdText, list);

            object val = _sqlCmd.ExecuteScalar();
            _sqlCmd.Parameters.Clear();
            return val;
        }

        /// <summary>
        /// 执行存储过程的 MySqlCommand (Select)命令
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="procName">存储过程名称</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回第一行第一列内容</returns>
        public static object ExecuteScalarProcedure(MySqlConnection sqlConn, string procName, List<MySqlParameter> list)
        {
            return ExecuteScalar(sqlConn, procName, CommandType.StoredProcedure, GetProcParas(sqlConn, procName, list));
        }

        /// <summary>
        /// 执行MySql文本的 MySqlCommand (Select)命令
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdText">MySql语句</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回第一行第一列内容</returns>
        public static object ExecuteScalarText(MySqlConnection sqlConn, string cmdText, List<MySqlParameter> list)
        {
            return ExecuteScalar(sqlConn, cmdText, CommandType.Text, list);
        }

        #endregion

        #region 获取存储过程的参数

        /// <summary>
        /// 获取存储过程的参数
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="ProcName">存储过程名称</param>
        /// <param name="list">参数列表</param>
        public static List<MySqlParameter> GetProcParas(MySqlConnection sqlConn, string ProcName, List<MySqlParameter> list)
        {
            string strSQL = string.Format("select * from INFORMATION_SCHEMA.PARAMETERS where SPECIFIC_NAME='{0}' order by ORDINAL_POSITION", ProcName);

            List<MySqlParameter> listPara = new List<MySqlParameter>();

            using (MySqlDataReader sqlReader = ExcuteReader(sqlConn, CommandType.Text, strSQL, null))
            {
                int iCount = 0;
                while (sqlReader.Read())
                {
                    MySqlParameter _SqlPara = new MySqlParameter();
                    _SqlPara.ParameterName = sqlReader["PARAMETER_NAME"].ToString();
                    _SqlPara.Direction = (sqlReader["PARAMETER_MODE"].ToString() == "IN") ? ParameterDirection.Input : ParameterDirection.Output;

                    switch (sqlReader["DATA_TYPE"].ToString())
                    {
                        case "int":
                            if (_SqlPara.Direction == ParameterDirection.Input)
                            {
                                _SqlPara.Value = list[iCount].Value;
                            }
                            _SqlPara.MySqlDbType = MySqlDbType.Int32;

                            break;
                        case "varchar":
                            if (_SqlPara.Direction == ParameterDirection.Input)
                            {
                                _SqlPara.Value = list[iCount].Value;
                            }
                            _SqlPara.MySqlDbType = MySqlDbType.VarChar;

                            break;
                        case "float":
                            if (_SqlPara.Direction == ParameterDirection.Input)
                            {
                                _SqlPara.Value = list[iCount].Value;
                            }
                            _SqlPara.MySqlDbType = MySqlDbType.Float;

                            break;
                        default: break;
                    }
                    //sqlCmd.Parameters.Add(_SqlPara);                    
                    listPara.Add(_SqlPara);
                    iCount++;
                }
            }
            return listPara;

        }

        #endregion

        #region 执行带返回参数的存储过程

        /// <summary>
        /// 执行存储过程,返回存储过程定义的返回值
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="procName">存储过程名称</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回存储过程中定义的返回值列表</returns>
        public static List<object> ExecteProcedureOutput(MySqlConnection sqlConn, string procName, List<MySqlParameter> list)
        {
            List<object> obj = new List<object>();

            MySqlCommand _sqlCmd = BuildQueryCommand(sqlConn, null, CommandType.StoredProcedure, procName, GetProcParas(sqlConn, procName, list));

            try
            {
                _sqlCmd.ExecuteNonQuery();
                for (int i = 0; i < list.Count; i++)
                {
                    obj.Add(_sqlCmd.Parameters[i].Value);
                }
            }
            catch
            {
                throw new Exception("There is something wrong with database;");
            }

            return obj;
        }

        #endregion

        #region GetTable方法

        /// <summary>
        /// 执行 MySqlCommand 命令,返回数据表集
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdText">SqlCommand命令内容(存储过程名称或者MySql语句内容)</param>
        /// <param name="cmdType">SqlCommand命令类型(存储过程或者MySql语句)</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回结果数据表集</returns>
        public static DataTableCollection GetTables(MySqlConnection sqlConn, string cmdText, CommandType cmdType, List<MySqlParameter> list)
        {
            DataSet ds = GetDataSet(sqlConn, cmdText, cmdType, list);
            DataTableCollection dtCollection = ds.Tables;
            return dtCollection;
        }

        /// <summary>
        /// 执行存储过程 MySqlCommand 命令,返回数据表集
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="procName">存储过程名称</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回结果数据表集</returns>
        public static DataTableCollection GetTablesProcedure(MySqlConnection sqlConn, string procName, List<MySqlParameter> list)
        {
            return GetTables(sqlConn, procName, CommandType.StoredProcedure, GetProcParas(sqlConn, procName, list));
        }

        /// <summary>
        /// 执行MySql文本 MySqlCommand 命令,返回数据表集
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdText">MySql语句</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回结果数据表集</returns>
        public static DataTableCollection GetTablesText(MySqlConnection sqlConn, string cmdText, List<MySqlParameter> list)
        {
            return GetTables(sqlConn, cmdText, CommandType.Text, list);
        }

        #endregion

        #region GetDataSet方法

        /// <summary>
        /// 执行 MySqlCommand 命令,返回DataSet对象
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdText">SqlCommand命令内容(存储过程名称或者MySql语句内容)</param>
        /// <param name="cmdType">SqlCommand命令类型(存储过程或者MySql语句)</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回DataSet对象</returns>
        public static DataSet GetDataSet(MySqlConnection sqlConn, string cmdText, CommandType cmdType, List<MySqlParameter> list)
        {
            try
            {
                DataSet ds = new DataSet();
                MySqlCommand _sqlCmd = BuildQueryCommand(sqlConn, null, cmdType, cmdText, list);

                MySqlDataAdapter _sqlAdapter = new MySqlDataAdapter();
                _sqlAdapter.SelectCommand = _sqlCmd;
                _sqlAdapter.Fill(ds);

                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 执行存储过程 MySqlCommand 命令,返回DataSet对象
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="proName">存储过程名称</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回DataSet对象</returns>
        public static DataSet GetDataSetProcedure(MySqlConnection sqlConn, string proName, List<MySqlParameter> list)
        {
            return GetDataSet(sqlConn, proName, CommandType.StoredProcedure, GetProcParas(sqlConn, proName, list));
        }

        /// <summary>
        /// 执行MySql文本 MySqlCommand 命令,返回DataSet对象
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdText">MySql语句</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回DataSet对象</returns>
        public static DataSet GetDataSetText(MySqlConnection sqlConn, string cmdText, List<MySqlParameter> list)
        {
            return GetDataSet(sqlConn, cmdText, CommandType.Text, list);
        }

        #endregion

        #region #. GetOneData//GetData(MySqlConnection SQLCheckTableExit, string ColumnName, string SQLString)

        /// <summary>
        /// 检查数据库中指定表是否存在
        /// </summary>
        /// <param name="SQLCheckTableExit">数据库连接对象</param>
        /// <param name="ColumnName">查询栏位</param>
        /// <param name="SQLString">查询语句</param>
        /// <returns>true:存在,false:不存在</returns>
        public static string GetData(MySqlConnection SQLCheckTableExit, string ColumnName, string SQLString)
        {
            if (SQLCheckTableExit.State != ConnectionState.Open)
                SQLCheckTableExit.Open();
            string CheckResult = "";
            MySqlCommand SQLCheckTableExitCMD = new MySqlCommand(SQLString, SQLCheckTableExit);
            MySqlDataReader SQLCheckTableExitDataReader = SQLCheckTableExitCMD.ExecuteReader();
            SQLCheckTableExitDataReader.Read();
            CheckResult = SQLCheckTableExitDataReader.GetString(ColumnName);

            SQLCheckTableExit.Close();
            SQLCheckTableExit.Dispose();
            SQLCheckTableExitCMD.Cancel();
            SQLCheckTableExitCMD.Dispose();
            SQLCheckTableExitDataReader.Close();
            return CheckResult;
        }
        #endregion

        #region #. 检查数据表是否存在//IsExistsTable(MySqlConnection sqlConn, string sTableName)

        /// <summary>
        /// 检查数据库中指定表是否存在
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="sTableName">表名称</param>
        /// <returns>true:存在,false:不存在</returns>
        public static bool IsExistsTable(MySqlConnection sqlConn, string sTableName)
        {
            if (sqlConn.State != ConnectionState.Open)
                sqlConn.Open();

            DataTable dt = sqlConn.GetSchema(SqlClientMetaDataCollectionNames.Tables, new string[] { null, null, null, "BASE TABLE" });
            DataRow[] drs = dt.Select(string.Format("TABLE_NAME='{0}'", sTableName));
            if (drs.Length > 0) return true;
            else return false;
        }

        #endregion

        #region #. GetTable方法//GetTables(MySqlConnection sqlConn, string cmdText)

        /// <summary>
        /// 执行 MySqlCommand 命令,返回数据表集
        /// </summary>
        /// <param name="sqlConn">数据库连接对象</param>
        /// <param name="cmdText">SqlCommand命令内容(存储过程名称或者MySql语句内容)</param>
        /// <param name="cmdType">SqlCommand命令类型(存储过程或者MySql语句)</param>
        /// <param name="list">参数列表</param>
        /// <returns>返回结果数据表集</returns>
        public static DataTable GetTables(MySqlConnection sqlConn, string cmdText)
        {
            MySqlDataAdapter SQLGetAllActionDataAdapter = new MySqlDataAdapter(cmdText, sqlConn);
            DataTable SQLGetAllActionDataTable = new DataTable();
            SQLGetAllActionDataAdapter.Fill(SQLGetAllActionDataTable);//填充数据到dt 
            return SQLGetAllActionDataTable;
        }
        #endregion

        #region #. DataTable 數據轉二維數組 //DataTableToArray(DataTable InTable)
        /// <summary>
        /// 數據轉二維數組功能函數
        /// </summary>
        /// <param name="InTable">輸入Table</param>
        /// <returns> object[,],返回二維數組</returns>
        public static object[,] DataTableToArray(DataTable InTable)
        {
            int RowIndex = InTable.Rows.Count;
            int ColIndex = InTable.Columns.Count;
            object[,] obj1 = new object[RowIndex, ColIndex];
            for (int i = 0; i < RowIndex; i++)
            {
                DataRow dr = InTable.Rows[i];
                for (int j = 0; j < ColIndex; j++)
                {
                    obj1[i, j] = dr[j].ToString();
                }
            }
            return obj1;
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
        #endregion
        public static bool CheckTableExit(string SerachString)//判断表格数据是否存在，如果存在提示是否覆盖。
        {
            bool CheckResult = false; ;
            MySqlConnection SQLCheckTableExit = BuildQueryConnection();
            if (SQLCheckTableExit.State != ConnectionState.Open)
                SQLCheckTableExit.Open();
            MySqlCommand SQLCheckTableExitCMD = new MySqlCommand(SerachString, SQLCheckTableExit);
            MySqlDataReader SQLCheckTableExitDataReader = SQLCheckTableExitCMD.ExecuteReader();
            SQLCheckTableExitDataReader.Read();
            double CheckResultCount = SQLCheckTableExitDataReader.GetDouble("count");
            SQLCheckTableExitCMD.Dispose();
            SQLCheckTableExitCMD.Cancel();
            SQLCheckTableExitDataReader.Close();
            CloseSqlConn(SQLCheckTableExit);
            if (CheckResultCount >= 1)
            {
                CheckResult = true;
            }
            else
            {
                CheckResult = false;
            }

            return CheckResult;
        }

        public static double GetDataListCount(string SerachString)//判断表格数据是否存在，如果存在提示是否覆盖。
        {
            double CheckResult = 0;
            MySqlConnection SQLCheckTableExit = BuildQueryConnection();
            if (SQLCheckTableExit.State != ConnectionState.Open)
                SQLCheckTableExit.Open();
            MySqlCommand SQLCheckTableExitCMD = new MySqlCommand(SerachString, SQLCheckTableExit);
            MySqlDataReader SQLCheckTableExitDataReader = SQLCheckTableExitCMD.ExecuteReader();
            SQLCheckTableExitDataReader.Read();
            CheckResult = SQLCheckTableExitDataReader.GetDouble("count");
            SQLCheckTableExitCMD.Dispose();
            SQLCheckTableExitCMD.Cancel();
            SQLCheckTableExitDataReader.Close();
            CloseSqlConn(SQLCheckTableExit);
            return CheckResult;
        }

        /// <summary>
        /// 检查数据库中指定數據是否存在
        /// </summary>
        /// <param name="SQLCheckTableExit">数据库连接对象</param>
        /// <param name="SearchTable">表名称</param>   
        /// <param name="ColumnName">查询栏位</param>
        /// <param name="SerachData">查询数据</param>
        /// <returns>true:存在,false:不存在</returns>
        public static bool CheckTableExit(string SearchTable, string ColumnName, string SerachData)//判断表格数据是否存在，如果存在提示是否覆盖。
        {
            MySqlConnection SQLCheckTableExit = BuildQueryConnection();
            if (SQLCheckTableExit.State != ConnectionState.Open)
                SQLCheckTableExit.Open();
            bool CheckResult = false;
            string SQLCheckTableExitString = string.Format("select count(1) as count from {0} where {1}='{2}'", SearchTable, ColumnName, SerachData);
            MySqlCommand SQLCheckTableExitCMD = new MySqlCommand(SQLCheckTableExitString, SQLCheckTableExit);
            MySqlDataReader SQLCheckTableExitDataReader = SQLCheckTableExitCMD.ExecuteReader();
            SQLCheckTableExitDataReader.Read();
            if (SQLCheckTableExitDataReader.GetDouble("count") >= 1)
                CheckResult = true;
            else
                CheckResult = false;
            SQLCheckTableExit.Dispose();
            SQLCheckTableExit.Close();
            SQLCheckTableExitCMD.Dispose();
            SQLCheckTableExitCMD.Cancel();
            SQLCheckTableExitDataReader.Close();
            return CheckResult;
        }


    }
}
