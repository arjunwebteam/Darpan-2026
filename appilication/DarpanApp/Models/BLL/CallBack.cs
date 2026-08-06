using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace DarpanApp.BLL
{
    public class CallBack
    {
        DAL.CallBack _CallBack = new DAL.CallBack();

        public Int64 InsertCallBack(Entities.CallBack objCallBack)
        {
            Int64 _status = 0;
            if (objCallBack != null)
            {
                _status = _CallBack.InsertCallBack(objCallBack);
            }
            return _status;
        }

        public Int64 DeleteCallBack(Int64 CallBackId)
        {
            Int64 _status = 0;
            if (CallBackId != 0)
            {
                _status = _CallBack.DeleteCallBack(CallBackId);
            }
            return _status;
        }

        public Int64 UpdateCallBackStatus(Int64 CallBackId)
        {
            Int64 _status = 0;
            if (CallBackId != 0)
            {
                _status = _CallBack.UpdateCallBackStatus(CallBackId);
            }
            return _status;
        }

        public List<Entities.CallBack> GetCallBackList(string Search, string Sort, string StartDate, string EndDate, string IsActive, int PageNo, int Items, ref int Total)
        {
            DataTable dt = _CallBack.GetCallBackList(Search, Sort, StartDate, EndDate, IsActive, PageNo, Items, ref Total);
            List<Entities.CallBack> lstCallBack = new List<Entities.CallBack>();

            if (PageNo > 1 && dt.Rows.Count == 0)
            {
                dt = _CallBack.GetCallBackList(Search, Sort, StartDate, EndDate, IsActive, PageNo - 1, Items, ref Total);
            }

            if (dt.Rows.Count != 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Entities.CallBack objCallBack = new Entities.CallBack();

                    objCallBack.RId = Convert.ToInt64(dr["RId"]);
                    objCallBack.CallBackId = Convert.ToInt64(dr["CallBackId"]);
                    objCallBack.Name = dr["Name"].ToString();
                    objCallBack.PhoneNo = dr["PhoneNo"].ToString(); 
                    objCallBack.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    objCallBack.UpdatedBy = dr["UpdatedBy"].ToString();
                    objCallBack.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"]);

                    lstCallBack.Add(objCallBack);

                }
            }
            return lstCallBack;
        }

        public DataTable CallBackExport(string Search, string Sort, string StartDate, string EndDate, string IsActive, ref int status)
        {
            return _CallBack.CallBackExport(Search, Sort, StartDate, EndDate, IsActive, ref status);
        }

        public Entities.CallBack GetCallBackById(Int64 CallBackId, ref int status)
        {
            DataTable dt = _CallBack.GetCallBackById(CallBackId, ref status);
            Entities.CallBack objCallBack = new Entities.CallBack();

            if (dt.Rows.Count == 1)
            {
                objCallBack.CallBackId = Convert.ToInt64(dt.Rows[0]["CallBackId"]);
                objCallBack.Name = dt.Rows[0]["Name"].ToString();
                objCallBack.PhoneNo = dt.Rows[0]["PhoneNo"].ToString(); 
                objCallBack.IsActive = Convert.ToBoolean(dt.Rows[0]["IsActive"]);
                objCallBack.UpdatedBy = dt.Rows[0]["UpdatedBy"].ToString();
                objCallBack.UpdatedDate = Convert.ToDateTime(dt.Rows[0]["UpdatedDate"]);
            }
            return objCallBack;
        }
    }
}