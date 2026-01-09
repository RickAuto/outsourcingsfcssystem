using SqlSugar;
using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Web.Http;

namespace ATSDeploySystemAPI.Controllers
{
    public class AtsStationController : ApiController
    {
        [HttpPost]
        [Route("api/check/miss/station")]
        public IHttpActionResult CheckMissStation(CheckDto dto)
        {
            using(var db = SugarDao.GetMySqlInstance(SugarDao.OthersCompanyAtsDeploy)) 
            {
                //檢查SN在系統內是否存在
                var sfcsCount = db.Queryable<otherscompanysfcssorting>().Where(p => p.PPID==dto.Sn).Count();
                if (sfcsCount == 0)
                {
                    return Json(new AjaxResultByEasyUI { success = false, message = "當前測試序號SFCS系統中不存在，請確認！" });
                }
                var atstestdetails = db.Queryable<otherscompanyatstestdetails>().Where(p => p.SN == dto.Sn && p.TestResult== "PASS").OrderByDescending(p => p.TestTime).First();
                if (atstestdetails != null)
                {
                    if(atstestdetails.StationID.ObjToInt()+1!= dto.StationNo)
                    {
                        return Json(new AjaxResultByEasyUI { success = false, message = "流程錯誤，請檢測！" });
                    }
                }

                //檢查維修記錄
                int repairCount = db.Queryable<otherscompany_repair_record>().Where(p => p.Ssn == dto.Sn && p.Status == "Open").Count();
                if (repairCount > 0) 
                {
                    return Json(new AjaxResultByEasyUI { success = false, message = "該SN處於維修中，請先解修後在操作！" });
                }

                int holdCount = db.Queryable<otherscompany_hold_record>().Where(p => p.Sn == dto.Sn && p.Status == "Open").Count();
                if (holdCount > 0)
                {
                    return Json(new AjaxResultByEasyUI { success = false, message = "該SN處於HOLD中，請先解HOLD後在操作！" });
                }
            }
            return Json(new AjaxResultByEasyUI { success = true, message = "流程檢測OK" });
        }

        [HttpPost]
        [Route("api/miss/station/add")]
        //[Log("過站資料",OperEnum.Insert)]
        public IHttpActionResult MissStation(AtsTestDetailsDto dto)
        {
            using (var db = SugarDao.GetMySqlInstance(SugarDao.OthersCompanyAtsDeploy))
            {
                try
                {
                    db.BeginTran();
                    if (dto.AtsTestDetailsInfo == null)
                    {
                        return Json(new AjaxResultByEasyUI { success = false, message = "必須上傳過站信息" });
                    }
                    if (dto.SpcTestHeaderInfo == null)
                    {
                        return Json(new AjaxResultByEasyUI { success = false, message = "必須上傳測試SPC信息" });
                    }
                    if (dto.SpcTestDetailList==null)
                    {
                        return Json(new AjaxResultByEasyUI { success = false, message = "必須上傳測試明細信息" });
                    }
                    //檢查維修記錄
                    dto.AtsTestDetailsInfo.No = SnowFlakeSingle.Instance.NextId();
                    db.Insertable(dto.AtsTestDetailsInfo).ExecuteCommand();

                    dto.SpcTestHeaderInfo.Id= SnowFlakeSingle.Instance.NextId();
                    dto.SpcTestHeaderInfo.OutCompany = dto.AtsTestDetailsInfo.OutCompanyCode;
                    db.Insertable(dto.SpcTestHeaderInfo).ExecuteCommand();
                    dto.SpcTestDetailList.ForEach(p =>
                    {
                        p.HeaderId = dto.SpcTestHeaderInfo.Id;
                        p.ProdSsn = dto.SpcTestHeaderInfo.ProdSsn;
                    });
                    db.Insertable(dto.SpcTestDetailList).ExecuteCommand();
                    if (dto.AtsTestDetailsInfo.TestResult == "NG")
                    {
                        if (dto.RepairRecordInfo == null)
                        {
                            return Json(new AjaxResultByEasyUI { success = false, message = "NG必須上傳維修信息" });
                        }
                        dto.RepairRecordInfo.Id = SnowFlakeSingle.Instance.NextId();
                        dto.RepairRecordInfo.OutCompany = dto.AtsTestDetailsInfo.OutCompanyCode;
                        db.Insertable(dto.RepairRecordInfo).ExecuteCommand();
                    }
                    db.CommitTran();
                }
                catch (Exception ex) 
                {
                    db.RollbackTran();
                    return Json(new AjaxResultByEasyUI { success = false, message = ex.Message });
                }
            }
            return Json(new AjaxResultByEasyUI { success = true });
        }
    }
}
