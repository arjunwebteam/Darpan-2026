using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using DarpanApp.Models;
using System.IO;

namespace DarpanApp.Controllers
{
    public class PrebookLandingController : Controller
    {
        BLL.CallBack _callback = new BLL.CallBack();
        BLL.Enquiry _Enquiries = new BLL.Enquiry();
        BLL.MailTemplates _MailTemplates = new BLL.MailTemplates();

        BLL.InnerPages _innerpage = new BLL.InnerPages();

        Entities.InnerPages objInnerPages = new Entities.InnerPages();

        public ActionResult Index(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult PostPrebookEnquiry(Entities.Enquires objEnquiry, HttpPostedFileBase file1, HttpPostedFileBase file2, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Prebook";
                var image = (file1 == null ? "NA" : Path.GetExtension(file1.FileName));
                var image2 = (file2 == null ? "NA" : Path.GetExtension(file2.FileName));

                if (objEnquiry.Type == "BOOK ONLINE CONSULTATION")
                {
                    objEnquiry.UpdatedDate = objEnquiry.UpdatedDate2;
                }
                else if (objEnquiry.Type == "BOOK HOME VISIT")
                {
                    objEnquiry.UpdatedDate = objEnquiry.UpdatedDate3;
                }
                else
                {
                    objEnquiry.UpdatedDate = objEnquiry.UpdatedDate;
                }

                status = _Enquiries.PrebookInsertEnquiry(objEnquiry, ref image, ref image2);
                if (status == 1)
                {
                    if (image != "" && image != "NA")
                    {
                        string FilePath = Path.Combine(ConfigurationManager.AppSettings["uploadPath"] + "\\PrebookVideos\\", image);
                        file1.SaveAs(FilePath);

                    }
                    if (image2 != "" && image2 != "NA")
                    {
                        string FilePath = Path.Combine(ConfigurationManager.AppSettings["uploadPath"] + "\\PrebookImages\\", image2);
                        file2.SaveAs(FilePath);

                    }
                    int status1 = 0;
                    //Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    //if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    //{
                    //    StringBuilder body = new StringBuilder();
                    //    body.Append(objTemplates.Description);
                    //    body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                    //    body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                    //    BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    //}
                    if (objEnquiry.Type == "BOOK ONLINE CONSULTATION")
                    {

                        StringBuilder body1 = new StringBuilder();
                        body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Darpan-curtains/images/For-those-who-Book-Online-Consultation.jpg\"/><br />");
                        body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> | Email: <a href=\"mailto:promo@darpanfurnishings.com\">promo@darpanfurnishings.com</a></div>");
                        body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    }
                    else if (objEnquiry.Type == "BOOK HOME VISIT")
                    {
                        StringBuilder body1 = new StringBuilder();
                        body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Darpan-curtains/images/For-those-who-Book-Home-Visit.jpg\"/><br />");
                        body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> | Email: <a href=\"mailto:promo@darpanfurnishings.com\">promo@darpanfurnishings.com</a></div>");
                        body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    }
                    else
                    {
                        StringBuilder body1 = new StringBuilder();
                        body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Darpan-curtains/images/Curtains-SALE-Camp-Final-06.jpg\"/><br />");
                        body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> | Email: <a href=\"mailto:promo@darpanfurnishings.com\">promo@darpanfurnishings.com</a></div>");
                        body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    }


                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry for Prebook", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());


                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Name]", objEnquiry.Name);
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[Address]", ((objEnquiry.RegisteredMember != null && objEnquiry.RegisteredMember != "") ? objEnquiry.RegisteredMember : "N/A"));
                        body.Replace("[Iam]", ((objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A"));
                        body.Replace("[Country]", ((objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A"));
                        body.Replace("[FriendName]", ((objEnquiry.FriendName != null && objEnquiry.FriendName != "") ? objEnquiry.FriendName : "N/A"));
                        body.Replace("[FriendFrom]", ((objEnquiry.FriendFrom != null && objEnquiry.FriendFrom != "") ? objEnquiry.FriendFrom : "N/A"));
                        body.Replace("[visit]", ((objEnquiry.FriendVisitingMonth != null && objEnquiry.FriendVisitingMonth != "") ? objEnquiry.FriendVisitingMonth : "N/A"));
                        if (objEnquiry.Type == "BOOK HOME VISIT")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day & time for HOME VISIT? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        else if (objEnquiry.Type == "PRE-BOOK STORE VISIT")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day&amp; time for STORE VISIT? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        else if (objEnquiry.Type == "BOOK ONLINE CONSULTATION")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day & time for ONLINE CONSULTATION? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        body.Replace("[MyNewHomes]", ((objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A"));
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[Field1]", (objEnquiry.Field1 != null && objEnquiry.Field1 != "") ? objEnquiry.Field1 : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("PrebookThankyou", "PrebookLanding", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });

        }

        public ActionResult PrebookThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }


    }
}
