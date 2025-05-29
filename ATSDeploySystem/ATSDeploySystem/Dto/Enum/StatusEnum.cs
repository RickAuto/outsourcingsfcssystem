using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATSDeploySystem
{
	public enum StatusEnum
	{
		[Description("維修關閉")]
		Closed,
		[Description("維修開啟")]
		Open,
		[Description("報廢")]
		Scrap,
	}
}
