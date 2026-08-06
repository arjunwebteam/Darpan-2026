using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DarpanApp.Controllers
{
    public class CallBackController : Controller
    {
        BLL.CallBack _CallBack = new BLL.CallBack();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult CallBackList(string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsActive = "", int PageNo = 1, int Items = 10)
        {
            List<Entities.CallBack> lstCallBack = new List<Entities.CallBack>();
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            int Total = 0;

            try
            {
                lstCallBack = _CallBack.GetCallBackList(Search, Sort, StartDate, EndDate, IsActive, PageNo, Items, ref Total);
            }
            catch
            {
                Total = -1;
            }

            ViewBag.lstCallBack = lstCallBack;

            ViewBag.PageNo = PageNo;
            ViewBag.Items = Items;
            ViewBag.Total = Total;

            ViewBag.sortcolumn = SortColumn;
            ViewBag.sortorder = SortOrder;
            return View();
        }

        [HttpPost]
        public ActionResult CallBackView(Int64 CallBackId)
        {
            string str = "";
            try
            {
                int status = 0;
                Entities.CallBack objCallBack = new Entities.CallBack();
                objCallBack = _CallBack.GetCallBackById(CallBackId, ref status);
                if (objCallBack != null && status != -1)
                {
                    return Json(new { ok = true, data = objCallBack });
                }
                else
                {
                    str = "<div class=\"error-alert closable\">Failed processing your request.</div>";
                    return Json(new { ok = false, data = str });
                }
            }
            catch (Exception ex)
            {
                str = "<div class=\"error-alert closable\">" + ex.Message + "</div>";
                return Json(new { ok = false, data = str });
            }
        }

        [HttpPost]
        public ActionResult CallBackStatus(Int64 CallBackId)
        {
            string str = "";
            bool _bool = true;
            try
            {
                Int64 status = _CallBack.UpdateCallBackStatus(CallBackId);
                switch (status)
                {
                    case 1:
                        str = "<div class=\"success closable\">Updated status successfully.</div>";
                        _bool = true;
                        break;
                    case -1:
                        str = "<div class=\"error-alert closable\">Failed updating status.</div>";
                        _bool = false;
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                str = "<div class=\"error-alert closable\">" + ex.Message + "</div>";
                _bool = false;
            }
            return Json(new { ok = _bool, data = str });
        }

        [HttpPost]
        public JsonResult CallBackDelete(Int64 CallBackId)
        {
            string str = "";
            bool _bool = true;
            try
            {
                Int64 status = _CallBack.DeleteCallBack(CallBackId);
                switch (status)
                {
                    case 1:
                        str = "<div class=\"success closable\">Successfully deleted record.</div>";
                        _bool = true;
                        break;
                    case -1:
                        str = "<div class=\"error-alert closable\">Failed deleting record</div>";
                        _bool = false;
                        break;
                    default:
                        str = "<div class=\"error-alert closable\">Failed deleting record</div>";
                        _bool = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                str = "<div class=\"error-alert closable\">" + ex.Message + "</div>";
                _bool = false;
            }
            return Json(new { ok = _bool, data = str });
        }

        public void ExportCallBack(string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsProcessed = "")
        {
            int status = 0;
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            DataTable dtUni = _CallBack.CallBackExport(Search, Sort, StartDate, EndDate, IsProcessed, ref status);
            MemoryStream stream = BLL.CSVUtility.GetCSV(dtUni);

            var filename = "CSV-CallBack-Export-" + DateTime.Now.ToString("dd-MM-yyyy") + ".csv";
            var contenttype = "text/csv";
            Response.Clear();
            Response.ContentType = contenttype;
            Response.AddHeader("content-disposition", "attachment;filename=" + filename);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(stream.ToArray());
            Response.End();
        }
    }
}
