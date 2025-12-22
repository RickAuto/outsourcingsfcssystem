using System;
using System.Linq;
using System.Text;

namespace ATSDeploySystemAPI
{
    ///<summary>
    ///Hold表
    ///</summary>
    public partial class otherscompany_hold_record
    {
        public otherscompany_hold_record()
        {


        }
        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>           
        public long Id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string Sn { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string Status { get; set; }

        /// <summary>
        /// Desc:Hold原因
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string Reason1 { get; set; }

        /// <summary>
        /// Desc:解Hold原因
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string Reason2 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string CreateBy { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string UpdateBy { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>           
        public string HoldType { get; set; }
        public int ToStation { get; set; }

		public string ToStationName { get; set; }

        /// <summary>
        /// Desc:
        /// Default:b'0'
        /// Nullable:False
        /// </summary>           
        public bool IsSync { get; set; } = false;

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string OutCompany { get; set; }
	}
}
