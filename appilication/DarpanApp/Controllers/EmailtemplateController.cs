using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml;

namespace DarpanApp.Controllers
{
    [Models.SessionClass.SessionExpireFilter]
    public class EmailtemplateController : Controller
    {
        public ActionResult Index()
        {
            DataTable dt = xmlbind();
            string MailTitle = "";
            string MailSubject = "";
            string MailContent = "";
            int status = 0;

            if (dt.Rows.Count == 1)
            {
                MailTitle = dt.Rows[0]["title"].ToString();
                MailSubject = dt.Rows[0]["subject"].ToString();
                MailContent = Server.UrlDecode(dt.Rows[0]["content"].ToString());
                status = 1;
            }
            else
            {
                status = -1;
            }

            ViewBag.MailTitle = MailTitle;
            ViewBag.MailSubject = MailSubject;
            ViewBag.MailContent = MailContent;
            ViewBag.status = status;

            return View();
        }

        [ValidateInput(false)]
        [HttpPost]
        public ActionResult Update(string MailTitle = "", string MailSubject = "", string MailContent = "")
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "utf-8", null);
                XmlElement rootNode = doc.CreateElement("records");

                XmlElement title = doc.CreateElement("title");
                title.InnerText = MailTitle;
                rootNode.AppendChild(title);

                XmlElement subject = doc.CreateElement("subject");
                subject.InnerText = MailSubject;
                rootNode.AppendChild(subject);

                XmlElement content = doc.CreateElement("content");
                content.InnerText = Server.UrlEncode(MailContent);
                rootNode.AppendChild(content);

                doc.AppendChild(xmlDeclaration);
                doc.AppendChild(rootNode);
                doc.Save(ConfigurationSettings.AppSettings["xmlpath"].ToString() + "mailTemplate.xml");

                TempData["message"] = "<div class=\"success\">Updated Mail Template Successfully</div>";
            }
            catch
            {
                TempData["message"] = "<div class=\"error\">Failed updating mail template.</div>";
            }
            return RedirectToAction("Index", "Emailtemplate");
        }

        public static DataTable xmlbind()
        {
            DataTable dt = new DataTable();
            if (System.IO.File.Exists(ConfigurationSettings.AppSettings["xmlpath"].ToString() + "/mailTemplate.xml"))
            {
                DataSet ds = new DataSet();
                ds.ReadXml(ConfigurationSettings.AppSettings["xmlpath"].ToString() + "/mailTemplate.xml");

                dt = ds.Tables[0];
            }
            return dt;
        }
    }
}
