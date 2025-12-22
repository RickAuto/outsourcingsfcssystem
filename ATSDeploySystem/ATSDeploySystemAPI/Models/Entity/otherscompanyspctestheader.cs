using System;
using System.Linq;
using System.Text;

namespace ATSDeploySystemAPI
{
	///<summary>
	///
	///</summary>
	public partial class otherscompanyspctestheader
	{
		public otherscompanyspctestheader()
		{


		}
		/// <summary>
		/// Desc:
		/// Default:0
		/// Nullable:False
		/// </summary>           
		[SqlSugar.SugarColumn(IsPrimaryKey = true)]
		public long Id { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string ProdSsn { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string Station { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string Stage { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string EquipId { get; set; }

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
		public string ErrorCode { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string TrnType { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public DateTime? TrnTime { get; set; }=DateTime.Now;

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string OutCompany { get; set; }

		/// <summary>
		/// Desc:
		/// Default:b'0'
		/// Nullable:False
		/// </summary>           
		public bool IsSync { get; set; } = false;

	}
}
