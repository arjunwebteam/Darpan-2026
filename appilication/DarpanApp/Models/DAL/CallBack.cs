using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace DarpanApp.DAL
{
    public class CallBack
    {
        DBAccess _dbAccess = new DBAccess();
        SqlParameter[] _sqlP;

        public Int64 InsertCallBack(Entities.CallBack objCallBack)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[]
                         {
                            new SqlParameter("@Name",objCallBack.Name),
                            new SqlParameter("@PhoneNo",(objCallBack.PhoneNo==null?(object)DBNull.Value:objCallBack.PhoneNo.ToString())), 
                            new SqlParameter("@IsActive",objCallBack.IsActive),
                            new SqlParameter("@QStatus",0)
                         };

                _sqlP[3].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("CallBackInsert", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[3].Value);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return _status;
        }

        public Int64 DeleteCallBack(Int64 CallBackId)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[] 
                    {
                        new SqlParameter("@CallBackId",CallBackId),
                        new SqlParameter("@QStatus",0)
                    };
                _sqlP[1].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("CallBackDelete", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[1].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _status;
        }

        public Int64 UpdateCallBackStatus(Int64 CallBackId)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[] 
                    {
                        new SqlParameter("@CallBackId",CallBackId),
                        new SqlParameter("@QStatus",0)
                    };
                _sqlP[1].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("CallBackUpdateStatus", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[1].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _status;
        }

        public DataTable GetCallBackList(string Search, string Sort, string StartDate, string EndDate, string IsActive, int PageNo, int Items, ref int Total)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@Search",Search),
                    new SqlParameter("@Sort",Sort),
                    new SqlParameter("@StartDate",StartDate),
                    new SqlParameter("@EndDate",EndDate),
                    new SqlParameter("@IsActive",IsActive),
                    new SqlParameter("@PageNo",PageNo),
                    new SqlParameter("@Items",Items),                    
                    new SqlParameter("@Total",0)
                };

                _sqlP[7].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("CallBackGetListByVariable", ref _sqlP);
                Total = Convert.ToInt32(_sqlP[7].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public DataTable CallBackExport(string Search, string Sort, string StartDate, string EndDate, string IsActive, ref int status)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@Search",Search),
                    new SqlParameter("@Sort",Sort),
                    new SqlParameter("@StartDate",StartDate),
                    new SqlParameter("@EndDate",EndDate),
                    new SqlParameter("@IsActive",IsActive),
                    new SqlParameter("@Qstatus",0)
                };

                _sqlP[5].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("CallBackExport", ref _sqlP);
                status = Convert.ToInt32(_sqlP[5].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public DataTable GetCallBackById(Int64 CallBackId, ref int status)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@CallBackId",CallBackId),
                    new SqlParameter("@QStatus",0)
                };
                _sqlP[1].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("CallBackGetById", ref _sqlP);
                status = Convert.ToInt32(_sqlP[1].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
    }
}