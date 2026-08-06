using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace DarpanApp.BLL
{
    public class Enquiry
    {
        DAL.Enquries _enquiry = new DAL.Enquries();

        public Int64 InsertEnquiry(Entities.Enquires objEnquires)
        {
            Int64 _status = 0;
            if (objEnquires != null)
            {
                _status = _enquiry.InsertEnquiry(objEnquires);
            }
            return _status;
        }

        public Int64 ArchitectsInsertEnquiry(Entities.Enquires objEnquires)
        {
            Int64 _status = 0;
            if (objEnquires != null)
            {
                _status = _enquiry.ArchitectsInsertEnquiry(objEnquires);
            }
            return _status;
        }

        public Int64 DeleteEnquiry(Int64 EnquiryId)
        {
            Int64 _status = 0;
            if (EnquiryId != 0)
            {
                _status = _enquiry.DeleteEnquiry(EnquiryId);
            }
            return _status;
        }

        public Int64 UpdateEnquiryStatus(Int64 EnquiryId)
        {
            Int64 _status = 0;
            if (EnquiryId != 0)
            {
                _status = _enquiry.UpdateEnquiryStatus(EnquiryId);
            }
            return _status;
        }

        public List<Entities.Enquires> GetEnquiryList(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, int PageNo, int Items, ref int Total)
        {
            DataTable dt = _enquiry.GetEnquiryList(Country, Search, Sort, StartDate, EndDate, IsActive, PageNo, Items, ref Total);
            List<Entities.Enquires> lstEnquiry = new List<Entities.Enquires>();

            if (PageNo > 1 && dt.Rows.Count == 0)
            {
                dt = _enquiry.GetEnquiryList(Country, Search, Sort, StartDate, EndDate, IsActive, PageNo - 1, Items, ref Total);
            }

            if (dt.Rows.Count != 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Entities.Enquires objEnquiry = new Entities.Enquires();

                    objEnquiry.RId = Convert.ToInt64(dr["RId"]);
                    objEnquiry.EnquiryId = Convert.ToInt64(dr["EnquiryId"]);
                    objEnquiry.Name = dr["Name"].ToString();
                    objEnquiry.Email = dr["Email"].ToString();
                    objEnquiry.PhoneNo = dr["PhoneNo"].ToString();
                    objEnquiry.Iam = dr["Iam"].ToString();
                    objEnquiry.LookingFor = dr["LookingFor"].ToString();
                    objEnquiry.Country = dr["Country"].ToString();
                    objEnquiry.MyNewHomes = dr["MyNewHomes"].ToString();
                    objEnquiry.IsActive = Convert.ToBoolean(dr["IsActive"]); 
                    objEnquiry.UpdatedBy = dr["UpdatedBy"].ToString();
                    objEnquiry.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"]);

                    lstEnquiry.Add(objEnquiry);

                }
            }
            return lstEnquiry;
        }

        public List<Entities.Enquires> GetArchitectsEnquiresGetListByVariable(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, string EType, int PageNo, int Items, ref int Total)
        {
            DataTable dt = _enquiry.GetArchitectsEnquiresGetListByVariable(Country, Search, Sort, StartDate, EndDate, IsActive, EType, PageNo, Items, ref Total);
            List<Entities.Enquires> lstEnquiry = new List<Entities.Enquires>();

            if (PageNo > 1 && dt.Rows.Count == 0)
            {
                dt = _enquiry.GetArchitectsEnquiresGetListByVariable(Country, Search, Sort, StartDate, EndDate, IsActive, EType, PageNo - 1, Items, ref Total);
            }

            if (dt.Rows.Count != 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Entities.Enquires objEnquiry = new Entities.Enquires();

                    objEnquiry.RId = Convert.ToInt64(dr["RId"]);
                    objEnquiry.EnquiryId = Convert.ToInt64(dr["EnquiryId"]);
                    objEnquiry.Name = dr["Name"].ToString();
                    objEnquiry.Email = dr["Email"].ToString();
                    objEnquiry.PhoneNo = dr["PhoneNo"].ToString();
                    objEnquiry.Iam = dr["Iam"].ToString();
                    objEnquiry.LookingFor = dr["LookingFor"].ToString();
                    objEnquiry.Country = dr["Country"].ToString();
                    objEnquiry.MyNewHomes = dr["MyNewHomes"].ToString();
                    objEnquiry.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    objEnquiry.UpdatedBy = dr["UpdatedBy"].ToString();
                    objEnquiry.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"]);
                    objEnquiry.ArchitectsWorkingIn = (dr["ArchitectsWorkingIn"] != DBNull.Value ? dr["ArchitectsWorkingIn"].ToString() : null);
                    objEnquiry.SpecialiseIn = (dr["SpecialiseIn"] != DBNull.Value ? dr["SpecialiseIn"].ToString() : null);
                    objEnquiry.RegisteredMember = (dr["RegisteredMember"] != DBNull.Value ? dr["RegisteredMember"].ToString() : null);

                    lstEnquiry.Add(objEnquiry);

                }
            }
            return lstEnquiry;
        }

        public DataTable EnquiresExport(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, ref int status)
        {
            return _enquiry.EnquiresExport(Country, Search, Sort, StartDate, EndDate, IsActive, ref status);            
        }
        public DataTable ArchitectEnquiresExport(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, string EType, ref int status)
        {
            return _enquiry.ArchitectEnquiresExport(Country, Search, Sort, StartDate, EndDate, IsActive, EType, ref status);
        }

        public DataTable PrebookEnquiresExport(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, string EType, ref int status)
        {
            return _enquiry.PrebookEnquiresExport(Country, Search, Sort, StartDate, EndDate, IsActive, EType, ref status);
        }

        public Entities.Enquires GetEnquiryById(Int64 EnquiryId, ref int status)
        {
            DataTable dt = _enquiry.GetEnquiryById(EnquiryId, ref status);
            Entities.Enquires objEnquiry = new Entities.Enquires();

            if (dt.Rows.Count == 1)
            {
                objEnquiry.EnquiryId = Convert.ToInt64(dt.Rows[0]["EnquiryId"]);
                objEnquiry.Type = dt.Rows[0]["Type"].ToString();
                objEnquiry.Name = dt.Rows[0]["Name"].ToString();
                objEnquiry.Email = dt.Rows[0]["Email"].ToString();
                objEnquiry.PhoneNo = dt.Rows[0]["PhoneNo"].ToString();
                objEnquiry.Iam = dt.Rows[0]["Iam"].ToString();
                objEnquiry.LookingFor = dt.Rows[0]["LookingFor"].ToString();
                objEnquiry.VisitingMonth = dt.Rows[0]["VisitingMonth"].ToString();
                objEnquiry.HeardAbtUs = dt.Rows[0]["HeardAbtUs"].ToString();
                objEnquiry.Country = dt.Rows[0]["Country"].ToString();
                objEnquiry.FriendName = dt.Rows[0]["FriendName"].ToString();
                objEnquiry.FriendEmail = dt.Rows[0]["FriendEmail"].ToString();
                objEnquiry.FriendPhone = dt.Rows[0]["FriendPhone"].ToString();
                objEnquiry.FriendFrom = dt.Rows[0]["FriendFrom"].ToString();
                objEnquiry.FriendVisitingMonth = dt.Rows[0]["FriendVisitingMonth"].ToString();
                objEnquiry.MyNewHomes = dt.Rows[0]["MyNewHomes"].ToString();
                objEnquiry.IsActive = Convert.ToBoolean(dt.Rows[0]["IsActive"]); 
                objEnquiry.UpdatedBy = dt.Rows[0]["UpdatedBy"].ToString();
                //objEnquiry.UpdatedDate = Convert.ToDateTime(dt.Rows[0]["UpdatedDate"]);
                objEnquiry.UpdatedDate = (dt.Rows[0]["UpdatedDate"] != DBNull.Value ? Convert.ToDateTime(dt.Rows[0]["UpdatedDate"]) : DateTime.MinValue);

                objEnquiry.ArchitectsWorkingIn = (dt.Rows[0]["ArchitectsWorkingIn"] != DBNull.Value ? dt.Rows[0]["ArchitectsWorkingIn"].ToString() : null);
                objEnquiry.SpecialiseIn = (dt.Rows[0]["SpecialiseIn"] != DBNull.Value ? dt.Rows[0]["SpecialiseIn"].ToString() : null);
                objEnquiry.RegisteredMember = (dt.Rows[0]["RegisteredMember"] != DBNull.Value ? dt.Rows[0]["RegisteredMember"].ToString() : null);
                objEnquiry.ZipCode = (dt.Rows[0]["ZipCode"] != DBNull.Value ? dt.Rows[0]["ZipCode"].ToString() : null);
                objEnquiry.Field1 = (dt.Rows[0]["Field1"] != DBNull.Value ? dt.Rows[0]["Field1"].ToString() : null);
                objEnquiry.Field2 = (dt.Rows[0]["Field2"] != DBNull.Value ? dt.Rows[0]["Field2"].ToString() : null);
                objEnquiry.Field3 = (dt.Rows[0]["Field3"] != DBNull.Value ? dt.Rows[0]["Field3"].ToString() : null);
            }
            return objEnquiry;
        }

        public Int64 PrebookInsertEnquiry(Entities.Enquires objEnquires, ref string image, ref string image2)
        {
            Int64 _status = 0;
            if (objEnquires != null)
            {
                _status = _enquiry.PrebookInsertEnquiry(objEnquires, ref image, ref image2);
            }
            return _status;
        }

        public List<Entities.Enquires> PrebookGetEnquiryList(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, string EType, int PageNo, int Items, ref int Total)
        {
            DataTable dt = _enquiry.PrebookGetEnquiryList(Country, Search, Sort, StartDate, EndDate, IsActive, EType, PageNo, Items, ref Total);
            List<Entities.Enquires> lstEnquiry = new List<Entities.Enquires>();

            if (PageNo > 1 && dt.Rows.Count == 0)
            {
                dt = _enquiry.PrebookGetEnquiryList(Country, Search, Sort, StartDate, EndDate, IsActive, EType, PageNo - 1, Items, ref Total);
            }

            if (dt.Rows.Count != 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Entities.Enquires objEnquiry = new Entities.Enquires();

                    objEnquiry.RId = Convert.ToInt64(dr["RId"]);
                    objEnquiry.EnquiryId = Convert.ToInt64(dr["EnquiryId"]);
                    objEnquiry.Name = dr["Name"].ToString();
                    objEnquiry.Email = dr["Email"].ToString();
                    objEnquiry.PhoneNo = dr["PhoneNo"].ToString();
                    objEnquiry.Iam = (dr["Iam"] != DBNull.Value ? dr["Iam"].ToString() : null);
                    objEnquiry.LookingFor = (dr["LookingFor"] != DBNull.Value ? dr["LookingFor"].ToString() : null);
                    objEnquiry.Country = (dr["Country"] != DBNull.Value ? dr["Country"].ToString() : null);
                    objEnquiry.FriendEmail = (dr["FriendEmail"] != DBNull.Value ? dr["FriendEmail"].ToString() : null);
                    objEnquiry.FriendPhone = (dr["FriendPhone"] != DBNull.Value ? dr["FriendPhone"].ToString() : null);
                    objEnquiry.MyNewHomes = (dr["MyNewHomes"] != DBNull.Value ? dr["MyNewHomes"].ToString() : null);
                    objEnquiry.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    objEnquiry.UpdatedBy = dr["UpdatedBy"].ToString();
                    //objEnquiry.UpdatedDate = Convert.ToDateTime(dr["UpdatedDate"]);
                    objEnquiry.Field4 = (dr["Field4"] != DBNull.Value ? dr["Field4"].ToString() : null);
                    objEnquiry.UpdatedDate = (dr["UpdatedDate"] != DBNull.Value ? Convert.ToDateTime(dr["UpdatedDate"]) : DateTime.MinValue);

                    lstEnquiry.Add(objEnquiry);

                }
            }
            return lstEnquiry;
        }

        #region BeddingSolutions

        public Int64 InsertEnquiryBeddingSolutions(Entities.Enquires objEnquires, ref Int64 EnquiryId)
        {
            Int64 _status = 0;
            if (objEnquires != null)
            {
                _status = _enquiry.InsertEnquiryBeddingSolutions(objEnquires, ref EnquiryId);
            }
            return _status;
        }

        #endregion

        #region bedsheetsoffers

        public Int64 InsertEnquirybedsheetsoffers(Entities.Enquires objEnquires, ref Int64 EnquiryId)
        {
            Int64 _status = 0;
            if (objEnquires != null)
            {
                _status = _enquiry.InsertEnquirybedsheetsoffers(objEnquires, ref EnquiryId);
            }
            return _status;
        }

        #endregion





        #region BookHomeVisit

        public Int64 InsertEnquiryBookHomeVisit(Entities.Enquires objEnquires, ref Int64 EnquiryId)
        {
            Int64 _status = 0;
            if (objEnquires != null)
            {
                _status = _enquiry.InsertEnquiryBookHomeVisit(objEnquires, ref EnquiryId);
            }
            return _status;
        }

        #endregion


    }
}