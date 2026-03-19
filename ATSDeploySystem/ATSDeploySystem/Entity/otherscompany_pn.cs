using System;
using System.Linq;
using System.Text;

namespace ATSDeploySystem
{
    ///<summary>
    ///料號設定基礎表
    ///</summary>
    public partial class otherscompany_pn
    {
           public otherscompany_pn(){


           }
           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
           public long Id {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
           public string PN {get;set;}

           /// <summary>
           /// Desc:是否自動上傳
           /// Default:b'0'
           /// Nullable:False
           /// </summary>           
           public bool IsAutoUpload {get;set;}

           /// <summary>
           /// Desc:列印是否帶有PO
           /// Default:b'0'
           /// Nullable:False
           /// </summary>           
           public bool IsPo {get;set;}

           /// <summary>
           /// Desc:包裝方式
           /// Default:Default
           /// Nullable:False
           /// </summary>           
           public string PackingType {get;set;}

           /// <summary>
           /// Desc:是否外購料號
           /// Default:b'0'
           /// Nullable:False
           /// </summary>           
           public bool IsWg {get;set;}

    }
}
