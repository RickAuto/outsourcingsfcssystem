using System;
using System.Linq;
using System.Text;

namespace ATSDeploySystemAPI
{
    ///<summary>
    ///操作日志记录
    ///</summary>
    public partial class sys_oper_log
    {
           public sys_oper_log(){


           }
        /// <summary>
        /// Desc:日志主键
        /// Default:
        /// Nullable:False
        /// </summary>           
        [SqlSugar.SugarColumn(IsIdentity =true,IsPrimaryKey =true)]
        public long operId {get;set;}

           /// <summary>
           /// Desc:模块标题
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string title {get;set;}

           /// <summary>
           /// Desc:业务类型（0其它 1新增 2修改 3删除）
           /// Default:0
           /// Nullable:True
           /// </summary>           
           public int? businessType {get;set;}

           /// <summary>
           /// Desc:方法名称
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string method {get;set;}

           /// <summary>
           /// Desc:请求方式
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string requestMethod {get;set;}

           /// <summary>
           /// Desc:操作类别（0其它 1后台用户 2手机端用户）
           /// Default:0
           /// Nullable:True
           /// </summary>           
           public int? operatorType {get;set;}

           /// <summary>
           /// Desc:操作人员
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string operName {get;set;}

           /// <summary>
           /// Desc:部门名称
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string deptName {get;set;}

           /// <summary>
           /// Desc:请求URL
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string operUrl {get;set;}

           /// <summary>
           /// Desc:主机地址
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string operIP {get;set;}

           /// <summary>
           /// Desc:操作地点
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string operLocation {get;set;}

           /// <summary>
           /// Desc:请求参数
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string operParam {get;set;}

           /// <summary>
           /// Desc:返回参数
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string jsonResult {get;set;}

           /// <summary>
           /// Desc:操作状态（0正常 1异常）
           /// Default:0
           /// Nullable:True
           /// </summary>           
           public int? status {get;set;}

           /// <summary>
           /// Desc:错误消息
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string errorMsg {get;set;}

           /// <summary>
           /// Desc:操作时间
           /// Default:
           /// Nullable:True
           /// </summary>           
           public DateTime? operTime {get;set;}

           /// <summary>
           /// Desc:请求用时
           /// Default:
           /// Nullable:True
           /// </summary>           
           public long? elapsed {get;set;}

    }
}
