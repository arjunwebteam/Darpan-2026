using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Configuration;
using System.Xml;


namespace DarpanApp.BLL
{
    public class AppInfo
    {
        DarpanApp.DAL.AppInfo _AppInfo = new DarpanApp.DAL.AppInfo();

        #region Admin

        #region Methods

        public Int64 UpdateAppInfoDetails(Entities.AppInfo objAppInfo)
        {
            Int64 _status = 0;
            _status = _AppInfo.UpdateAppInfoDetails(objAppInfo);

            return _status;
        }

        public Int64 GetAppInfoEmail(ref string CompanyEmail)
        {
            Int64 _status = 0;
            _status = _AppInfo.GetAppInfoEmail(ref CompanyEmail);
            return _status;
        }

        #endregion

        #region Entities filling

        public Entities.AppInfo GetAppInfoDetails(ref int Status)
        {
            DataTable dt = _AppInfo.GetAppInfoDetails(ref Status);
            Entities.AppInfo objAppInfo = new Entities.AppInfo();

            if (Status == 1 && dt.Rows.Count == 1)
            {
                objAppInfo.AppInfoId = Convert.ToInt64(dt.Rows[0]["AppInfoId"]);
                objAppInfo.SiteName = dt.Rows[0]["SiteName"].ToString();
                objAppInfo.CompanyAddress = (dt.Rows[0]["CompanyAddress"] != DBNull.Value ? dt.Rows[0]["CompanyAddress"].ToString() : null);
                objAppInfo.CompanyWebSite = (dt.Rows[0]["CompanyWebSite"] != DBNull.Value ? dt.Rows[0]["CompanyWebSite"].ToString() : null);
                objAppInfo.CompanyEmail = (dt.Rows[0]["CompanyEmail"] != DBNull.Value ? dt.Rows[0]["CompanyEmail"].ToString() : null);
                objAppInfo.CompanyPhone = (dt.Rows[0]["CompanyPhone"] != DBNull.Value ? dt.Rows[0]["CompanyPhone"].ToString() : null);
                objAppInfo.PresidentEmail = (dt.Rows[0]["PresidentEmail"] != DBNull.Value ? dt.Rows[0]["PresidentEmail"].ToString() : null);
                objAppInfo.PresidentPhone = (dt.Rows[0]["PresidentPhone"] != DBNull.Value ? dt.Rows[0]["PresidentPhone"].ToString() : null);
                objAppInfo.SecretaryEmail = (dt.Rows[0]["SecretaryEmail"] != DBNull.Value ? dt.Rows[0]["SecretaryEmail"].ToString() : null);
                objAppInfo.SecretaryPhone = (dt.Rows[0]["SecretaryPhone"] != DBNull.Value ? dt.Rows[0]["SecretaryPhone"].ToString() : null);
                objAppInfo.CustomerCareNumber = (dt.Rows[0]["CustomerCareNumber"] != DBNull.Value ? dt.Rows[0]["CustomerCareNumber"].ToString() : null);
                objAppInfo.TollFreeNumber = (dt.Rows[0]["TollFreeNumber"] != DBNull.Value ? dt.Rows[0]["TollFreeNumber"].ToString() : null);
                objAppInfo.FacebookUrl = (dt.Rows[0]["FacebookUrl"] != DBNull.Value ? dt.Rows[0]["FacebookUrl"].ToString() : null);
                objAppInfo.TwitterUrl = (dt.Rows[0]["TwitterUrl"] != DBNull.Value ? dt.Rows[0]["TwitterUrl"].ToString() : null);
                objAppInfo.YoutubeUrl = (dt.Rows[0]["YoutubeUrl"] != DBNull.Value ? dt.Rows[0]["YoutubeUrl"].ToString() : null);
                objAppInfo.SupportEmail = (dt.Rows[0]["SupportEmail"] != DBNull.Value ? dt.Rows[0]["SupportEmail"].ToString() : null);
                objAppInfo.EnqueryEmail = (dt.Rows[0]["EnqueryEmail"] != DBNull.Value ? dt.Rows[0]["EnqueryEmail"].ToString() : null);
                objAppInfo.PageTitle = (dt.Rows[0]["PageTitle"] != DBNull.Value ? dt.Rows[0]["PageTitle"].ToString() : null);
                objAppInfo.MetaDescription = (dt.Rows[0]["MetaDescription"] != DBNull.Value ? dt.Rows[0]["MetaDescription"].ToString() : null);
                objAppInfo.MetaKeywords = (dt.Rows[0]["MetaKeywords"] != DBNull.Value ? dt.Rows[0]["MetaKeywords"].ToString() : null);
                objAppInfo.Topline = (dt.Rows[0]["Topline"] != DBNull.Value ? dt.Rows[0]["Topline"].ToString() : null);
                objAppInfo.PageItems = (dt.Rows[0]["PageItems"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["PageItems"].ToString()) : 0);
                objAppInfo.UpdatedBy = (dt.Rows[0]["UpdatedBy"] != DBNull.Value ? dt.Rows[0]["UpdatedBy"].ToString() : null);
                objAppInfo.UpdatedTime = Convert.ToDateTime(dt.Rows[0]["UpdatedTime"]);

            }
            return objAppInfo;
        }

        #endregion

        #endregion

    }
}