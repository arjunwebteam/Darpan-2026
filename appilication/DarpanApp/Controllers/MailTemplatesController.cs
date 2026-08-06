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
    public class MailTemplatesController : Controller
    {
        BLL.MailTemplates _mailtemplate = new BLL.MailTemplates();
        public ActionResult Index()
        {
            return View();
        }

        [DarpanApp.Models.SessionClass.SessionExpireFilter]
        public ActionResult AddMailTemplate()
        {
            return View();
        }

        [DarpanApp.Models.SessionClass.SessionExpireFilter]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult AddMailTemplate(Entities.MailTemplates objMailTemplate)
        {
            try
            {

                objMailTemplate.UpdatedBy = HttpContext.User.Identity.Name.ToString();
                Int64 _status = _mailtemplate.InsertMailTemplates(objMailTemplate);
                if (_status == 1)
                {
                    TempData["message"] = "<div class=\"alert alert-success alert-dismissable\">Created MailTemplate Successfully</div>";
                    return RedirectToAction("Index", "MailTemplates");
                }
                if (_status == 2)
                {
                    TempData["message"] = "<div class=\"alert alert-success alert-dismissable\">Updated MailTemplate Successfully</div>";
                    return RedirectToAction("Index", "MailTemplates");
                }
                else
                {
                    TempData["message"] = "<div class=\"alert alert-danger alert-dismissable\">Failed uploading page.</div>";
                    return RedirectToAction("AddMailTemplate", "MailTemplates");
                }
            }
            catch
            {
                TempData["message"] = "<div class=\"alert alert-danger alert-dismissable\">Failed transaction.</div>";
                return RedirectToAction("AddMailTemplate", "MailTemplates");
            }

        }

        [DarpanApp.Models.SessionClass.SessionExpireFilter]
        public ActionResult EditMailTemplate(Int64 MailTemplateId = 0)
        {
            try
            {

                int _qstatus = 0;
                Entities.MailTemplates objTemplates = _mailtemplate.GetMailTemplateById("", MailTemplateId, ref _qstatus);

                if (_qstatus == 1)
                {
                    ViewBag.objTemplates = objTemplates;
                    ViewBag.status = _qstatus;
                }
                else
                {
                    TempData["message"] = "<div class=\"alert alert-danger alert-dismissable\">Failed transaction.</div>";
                    return RedirectToAction("Index", "MailTemplates");
                }
            }
            catch
            {
                TempData["message"] = "<div class=\"alert alert-danger alert-dismissable\">Failed transaction.</div>";
                return RedirectToAction("Index", "MailTemplates");
            }
            return View();
        }

        [DarpanApp.Models.SessionClass.SessionExpireFilter]
        public ActionResult ViewMailTemplate(Int64 MailTemplateId = 0)
        {
            try
            {

                int _qstatus = 0;
                Entities.MailTemplates objTemplates = _mailtemplate.GetMailTemplateById("", MailTemplateId, ref _qstatus);

                if (_qstatus == 1)
                {
                    ViewBag.objTemplates = objTemplates;
                    ViewBag.status = _qstatus;
                }
                else
                {
                    TempData["message"] = "<div class=\"alert alert-danger alert-dismissable\">Failed transaction.</div>";
                    return RedirectToAction("Index", "MailTemplates");
                }
            }
            catch
            {
                TempData["message"] = "<div class=\"alert alert-danger alert-dismissable\">Failed transaction.</div>";
                return RedirectToAction("Index", "MailTemplates");
            }
            return View();
        }
        public ActionResult MailTemplatesList(string Search = "", string SortColumn = "", string SortOrder = "", int PageNo = 1, int Items = 10)
        {
            List<Entities.MailTemplates> lstMailTemplates = new List<Entities.MailTemplates>();
            string Sort = (SortColumn != "" ? SortColumn + " " + SortOrder : "");
            int Total = 0;

            try
            {
                lstMailTemplates = _mailtemplate.GetMailTemplatesListByVariable(Search, Sort, PageNo, Items, ref Total);
            }
            catch
            {
                Total = -1;
            }

            ViewBag.lstMailTemplates = lstMailTemplates;

            ViewBag.PageNo = PageNo;
            ViewBag.Items = Items;
            ViewBag.Total = Total;
            ViewBag.sortcolumn = SortColumn;
            ViewBag.sortorder = SortOrder;
            return View();
        }

        [HttpPost]
        public ActionResult MailTemplatesView(Int64 MailTemplateId,string Heading)
        {
            string str = "";
            try
            {
                int status = 0;
                Entities.MailTemplates objMailTemplates = new Entities.MailTemplates();
                objMailTemplates = _mailtemplate.GetMailTemplateById(Heading,MailTemplateId, ref status);
                if (objMailTemplates != null && status != -1)
                {
                    return Json(new { ok = true, data = objMailTemplates });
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

        //[HttpPost]
        //public ActionResult MailTemplatesStatus(Int64 MailTemplateId)
        //{
        //    string str = "";
        //    bool _bool = true;
        //    try
        //    {
        //        Int64 status = _mailtemplate.(MailTemplateId);
        //        switch (status)
        //        {
        //            case 1:
        //                str = "<div class=\"success closable\">Updated enquiry status successfully.</div>";
        //                _bool = true;
        //                break;
        //            case -1:
        //                str = "<div class=\"error-alert closable\">Failed updating enquiry status.</div>";
        //                _bool = false;
        //                break;
        //            default:
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        str = "<div class=\"error-alert closable\">" + ex.Message + "</div>";
        //        _bool = false;
        //    }
        //    return Json(new { ok = _bool, data = str });
        //}

        [HttpPost]
        public JsonResult MailTemplatesDelete(Int64 MailTemplateId)
        {
            string str = "";
            bool _bool = true;
            try
            {
                Int64 status = _mailtemplate.DeleteMailTemplate(MailTemplateId);
                switch (status)
                {
                    case 1:
                        str = "<div class=\"alert alert-success alert-dismissable\">Successfully  deleted enquiry</div>";
                        _bool = true;
                        break;
                    case -1:
                        str = "<div class=\"alert alert-danger alert-dismissable\">Failed uploading page.</div>";
                        _bool = false;
                        break;
                    default:
                        str = "<div class=\"alert alert-danger alert-dismissable\">Failed uploading page.</div>";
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

    }
}
