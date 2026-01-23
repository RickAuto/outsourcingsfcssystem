using System;
using System.Linq;
using System.Text;

namespace ATSDeploySystem
{
    ///<summary>
    ///
    ///</summary>
    public partial class sys_task_todo
    {
           public sys_task_todo(){


           }
           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
          
        public long Id {get;set;}

           /// <summary>
           /// Desc:sql語句
           /// Default:
           /// Nullable:False
           /// </summary>           
           public string SqlText {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
           public string SqlParm {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
           public string Type {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
           public string OutCompany {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
           public string CreateBy {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
           public DateTime CreateTime {get;set;}

        /// <summary>
        /// Desc:
        /// Default:b'0'
        /// Nullable:False
        /// </summary>           
        public bool IsSync { get; set; } = false;
        public long GroupId { get; set; }
    }
}
