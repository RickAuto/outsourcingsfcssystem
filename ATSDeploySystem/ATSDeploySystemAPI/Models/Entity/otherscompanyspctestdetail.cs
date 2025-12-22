using System;
using System.Linq;
using System.Text;

namespace ATSDeploySystemAPI
{
	///<summary>
	///
	///</summary>
	public partial class otherscompanyspctestdetail
	{
		public otherscompanyspctestdetail()
		{


		}
		/// <summary>
		/// Desc:
		/// Default:0
		/// Nullable:True
		/// </summary>           
		public long? HeaderId { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string Unit { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string TestItem { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public float? TestValue { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public float? Upper { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public float? Lower { get; set; }

		/// <summary>
		/// Desc:Y 測試通過  N不通過
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string TestResult { get; set; }

		/// <summary>
		/// Desc:
		/// Default:
		/// Nullable:True
		/// </summary>           
		public string ProdSsn { get; set; }

	}
}
