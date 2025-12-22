using System;
using System.Linq;
using System.Text;

namespace ATSDeploySystemAPI
{
    ///<summary>
    ///
    ///</summary>
    public partial class userpermission
    {
        public userpermission()
        {
        }
        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>           
        public long NO { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string ID { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// Desc:
        /// Default:Ab11111111
        /// Nullable:True
        /// </summary>           
        public string PassWd { get; set; }

        /// <summary>
        /// Desc:
        /// Default:Admin
        /// Nullable:True
        /// </summary>           
        public string Permission { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string UserForm { get; set; }
        public string OutCompany { get; set; }

        public bool IsSync { get; set; }
    }
}
