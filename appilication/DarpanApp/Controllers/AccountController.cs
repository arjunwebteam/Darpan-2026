using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DarpanApp.Models;
using System.Data;

namespace DarpanApp.Controllers
{
    public class AccountController : Controller
    {
        BLL.Enquiry _enquiry = new BLL.Enquiry();

        #region Validate User

        BLL.Users _user = new BLL.Users();

        public ActionResult LogOn()
        {
            return View();
        }

        [HttpPost]
        public ActionResult LogOn(Entities.LogOnModel model, string returnUrl)
        {
            //if (ModelState.IsValid && Session["captchastring"] != null)
            //{
            //    if (Session["captchastring"].ToString() == model.Captcha)
            //    {
                    int status = 0;
                    Entities.Users objUser = _user.GetUserByUserName(model.UserName, ref status);
                    if (objUser != null && objUser.UserId != 0 && objUser.UserName == model.UserName && BLL.Password.VerifyHash(model.Password.Trim(), "SHA512", objUser.Password))
                    {
                        Session["username"] = HttpContext.User.Identity.Name.ToString();
                        var authTicket = new FormsAuthenticationTicket(
                            1,                             // version
                            objUser.UserName,              // user name
                            DateTime.Now,                  // created
                            DateTime.Now.AddMinutes(20),   // expires
                            model.RememberMe,              // persistent?
                            objUser.UserName);

                        string encryptedTicket = FormsAuthentication.Encrypt(authTicket);

                        var authCookie = new HttpCookie("UserCookie", encryptedTicket);
                        HttpContext.Response.Cookies.Add(authCookie);
                        FormsAuthentication.RedirectFromLoginPage(model.UserName, model.RememberMe);
                    }
                    else
                    {
                        ViewBag.Message = "<div class=\"error closable\">Username or password is incorrect.</div>";
                    }
            //    }
            //    else
            //    {
            //        ViewBag.Message = "<div class=\"error closable\">The security code you entered is incorrect. Enter the security code as shown in the image.</div>";
            //    }
            //}
            //else
            //{
            //    ViewBag.Message = "<div class=\"error closable\">The security code you entered is incorrect. Enter the security code as shown in the image.</div>";
            //}
            return View();
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            return RedirectToAction("LogOn", "Account");
        }

        public ActionResult ForgotPassword(ControllerContext context)
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(Entities.ForgotPasswordModel model)
        {
            try
            {
                if (Session["captchastring"].ToString() == model.Captcha)
                {
                    int _status = 0;
                    Entities.Users _objuser = _user.GetUserByEmail(model.Email, ref _status);

                    if (_objuser.UserId == 0)
                    {
                        ViewBag.Message = "<div class=\"error-alert closable\">" + model.UserName + " Not Registered.</div>";
                    }
                    else
                    {
                        string _password = BLL.Password.GetUniqueKey(8);
                        string _passwordhash = BLL.Password.ComputeHash(_password, "SHA512", null);

                        Int64 _pstatus = _user.ChangePassword(_objuser.UserId, _passwordhash);
                        if (_pstatus == 1)
                        {
                            StringBuilder body = new StringBuilder();
                            body.Append("<p>Dear " + _objuser.UserName + ", <br /><br />You have requested password retrieve. Please find the login details below. <br />");
                            body.Append("<br />Password: " + _password + " <br /><br /><a href=\"" + ConfigurationManager.AppSettings["adminsiteurl"].ToString() + "\">Click here to Login.</a><br /><br />");
                            body.Append("Thank You,<br />Darpan Admin</p>");
                            BLL.Common.SendMail(model.Email, "Password Details From Admin Team", body.ToString());

                            TempData["message"] = "<div class=\"success closable\">Password details sent to Email-Id registered.</div>";
                            return RedirectToAction("LogOn", "Account");
                        }
                        else
                        {
                            ViewBag.Message = "<div class=\"error closable\">Failed processing your request.</div>";
                        }
                    }                    
                }
                else
                {
                    ViewBag.Message = "<div class=\"error-alert closable\">Security code you entered is incorrect. Enter the security code as shown in the image.</div>";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "<div class=\"error-alert closable\">" + ex.Message + "</div>";
            }
            return View();
        }

        [Models.SessionClass.SessionExpireFilter]
        public ActionResult ChangePassword()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [Models.SessionClass.SessionExpireFilter]
        public ActionResult ChangePassword(Entities.ChangePasswordModel model)
        {
            if (ModelState.IsValid)
            {
                bool changePasswordSucceeded = false;
                try
                {
                    int status = 0;
                    Entities.Users objuser = _user.GetUserByUserName(HttpContext.User.Identity.Name, ref status);
                    if (objuser != null && objuser.UserId != 0 && status != -1)
                    {
                        if (BLL.Password.VerifyHash(model.OldPassword, "SHA512", objuser.Password) == true)
                        {
                            string newpass = BLL.Password.ComputeHash(model.NewPassword, "SHA512", null);
                            Int64 _pstatus = _user.ChangePassword(objuser.UserId, newpass);
                            if (_pstatus == 1)
                            {
                                changePasswordSucceeded = true;
                            }
                            else
                            {
                                changePasswordSucceeded = false;
                            }
                        }
                        else
                        {
                            changePasswordSucceeded = false;
                        }
                    }
                    else
                    {
                        changePasswordSucceeded = false;
                    }
                }
                catch
                {
                    changePasswordSucceeded = false;
                }

                TempData["message"] = (changePasswordSucceeded == true ?"<div class=\"success closable\">Password changed successfully.</div>":"<div class=\"error closable\">Current password is incorrect or new password is invalid.</div>");                
            }
            return View(model);
        }
        
        #endregion

        #region captcha

        [HttpPost]
        public JsonResult getCaptcha()
        {
            string str = "";
            try
            {
                ControllerContext context = new System.Web.Mvc.ControllerContext();
                str = HttpContext.Session["captchastring"].ToString();
                return Json(new { ok = true, data = str });
            }
            catch (Exception ex)
            {
                str = "<div class=\"error-alert closable\">" + ex.Message + "</div>";
                return Json(new { ok = false, data = str });
            }
        }

        public CaptchaImageResult ShowCaptchaImage()
        {
            return new CaptchaImageResult();
        }

        #endregion

        public ActionResult TimeoutRedirect()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            // replace with username if this is the wrong cookie name
            Response.Cookies.Remove(FormsAuthentication.FormsCookieName);
            Session.Clear();
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
            Response.Cache.SetNoStore();
            Response.AppendHeader("Pragma", "no-cache");

            // send an expired cookie back to the browser
            var ticketExpiration = DateTime.Now.AddDays(-7);
            var authTicket = new FormsAuthenticationTicket(
                1,
                // replace with username if this is the wrong cookie name
                FormsAuthentication.FormsCookieName,
                DateTime.Now,
                ticketExpiration,
                false,
                String.Empty);
            var cookie = new HttpCookie("UserCookie")
            {
                Expires = ticketExpiration,
                Value = FormsAuthentication.Encrypt(authTicket),
                HttpOnly = true
            };

            Response.Cookies.Add(cookie);

            TempData["message"] = "<div class=\"alert closable\">Your session as expired.</div>";

            return RedirectToAction("LogOn", "Account");
        }
         
    }
}
