using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ATSDeploySystemAPI
{
    public class AtsTestDetailsDto
    {
        public otherscompanyatstestdetails AtsTestDetailsInfo { get; set; }

        public otherscompany_repair_record RepairRecordInfo { get; set; }

        public otherscompanyspctestheader SpcTestHeaderInfo { get; set; }

        public List<otherscompanyspctestdetail> SpcTestDetailList { get; set; }
    }
}