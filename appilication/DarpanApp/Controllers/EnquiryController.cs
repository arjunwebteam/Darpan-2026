using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DarpanApp.Controllers
{
    [Models.SessionClass.SessionExpireFilter]
    public class EnquiryController : Controller
    {
        BLL.Enquiry _enquiry = new BLL.Enquiry();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Enquiries(string Country = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsActive = "", int PageNo = 1, int Items = 10)
        {
            List<Entities.Enquires> lstEnquires = new List<Entities.Enquires>();
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            int Total = 0;
            
            try
            {
                lstEnquires = _enquiry.GetEnquiryList(Country, Search, Sort, StartDate, EndDate, IsActive, PageNo, Items, ref Total);
            }
            catch
            {
                Total = -1;
            }

            ViewBag.lstEnquires = lstEnquires;
            
            ViewBag.PageNo = PageNo;
            ViewBag.Items = Items;
            ViewBag.Total = Total;
            ViewBag.sortcolumn = SortColumn;
            ViewBag.sortorder = SortOrder;
            return View();
        }

        [HttpPost]
        public ActionResult EnquiryView(Int64 EnquiryId)
        {
            string str = "";
            try
            {
                int status = 0;
                Entities.Enquires objEnquires = new Entities.Enquires();
                objEnquires = _enquiry.GetEnquiryById(EnquiryId, ref status);                

                if (objEnquires != null && status != -1)
                {
                    return Json(new { ok = true, data = objEnquires });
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
        public ActionResult EnquiryStatus(Int64 EnquiryId)
        {
            string str = "";
            bool _bool = true;
            try
            {
                Int64 status = _enquiry.UpdateEnquiryStatus(EnquiryId);
                switch (status)
                {
                    case 1:
                        str = "<div class=\"success closable\">Updated enquiry status successfully.</div>";
                        _bool = true;
                        break;
                    case -1:
                        str = "<div class=\"error-alert closable\">Failed updating enquiry status.</div>";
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
        public JsonResult EnquiryDelete(Int64 EnquiryId)
        {
            string str = "";
            bool _bool = true;
            try
            {
                Int64 status = _enquiry.DeleteEnquiry(EnquiryId);
                switch (status)
                {
                    case 1:
                        str = "<div class=\"success closable\">Successfully deleted enquiry record.</div>";
                        _bool = true;
                        break;
                    case -1:
                        str = "<div class=\"error-alert closable\">Failed deleting enquiry record</div>";
                        _bool = false;
                        break;
                    default:
                        str = "<div class=\"error-alert closable\">Failed deleting enquiry record</div>";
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

        public void ExportEnquiry(string City = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsProcessed = "")
        {
            int status = 0;
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            DataTable dtUni = _enquiry.EnquiresExport(City, Search, Sort, StartDate, EndDate, IsProcessed, ref status);
            MemoryStream stream = BLL.CSVUtility.GetCSV(dtUni);

            var filename = "CSV-Enquiry-Export-"+DateTime.Now.ToString("dd-MM-yyyy")+".csv";
            var contenttype = "text/csv";
            Response.Clear();
            Response.ContentType = contenttype;
            Response.AddHeader("content-disposition", "attachment;filename=" + filename);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(stream.ToArray());
            Response.End();
        }


        #region ArchitectEnquiries

        public ActionResult ArchitectIndex(string EType = "")
        {
            ViewBag.EType = EType;
            return View();
        }

        public ActionResult ArchitectEnquiries(string Country = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsActive = "", string EType="", int PageNo = 1, int Items = 10)
        {
            List<Entities.Enquires> lstEnquires = new List<Entities.Enquires>();
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            int Total = 0;

            try
            {
                lstEnquires = _enquiry.GetArchitectsEnquiresGetListByVariable(Country, Search, Sort, StartDate, EndDate, IsActive, EType, PageNo, Items, ref Total);
            }
            catch
            {
                Total = -1;
            }

            ViewBag.lstEnquires = lstEnquires;

            ViewBag.PageNo = PageNo;
            ViewBag.Items = Items;
            ViewBag.Total = Total;
            ViewBag.sortcolumn = SortColumn;
            ViewBag.sortorder = SortOrder;
            ViewBag.EType = EType;
            return View();
        }

        //public void ArchitectExportEnquiry(string City = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsProcessed = "", string EType = "")
        //{
        //    int status = 0;
        //    string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
        //    DataTable dtUni = _enquiry.ArchitectEnquiresExport(City, Search, Sort, StartDate, EndDate, IsProcessed, EType, ref status);
        //    MemoryStream stream = BLL.CSVUtility.GetCSV(dtUni);

        //    var filename = "CSV-Enquiry-Export-" + DateTime.Now.ToString("dd-MM-yyyy") + ".csv";
        //    var contenttype = "text/csv";
        //    Response.Clear();
        //    Response.ContentType = contenttype;
        //    Response.AddHeader("content-disposition", "attachment;filename=" + filename);
        //    Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //    Response.BinaryWrite(stream.ToArray());
        //    Response.End();
        //}

        public void ArchitectExportEnquiry(string City = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsProcessed = "", string EType = "")
        {
            try
            {
                int status = 0;
                string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
                DataTable dtUni = _enquiry.ArchitectEnquiresExport(City, Search, Sort, StartDate, EndDate, IsProcessed, EType, ref status);
                //MemoryStream stream = BLL.Common.CSVUtility.GetCSV(dtUni);

                //var filename = "XLSX-Enquiries-Export-" + DateTime.UtcNow.ToString("dd-MM-yyyy") + ".xlsx";
                //var contenttype = "text/csv";
                //Response.Clear();
                //Response.ContentType = contenttype;
                //Response.AddHeader("content-disposition", "attachment;filename=" + filename);
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                //Response.BinaryWrite(stream.ToArray());
                //Response.End();
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dtUni, "Enquiry-Export");

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=Enquiry-Export-" + DateTime.UtcNow.ToString("dd-MM-yyyy") + ".xlsx");
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["message"] = "<div class=\"alert alert-danger alert-dismissable\">" + ex.Message + ".</div>";
            }
        }

        #endregion

        #region Direct_Canpaign

        public ActionResult DirectCampaignIndex(string EType = "Direct Campaign")
        {
            ViewBag.EType = EType;
            return View();
        }

        public ActionResult DirectCampaignEnquiries(string Country = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsActive = "", string EType = "Direct Campaign", int PageNo = 1, int Items = 10)
        {
            List<Entities.Enquires> lstEnquires = new List<Entities.Enquires>();
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            int Total = 0;

            try
            {
                lstEnquires = _enquiry.GetArchitectsEnquiresGetListByVariable(Country, Search, Sort, StartDate, EndDate, IsActive, EType, PageNo, Items, ref Total);
            }
            catch
            {
                Total = -1;
            }

            ViewBag.lstEnquires = lstEnquires;

            ViewBag.PageNo = PageNo;
            ViewBag.Items = Items;
            ViewBag.Total = Total;
            ViewBag.sortcolumn = SortColumn;
            ViewBag.sortorder = SortOrder;
            ViewBag.EType = EType;
            return View();
        }

        public void DirectCampaignExportEnquiry(string City = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsProcessed = "", string EType = "Direct Campaign")
        {
            int status = 0;
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            DataTable dtUni = _enquiry.ArchitectEnquiresExport(City, Search, Sort, StartDate, EndDate, IsProcessed, EType, ref status);
            MemoryStream stream = BLL.CSVUtility.GetCSV(dtUni);

            var filename = "CSV-Enquiry-Export-" + DateTime.Now.ToString("dd-MM-yyyy") + ".csv";
            var contenttype = "text/csv";
            Response.Clear();
            Response.ContentType = contenttype;
            Response.AddHeader("content-disposition", "attachment;filename=" + filename);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(stream.ToArray());
            Response.End();
        }

        #endregion

        #region Prebook

        public ActionResult PreBookIndex(string EType = "Prebook")
        {
            ViewBag.EType = EType;
            return View();
        }

        public ActionResult PreBookEnquiries(string Country = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsActive = "", string EType = "Prebook", int PageNo = 1, int Items = 10)
        {
            List<Entities.Enquires> lstEnquires = new List<Entities.Enquires>();
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            int Total = 0;

            try
            {
                lstEnquires = _enquiry.PrebookGetEnquiryList(Country, Search, Sort, StartDate, EndDate, IsActive, EType, PageNo, Items, ref Total);
            }
            catch
            {
                Total = -1;
            }

            ViewBag.lstEnquires = lstEnquires;

            ViewBag.PageNo = PageNo;
            ViewBag.Items = Items;
            ViewBag.Total = Total;
            ViewBag.sortcolumn = SortColumn;
            ViewBag.sortorder = SortOrder;
            ViewBag.EType = EType;
            return View();
        }

     
        public void PreBookExportEnquiry(string City = "", string Search = "", string SortColumn = "", string SortOrder = "", string StartDate = "", string EndDate = "", string IsProcessed = "", string EType = "")
        {
            try
            {
                int status = 0;
                string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
                DataTable dtUni = _enquiry.PrebookEnquiresExport(City, Search, Sort, StartDate, EndDate, IsProcessed, EType, ref status);

                if (EType == "Curtain Fabrics Offer")
                {
                    EType = "curtain";
                }
               
                //MemoryStream stream = BLL.Common.CSVUtility.GetCSV(dtUni);

                //var filename = "XLSX-Enquiries-Export-" + DateTime.UtcNow.ToString("dd-MM-yyyy") + ".xlsx";
                //var contenttype = "text/csv";
                //Response.Clear();
                //Response.ContentType = contenttype;
                //Response.AddHeader("content-disposition", "attachment;filename=" + filename);
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                //Response.BinaryWrite(stream.ToArray());
                //Response.End();
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dtUni, "Prebook-Export");

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=" + EType + "- Export-" + DateTime.UtcNow.ToString("dd-MM-yyyy") + ".xlsx");
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["message"] = "<div class=\"alert alert-danger alert-dismissable\">" + ex.Message + ".</div>";
            }
        }

        #endregion
    }
}
