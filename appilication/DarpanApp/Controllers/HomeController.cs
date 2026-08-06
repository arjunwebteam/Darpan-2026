using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using DarpanApp.Models;
using System.IO;
//using System.Net.Http;
using System.Net;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Security;

namespace DarpanApp.Controllers
{
    public class HomeController : Controller
    {
        BLL.CallBack _callback = new BLL.CallBack();
        BLL.Enquiry _Enquiries = new BLL.Enquiry();
        BLL.MailTemplates _MailTemplates = new BLL.MailTemplates();

        BLL.InnerPages _innerpage = new BLL.InnerPages();

        Entities.InnerPages objInnerPages = new Entities.InnerPages();

        #region CallBack
        public ActionResult PostCallBack()
        {
            return View();
        }

        [HttpPost]
        public ActionResult PostCallBack(Entities.CallBack objCallback)
        {

            Int64 status = 0;
            if (objCallback != null)
            {

                status = _callback.InsertCallBack(objCallback);
                if (status == 1)
                {
                    TempData["message"] = "Thank you for Registering!!";
                }
                else
                {
                    TempData["message"] = "Failed Transaction!!";
                }
            }
            return RedirectToAction("Index", "Home");
        }
        #endregion

        public ActionResult Index(string from = "")
        {
             ViewBag.From = from;
            return View();
        }
         
        public ActionResult Index1(string from = "")
        {
            ViewBag.From = from;
            return View();
        }
        
        public ActionResult PostEnquiry(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {

                    string baseurl = ConfigurationManager.AppSettings["baseurl"];

                    ////User Mail
                    //StringBuilder body = new StringBuilder();
                    //string template = BLL.Common.GetTemplate(objEnquiry.Name, baseurl);
                    ////body.Append("<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma;\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" src=\"" + baseurl + "Content/images/mlogo.png\" alt=\"\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\" alt=\"\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px;font-family:Tahoma;\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize;\">" + objEnquiry.Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px;\"><font style=\"color:#333;font-size:16px;font-family:Tahoma;\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px;\"><font style=\"color:#000;font-size:16px;font-family:Tahoma; text-decoration:underline;\">Offer of the month</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px;\"><font style=\"color:#000;font-size:14px;font-family:Tahoma;\">Wake-Up to 2 Awesome Offers<br />Only to Sleep on a Better Mattress <br /> <br />1. FREE 1-Week-Trial. <br />2. 20% OFF on new mattress. <br /> To Claim the Offer <a target=\"_blank\" href=\"http://nri.darpanfurnishings.com/mattress\">click here</a></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040;font-family:Tahoma;\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td colspan=\"3\" align=\"center\">If you wish to speak to us on this, you may call us on<br /><br /><font style=\"font-size:12px; color:#333333;\">India Phone Number :  +91 88863 45662<br /><br />or <font style=\"font-size:16px; color:#000000;\">email us to</font> : <a href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\" alt=\"\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma;font-size:17px;\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040;font-family:Tahoma;\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px;font-family:Tahoma;\"><font color=\"#666666\">Darpan Furnishings<br><a target=\"_blank\" style=\"color: #ff6600\" href=\"" + baseurl + "\">" + baseurl + "</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040;font-family:Tahoma;\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma;font-size:13px;color:#acacac;\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>");
                    ////body.Append("<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + objEnquiry.Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Mattress Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress <br><br>1. FREE 1-Week-Trial. <br>2. 20% OFF on new mattress. <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a></font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20 % discount on fabric. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 15 Jan 2016).</font></td><td>&nbsp;</td></tr>                    <tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>3. Free design consultancy. <br>4. 20 % discount on fabric. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 15 Jan 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers </font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate.<br>2. Free design consultancy. <br>3. 20 % discount on wallpapers & FREE Laying. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 15 Jan 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 88863 45662<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"" + baseurl + "\">" + baseurl + "</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>");
                   //BLL.Common.SendMail(objEnquiry.Email, "Thank you! Darpan Furnishing", template);

                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }


                    //Admin Mail
                    StringBuilder body1 = new StringBuilder();
                    body1.Append("<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma;\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" src=\"" + baseurl + "Content/images/mlogo.png\" alt=\"\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\" alt=\"\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px;font-family:Tahoma;\"><i>Dear <font color=\"#0490BF\">Admin,</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px;\"><font style=\"color:#333;font-size:16px;font-family:Tahoma;\">We have a enquiry post, please find the details below.</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040;font-family:Tahoma;\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td colspan=\"3\"><table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Name : " + objEnquiry.Name + "</td><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Email : " + objEnquiry.Email + "</td></tr><tr><td height=\"7\">&nbsp;</td></tr><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Phone  : " + (objEnquiry.PhoneNo != null ? objEnquiry.PhoneNo : "N/A") + "</td><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Country : " + objEnquiry.Country + "</td></tr><tr><td height=\"7\">&nbsp;</td></tr><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">I  : " + (objEnquiry.Iam != null ? objEnquiry.Iam : "N/A") + "</td><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Looking For : " + (objEnquiry.LookingFor != null ? objEnquiry.LookingFor : "N/A") + "</td></tr><tr><td height=\"7\">&nbsp;</td></tr><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Contact Preference : N/A </td><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Visiting Month : " + (objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A") + "</td></tr><tr><td height=\"7\">&nbsp;</td></tr><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Heard About Us : " + (objEnquiry.HeardAbtUs != null ? objEnquiry.HeardAbtUs : "N/A") + "</td> </tr><tr><td height=\"7\">&nbsp;</td></tr></tbody></table></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\" alt=\"\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma;font-size:17px;\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040;font-family:Tahoma;\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px;font-family:Tahoma;\"><font color=\"#666666\">Darpan Furnishings<br><a target=\"_blank\" style=\"color: #ff6600\" href=\"" + baseurl + "\">" + baseurl + "</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040;font-family:Tahoma;\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma;font-size:13px;color:#acacac;\">Copyrights &copy; 2020 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>");

                    string tomail = ConfigurationManager.AppSettings["adminemail"];

                    BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body1.ToString());
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("Thankyou", "Home", new { name = objEnquiry.Name });
        }

        [HttpPost]
        public ActionResult PostEnquiry1(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {

                    string baseurl = ConfigurationManager.AppSettings["baseurl"];

                    //User Mail
                    StringBuilder body = new StringBuilder();
                    string template = BLL.Common.GetTemplate(objEnquiry.Name, baseurl);
                    //body.Append("<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma;\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" src=\"" + baseurl + "Content/images/mlogo.png\" alt=\"\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\" alt=\"\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px;font-family:Tahoma;\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize;\">" + objEnquiry.Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px;\"><font style=\"color:#333;font-size:16px;font-family:Tahoma;\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px;\"><font style=\"color:#000;font-size:16px;font-family:Tahoma; text-decoration:underline;\">Offer of the month</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px;\"><font style=\"color:#000;font-size:14px;font-family:Tahoma;\">Wake-Up to 2 Awesome Offers<br />Only to Sleep on a Better Mattress <br /> <br />1. FREE 1-Week-Trial. <br />2. 20% OFF on new mattress. <br /> To Claim the Offer <a target=\"_blank\" href=\"http://nri.darpanfurnishings.com/mattress\">click here</a></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040;font-family:Tahoma;\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td colspan=\"3\" align=\"center\">If you wish to speak to us on this, you may call us on<br /><br /><font style=\"font-size:12px; color:#333333;\">India Phone Number :  +91 88863 45662<br /><br />or <font style=\"font-size:16px; color:#000000;\">email us to</font> : <a href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\" alt=\"\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma;font-size:17px;\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040;font-family:Tahoma;\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px;font-family:Tahoma;\"><font color=\"#666666\">Darpan Furnishings<br><a target=\"_blank\" style=\"color: #ff6600\" href=\"" + baseurl + "\">" + baseurl + "</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040;font-family:Tahoma;\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma;font-size:13px;color:#acacac;\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>");
                    //body.Append("<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + objEnquiry.Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Mattress Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress <br><br>1. FREE 1-Week-Trial. <br>2. 20% OFF on new mattress. <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a></font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20 % discount on fabric. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 15 Jan 2016).</font></td><td>&nbsp;</td></tr>                    <tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>3. Free design consultancy. <br>4. 20 % discount on fabric. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 15 Jan 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers </font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate.<br>2. Free design consultancy. <br>3. 20 % discount on wallpapers & FREE Laying. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 15 Jan 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 88863 45662<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"" + baseurl + "\">" + baseurl + "</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>");

                    BLL.Common.SendMail(objEnquiry.Email, "Thank you! Darpan Furnishing", template);


                    //Admin Mail
                    StringBuilder body1 = new StringBuilder();
                    body1.Append("<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma;\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" src=\"" + baseurl + "Content/images/mlogo.png\" alt=\"\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\" alt=\"\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px;font-family:Tahoma;\"><i>Dear <font color=\"#0490BF\">Admin,</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px;\"><font style=\"color:#333;font-size:16px;font-family:Tahoma;\">We have a enquiry post, please find the details below.</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040;font-family:Tahoma;\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td colspan=\"3\"><table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Name : " + objEnquiry.Name + "</td><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Email : " + objEnquiry.Email + "</td></tr><tr><td height=\"7\">&nbsp;</td></tr><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Phone  : " + (objEnquiry.PhoneNo != null ? objEnquiry.PhoneNo : "N/A") + "</td><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Country : " + objEnquiry.Country + "</td></tr><tr><td height=\"7\">&nbsp;</td></tr><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">I  : " + (objEnquiry.Iam != null ? objEnquiry.Iam : "N/A") + "</td><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Looking For : " + (objEnquiry.LookingFor != null ? objEnquiry.LookingFor : "N/A") + "</td></tr><tr><td height=\"7\">&nbsp;</td></tr><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Contact Preference : N/A </td><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Visiting Month : " + (objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A") + "</td></tr><tr><td height=\"7\">&nbsp;</td></tr><tr><td style=\"color: rgb(51, 51, 51); font-family: Tahoma; font-size: 14px;\">Heard About Us : " + (objEnquiry.HeardAbtUs != null ? objEnquiry.HeardAbtUs : "N/A") + "</td> </tr><tr><td height=\"7\">&nbsp;</td></tr></tbody></table></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" border=\"0\" height=\"7\" src=\"" + baseurl + "/Content/images/border-b.jpg\" alt=\"\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma;font-size:17px;\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040;font-family:Tahoma;\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px;font-family:Tahoma;\"><font color=\"#666666\">Darpan Furnishings<br><a target=\"_blank\" style=\"color: #ff6600\" href=\"" + baseurl + "\">" + baseurl + "</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040;font-family:Tahoma;\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma;font-size:13px;color:#acacac;\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>");

                    string tomail = ConfigurationManager.AppSettings["adminemail"];

                    BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body1.ToString());
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("Thankyou1", "Home", new { name = objEnquiry.Name });
        }

        public ActionResult Thankyou(string name)
        {
            ViewBag.Name = name;
            return View();
        } 

        public ActionResult Index2(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        public ActionResult Index3(string from = "")
        {
            ViewBag.From = from;
            return View();
        }
         
        [HttpPost]
        public ActionResult PostEnquiry3(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("Thankyou3", "Home", new { name = objEnquiry.Name });
        }
         
        public ActionResult Thankyou1(string name)
        {
            ViewBag.Name = name;
            return View();
        }

        public ActionResult Thankyou2(string name)
        {
            ViewBag.Name = name;
            return View();
        }

        public ActionResult Thankyou3(string name)
        {
            ViewBag.Name = name;
            return View();
        }

        public ActionResult EnquiryForm(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        public ActionResult EnquiryForm2(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        public ActionResult Wallpaper(string from = "")
        {
            Entities.InnerPages objInnerPages = new Entities.InnerPages();
            BLL.InnerPages _InnerPages = new BLL.InnerPages();
            int status = 0;
            objInnerPages = _InnerPages.GetInnerPagesListById(0, "Sponsors Content", ref status);

            ViewBag.From = from;
            return View();
        }
       
        [HttpPost]
        public ActionResult PostEnquiry4(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
            }
            return RedirectToAction("WallpaperThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult WallpaperThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        public ActionResult Mattress(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry5(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");                        

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }                
            }
            return RedirectToAction("MattressThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult MattressThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #region uphoslery

        public ActionResult Uphoslery(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry6(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                       // BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("UphosleryThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult UphosleryThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region architects

        public ActionResult Architects(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry7(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("ArchitectsThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult ArchitectsThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region drapes

        public ActionResult Drapes(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry8(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("DrapesThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult DrapesThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region blogform

        public ActionResult BlogEnquiryForm(string from = "", string name = "", string refer = "", string rurl = "", string val = "")
        {
            ViewBag.From = from;
            ViewBag.name = name;
            ViewBag.refer = refer;
            ViewBag.rurl = rurl;
            ViewBag.val = val;
            return View();
        } 

        [HttpPost]
        public ActionResult PostBlogEnquiry(Entities.Enquires objEnquiry,string Secure = "")
        {
            if (ConfigurationManager.AppSettings["recaptcha"].ToString() == "Yes")
            {
                if (!ReCaptchaPassed(Secure))
                {
                    TempData["message"] = "<div class=\"error closable\">reCAPTCHA Validation Failed, Please try again.</div>";
                    return RedirectToAction("BlogEnquiryForm", "Home");
                }
            }
            string str = "";
            bool _bool = true;
            string returnUrl = "";
            if (objEnquiry.returnurl != null && objEnquiry.returnurl != "")
            {
                string rurl = objEnquiry.returnurl;
                returnUrl = Uri.UnescapeDataString(rurl);
                if (returnUrl.Contains("&amp;"))
                {
                    returnUrl = returnUrl.Replace("&amp;", "&");

                }
            }
            Int64 status = 0; 
            if (objEnquiry != null)
            { 
                objEnquiry.IsActive = false;
                    //objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                    status = _Enquiries.InsertEnquiry(objEnquiry);
                    if (status == 1)
                    {
                        int status1 = 0;
                        Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                        if (objTemplates != null && objTemplates.MailTemplateId != 0)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append(objTemplates.Description);
                            body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                            //BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                        }

                        int status2 = 0;
                        Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                        if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append(objTemplates1.Description);
                            body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                            body.Replace("[Email]", objEnquiry.Email);
                            body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                            body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                            body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                            body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                            body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                            body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                            body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                            body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                            string tomail = ConfigurationManager.AppSettings["adminemail"];

                            //BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                        }
                        //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                    } 
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            if (objEnquiry.returnurl != null && objEnquiry.returnurl != "")
            {
                return Redirect(returnUrl);
            }
            else
            {
                return Json(new { ok = false, data = str });
                
            }
            //return Redirect(returnUrl);
        }

        [HttpPost]
        public ActionResult PostBlogEnquiryForNriHomes(Entities.Enquires objEnquiry)
        {
            string str = "";
            bool _bool = true;
            string returnUrl = "";
            if (objEnquiry.returnurl != null && objEnquiry.returnurl != "")
            {
                string rurl = objEnquiry.returnurl;
                returnUrl = Uri.UnescapeDataString(rurl);
                if (returnUrl.Contains("&amp;"))
                {
                    returnUrl = returnUrl.Replace("&amp;", "&");

                }
            }
            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                //objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
           
                return Json(new { ok = true, data = str });

            
            //return Redirect(returnUrl);
        } 

        public ActionResult BlogThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion


        #region nriinfluencer

        public ActionResult NriInfluencer(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry9(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Nri Influencer Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body1 = new StringBuilder();
                        body1.Append(objTemplates1.Description);
                        body1.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body1.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body1.Replace("[Email]", objEnquiry.Email);
                        body1.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body1.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body1.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body1.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body1.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body1.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body1.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body1.Replace("[FriendName]", (objEnquiry.FriendName != null && objEnquiry.FriendName != "") ? objEnquiry.FriendName : "N/A");
                        body1.Replace("[FriendEmail]", (objEnquiry.FriendEmail != null && objEnquiry.FriendEmail != "") ? objEnquiry.FriendEmail : "N/A");
                        body1.Replace("[FriendPhone]", (objEnquiry.FriendPhone != null && objEnquiry.FriendPhone != "") ? objEnquiry.FriendPhone : "N/A");
                        body1.Replace("[FriendFrom]", (objEnquiry.FriendFrom != null && objEnquiry.FriendFrom != "") ? objEnquiry.FriendFrom : "N/A");
                        body1.Replace("[FriendVisitingMonth]", (objEnquiry.FriendVisitingMonth != null && objEnquiry.FriendVisitingMonth != "") ? objEnquiry.FriendVisitingMonth : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body1.ToString());
                    }

                    int status3 = 0;
                    Entities.MailTemplates objTemplates2 = _MailTemplates.GetMailTemplateById("NRI Friend Found this interesting! Darpan Furnishing", 0, ref status3);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body2 = new StringBuilder();
                        body2.Append(objTemplates1.Description);
                        body2.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body2.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body2.Replace("[Email]", objEnquiry.Email);
                        body2.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body2.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body2.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body2.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body2.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body2.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body2.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body2.Replace("[FriendName]", (objEnquiry.FriendName != null && objEnquiry.FriendName != "") ? objEnquiry.FriendName : "N/A");
                        body2.Replace("[FriendEmail]", (objEnquiry.FriendEmail != null && objEnquiry.FriendEmail != "") ? objEnquiry.FriendEmail : "N/A");
                        body2.Replace("[FriendPhone]", (objEnquiry.FriendPhone != null && objEnquiry.FriendPhone != "") ? objEnquiry.FriendPhone : "N/A");
                        body2.Replace("[FriendFrom]", (objEnquiry.FriendFrom != null && objEnquiry.FriendFrom != "") ? objEnquiry.FriendFrom : "N/A");
                        body2.Replace("[FriendVisitingMonth]", (objEnquiry.FriendVisitingMonth != null && objEnquiry.FriendVisitingMonth != "") ? objEnquiry.FriendVisitingMonth : "N/A");

                        string tomail1 = objEnquiry.FriendEmail;

                        BLL.Common.SendMail(tomail1, "Dear " + objEnquiry.FriendName + ", Found this interesting!", body2.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }               
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("NriInfluencerThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult NriInfluencerThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion


        #region DirectCampaign

        public ActionResult DirectCampaign(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry10(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Direct Campaign";
                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                //status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    //int status1 = 0;
                    //Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    //if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    //{
                    //    StringBuilder body = new StringBuilder();
                    //    body.Append(objTemplates.Description);
                    //    body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                    //    body.Replace("[DirectCampaignImg]", "<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Content/uploads/images/sub-bnr-des.jpg\"/>");
                    //    body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                    StringBuilder body = new StringBuilder();                        
                        body.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Content/uploads/images/Darpan-NRID-FB-Post-1.jpg\"/><br />");
                        body.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                        body.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        BLL.Common.SendMail(objEnquiry.Email, "Thank You - Darpan Furnishing", body.ToString());
                    //}

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body1 = new StringBuilder();
                        body1.Append(objTemplates1.Description);
                        body1.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body1.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body1.Replace("[Email]", objEnquiry.Email);
                        body1.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body1.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body1.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body1.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body1.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body1.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body1.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body1.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("DirectCampaignThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult DirectCampaignThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion


        #region nriinfluencer2016

        public ActionResult NriInfluencer2016(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry11(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                       // BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("NriInfluencer2016Thankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult NriInfluencer2016Thankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion


        #region New_Home

        public ActionResult NewHome(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry12(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("NewHomeThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult NewHomeThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region bedding_solution

        public ActionResult BeddingSolution(string from = "")
        {

            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry13(Entities.Enquires objEnquiry, string ph = "", string Honeypot = "")
        {
            Int64 _status = 0;
            if (!string.IsNullOrEmpty(Honeypot))
            {
                TempData["message"] = "Bot activity detected.";
                ModelState.AddModelError("", "Bot activity detected.");
                return RedirectToAction("BeddingSolution", "Home");
            }
            string YoursecretKey = ConfigurationManager.AppSettings["CapchaSecreatKey"].ToString();

            var capcha = ConfigurationManager.AppSettings["ShowCapcha"].ToString();

            string captchaResponse = Request["g-recaptcha-response"];
            string clientHost = Request.Url.Host;

            bool isHuman = BLL.Common.VerifyCaptcha(captchaResponse, clientHost);

            
            if (capcha == "No")
            {
                isHuman = true;
            }
            if (!isHuman)
            {
                TempData["message"] = "reCAPTCHA validation failed. Please try again.";
                ModelState.AddModelError(string.Empty, "reCAPTCHA validation failed. Please try again.");

                return RedirectToAction("BeddingSolution", "Home");
            }
            try
            {

                Int64 EnquiryId = 0;

                Int64 status = 0;
                if (objEnquiry != null)
                {
                    objEnquiry.IsActive = false;
                    objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                    objEnquiry.UpdatedBy = "Bedding Solutions";
                    status = _Enquiries.InsertEnquiryBeddingSolutions(objEnquiry, ref EnquiryId);
                    if (status == 1)
                    {
                        int status1 = 0;
                        Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                        if (objTemplates != null && objTemplates.MailTemplateId != 0)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append(objTemplates.Description);
                            body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                            BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                        }

                        //StringBuilder body1 = new StringBuilder();
                        //body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/bedding-solution/img/Winterwows.jpg\"/><br />");
                        //body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                        //body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        //BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());

                        int status2 = 0;
                        Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                        if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append(objTemplates1.Description);
                            body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                            body.Replace("[Email]", objEnquiry.Email);
                            body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                            body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                            body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                            body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                            body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                            body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                            body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                            body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                            body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                            string tomail = ConfigurationManager.AppSettings["adminemail"];

                            BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                        }
                        //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                    }
                    else
                    {
                        TempData["message"] = "Failed Transaction";
                        return RedirectToAction("BeddingSolution", "Home");

                    }
                }
               
                return RedirectToAction("BeddingSolutionThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs, id = EnquiryId });

                
            }
            catch
            {
                return RedirectToAction("BeddingSolution", "Home");
            }
        }

        public ActionResult BeddingSolutionThankyou(string name, string from, Int64 id)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            int status = 0;
            Entities.Enquires objEnquiries = _Enquiries.GetEnquiryById(id, ref status);
            ViewBag.Email = objEnquiries.Email;
            ViewBag.id = id;
            return View();
        }

        public ActionResult BeddingSolution1(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        public ActionResult BeddingSolutionThankyou1(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiryBS(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("BeddingSolutionThankyou1", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        #endregion

        //homefurnishingsoffers
        public ActionResult homefurnishingsoffers(string from = "")
        {

            ViewBag.From = from;
            return View();
        }
        [HttpPost]
        public ActionResult PostEnquiryhomefurnishingsoffers(Entities.Enquires objEnquiry, string ph = "", string Honeypot = "")
        {
            Int64 _status = 0;
            if (!string.IsNullOrEmpty(Honeypot))
            {
                TempData["message"] = "Bot activity detected.";
                ModelState.AddModelError("", "Bot activity detected.");
                return RedirectToAction("homefurnishingsoffers", "Home");
            }
            string YoursecretKey = ConfigurationManager.AppSettings["CapchaSecreatKey"].ToString();

            var capcha = ConfigurationManager.AppSettings["ShowCapcha"].ToString();

            string captchaResponse = Request["g-recaptcha-response"];
            string clientHost = Request.Url.Host;

            bool isHuman = BLL.Common.VerifyCaptcha(captchaResponse, clientHost);


            if (capcha == "No")
            {
                isHuman = true;
            }
            if (!isHuman)
            {
                TempData["message"] = "reCAPTCHA validation failed. Please try again.";
                ModelState.AddModelError(string.Empty, "reCAPTCHA validation failed. Please try again.");

                return RedirectToAction("homefurnishingsoffers", "Home");
            }
            try
            {

                Int64 EnquiryId = 0;

                Int64 status = 0;
                if (objEnquiry != null)
                {
                    objEnquiry.IsActive = false;
                    objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                    objEnquiry.UpdatedBy = "home furnishings offers";
                    status = _Enquiries.InsertEnquiryBeddingSolutions(objEnquiry, ref EnquiryId);
                    if (status == 1)
                    {
                        int status1 = 0;
                        Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                        if (objTemplates != null && objTemplates.MailTemplateId != 0)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append(objTemplates.Description);
                            body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                            BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                        }

                        //StringBuilder body1 = new StringBuilder();
                        //body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/bedding-solution/img/Winterwows.jpg\"/><br />");
                        //body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                        //body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        //BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());

                        int status2 = 0;
                        Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                        if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append(objTemplates1.Description);
                            body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                            body.Replace("[Email]", objEnquiry.Email);
                            body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                            body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                            body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                            body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                            body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                            body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                            body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                            body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                            body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                            string tomail = ConfigurationManager.AppSettings["adminemail"];

                            BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                        }
                        //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                    }
                    else
                    {
                        TempData["message"] = "Failed Transaction";
                        return RedirectToAction("homefurnishingsoffers", "Home");

                    }
                }

                return RedirectToAction("homefurnishingsoffersThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs, id = EnquiryId });


            }
            catch
            {
                return RedirectToAction("homefurnishingsoffers", "Home");
            }
        }

        public ActionResult homefurnishingsoffersThankyou(string name, string from, Int64 id)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            int status = 0;
            Entities.Enquires objEnquiries = _Enquiries.GetEnquiryById(id, ref status);
            ViewBag.Email = objEnquiries.Email;
            ViewBag.id = id;
            return View();
        }

        //homefurnishingsoffers End


        #region BookHomeVisit

        public ActionResult BookHomeVisit(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquirybh(Entities.Enquires objEnquiry, string ph = "", string Time = "")
        {
            string filename = "Log_" + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";
            var relativePath = "~/Content/logfiles/" + filename;
            var filepath = HttpContext.Server.MapPath(relativePath);

            Int64 EnquiryId = 0;

            Int64 status = 0;
            try { 
            if (objEnquiry != null)
            {
                logreport("Entered Into Enquiry Process", Request.Path, filepath);
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Book HomeVisit";
                objEnquiry.Field4 = DateTime.UtcNow.ToString("d/M/yyyy");
                var date = Convert.ToString(objEnquiry.UpdatedDate.ToString("d/M/yyyy")) + " " + Time;
                objEnquiry.UpdatedDate = Convert.ToDateTime(date, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);

                //string dateString = objEnquiry.UpdatedDate.ToString("d/M/yyyy");
                //DateTime date3 = DateTime.ParseExact(dateString, @"d/M/yyyy",System.Globalization.CultureInfo.InvariantCulture);
                //objEnquiry.UpdatedDate = date3 + " " + Time;

                status = _Enquiries.InsertEnquiryBookHomeVisit(objEnquiry, ref EnquiryId);
                logreport("Request Inserted Successfully", Request.Path, filepath);
                if (status == 1)
                {
                    //StringBuilder body1 = new StringBuilder();
                    //body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Landing-page-assets/images/Auto-Reply-Emailer.jpg\"/><br />");
                    //body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a></div>");
                    //body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                    //BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());

                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                        logreport("User Notification Email Sent", Request.Path, filepath);
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                        logreport("Admin Notification Email Sent", Request.Path, filepath);
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            }
            catch(Exception ex)
            {
                TempData["message"] = "<div class=\"error closable\">" + ex + "</div>";
                logreport(ex.Message, Request.Path, filepath);

            }
            return RedirectToAction("BookHomeVisitThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs, id = EnquiryId });
        }

        public ActionResult BookHomeVisitThankyou(string name, string from, Int64 id)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            int status = 0;
            Entities.Enquires objEnquiries = _Enquiries.GetEnquiryById(id, ref status);
            ViewBag.Email = objEnquiries.Email;
            ViewBag.id = id;
            return View();
        }

        public void logreport(string error = "", string pageName = "", string filepath = "")
        {

            if (System.IO.File.Exists(filepath))
            {
                using (StreamWriter stwriter = new StreamWriter(filepath, true))
                {
                    stwriter.WriteLine("-------------------START-------------" + DateTime.Now);
                    stwriter.WriteLine("Page :" + pageName);
                    stwriter.WriteLine(error);
                    stwriter.WriteLine("-------------------END-------------" + DateTime.Now);
                }
            }
            else
            {
                StreamWriter stwriter = System.IO.File.CreateText(filepath);
                stwriter.WriteLine("-------------------START-------------" + DateTime.Now);
                stwriter.WriteLine("Page :" + pageName);
                stwriter.WriteLine(error);
                stwriter.WriteLine("-------------------END-------------" + DateTime.Now);
                stwriter.Close();
            }
        }

        #endregion

        #region curtain

        public ActionResult CurtainOffers(string from = "")
        {
            ViewBag.From = from;
            return View();
        }
      

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult PostcurtainEnquiry(Entities.Enquires objEnquiry, HttpPostedFileBase file1, HttpPostedFileBase file2, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Curtains";
              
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

                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");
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
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                      //  BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("CurtainsOfferThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });

        }

        public ActionResult CurtainsOfferThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region crockery

        public ActionResult Crockery(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiry14(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                status = _Enquiries.InsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        //BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("CrockeryThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult CrockeryThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        [ValidateInput(false)]
        [OutputCache(VaryByParam = "*", Duration = 60)]
        public ActionResult GetPageDetails(string PageTitle = "", Int64 PageId = 0)
        {
            try
            {
                int status = 0;

                objInnerPages = _innerpage.GetInnerPagesListById(PageId, PageTitle, ref status);
                if (objInnerPages.Heading != null && objInnerPages.Heading != "")
                {
                    ViewBag.InnerPage = objInnerPages;
                }
                else
                {
                    return RedirectToAction("Error404", "Error");
                }
            }
            catch
            {
                return RedirectToAction("Error404", "Error");
            }
            return View();
        }

        #region Architects/Int.Designers
       
        public ActionResult ArchitectsIntDesigners(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostArchitectsEnquiry(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Architect";
                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("Architects User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Architects Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");
                        body.Replace("[ArchitectsWorkingIn]", (objEnquiry.ArchitectsWorkingIn != null && objEnquiry.ArchitectsWorkingIn != "") ? objEnquiry.ArchitectsWorkingIn : "N/A");
                        body.Replace("[SpecialiseIn]", (objEnquiry.SpecialiseIn != null && objEnquiry.SpecialiseIn != "") ? objEnquiry.SpecialiseIn : "N/A");
                        body.Replace("[RegisteredMember]", (objEnquiry.RegisteredMember != null && objEnquiry.RegisteredMember != "") ? objEnquiry.RegisteredMember : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                       // BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("ArchitectsIntDesignersThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult ArchitectsIntDesignersThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region Gifting Landing

        public ActionResult CorporateGifting(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostCorporateGiftingEnquiry(Entities.Enquires objEnquiry, string ph = "", string OSpecialiseIn = "", string OLocation = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {                
                if (objEnquiry.SpecialiseIn == "Others")
                {
                    objEnquiry.SpecialiseIn = OSpecialiseIn;
                }
                if (objEnquiry.Country == "Others")
                {
                    objEnquiry.Country = OLocation;
                }
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Corporate Gifting";
                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("Corporate Gifting User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");
                        body.Replace("[ArchitectsWorkingIn]", (objEnquiry.ArchitectsWorkingIn != null && objEnquiry.ArchitectsWorkingIn != "") ? objEnquiry.ArchitectsWorkingIn : "N/A");
                        body.Replace("[SpecialiseIn]", (objEnquiry.SpecialiseIn != null && objEnquiry.SpecialiseIn != "") ? objEnquiry.SpecialiseIn : "N/A");
                        body.Replace("[RegisteredMember]", (objEnquiry.RegisteredMember != null && objEnquiry.RegisteredMember != "") ? objEnquiry.RegisteredMember : "N/A");

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Corporate Gifting Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");
                        body.Replace("[ArchitectsWorkingIn]", (objEnquiry.ArchitectsWorkingIn != null && objEnquiry.ArchitectsWorkingIn != "") ? objEnquiry.ArchitectsWorkingIn : "N/A");
                        body.Replace("[SpecialiseIn]", (objEnquiry.SpecialiseIn != null && objEnquiry.SpecialiseIn != "") ? objEnquiry.SpecialiseIn : "N/A");
                        body.Replace("[RegisteredMember]", (objEnquiry.RegisteredMember != null && objEnquiry.RegisteredMember != "") ? objEnquiry.RegisteredMember : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                      //  BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("CorporateGiftingThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult CorporateGiftingThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region Diwali       

        public ActionResult Diwali(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostDiwaliEnquiry(Entities.Enquires objEnquiry, string ph = "", string OLookingFor = "", string OLocation = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                if (objEnquiry.LookingFor == "Others")
                {
                    objEnquiry.LookingFor = OLookingFor;
                }
                if (objEnquiry.Country == "Others")
                {
                    objEnquiry.Country = OLocation;
                }
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Diwali Radio Campaign";
                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("Diwali User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");
                        body.Replace("[ArchitectsWorkingIn]", (objEnquiry.ArchitectsWorkingIn != null && objEnquiry.ArchitectsWorkingIn != "") ? objEnquiry.ArchitectsWorkingIn : "N/A");
                        body.Replace("[SpecialiseIn]", (objEnquiry.SpecialiseIn != null && objEnquiry.SpecialiseIn != "") ? objEnquiry.SpecialiseIn : "N/A");
                        body.Replace("[RegisteredMember]", (objEnquiry.RegisteredMember != null && objEnquiry.RegisteredMember != "") ? objEnquiry.RegisteredMember : "N/A");

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Diwali Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");
                        body.Replace("[ArchitectsWorkingIn]", (objEnquiry.ArchitectsWorkingIn != null && objEnquiry.ArchitectsWorkingIn != "") ? objEnquiry.ArchitectsWorkingIn : "N/A");
                        body.Replace("[SpecialiseIn]", (objEnquiry.SpecialiseIn != null && objEnquiry.SpecialiseIn != "") ? objEnquiry.SpecialiseIn : "N/A");
                        body.Replace("[RegisteredMember]", (objEnquiry.RegisteredMember != null && objEnquiry.RegisteredMember != "") ? objEnquiry.RegisteredMember : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        //BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("DiwaliThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult DiwaliThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }
        
        #endregion

        #region NewHome_Styling_Campaign

        public ActionResult NewHomeStylingCampaign(string from = "")
        {
            ViewBag.From = from;
            return View();
        }        

        [HttpPost]
        public ActionResult PostNewHomeEnquiry(Entities.Enquires objEnquiry, string txtCUcaptcha, string ph = "")
        {            
                if (Session["captchastring"].ToString() == txtCUcaptcha && objEnquiry.Email != null && objEnquiry.Email != "")
                {
                    Int64 status = 0;
                    if (objEnquiry != null)
                    {
                        objEnquiry.IsActive = false;
                        objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                        objEnquiry.UpdatedBy = "New Home Styling Campaign";
                        status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                        if (status == 1)
                        {
                            int status1 = 0;
                            Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                            if (objTemplates != null && objTemplates.MailTemplateId != 0)
                            {
                                StringBuilder body = new StringBuilder();
                                body.Append(objTemplates.Description);
                                body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                                body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                                BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                            }

                            int status2 = 0;
                            Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry for New Home Styling Campaign", 0, ref status2);

                            if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                            {
                                StringBuilder body = new StringBuilder();
                                body.Append(objTemplates1.Description);
                                body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                            body.Replace("[Email]", objEnquiry.Email);
                            body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                            body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                            body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                            body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                            body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                            body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                            body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                            body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");
                            body.Replace("[ZipCode]", (objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A");

                            string tomail = ConfigurationManager.AppSettings["adminemail"];

                                //BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                            }
                            //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                        }
                        else
                        {
                            TempData["message"] = "Failed Transaction";
                        }
                    }
                    return RedirectToAction("NewHomeStylingCampaignThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
                }
                else
                {
                    TempData["message"] = "Please enter security code.";
                    return RedirectToAction("NewHomeStylingCampaign", "Home");
                }          
        }

        public ActionResult NewHomeStylingCampaignThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion   
     
        #region SofaFabric

        public ActionResult SofaFabric(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostSofaFabricEnquiry(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;

                objEnquiry.UpdatedBy = "Sofa Fabric";

                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry for Sofa Fabric Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        body.Replace("[UpdatedBy]", (objEnquiry.UpdatedBy != null && objEnquiry.UpdatedBy != "") ? objEnquiry.UpdatedBy : "N/A");

                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        //BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("SofaFabricThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }

        public ActionResult SofaFabricThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region Captcha

        [HttpPost]
        public JsonResult GetCaptcha()
        {
            try
            {
                string str = HttpContext.Session["captchastring"].ToString();

                return Json(new { ok = true, data = str, message = "" });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

        public CaptchaImageResult ShowCaptchaImage()
        {
            return new CaptchaImageResult();
        }

        #endregion
    
        #region Curtain_Offers



        public ActionResult Darpancurtains(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult PostDarpancurtainsEnquiry(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Curtain Fabrics Offer";

                var image = "NA";
                var image2 = "NA";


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
                    objEnquiry.UpdatedDate = DateTime.UtcNow;
                }

                status = _Enquiries.PrebookInsertEnquiry(objEnquiry, ref image, ref image2);
                if (status == 1)
                {
                  
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }


                    //if (objEnquiry.Type == "BOOK ONLINE CONSULTATION")
                    //{
                    //    StringBuilder body1 = new StringBuilder();
                    //    body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Darpan-curtains/images/Curtain.jpg\"/><br />");
                    //    body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                    //    body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                    //    BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    //}
                    //else if (objEnquiry.Type == "BOOK HOME VISIT")
                    //{
                    //    StringBuilder body1 = new StringBuilder();
                    //    body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Darpan-curtains/images/Curtain.jpg\"/><br />");
                    //    body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a></div>");
                    //    body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                    //    BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    //}
                    //else
                    //{
                    //    StringBuilder body1 = new StringBuilder();
                    //    body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Darpan-curtains/images/Curtains-SALE-Camp-Final-06.jpg\"/><br />");
                    //    body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                    //    body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                    //    BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    //}

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry for Curtain Fabrics Offer", 0, ref status2);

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
                        body.Replace("[FriendName]", ((objEnquiry.FriendName != null && objEnquiry.FriendName != "") ? "What spaces of your home need curtains? : " + objEnquiry.FriendName : "N /A"));
                        body.Replace("[FriendFrom]", ((objEnquiry.FriendFrom != null && objEnquiry.FriendFrom != "") ? objEnquiry.FriendFrom : "N/A"));
                        body.Replace("[visit]", ((objEnquiry.FriendVisitingMonth != null && objEnquiry.FriendVisitingMonth != "") ? objEnquiry.FriendVisitingMonth : "N/A"));
                        if (objEnquiry.Type == "BOOK HOME VISIT")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day & time for home visit? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        else if (objEnquiry.Type == "PRE-BOOK STORE VISIT")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day&amp; time for STORE VISIT? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        else if (objEnquiry.Type == "BOOK ONLINE CONSULTATION")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day & time for online consultation? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        body.Replace("[MyNewHomes]", ((objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A"));
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[Field1]", (objEnquiry.Field1 != null && objEnquiry.Field1 != "") ? objEnquiry.Field1 : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? "Are you looking for? : " + objEnquiry.LookingFor : " ");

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
            return RedirectToAction("DarpancurtainsThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });

        }

        public ActionResult DarpancurtainsThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        public static bool ReCaptchaPassed(string gRecaptchaResponse)
        {
            HttpClient httpClient = new HttpClient();
            var res = httpClient.GetAsync($"https://www.google.com/recaptcha/api/siteverify?secret=6LfzgbcaAAAAAPzEpXtfqQqRTeifQRy3tcidecIT&response=" + gRecaptchaResponse).Result;
            if (res.StatusCode != HttpStatusCode.OK)
                return false;

            string JSONres = res.Content.ReadAsStringAsync().Result;
            dynamic JSONdata = JObject.Parse(JSONres);
            if (JSONdata.success != "true")
                return false;

            return true;
        }
        #endregion


        #region Darpan_Window_Blinds

        public ActionResult DarpanWindowsblinds(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult PostDarpanWindowsblindsEnquiry(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = objEnquiry.PhoneNo;
                objEnquiry.UpdatedBy = "Window Blinds";

                var image = "NA";
                var image2 = "NA";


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
                    objEnquiry.UpdatedDate = DateTime.UtcNow;
                }

                status = _Enquiries.PrebookInsertEnquiry(objEnquiry, ref image, ref image2);
                if (status == 1)
                {
                  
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
                        body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/WindowsBlinds/images/blind-styling-mob.jpg\"/><br />");
                        body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> | Email: <a href=\"mailto:promo@darpanfurnishings.com\">promo@darpanfurnishings.com</a></div>");
                        body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    }
                    else if (objEnquiry.Type == "BOOK HOME VISIT")
                    {
                        StringBuilder body1 = new StringBuilder();
                        body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/WindowsBlinds/images/blind-styling-mob.jpg\"/><br />");
                        body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> | Email: <a href=\"mailto:promo@darpanfurnishings.com\">promo@darpanfurnishings.com</a></div>");
                        body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    }
                    else
                    {
                        StringBuilder body1 = new StringBuilder();
                        body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/WindowsBlinds/images/blind-styling-mob.jpg\"/><br />");
                        body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> | Email: <a href=\"mailto:promo@darpanfurnishings.com\">promo@darpanfurnishings.com</a></div>");
                        body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                        BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());
                    }

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry for Curtain Fabrics Offer", 0, ref status2);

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
                        body.Replace("[FriendName]", ((objEnquiry.FriendName != null && objEnquiry.FriendName != "") ? "What spaces of your home need Blinds? " + objEnquiry.FriendName : "N /A"));
                        body.Replace("[FriendFrom]", ((objEnquiry.FriendFrom != null && objEnquiry.FriendFrom != "") ? objEnquiry.FriendFrom : "N/A"));
                        body.Replace("[visit]", ((objEnquiry.FriendVisitingMonth != null && objEnquiry.FriendVisitingMonth != "") ? objEnquiry.FriendVisitingMonth : "N/A"));
                        if (objEnquiry.Type == "BOOK HOME VISIT")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day & time for home visit? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        else if (objEnquiry.Type == "PRE-BOOK STORE VISIT")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day&amp; time for STORE VISIT? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        else if (objEnquiry.Type == "BOOK ONLINE CONSULTATION")
                        {
                            body.Replace("[FriendVisitingMonth]", ((objEnquiry.UpdatedDate != null && objEnquiry.UpdatedDate != DateTime.MinValue) ? "What would be a better day & time for online consultation? : " + objEnquiry.UpdatedDate.ToString("yyyy/MM/dd") : "N/A"));
                        }
                        body.Replace("[MyNewHomes]", ((objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A"));
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[Field1]", (objEnquiry.Field1 != null && objEnquiry.Field1 != "") ? objEnquiry.Field1 : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? "Are you looking for? : " + objEnquiry.LookingFor : " ");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                       // BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("DarpanWindowsblindsThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });

        }

        public ActionResult DarpanWindowsblindsThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #endregion

        #region 2022_Wallpapers

        public ActionResult Wallpapers2022(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PosWallpaper2022Enquiry(Entities.Enquires objEnquiry)
        {
           
                Int64 status = 0;
                if (objEnquiry != null)
                {
                    objEnquiry.IsActive = false;                    
                    objEnquiry.UpdatedBy = "Darpan Wallpapers";
                    status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                    if (status == 1)
                    {
                        int status1 = 0;
                        Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                        if (objTemplates != null && objTemplates.MailTemplateId != 0)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append(objTemplates.Description);
                            body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                            BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                        }

                        int status2 = 0;
                        Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry for New Home Styling Campaign", 0, ref status2);

                        if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append(objTemplates1.Description);
                            body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                            body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                            body.Replace("[Email]", objEnquiry.Email);
                            body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                            body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                            body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                            body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                            body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                            body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                            body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                            body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");
                            body.Replace("[ZipCode]", (objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A");

                            string tomail = ConfigurationManager.AppSettings["adminemail"];

                            //BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                        }
                        //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                    }
                    else
                    {
                        TempData["message"] = "Failed Transaction";
                    }
                }
                return RedirectToAction("Wallpapers2022Thankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });                     
        }

        public ActionResult Wallpapers2022Thankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }


        #endregion

        public ActionResult MattressExchangeOffer(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        [HttpPost]
        public ActionResult PostEnquiryExchangeOffers(Entities.Enquires objEnquiry, string ph = "")
        {

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.PhoneNo = ph + " " + objEnquiry.PhoneNo;
                
                objEnquiry.UpdatedBy = "Mattress Exchange Offer";
                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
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

                    StringBuilder body1 = new StringBuilder();
                    body1.Append("<img alt=\"Mattress Exchange Offers\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/MattressExchange/images/Mattress-Offer_Mailer_910x1300.jpg\"/><br />");
                    body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> | Email: <a href=\"mailto:promo@darpanfurnishings.com\">promo@darpanfurnishings.com</a></div>");
                    body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                    BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing - Mattress Exchange Offers", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
            }
            return RedirectToAction("MattressExchangeOfferThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }
        
        public ActionResult MattressExchangeOfferThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;
            return View();
        }

        #region bedsheets-offers
        public ActionResult bedsheetsoffers(string from = "")
        {
            ViewBag.From = from;
            return View();
        }
    
        public ActionResult PostEnquirybedsheetsoffers(Entities.Enquires objEnquiry, string ph = "")
        {
            Int64 EnquiryId = 0;

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.UpdatedBy = "Bed Sheet Offer";

                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    //StringBuilder body1 = new StringBuilder();
                    //body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/bedding-solution/img/last_banner_Desktop.jpg\"/><br />");
                    //body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                    //body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                   // BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body.ToString());

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("bedsheetsoffersThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs, id = EnquiryId });
        }
        public ActionResult bedsheetsoffersThankyou(string name, string from )
        {
            ViewBag.Name = name;
            ViewBag.From = from;
           
            return View();
        }
        #endregion

        #region combo-offers
        public ActionResult combooffers(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        public ActionResult PostEnquirycombooffers(Entities.Enquires objEnquiry, string ph = "")
        {
            Int64 EnquiryId = 0;

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.UpdatedBy = "combo offers";

                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    //StringBuilder body1 = new StringBuilder();
                    //body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/bedding-solution/img/last_banner_Desktop.jpg\"/><br />");
                    //body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                    //body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                    // BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body.ToString());

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        // BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("combooffersThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs });
        }
        public ActionResult combooffersThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;

            return View();
        }
        #endregion

        #region mattress-offers
        public ActionResult Mattressoffers(string from = "")
        {
            ViewBag.From = from;
            return View();
        }

        public ActionResult PostEnquiryMattressoffers(Entities.Enquires objEnquiry, string ph = "")
        {
            Int64 EnquiryId = 0;

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.UpdatedBy = "Mattress offers";

                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    //StringBuilder body1 = new StringBuilder();
                    //body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/Mattressoffer/img/last_banner_Desktop.jpg\"/><br />");
                    //body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                    //body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                    //BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("MattressoffersThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs, id = EnquiryId });
        }
        public ActionResult MattressoffersThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;

            return View();
        }
        #endregion

        #region NewHomeOwners
        public ActionResult NewHomeOwners(string from = "")
        {
            ViewBag.From = from;
            return View();
        }
        public ActionResult PostEnquiryNewHomeOwners(Entities.Enquires objEnquiry, string ph = "")
        {
            Int64 EnquiryId = 0;

            Int64 status = 0;
            if (objEnquiry != null)
            {
                objEnquiry.IsActive = false;
                objEnquiry.UpdatedBy = "New Home Owners";

                status = _Enquiries.ArchitectsInsertEnquiry(objEnquiry);
                if (status == 1)
                {
                    int status1 = 0;
                    Entities.MailTemplates objTemplates = _MailTemplates.GetMailTemplateById("User Enquiry Darpan Furnishing", 0, ref status1);

                    if (objTemplates != null && objTemplates.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));

                        BLL.Common.SendMail(objEnquiry.Email, objTemplates.Subject, body.ToString());
                    }

                    //StringBuilder body1 = new StringBuilder();
                    //body1.Append("<img alt=\"Direct Campaign\" width=\"1000\" src=\"http://nri.darpanfurnishings.com/bedding-solution/img/last_banner_Desktop.jpg\"/><br />");
                    //body1.Append("<br /><div style=\"text-align:center; font-size:18px;\">Call: <a href=\"tel:+919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"tel:+919642528833\">+919642528833</a> | WhatsApp: <a href=\"https://api.whatsapp.com/send?phone=919642528833\" data-placement=\"bottom\" data-toggle=\"tooltip\" title=\"\" data-original-title=\"WhatsApp\">+91 9642528833</a> </div>");
                    //body1.Append("<br /><br />Thank You,<br />Darpan Furnishings</p>");

                    //BLL.Common.SendMail(objEnquiry.Email, "Thank You for Submitting Enquiry - Darpan Furnishings", body1.ToString());

                    int status2 = 0;
                    Entities.MailTemplates objTemplates1 = _MailTemplates.GetMailTemplateById("Admin Enquiry Darpan Furnishing", 0, ref status2);

                    if (objTemplates1 != null && objTemplates1.MailTemplateId != 0)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(objTemplates1.Description);
                        body.Replace("[usersiteurl]", ConfigurationManager.AppSettings["baseurl"].ToString());
                        body.Replace("[USERNAME]", BLL.Common.UppercaseFirst(objEnquiry.Name));
                        body.Replace("[Email]", objEnquiry.Email);
                        body.Replace("[VisitingMonth]", objEnquiry.VisitingMonth != null ? objEnquiry.VisitingMonth : "N/A");
                        body.Replace("[Type]", objEnquiry.Type != null ? objEnquiry.Type : "N/A");
                        body.Replace("[Iam]", (objEnquiry.Iam != null && objEnquiry.Iam != "") ? objEnquiry.Iam : "N/A");
                        body.Replace("[PhoneNo]", ((objEnquiry.PhoneNo != null && objEnquiry.PhoneNo != "") ? objEnquiry.PhoneNo : "N/A"));
                        body.Replace("[ZipCode]", ((objEnquiry.ZipCode != null && objEnquiry.ZipCode != "") ? objEnquiry.ZipCode : "N/A"));
                        body.Replace("[HeardAbtUs]", (objEnquiry.HeardAbtUs != null && objEnquiry.HeardAbtUs != "") ? objEnquiry.HeardAbtUs : "N/A");
                        body.Replace("[LookingFor]", (objEnquiry.LookingFor != null && objEnquiry.LookingFor != "") ? objEnquiry.LookingFor : "N/A");
                        body.Replace("[Country]", (objEnquiry.Country != null && objEnquiry.Country != "") ? objEnquiry.Country : "N/A");
                        body.Replace("[MyNewHomes]", (objEnquiry.MyNewHomes != null && objEnquiry.MyNewHomes != "") ? objEnquiry.MyNewHomes : "N/A");

                        string tomail = ConfigurationManager.AppSettings["adminemail"];

                        BLL.Common.SendMail(tomail, "Enquiry Details of " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(objEnquiry.Name) + " on " + DateTime.Now.ToString("MMM dd - yyyy") + " - Darpan Furnishings", body.ToString());
                    }
                    //TempData["message"] = "<div class=\"success closable\">Thanks for contacting Project Name. We will be in touch with you soon.</div>";                    
                }
                else
                {
                    TempData["message"] = "Failed Transaction";
                }
            }
            return RedirectToAction("NewHomeOwnersThankyou", "Home", new { name = objEnquiry.Name, from = objEnquiry.HeardAbtUs, id = EnquiryId });
        }
        public ActionResult NewHomeOwnersThankyou(string name, string from)
        {
            ViewBag.Name = name;
            ViewBag.From = from;

            return View();
        }
        #endregion
    
    }
}
