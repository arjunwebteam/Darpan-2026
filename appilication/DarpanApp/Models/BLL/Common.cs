using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Web.Security;
using System.IO;
using System.Web.Mail;
using System.Configuration;
using System.Web.Configuration;
using System.Net.Configuration;
using System.Net.Mail;
using System.Xml;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using System.Net.Sockets;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Threading.Tasks;
using RestSharp;
using System.Collections.Specialized;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading;
using Newtonsoft.Json.Linq;





namespace DarpanApp.BLL
{
    public class Common
    {

        //public static string GetLatitudeLongitude(string address)
        //{
        //    string result = string.Empty;
        //    //Get geocode response
        //    WebClient Client = new WebClient();
        //    using (Stream strm = Client.OpenRead(address))
        //    {
        //        StreamReader sr = new StreamReader(strm);
        //        result = sr.ReadToEnd();
        //    }
        //    //Deserialize into .Net object
        //    JavaScriptSerializer jss = new JavaScriptSerializer();
        //    MyGeoCodeResponse _MyGeoCodeResponse = jss.Deserialize<MyGeoCodeResponse>(result);

        //    string _latitude = _MyGeoCodeResponse.results[0].geometry.location.lat;
        //    string _longitude = _MyGeoCodeResponse.results[0].geometry.location.lng;

        //    return _latitude + "," + _longitude;
        //}

        public static string SetPaging(string pagestyle, Int64 RecordsPerPage, ref Int64 TotalRecords, Int64 CurrentPageNo)
        {
            Int64 Page_Mod = default(Int64);
            Int64 Page_Size = default(Int64);
            StringBuilder sbPage_HTML = new StringBuilder();
            string strRet = string.Empty;
            string strRSS = string.Empty;
            Int64 Page_Mid = 0;
            Int64 MaxPageSize = 5;

            if (TotalRecords > RecordsPerPage)
            {
                Page_Mid = (MaxPageSize / 2);
                Page_Mid = Page_Mid + 1;

                if (RecordsPerPage > 0)
                {
                    Page_Mod = TotalRecords % RecordsPerPage;
                    Page_Size = (TotalRecords / RecordsPerPage);
                    if (Page_Mod > 0)
                    {
                        Page_Size = Page_Size + 1;
                    }
                }
                else
                {
                    Page_Size = 1;
                }

                if ((Page_Size > 1))
                {
                    Int64 Start = ((CurrentPageNo - 1) * RecordsPerPage) + 1;
                    Int64 End = ((CurrentPageNo - 1) * RecordsPerPage) + RecordsPerPage;
                    if (End > TotalRecords)
                        End = TotalRecords;
                    sbPage_HTML.Append("<div class='" + pagestyle + "'><ul>");
                    //sbPage_HTML.Append("<div class='pagination'>v><ul>");
                    //sbPage_HTML.Append("<li>Showing " + Start.ToString() + " - " + End.ToString() + " of " + TotalRecords.ToString() + "</li><li>&nbsp</li><li>&nbsp</li><li>&nbsp</li>");
                    // sbPage_HTML.Append("<div class='pagination'></div><div class='pager'>");
                }

                bool isShow_Forward = true;

                if (CurrentPageNo > Page_Mid)
                {
                    sbPage_HTML.Append("<li><a id='Prev'>" + "Prev" + "</a></li>");
                }

                for (int i = 1; i <= MaxPageSize; i++)
                {
                    Int64 PageId = default(Int64);
                    if (CurrentPageNo > Page_Mid)
                    {
                        PageId = CurrentPageNo + (i - Page_Mid);
                    }
                    else
                    {
                        PageId = i;
                    }
                    if (PageId <= Page_Size)
                    {
                        if (Convert.ToInt64(CurrentPageNo) == PageId)
                        {
                            sbPage_HTML.Append("<li class='active'><a>" + PageId.ToString() + "</a></li>");

                        }
                        else
                        {
                            sbPage_HTML.Append("<li><a id='" + PageId.ToString() + "'>" + PageId.ToString() + "</a></li>");
                            //sbPage_HTML.Append("<a id='pgr_" + PageId.ToString() + "' href='?pageno=" + PageId.ToString() + "'>" + PageId.ToString() + "</a>");

                        }
                    }
                    if (PageId == Page_Size)
                    {
                        isShow_Forward = false;
                    }
                }


                if (isShow_Forward == true)
                {
                    sbPage_HTML.Append("<li><a id='Next'>" + "Next" + "</a></li>");
                }

                if ((Page_Size > 1))
                {
                    sbPage_HTML.Append("</ul></div>");
                }

            }

            strRet = sbPage_HTML.ToString();
            return strRet;
        }

        public static string SetPagingWithUrl(string pagestyle, Int64 RecordsPerPage, ref Int64 TotalRecords, Int64 CurrentPageNo, string PreUrl, string PostUrl)
        {
            Int64 Page_Mod = default(Int64);
            Int64 Page_Size = default(Int64);
            StringBuilder sbPage_HTML = new StringBuilder();
            string strRet = string.Empty;
            string strRSS = string.Empty;
            Int64 Page_Mid = 0;
            Int64 MaxPageSize = 5;

            if (TotalRecords > RecordsPerPage)
            {
                Page_Mid = (MaxPageSize / 2);
                Page_Mid = Page_Mid + 1;

                if (RecordsPerPage > 0)
                {
                    Page_Mod = TotalRecords % RecordsPerPage;
                    Page_Size = (TotalRecords / RecordsPerPage);
                    if (Page_Mod > 0)
                    {
                        Page_Size = Page_Size + 1;
                    }
                }
                else
                {
                    Page_Size = 1;
                }

                if ((Page_Size > 1))
                {
                    Int64 Start = ((CurrentPageNo - 1) * RecordsPerPage) + 1;
                    Int64 End = ((CurrentPageNo - 1) * RecordsPerPage) + RecordsPerPage;
                    if (End > TotalRecords)
                        End = TotalRecords;
                    sbPage_HTML.Append("<div class='" + pagestyle + "'><ul>");
                    //sbPage_HTML.Append("<div class='pagination'>v><ul>");
                    //sbPage_HTML.Append("<li>Showing " + Start.ToString() + " - " + End.ToString() + " of " + TotalRecords.ToString() + "</li><li>&nbsp</li><li>&nbsp</li><li>&nbsp</li>");
                    // sbPage_HTML.Append("<div class='pagination'></div><div class='pager'>");
                }

                bool isShow_Forward = true;

                if (CurrentPageNo > Page_Mid)
                {
                    sbPage_HTML.Append("<li><a href=\"" + PreUrl + "page-" + (CurrentPageNo - 1) + "/" + PostUrl + "\">" + "Prev" + "</a></li>");
                }

                for (int i = 1; i <= MaxPageSize; i++)
                {
                    Int64 PageId = default(Int64);
                    if (CurrentPageNo > Page_Mid)
                    {
                        PageId = CurrentPageNo + (i - Page_Mid);
                    }
                    else
                    {
                        PageId = i;
                    }
                    if (PageId <= Page_Size)
                    {
                        if (Convert.ToInt64(CurrentPageNo) == PageId)
                        {
                            sbPage_HTML.Append("<li class='active'><a>" + PageId.ToString() + "</a></li>");

                        }
                        else
                        {
                            sbPage_HTML.Append("<li><a href=\"" + PreUrl + "page-" + PageId.ToString() + "/" + PostUrl + "\">" + PageId.ToString() + "</a></li>");
                            //sbPage_HTML.Append("<a id='pgr_" + PageId.ToString() + "' href='?pageno=" + PageId.ToString() + "'>" + PageId.ToString() + "</a>");

                        }
                    }
                    if (PageId == Page_Size)
                    {
                        isShow_Forward = false;
                    }
                }


                if (isShow_Forward == true)
                {
                    sbPage_HTML.Append("<li><a href=\"" + PreUrl + "page-" + (CurrentPageNo + 1) + "/" + PostUrl + "\">" + "Next" + "</a></li>");
                }

                if ((Page_Size > 1))
                {
                    sbPage_HTML.Append("</ul></div>");
                }

            }

            strRet = sbPage_HTML.ToString();
            return strRet;
        }

        public static string datetimefn(string dt)
        {
            try
            {
                if (dt != null)
                {
                    if (Convert.ToDateTime(dt).ToString("dd-MM-yyyy") != null && Convert.ToDateTime(dt).ToString("dd-MM-yyyy").Trim() != "")
                    {
                        if (Convert.ToDateTime(dt).ToString("dd-MM-yyyy") != "01-01-1900")
                        {
                            dt = Convert.ToDateTime(dt).ToString("dd-MM-yyyy");
                        }
                        else
                        {
                            dt = "";
                        }
                    }
                    else
                    {
                        dt = "";
                    }
                }
            }
            catch (Exception ex)
            {
                dt = ex.Message;
            }

            return dt;
        }

        public static string dteditfn(string dt)
        {
            try
            {
                if (dt != null)
                {
                    if (Convert.ToDateTime(dt).ToString("MM-dd-yyyy") != null && Convert.ToDateTime(dt).ToString("MM-dd-yyyy").Trim() != "")
                    {
                        if (Convert.ToDateTime(dt).ToString("MM-dd-yyyy") != "01-01-1900")
                        {
                            dt = Convert.ToDateTime(dt).ToString("MM-dd-yyyy");
                        }
                        else
                        {
                            dt = "";
                        }
                    }
                    else
                    {
                        dt = "";
                    }
                }
            }
            catch (Exception ex)
            {
                dt = ex.Message;
            }

            return dt;
        }

        public static string mvalue(string value)
        {
            if (value.Length == 0 || Convert.ToInt64(value) == 0)
            {
                return "";
            }
            else
            {
                System.Globalization.NumberFormatInfo nfi;
                nfi = new NumberFormatInfo();
                nfi.CurrencySymbol = "";
                value = string.Format(nfi, "{0:C0}", Convert.ToInt64(value));
                return value;
            }
        }

        public static string ShortString(string value, int len)
        {
            if (value.Length > len)
            {
                value = value.Substring(0, len);
                value = value.Substring(0, (value.LastIndexOf(" "))) + "...";
            }

            return value;
        }

        public static void ExportToSpreadsheet(DataTable dt, string name)
        {

            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader(
                "content-disposition", string.Format("attachment; filename={0}", name + ".xls"));
            HttpContext.Current.Response.ContentType = "application/ms-excel";

            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {
                    //  Create a form to contain the grid
                    Table table = new Table();

                    GridView gv = new GridView();
                    gv.DataSource = dt;
                    gv.DataBind();

                    //  add the header row to the table
                    if (gv.HeaderRow != null)
                    {
                        table.Rows.Add(gv.HeaderRow);
                    }

                    //  add each of the data rows to the table
                    foreach (GridViewRow row in gv.Rows)
                    {
                        table.Rows.Add(row);
                    }

                    //  add the footer row to the table
                    if (gv.FooterRow != null)
                    {
                        table.Rows.Add(gv.FooterRow);
                    }

                    table.RenderControl(htw);

                    //  render the htmlwriter into the response
                    HttpContext.Current.Response.Write(sw.ToString());
                    HttpContext.Current.Response.End();
                }
            }
        }

        public static void SendMailBKP(string to, string subject, string body)
        {
            try
            {
                string fromemail = ConfigurationManager.AppSettings["fromemail"];
                string[] emails = to.Split(',');
                foreach (string recipientemail in emails)
                {
                    Configuration config = WebConfigurationManager.OpenWebConfiguration(HttpContext.Current.Request.ApplicationPath);
                    MailSettingsSectionGroup settings = (MailSettingsSectionGroup)config.GetSectionGroup("system.net/mailSettings");
                    MailAddress from = new MailAddress(fromemail);
                    MailAddress to1 = new MailAddress(recipientemail);
                    System.Net.Mail.MailMessage mm = new System.Net.Mail.MailMessage(from, to1);
                    mm.BodyEncoding = Encoding.UTF8;
                    mm.Subject = subject;
                    mm.Body = body;
                    mm.Priority = System.Net.Mail.MailPriority.High;
                    mm.IsBodyHtml = true;
                    System.Net.Mail.SmtpClient Client = new System.Net.Mail.SmtpClient(settings.Smtp.Network.Host, settings.Smtp.Network.Port);
                    Client.Credentials = new System.Net.NetworkCredential(settings.Smtp.Network.UserName, settings.Smtp.Network.Password);
                    if (ConfigurationManager.AppSettings["EnableSsl"] == "true")
                    { Client.EnableSsl = true; }
                    else { Client.EnableSsl = false; }
                    Client.Send(mm);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string SendMail(string toEmail, string subject, string bodyContent)
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string senderEmail = ConfigurationManager.AppSettings["adminemail"].ToString();
            String to = toEmail;
            string senderName = ConfigurationManager.AppSettings["mailname"].ToString();
            string recipientName = ConfigurationManager.AppSettings["mailname"].ToString();

            var client = new RestClient("https://api.brevo.com/v3/smtp/email");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            //request.AddHeader("api-key", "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");
            request.AddHeader("api-key", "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");
            request.AddHeader("Cookie", "__cf_bm=7kmPe.jXN.sX1d1haElqTiBmnOHuyngn8hDeM25QOHE-1697541054-0-AeerXw5guGGB46IqGh5PXa961aZe4dBeTXyeyrGXwlylyEJHzjR3aCost7xionooYdtuMLmOXlvTGymoDARalPE=");

            var emailBody = new
            {
                sender = new
                {
                    name = senderName,
                    email = senderEmail
                },
                to = new[]
                {
            new
            {
               name = recipientName,
                email = to

            }
        },
                htmlContent = bodyContent,
                subject = subject,
                replyTo = new
                {
                    email = senderEmail,
                    name = senderName
                },
                tags = new[] { "tag1", "tag2" }
            };

            var body = JsonConvert.SerializeObject(emailBody);
            request.AddParameter("application/json", body, ParameterType.RequestBody);

            IRestResponse response = client.Execute(request);
            var mailResponse = response.Content;
            return mailResponse;
        }

        //[HttpGet]
        //public static async Task SendMail(string to, string subject, string body)
        //{
        //    try
        //    {
        //        string[] emails = to.Split(',');
        //        string from1 = ConfigurationManager.AppSettings["fromemail"].ToString();
        //        foreach (string recipientemail in emails)
        //        {
        //            var client = new SendGridClient(ConfigurationManager.AppSettings["GridMailKey"]);
        //            var frommail = new EmailAddress(from1, ConfigurationManager.AppSettings["mailname"]);
        //            var tomail = new EmailAddress(recipientemail);
        //            var htmlContent = body;
        //            var msg = MailHelper.CreateSingleEmail(frommail, tomail, subject, "", htmlContent);
        //            var response = await client.SendEmailAsync(msg);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        public static string verify(string str)
        {
            str = (str == "Select" ? "" : str);
            str = (str == "1/1/1900 12:00:00 AM" ? "" : str);
            str = (str == "0" ? "" : str);

            DateTime dt = new DateTime();

            if (DateTime.TryParse(str, out dt))
            {
                str = datetimefn(str);
            }

            return str;
        }

        public static void GetCountryNames(DropDownList dropDown)
        {
            Hashtable h = new Hashtable();
            Dictionary<string, string> objDic = new Dictionary<string, string>();

            foreach (CultureInfo ObjCultureInfo in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
            {
                RegionInfo objRegionInfo = new RegionInfo(ObjCultureInfo.Name);
                if (!objDic.ContainsKey(objRegionInfo.EnglishName))
                {
                    objDic.Add(objRegionInfo.EnglishName, objRegionInfo.TwoLetterISORegionName.ToLower());
                }
            }
            SortedList<string, string> sortedList = new SortedList<string, string>(objDic);
            foreach (KeyValuePair<string, string> val in sortedList)
            {
                dropDown.Items.Add(new ListItem(val.Key, val.Key));
            }
            dropDown.Items.Insert(0, new ListItem("Select", "Select"));
            dropDown.Items.Insert(1, new ListItem("Other Country", "Other"));
        }

        public static string StripTagsCharArray(string source)
        {
            char[] array = new char[source.Length];
            int arrayIndex = 0;
            bool inside = false;

            for (int i = 0; i < source.Length; i++)
            {
                char let = source[i];
                if (let == '<')
                {
                    inside = true;
                    continue;
                }
                if (let == '>')
                {
                    inside = false;
                    continue;
                }
                if (!inside)
                {
                    array[arrayIndex] = let;
                    arrayIndex++;
                }
            }
            return new string(array, 0, arrayIndex);
        }

        public static void Resize(string sourceFile, string displayFilePath, string imgType, int width, int height)
        {
            int displayWidth = 0;
            int displayHeight = 0;

            using (var DisplayBmp = new Bitmap(sourceFile))
            {
                float currentwidth = (float)DisplayBmp.Width;
                float Currentheight = (float)DisplayBmp.Height;
                float i, j;
                if (currentwidth >= width)
                {
                    // Applies to Horizantal images
                    if (currentwidth > Currentheight)
                    {
                        i = (Currentheight / currentwidth);
                        j = i * width;
                        displayWidth = width;
                        displayHeight = Convert.ToInt32(j);
                    }
                    // Applies to Vertical images
                    else
                    {
                        if (Currentheight >= height)
                        {
                            i = (currentwidth / Currentheight);
                            j = i * height;
                            displayHeight = height;
                            displayWidth = Convert.ToInt32(j);
                        }
                        else
                        {
                            displayWidth = Convert.ToInt32(currentwidth);
                            displayHeight = Convert.ToInt32(Currentheight);
                        }
                    }
                }
                else
                {
                    displayWidth = Convert.ToInt32(currentwidth);
                    displayHeight = Convert.ToInt32(Currentheight);
                }

                // Create a new instance for thumbnail.
                var displaySize = new Size(displayWidth, displayHeight);

                // naming according to the type
                string _imgtype = "";

                switch (imgType)
                {
                    case "thumb":
                        _imgtype = "thumb_";
                        break;
                    case "normal":
                        _imgtype = "";
                        break;
                    default:
                        break;
                }

                var displayFile = Path.GetFileNameWithoutExtension(sourceFile) + ".jpg";

                // Set thumbnail file path into a variable.
                var destinationFile = displayFilePath + "\\" + _imgtype + displayFile; //Change the thumbnail path if you want

                // Create Bitmap image from source image and thumb size object
                using (var display = new Bitmap(DisplayBmp, displaySize))
                {
                    // Create Graphics object from original Image
                    using (Graphics g = Graphics.FromImage(display))
                    {
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                        //Set Image codec of JPEG type, the index of JPEG codec is "1"
                        System.Drawing.Imaging.ImageCodecInfo codec = System.Drawing.Imaging.ImageCodecInfo.GetImageEncoders()[1];

                        //Set the parameters for defining the quality of the thumbnail... here it is set to 100%
                        var eParams = new System.Drawing.Imaging.EncoderParameters(1);
                        eParams.Param[0] = new System.Drawing.Imaging.EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 95L);

                        //Now draw the image on the instance of thumbnail Bitmap object
                        g.DrawImage(DisplayBmp, new Rectangle(0, 0, display.Width, display.Height));

                        //Thumbnail saved into specified path
                        display.Save(destinationFile, codec, eParams);
                    }
                }
            }
        }

        public static string FileUpload(HttpPostedFileBase file, string _tempFolder, string _imgPath, Int32 _thumbwidth, Int32 _thumbheight, Int32 _normalwidth, Int32 _normalheigth)
        {
            string path = ConfigurationManager.AppSettings["uploadPath"].ToString() + _tempFolder;
            string path1 = ConfigurationManager.AppSettings["uploadPath"].ToString() + _imgPath;

            file.SaveAs(path + file.FileName);

            Resize(path + file.FileName, path1, "thumb", _thumbwidth, _thumbheight);
            Resize(path + file.FileName, path1, "normal", _normalwidth, _normalheigth);

            return file.FileName;
        }

        public static string EncodeURL(string input)
        {
            if (input != null && input != "")
            {
                return Regex.Replace(input.Trim().Replace("/", "_").Replace(" ", "-").ToLower(), @"([^a-zA-Z0-9_-]|^\s)", string.Empty);
            }
            else { return input; }
        }

        public static string DecodeURL(string input)
        {
            return System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(input.Trim().Replace("_", "/").Replace("-", " ").Replace(".", "-"));
        }

        //public static string Captcha()
        //{
        //    string str = CaptchaImage.GenerateRandomCode(CaptchaType.AlphaNumeric, 6); //creating the strting to show in CAPTCHA image
        //    return str;
        //}

        public static Guid generateGUID()
        {
            return Guid.NewGuid();
        }

        public static string UppercaseFirst(string s)
        {
            // Check for empty string.
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            // Return char and concat substring.
            return char.ToUpper(s[0]) + s.Substring(1);
        }

        public static string ValidateImage(string absoluteUrl, string defaultUrl)
        {
            Uri myUri = null;
            if (Uri.TryCreate(absoluteUrl, UriKind.Absolute, out myUri))
            {
                using (WebClient client = new WebClient())
                {
                    try
                    {
                        using (Stream stream = client.OpenRead(myUri))
                        {
                            System.Drawing.Image image = System.Drawing.Image.FromStream(stream);
                            return (image != null) ? absoluteUrl : defaultUrl;
                        }
                    }
                    catch (ArgumentException)
                    {
                        return defaultUrl;
                    }
                    catch (WebException)
                    {
                        return defaultUrl;
                    }
                }
            }
            else
            {
                return defaultUrl;
            }
        }

        public static string DisplayAs12HourTime(string timeValue)
        {
            TimeSpan ts = new TimeSpan();
            if (Convert.IsDBNull(timeValue) && !TimeSpan.TryParse(timeValue, out ts))
            {
                return "N/A";
            }
            else
            {
                ts = TimeSpan.Parse(timeValue);
                if (ts.Hours >= 12)
                {
                    return String.Format("{0:#0}:{1:00} PM", ts.Hours - 12, ts.Minutes);
                }
                else
                {
                    return String.Format("{0:#0}:{1:00} AM", ts.Hours, ts.Minutes);
                }
            }
        }

        public static DateTime ConvertPayPalDateTime(string payPalDateTime)
        {
            CultureInfo enUS = new CultureInfo("en-US");
            // accept a few different date formats because of PST/PDT timezone and slight month difference in sandbox vs. prod.
            string[] dateFormats = { "HH:mm:ss MMM dd, yyyy PST", "HH:mm:ss MMM. dd, yyyy PST", "HH:mm:ss MMM dd, yyyy PDT", "HH:mm:ss MMM. dd, yyyy PDT",
                             "HH:mm:ss dd MMM yyyy PST", "HH:mm:ss dd MMM. yyyy PST", "HH:mm:ss dd MMM yyyy PDT", "HH:mm:ss dd MMM. yyyy PDT"};
            DateTime outputDateTime;

            DateTime.TryParseExact(payPalDateTime, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out outputDateTime);

            // convert to local timezone
            TimeZoneInfo hwZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");

            outputDateTime = TimeZoneInfo.ConvertTime(outputDateTime, hwZone, TimeZoneInfo.Local);

            return outputDateTime;
        }

        public static string GetTemplate(string Name, string baseurl)
        {

            return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#ff6600; line-height:22px\"><font style=\"color:#ff6600; font-size:16px; font-family:Tahoma\"><b>Please flash this at our stores to avail offers.</b></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>2. Free design consultancy. <br>3. Upto 50% off on selected Curtain Fabric <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20% discount on fabric. Send an enquiry, show the enquiry email <br>5. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Carpet Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Carpets 20% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Pillows Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Pillows Buy 1 Get 1 Free <br>2. Quilts & Comforters 50% off<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Bed & Bath Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Bed & Bath 50% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Artefacts Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Upto 50% off on selected Artefacts <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Crockery Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br />1. Crockery 20% OFF CORELLE <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Wallpapers 20% OFF <br><span style=\"padding-left:20px\"><b>A.</b> 20% discount on wallpapers.</span><br><span style=\"padding-left:20px\"><b>B.</b> Free home Visit and Estimate</span><br><span style=\"padding-left:20px\"><b>C.</b> Free Design Consultancy</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\"> Mattress offer</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\"><!--1. Classy Comforter 50% OFF <br>--><!-- 2. Quality Quilts 50% OFF <br>3. Bespoke Bed Sheets 50% OFF<br>4. Perfect Pillows 50% OFF<br>-->1. Magnificent Mattress offer<br>Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress<br><span style=\"padding-left:20px\"><b>A.</b> Free 1-Week-Trial</span><br><span style=\"padding-left:20px\"><b>B.</b> 20% OFF on new mattress* (Spring Air, Spring well, Spring fit, Magniflex, MM foam) on <br><span style=\"padding-left:35px\"> Payments by Cash or Credit Card.</span></span><br><span>EMI option is available on Selected Credit Cards, Through, Bajaj Finance: Zero Down payment.</span><br><span>To know more offers on other mattress Brands, please visit the Stores</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Jan 2018).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">NRI's Phone Number : +91 88863 45662<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 96425 28833<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"www.darpanfurnishings.com\">www.darpanfurnishings.com</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";

            //Septenber month 9th 17 template bkp
            //return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#ff6600; line-height:22px\"><font style=\"color:#ff6600; font-size:16px; font-family:Tahoma\"><b>Please flash this at our stores to avail offers.</b></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>2. Free design consultancy. <br>3. 20% discount on fabric. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th Sep 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20% discount on fabric. Send an enquiry, show the enquiry email <br>5. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th Sep 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Carpet Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Carpets 20% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th Sep 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\"> Mattress offer</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\"><!--1. Classy Comforter 50% OFF <br>--><!--     2. Quality Quilts 50% OFF <br>3. Bespoke Bed Sheets 50% OFF<br>4. Perfect Pillows 50% OFF<br>-->1. Magnificent Mattress offer<br>Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress<br><span style=\"padding-left:20px\"><b>A.</b> Free Home Delivery</span><br><span style=\"padding-left:20px\"><b>B.</b> 20% OFF on new mattress (Spring Air, Spring well, Spring fit, Magniflex, MM foam).</span><br><span style=\"padding-left:20px\"><b>C.</b> To know more offers on other mattress Brands, please visit the Stores</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th Sep 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">NRI's Phone Number : +91 88863 45662<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 96425 28833<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"www.darpanfurnishings.com\">www.darpanfurnishings.com</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";

            //July Month 7th 2017 Template bkp
            //return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#ff6600; line-height:22px\"><font style=\"color:#ff6600; font-size:16px; font-family:Tahoma\"><b>Please flash this at our stores to avail offers.</b></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>2. Free design consultancy. <br>3. 20% discount on fabric. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20% discount on fabric. Send an enquiry, show the enquiry email <br>5. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\"> Mattress offer</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\"><!--1. Classy Comforter 50% OFF <br>--><!--     2. Quality Quilts 50% OFF <br>3. Bespoke Bed Sheets 50% OFF<br>4. Perfect Pillows 50% OFF<br>-->1. Magnificent Mattress offer<br>Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress<br><span style=\"padding-left:20px\"><b>A.</b> FREE 1-Week-Trial. (On selected participating Brands)</span><br><span style=\"padding-left:20px\"><b>B.</b> 20% Off on Mattress Brands (Spring Air, Spring well, Spring fit, Magniflex, MM foam).</span><br><span style=\"padding-left:20px\"><b>C.</b> To know more offers on other mattress Brands, please visit the Stores</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home Visit and Estimate. <br>2. Free design consultancy. <br>3. 20% discount on wallpapers & FREE Laying. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Lifestyle Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Crockery 20% OFF <br>2. Carpets 20% OFF <br>3. Artefacts 15% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">NRI's Phone Number : +91 88863 45662<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 96425 28833<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"www.darpanfurnishings.com\">www.darpanfurnishings.com</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";
            //return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#ff6600; line-height:22px\"><font style=\"color:#ff6600; font-size:16px; font-family:Tahoma\"><b>Please flash this at our stores to avail offers.</b></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>2. Free design consultancy. <br>3. 20% discount on fabric. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20% discount on fabric. Send an enquiry, show the enquiry email <br>5. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Mattress Offer</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\"><!--1. Classy Comforter 50% OFF <br>--><!--     2. Quality Quilts 50% OFF <br>3. Bespoke Bed Sheets 50% OFF<br>4. Perfect Pillows 50% OFF<br>-->1. Magnificent Mattress offer<br>Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress<br><span style=\"padding-left:20px\"><b>A.</b> FREE 1-Week-Trial.</span><br><span style=\"padding-left:20px\"><b>B.</b> 20% Off on Mattress Brands (Spring Air, Spring well, Spring fit, Magniflex, MM foam).</span><br><span style=\"padding-left:20px\"><b>C.</b> To know more offers on other mattress Brands Please visit the Stores</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home Visit and Estimate. <br>2. Free design consultancy. <br>3. 20% discount on wallpapers & FREE Laying. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Lifestyle Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Crockery 20% OFF <br>2. Carpets 20% OFF <br>3. Artefacts 15% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">NRI's Phone Number : +91 88863 45662<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 96425 28833<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"www.darpanfurnishings.com\">www.darpanfurnishings.com</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";
            //return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Mattress Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress <br><br>1. FREE 1-Week-Trial. <br>2. 20% OFF on new mattress. <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a></font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20 % discount on fabric. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Mar 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>3. Free design consultancy. <br>4. 20 % discount on fabric. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Mar 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers </font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate.<br>2. Free design consultancy. <br>3. 20 % discount on wallpapers & FREE Laying. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Mar 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 88863 45662<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"" + baseurl + "\">" + baseurl + "</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";
        }

        public static string BeddingGetTemplate(string Name, string baseurl)
        {
            return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#ff6600; line-height:22px\"><font style=\"color:#ff6600; font-size:16px; font-family:Tahoma\"><b>Please flash this at our stores to avail offers.</b></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>2. Free design consultancy. <br>3. 20% discount on fabric. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Oct 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20% discount on fabric. Send an enquiry, show the enquiry email <br>5. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Oct 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Carpet Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Carpets 20% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Oct 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Crockery Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td>                      <td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br />1. Crockery 20% OFF CORELLE <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Oct 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Wallpapers 20% OFF <br><span style=\"padding-left:20px\"><b>A.</b> 20% discount on wallpapers & FREE Laying.</span><br><span style=\"padding-left:20px\"><b>B.</b> Free home Visit and Estimate</span><br><span style=\"padding-left:20px\"><b>C.</b> Free Design Consultancy</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Oct 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\"> Mattress offer</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\"><!--1. Classy Comforter 50% OFF <br>--><!--     2. Quality Quilts 50% OFF <br>3. Bespoke Bed Sheets 50% OFF<br>4. Perfect Pillows 50% OFF<br>-->1. Magnificent Mattress offer<br>Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress<br><span style=\"padding-left:20px\"><b>A.</b> Free Home Delivery</span><br><span style=\"padding-left:20px\"><b>B.</b> 20% OFF on new mattress (Spring Air, Spring well, Spring fit, Magniflex, MM foam).</span><br><span style=\"padding-left:20px\"><b>C.</b> To know more offers on other mattress Brands, please visit the Stores</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Oct 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">NRI's Phone Number : +91 88863 45662<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 96425 28833<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"www.darpanfurnishings.com\">www.darpanfurnishings.com</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";

            //Septenber month 9th 17 template bkp
            //return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#ff6600; line-height:22px\"><font style=\"color:#ff6600; font-size:16px; font-family:Tahoma\"><b>Please flash this at our stores to avail offers.</b></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>2. Free design consultancy. <br>3. 20% discount on fabric. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th Sep 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20% discount on fabric. Send an enquiry, show the enquiry email <br>5. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th Sep 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Carpet Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Carpets 20% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th Sep 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\"> Mattress offer</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\"><!--1. Classy Comforter 50% OFF <br>--><!--     2. Quality Quilts 50% OFF <br>3. Bespoke Bed Sheets 50% OFF<br>4. Perfect Pillows 50% OFF<br>-->1. Magnificent Mattress offer<br>Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress<br><span style=\"padding-left:20px\"><b>A.</b> Free Home Delivery</span><br><span style=\"padding-left:20px\"><b>B.</b> 20% OFF on new mattress (Spring Air, Spring well, Spring fit, Magniflex, MM foam).</span><br><span style=\"padding-left:20px\"><b>C.</b> To know more offers on other mattress Brands, please visit the Stores</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th Sep 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">NRI's Phone Number : +91 88863 45662<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 96425 28833<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"www.darpanfurnishings.com\">www.darpanfurnishings.com</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";

            //July Month 7th 2017 Template bkp
            //return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#ff6600; line-height:22px\"><font style=\"color:#ff6600; font-size:16px; font-family:Tahoma\"><b>Please flash this at our stores to avail offers.</b></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>2. Free design consultancy. <br>3. 20% discount on fabric. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20% discount on fabric. Send an enquiry, show the enquiry email <br>5. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\"> Mattress offer</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\"><!--1. Classy Comforter 50% OFF <br>--><!--     2. Quality Quilts 50% OFF <br>3. Bespoke Bed Sheets 50% OFF<br>4. Perfect Pillows 50% OFF<br>-->1. Magnificent Mattress offer<br>Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress<br><span style=\"padding-left:20px\"><b>A.</b> FREE 1-Week-Trial. (On selected participating Brands)</span><br><span style=\"padding-left:20px\"><b>B.</b> 20% Off on Mattress Brands (Spring Air, Spring well, Spring fit, Magniflex, MM foam).</span><br><span style=\"padding-left:20px\"><b>C.</b> To know more offers on other mattress Brands, please visit the Stores</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home Visit and Estimate. <br>2. Free design consultancy. <br>3. 20% discount on wallpapers & FREE Laying. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Lifestyle Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Crockery 20% OFF <br>2. Carpets 20% OFF <br>3. Artefacts 15% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">NRI's Phone Number : +91 88863 45662<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 96425 28833<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"www.darpanfurnishings.com\">www.darpanfurnishings.com</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";
            //return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#ff6600; line-height:22px\"><font style=\"color:#ff6600; font-size:16px; font-family:Tahoma\"><b>Please flash this at our stores to avail offers.</b></font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>2. Free design consultancy. <br>3. 20% discount on fabric. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20% discount on fabric. Send an enquiry, show the enquiry email <br>5. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Mattress Offer</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\"><!--1. Classy Comforter 50% OFF <br>--><!--     2. Quality Quilts 50% OFF <br>3. Bespoke Bed Sheets 50% OFF<br>4. Perfect Pillows 50% OFF<br>-->1. Magnificent Mattress offer<br>Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress<br><span style=\"padding-left:20px\"><b>A.</b> FREE 1-Week-Trial.</span><br><span style=\"padding-left:20px\"><b>B.</b> 20% Off on Mattress Brands (Spring Air, Spring well, Spring fit, Magniflex, MM foam).</span><br><span style=\"padding-left:20px\"><b>C.</b> To know more offers on other mattress Brands Please visit the Stores</span><br><span style=\"padding-left:20px\"><b>D.</b> EMI option is available on Selected Credit Cards</span><br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home Visit and Estimate. <br>2. Free design consultancy. <br>3. 20% discount on wallpapers & FREE Laying. Send an enquiry, show the enquiry email <br>4. EMI option is available on Selected Credit Cards<br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Lifestyle Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">1. Crockery 20% OFF <br>2. Carpets 20% OFF <br>3. Artefacts 15% OFF <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 30th June 2017).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">NRI's Phone Number : +91 88863 45662<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 96425 28833<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"www.darpanfurnishings.com\">www.darpanfurnishings.com</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";
            //return "<table width=\"670\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" bgcolor=\"#eff1f0\" align=\"center\"><tbody><tr><td><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" align=\"center\"><tbody><tr><td height=\"15\">&nbsp;</td></tr><tr><td bgcolor=\"#ffffff\"><table width=\"640\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"font-family:Tahoma\"><tbody><tr><td width=\"20\" height=\"10\">&nbsp;</td><td width=\"560\" height=\"10\">&nbsp;</td><td width=\"20\" height=\"10\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#fcb924\" align=\"center\"><a title=\"Darpan\" target=\"_blank\" href=\"" + baseurl + "\"><img width=\"214\" border=\"0\" alt=\"\" src=\"" + baseurl + "Content/images/mlogo.png\"></a></td><td>&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"20\">&nbsp;</td><td valign=\"middle\" height=\"10\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td height=\"20\">&nbsp;</td></tr><tr><td>&nbsp;</td><td align=\"left\" style=\"font-size:18px; font-family:Tahoma\"><i>Dear <font color=\"#000\" style=\"text-transform:capitalize\">" + Name + ",</font></i></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img border=\"0\" src=\"" + baseurl + "/Content/images/shadow-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#222222; line-height:22px\"><font style=\"color:#333; font-size:16px; font-family:Tahoma\">Thank you for sharing your requirement. One of our interior design consultant shall get in touch with you within 24 hours.</font></td><td>&nbsp;</td></tr><tr><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td><td height=\"15\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Mattress Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">Wake-Up to 2 Awesome Offers<br>Only to Sleep on a Better Mattress <br><br>1. FREE 1-Week-Trial. <br>2. 20% OFF on new mattress. <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a></font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Sofa Fabric / Upholsetry</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free check up. <br>2. Free home visit and estimate. <br>3. Free design consultancy. <br>4. 20 % discount on fabric. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Mar 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Curtain Offers</font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate . <br>3. Free design consultancy. <br>4. 20 % discount on fabric. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Mar 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:16px; font-family:Tahoma; text-decoration:underline\">Wallpapers </font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"color:#222222; line-height:22px\"><font style=\"color:#000; font-size:14px; font-family:Tahoma\">AWESOME OFFERS<br>1. Free home visit and estimate.<br>2. Free design consultancy. <br>3. 20 % discount on wallpapers & FREE Laying. Send an enquiry, show the enquiry email <br>To Claim The Offer: Call <a href=\"callto:+919642528833\">+91 9642528833</a> (Valid till 31st Mar 2016).</font></td><td>&nbsp;</td></tr><tr><td height=\"5\"></td><td height=\"5\"></td><td height=\"5\"></td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" bgcolor=\"#f7f7f7\" style=\"color:#404040; font-family:Tahoma\"><table width=\"604\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr><tr><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td><td align=\"center\" colspan=\"3\">If you wish to speak to us on this, you may call us on<br><br><font style=\"font-size:12px; color:#333333\">India Phone Number : +91 88863 45662<br><br>or <font style=\"font-size:16px; color:#000000\">email us to</font> : <a target=\"_blank\" href=\"mailto:info@darpanfurnishings.com\">info@darpanfurnishings.com</a></font></td><td height=\"7\">&nbsp;</td><td height=\"7\">&nbsp;</td></tr><tr><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td><td height=\"10\">&nbsp;</td></tr></tbody></table></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\"><img width=\"604\" height=\"7\" border=\"0\" alt=\"\" src=\"" + baseurl + "/Content/images/border-b.jpg\"></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" style=\"font-family:Tahoma; font-size:17px\">Thanking you</td><td>&nbsp;</td></tr><tr><td height=\"5\">&nbsp;</td><td valign=\"middle\" height=\"5\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td height=\"5\">&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"left\" style=\"font-size:13px; font-family:Tahoma\"><font color=\"#666666\">Darpan Furnishings<br><a style=\"color:#ff6600\" target=\"_blank\" href=\"" + baseurl + "\">" + baseurl + "</a></font></td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td>&nbsp;</td></tr><tr><td>&nbsp;</td><td valign=\"middle\" align=\"center\" style=\"color:#404040; font-family:Tahoma\">&nbsp;</td><td>&nbsp;</td></tr></tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td align=\"center\" style=\"font-family:Tahoma; font-size:13px; color:#acacac\">Copyrights &copy; 2015 Darpan Furnishings All Rights Reserved.</td></tr><tr><td>&nbsp;</td></tr></tbody></table></td></tr></tbody></table>";
        }

        public static string GetHTTPresponse(string _URL)
        {
            System.Net.WebRequest req = System.Net.WebRequest.Create(_URL);
            System.Net.WebResponse resp = req.GetResponse();
            System.IO.StreamReader sr = new System.IO.StreamReader(resp.GetResponseStream());
            return sr.ReadToEnd().Trim();
        }




        #region RecapchaV2-IamNotRobot

        public static async Task<bool> ValidateCaptchaAsync(string captchaResponse, string clientHost)
        {
            BLL.AppInfo _appinfo = new BLL.AppInfo();
            int status1 = 0;
            //Entities.AppInfo objAppInfo = _appinfo.GetAppInfoDetails(ref status1);

            // Secret key from configuration

            string secretKey = ConfigurationManager.AppSettings["CapchaSecreatKey"].ToString();
            //objAppInfo.CapchaSecreatKey;
            string captchaVerificationUrl = $"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={captchaResponse}";

            // Return false if the captcha response is missing
            if (string.IsNullOrEmpty(captchaResponse))
            {
                return false;
            }

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    // Send the verification request to Google reCAPTCHA API
                    var response = await httpClient.GetStringAsync(captchaVerificationUrl);

                    // Parse the response
                    var json = JObject.Parse(response);

                    // Check if the CAPTCHA validation succeeded
                    bool success = json.Value<bool>("success");

                    // Optional: Check additional fields like hostname for extra security
                    string hostname = json.Value<string>("hostname");
                    if (success && hostname == clientHost)
                    {
                        // For reCAPTCHA v3: Validate score (if applicable)
                        if (json.TryGetValue("score", out JToken scoreToken))
                        {
                            double score = scoreToken.Value<double>();
                            if (score >= 0.7) // Adjust score threshold based on your preference
                            {
                                return true;
                            }
                            else
                            {
                                // Log low-score attempts for monitoring
                                Console.WriteLine($"Low CAPTCHA score: {score}");
                            }
                        }
                        else
                        {
                            return true; // For v2 CAPTCHA, we rely only on success and hostname.
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exceptions for debugging purposes
                Console.WriteLine($"CAPTCHA validation error: {ex.Message}");
            }

            return false;
        }


        public static bool VerifyCaptcha(string captchaResponse, string clientHost)
        {
            BLL.AppInfo _appinfo = new BLL.AppInfo();
            int status1 = 0;

            string secretKey = ConfigurationManager.AppSettings["CapchaSecreatKey"];
            string captchaVerificationUrl = $"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={captchaResponse}";

            if (string.IsNullOrEmpty(captchaResponse))
            {
                return false;
            }

            try
            {
                using (var client = new System.Net.WebClient())
                {
                    var response = client.DownloadString(captchaVerificationUrl);
                    var json = Newtonsoft.Json.Linq.JObject.Parse(response);

                    bool success = json["success"]?.ToObject<bool>() ?? false;

                    if (success && json.TryGetValue("hostname", out var hostname) && hostname.ToString() == clientHost)
                    {
                        if (json.TryGetValue("score", out var score))
                        {
                            double scoreValue;
                            if (double.TryParse(score.ToString(), out double parsedScore) && parsedScore >= 0.5)
                            {
                                return true;
                            }
                        }
                        else
                        {
                            return true; // If score is not present, just rely on success flag
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error verifying CAPTCHA: " + ex.Message);
            }

            return false;
        }

        #endregion
    }
    public static class CSVUtility
    {
        public static MemoryStream GetCSV(DataTable data)
        {
            string[] fieldsToExpose = new string[data.Columns.Count];
            for (int i = 0; i < data.Columns.Count; i++)
            {
                fieldsToExpose[i] = data.Columns[i].ColumnName;
            }

            return GetCSV(fieldsToExpose, data);
        }

        public static MemoryStream GetCSV(string[] fieldsToExpose, DataTable data)
        {
            MemoryStream stream = new MemoryStream();
            using (var writer = new StreamWriter(stream))
            {
                for (int i = 0; i < fieldsToExpose.Length; i++)
                {
                    if (i != 0) { writer.Write(","); }
                    //writer.Write("\"");
                    writer.Write(fieldsToExpose[i]);
                    //writer.Write("\"");                    
                }
                //writer.Write("\n");
                writer.Write(Environment.NewLine);

                foreach (DataRow row in data.Rows)
                {
                    for (int i = 0; i < fieldsToExpose.Length; i++)
                    {
                        if (i != 0) { writer.Write(","); }
                        //writer.Write("\"");
                        writer.Write(Regex.Replace(row[fieldsToExpose[i]].ToString(), @"\t|\n|\r", ""));
                        //writer.Write("\"");
                    }
                    //writer.Write("\n");
                    writer.Write(Environment.NewLine);
                }
            }

            return stream;
        }
    }

}
