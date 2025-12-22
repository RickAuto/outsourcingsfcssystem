using System;
using System.Linq;
using System.Text;

namespace ATSDeploySystemAPI
{
    ///<summary>
    ///
    ///</summary>
    public partial class otherscompanycartonidtracking
    {
		public otherscompanycartonidtracking()
		{


		}
		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:False
		/// </summary>           
		public long No { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string CartonID { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string Model { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string PN { get; set; }

		/// <summary>
		/// Desc:
		/// Default:0
		/// Nullable:True
		/// </summary>           
		public int? FullQty { get; set; }

		/// <summary>
		/// Desc:
		/// Default:0
		/// Nullable:True
		/// </summary>           
		public int? InQty { get; set; }

		/// <summary>
		/// Desc:
		/// Default:0
		/// Nullable:True
		/// </summary>           
		public int? FullBoxQty { get; set; }

		/// <summary>
		/// Desc:
		/// Default:0
		/// Nullable:True
		/// </summary>           
		public int? InBoxQty { get; set; }

		/// <summary>
		/// Desc:
		/// Default:0
		/// Nullable:True
		/// </summary>           
		public int? SN1Checked { get; set; }

		/// <summary>
		/// Desc:
		/// Default:0
		/// Nullable:True
		/// </summary>           
		public int? SN2Checked { get; set; }

		/// <summary>
		/// Desc:
		/// Default:b'0'
		/// Nullable:False
		/// </summary>           
		public bool IsSync { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string OutCompany { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string Mo { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string UseIp { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public DateTime? CreateDate { get; set; }

		public bool IsClosed { get; set; }

	}
}
