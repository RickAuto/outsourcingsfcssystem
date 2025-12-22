
using SqlSugar;
using System.Configuration;

namespace ATSDeploySystemAPI
{
    public class SugarDao
    {

		public static string OthersCompanyAtsDeploy
        {
			get
			{
				string reval = "server=localhost;database=OthersCompanyAtsDeploy;userid=root;password=$17tybcR07o3;Charset=utf8;Pooling=true;Max Pool Size=4096;Connect Timeout=5;";
				return reval;
			}
		}


		public static SqlSugarClient GetMsSqlInstance(string Env)
        {
            return new SqlSugarClient(new ConnectionConfig()
            {
                ConnectionString = Env,
                DbType = SqlSugar.DbType.SqlServer,//数据库类型
                IsAutoCloseConnection = true //不设成true要手动close
            });
        }

        public static SqlSugarClient GetMySqlInstance(string Env)
        {
            return new SqlSugarClient(new ConnectionConfig()
            {
                ConnectionString = Env,
                DbType = SqlSugar.DbType.MySql,//数据库类型
                IsAutoCloseConnection = true //不设成true要手动close
            });
        }

        public static SqlSugarClient GetOracleInstance(string Env)
        {
            return new SqlSugarClient(new ConnectionConfig()
            {
                ConnectionString = Env,
                DbType = SqlSugar.DbType.Oracle,//数据库类型
                IsAutoCloseConnection = true //不设成true要手动close
            });
        }
    }
}