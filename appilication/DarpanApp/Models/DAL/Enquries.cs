using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace DarpanApp.DAL
{
    public class Enquries
    {
        DBAccess _dbAccess = new DBAccess();
        SqlParameter[] _sqlP;

        public Int64 InsertEnquiry(Entities.Enquires objEnquires)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[]
                         {
                            new SqlParameter("@EnquiryId",objEnquires.EnquiryId),
                            new SqlParameter("@Type",(objEnquires.Type==null?(object)DBNull.Value:objEnquires.Type.ToString())),
                            new SqlParameter("@Name",(objEnquires.Name==null?(object)DBNull.Value:objEnquires.Name.ToString())),
                            new SqlParameter("@Email",(objEnquires.Email==null?(object)DBNull.Value:objEnquires.Email.ToString())),
                            new SqlParameter("@PhoneNo",(objEnquires.PhoneNo==null?(object)DBNull.Value:objEnquires.PhoneNo.ToString())),
                            new SqlParameter("@Iam",(objEnquires.Iam ==null?(object)DBNull.Value:objEnquires.Iam.ToString())),
                            new SqlParameter("@Country",(objEnquires.Country==null?(object)DBNull.Value:objEnquires.Country.ToString())),
                            new SqlParameter("@LookingFor",(objEnquires.LookingFor==null?(object)DBNull.Value:objEnquires.LookingFor.ToString())),
                            new SqlParameter("@VisitingMonth",(objEnquires.VisitingMonth==null?(object)DBNull.Value:objEnquires.VisitingMonth.ToString())),
                            new SqlParameter("@HeardAbtUs",(objEnquires.HeardAbtUs==null?(object)DBNull.Value:objEnquires.HeardAbtUs.ToString())),
                            new SqlParameter("@FriendName",(objEnquires.FriendName ==null?(object)DBNull.Value:objEnquires.FriendName.ToString())),
                            new SqlParameter("@FriendEmail",(objEnquires.FriendEmail==null?(object)DBNull.Value:objEnquires.FriendEmail.ToString())),
                            new SqlParameter("@FriendPhone",(objEnquires.FriendPhone==null?(object)DBNull.Value:objEnquires.FriendPhone.ToString())),
                            new SqlParameter("@FriendFrom",(objEnquires.FriendFrom==null?(object)DBNull.Value:objEnquires.FriendFrom.ToString())),
                            new SqlParameter("@FriendVisitingMonth",(objEnquires.FriendVisitingMonth==null?(object)DBNull.Value:objEnquires.FriendVisitingMonth.ToString())),
                            new SqlParameter("@MyNewHomes",(objEnquires.MyNewHomes==null?(object)DBNull.Value:objEnquires.MyNewHomes.ToString())),
                            new SqlParameter("@IsActive",objEnquires.IsActive),
                            new SqlParameter("@QStatus",0),
                            new SqlParameter("@ArchitectsWorkingIn",(objEnquires.ArchitectsWorkingIn==null?(object)DBNull.Value:objEnquires.ArchitectsWorkingIn.ToString())),
                            new SqlParameter("@SpecialiseIn",(objEnquires.SpecialiseIn==null?(object)DBNull.Value:objEnquires.SpecialiseIn.ToString())),
                            new SqlParameter("@RegisteredMember",(objEnquires.RegisteredMember==null?(object)DBNull.Value:objEnquires.RegisteredMember.ToString())),
                            new SqlParameter("@ZipCode",(objEnquires.ZipCode==null?(object)DBNull.Value:objEnquires.ZipCode.ToString())),
                            new SqlParameter("@Field1",(objEnquires.Field1==null?(object)DBNull.Value:objEnquires.Field1.ToString())),
                            new SqlParameter("@Field2",(objEnquires.Field2==null?(object)DBNull.Value:objEnquires.Field2.ToString())),
                            new SqlParameter("@Field3",(objEnquires.Field3==null?(object)DBNull.Value:objEnquires.Field3.ToString())),
                            new SqlParameter("@Field4",(objEnquires.Field4==null?(object)DBNull.Value:objEnquires.Field4.ToString())),
                         };
                
                _sqlP[17].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("EnquiresInsert", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[17].Value);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return _status;
        }

        public Int64 ArchitectsInsertEnquiry(Entities.Enquires objEnquires)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[]
                         {
                            new SqlParameter("@EnquiryId",objEnquires.EnquiryId),
                            new SqlParameter("@Type",(objEnquires.Type==null?(object)DBNull.Value:objEnquires.Type.ToString())),
                            new SqlParameter("@Name",(objEnquires.Name==null?(object)DBNull.Value:objEnquires.Name.ToString())),
                            new SqlParameter("@Email",(objEnquires.Email==null?(object)DBNull.Value:objEnquires.Email.ToString())),
                            new SqlParameter("@PhoneNo",(objEnquires.PhoneNo==null?(object)DBNull.Value:objEnquires.PhoneNo.ToString())),
                            new SqlParameter("@Iam",(objEnquires.Iam ==null?(object)DBNull.Value:objEnquires.Iam.ToString())),
                            new SqlParameter("@Country",(objEnquires.Country==null?(object)DBNull.Value:objEnquires.Country.ToString())),
                            new SqlParameter("@LookingFor",(objEnquires.LookingFor==null?(object)DBNull.Value:objEnquires.LookingFor.ToString())),
                            new SqlParameter("@VisitingMonth",(objEnquires.VisitingMonth==null?(object)DBNull.Value:objEnquires.VisitingMonth.ToString())),
                            new SqlParameter("@HeardAbtUs",(objEnquires.HeardAbtUs==null?(object)DBNull.Value:objEnquires.HeardAbtUs.ToString())),
                            new SqlParameter("@FriendName",(objEnquires.FriendName ==null?(object)DBNull.Value:objEnquires.FriendName.ToString())),
                            new SqlParameter("@FriendEmail",(objEnquires.FriendEmail==null?(object)DBNull.Value:objEnquires.FriendEmail.ToString())),
                            new SqlParameter("@FriendPhone",(objEnquires.FriendPhone==null?(object)DBNull.Value:objEnquires.FriendPhone.ToString())),
                            new SqlParameter("@FriendFrom",(objEnquires.FriendFrom==null?(object)DBNull.Value:objEnquires.FriendFrom.ToString())),
                            new SqlParameter("@FriendVisitingMonth",(objEnquires.FriendVisitingMonth==null?(object)DBNull.Value:objEnquires.FriendVisitingMonth.ToString())),
                            new SqlParameter("@MyNewHomes",(objEnquires.MyNewHomes==null?(object)DBNull.Value:objEnquires.MyNewHomes.ToString())),
                            new SqlParameter("@IsActive",objEnquires.IsActive),
                            new SqlParameter("@UpdatedBy",objEnquires.UpdatedBy),
                            new SqlParameter("@QStatus",0),
                            new SqlParameter("@ArchitectsWorkingIn",(objEnquires.ArchitectsWorkingIn==null?(object)DBNull.Value:objEnquires.ArchitectsWorkingIn.ToString())),
                            new SqlParameter("@SpecialiseIn",(objEnquires.SpecialiseIn==null?(object)DBNull.Value:objEnquires.SpecialiseIn.ToString())),
                            new SqlParameter("@RegisteredMember",(objEnquires.RegisteredMember==null?(object)DBNull.Value:objEnquires.RegisteredMember.ToString())),
                            new SqlParameter("@ZipCode",(objEnquires.ZipCode==null?(object)DBNull.Value:objEnquires.ZipCode.ToString())),
                            new SqlParameter("@Field1",(objEnquires.Field1==null?(object)DBNull.Value:objEnquires.Field1.ToString())),
                            new SqlParameter("@Field2",(objEnquires.Field2==null?(object)DBNull.Value:objEnquires.Field2.ToString())),
                            new SqlParameter("@Field3",(objEnquires.Field3==null?(object)DBNull.Value:objEnquires.Field3.ToString())),
                            new SqlParameter("@Field4",(objEnquires.Field4==null?(object)DBNull.Value:objEnquires.Field4.ToString())),
                         };

                _sqlP[18].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("ArchitectsEnquiresInsert", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[18].Value);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return _status;
        }

        public Int64 DeleteEnquiry(Int64 EnquiryId)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[] 
                    {
                        new SqlParameter("@EnquiryId",EnquiryId),
                        new SqlParameter("@QStatus",0)
                    };
                _sqlP[1].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("EnquiresDelete", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[1].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _status;
        }

        public Int64 UpdateEnquiryStatus(Int64 EnquiryId)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[] 
                    {
                        new SqlParameter("@EnquiryId",EnquiryId),
                        new SqlParameter("@QStatus",0)
                    };
                _sqlP[1].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("EnquiresUpdateStatus", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[1].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _status;
        }

        public DataTable GetEnquiryList(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, int PageNo, int Items, ref int Total)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@Country",Country),
                    new SqlParameter("@Search",Search),
                    new SqlParameter("@Sort",Sort),
                    new SqlParameter("@StartDate",StartDate),
                    new SqlParameter("@EndDate",EndDate),
                    new SqlParameter("@IsActive",IsActive),
                    new SqlParameter("@PageNo",PageNo),
                    new SqlParameter("@Items",Items),                    
                    new SqlParameter("@Total",0)
                };

                _sqlP[8].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("EnquiresGetListByVariable", ref _sqlP);
                Total = Convert.ToInt32(_sqlP[8].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public DataTable GetArchitectsEnquiresGetListByVariable(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, string EType, int PageNo, int Items, ref int Total)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@Country",Country),
                    new SqlParameter("@Search",Search),
                    new SqlParameter("@Sort",Sort),
                    new SqlParameter("@StartDate",StartDate),
                    new SqlParameter("@EndDate",EndDate),
                    new SqlParameter("@IsActive",IsActive),
                    new SqlParameter("@PageNo",PageNo),
                    new SqlParameter("@Items",Items),                    
                    new SqlParameter("@Total",0),
                    new SqlParameter("@EType",EType)
                };

                _sqlP[8].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("ArchitectsEnquiresGetListByVariable", ref _sqlP);
                Total = Convert.ToInt32(_sqlP[8].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public DataTable EnquiresExport(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, ref int status)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@Country",Country),
                    new SqlParameter("@Search",Search),
                    new SqlParameter("@Sort",Sort),
                    new SqlParameter("@StartDate",StartDate),
                    new SqlParameter("@EndDate",EndDate),
                    new SqlParameter("@IsActive",IsActive),
                    new SqlParameter("@Qstatus",0)
                };

                _sqlP[6].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("EnquiresExport", ref _sqlP);
                status = Convert.ToInt32(_sqlP[6].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public DataTable ArchitectEnquiresExport(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, string EType, ref int status)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@Country",Country),
                    new SqlParameter("@Search",Search),
                    new SqlParameter("@Sort",Sort),
                    new SqlParameter("@StartDate",StartDate),
                    new SqlParameter("@EndDate",EndDate),
                    new SqlParameter("@IsActive",IsActive),
                    new SqlParameter("@Qstatus",0),
                    new SqlParameter("@EType",EType)
                };

                _sqlP[6].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("ArchitectEnquiresExport", ref _sqlP);
                status = Convert.ToInt32(_sqlP[6].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public DataTable GetEnquiryById(Int64 EnquiryId, ref int status)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@EnquiryId",EnquiryId),
                    new SqlParameter("@QStatus",0)
                };
                _sqlP[1].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("EnquiresGetById", ref _sqlP);
                status = Convert.ToInt32(_sqlP[1].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public Int64 PrebookInsertEnquiry(Entities.Enquires objEnquires, ref string image, ref string image2)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[]
                         {
                            new SqlParameter("@EnquiryId",objEnquires.EnquiryId),
                            new SqlParameter("@Type",(objEnquires.Type==null?(object)DBNull.Value:objEnquires.Type.ToString())),
                            new SqlParameter("@Name",(objEnquires.Name==null?(object)DBNull.Value:objEnquires.Name.ToString())),
                            new SqlParameter("@Email",(objEnquires.Email==null?(object)DBNull.Value:objEnquires.Email.ToString())),
                            new SqlParameter("@PhoneNo",(objEnquires.PhoneNo==null?(object)DBNull.Value:objEnquires.PhoneNo.ToString())),
                            new SqlParameter("@Iam",(objEnquires.Iam ==null?(object)DBNull.Value:objEnquires.Iam.ToString())),
                            new SqlParameter("@Country",(objEnquires.Country==null?(object)DBNull.Value:objEnquires.Country.ToString())),
                            new SqlParameter("@LookingFor",(objEnquires.LookingFor==null?(object)DBNull.Value:objEnquires.LookingFor.ToString())),
                            new SqlParameter("@VisitingMonth",(objEnquires.VisitingMonth==null?(object)DBNull.Value:objEnquires.VisitingMonth.ToString())),
                            new SqlParameter("@HeardAbtUs",(objEnquires.HeardAbtUs==null?(object)DBNull.Value:objEnquires.HeardAbtUs.ToString())),
                            new SqlParameter("@FriendName",(objEnquires.FriendName ==null?(object)DBNull.Value:objEnquires.FriendName.ToString())),
                            new SqlParameter("@FriendEmail",(image==null?(object)DBNull.Value:image)),
                            new SqlParameter("@FriendPhone",(image2==null?(object)DBNull.Value:image2)),
                            new SqlParameter("@FriendFrom",(objEnquires.FriendFrom==null?(object)DBNull.Value:objEnquires.FriendFrom.ToString())),
                            new SqlParameter("@FriendVisitingMonth",(objEnquires.FriendVisitingMonth==null?(object)DBNull.Value:objEnquires.FriendVisitingMonth.ToString())),
                            new SqlParameter("@MyNewHomes",(objEnquires.MyNewHomes==null?(object)DBNull.Value:objEnquires.MyNewHomes.ToString())),
                            new SqlParameter("@IsActive",objEnquires.IsActive),
                            new SqlParameter("@QStatus",0),
                            new SqlParameter("@ArchitectsWorkingIn",(objEnquires.ArchitectsWorkingIn==null?(object)DBNull.Value:objEnquires.ArchitectsWorkingIn.ToString())),
                            new SqlParameter("@SpecialiseIn",(objEnquires.SpecialiseIn==null?(object)DBNull.Value:objEnquires.SpecialiseIn.ToString())),
                            new SqlParameter("@RegisteredMember",(objEnquires.RegisteredMember==null?(object)DBNull.Value:objEnquires.RegisteredMember.ToString())),
                            new SqlParameter("@UpdatedBy",(objEnquires.UpdatedBy==null?(object)DBNull.Value:objEnquires.UpdatedBy.ToString())),
                            new SqlParameter("@UpdatedDate",(objEnquires.UpdatedDate==DateTime.MinValue?(object)DBNull.Value:objEnquires.UpdatedDate)),
                            new SqlParameter("@ZipCode",(objEnquires.ZipCode==null?(object)DBNull.Value:objEnquires.ZipCode.ToString())),
                            new SqlParameter("@Field1",(objEnquires.Field1==null?(object)DBNull.Value:objEnquires.Field1.ToString())),
                            new SqlParameter("@Field2",(objEnquires.Field2==null?(object)DBNull.Value:objEnquires.Field2.ToString())),
                            new SqlParameter("@Field3",(objEnquires.Field3==null?(object)DBNull.Value:objEnquires.Field3.ToString())),
                            new SqlParameter("@Field4",(objEnquires.Field4==null?(object)DBNull.Value:objEnquires.Field4.ToString())),
                         };

                _sqlP[11].SqlDbType = SqlDbType.NVarChar;
                _sqlP[11].Size = 256;
                _sqlP[11].Direction = System.Data.ParameterDirection.InputOutput;

                _sqlP[12].SqlDbType = SqlDbType.NVarChar;
                _sqlP[12].Size = 256;
                _sqlP[12].Direction = System.Data.ParameterDirection.InputOutput;

                _sqlP[17].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("PrebookEnquiresInsert", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[17].Value);

                image = _sqlP[11].Value.ToString();
                image2 = _sqlP[12].Value.ToString();
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return _status;
        }

        public DataTable PrebookGetEnquiryList(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, string EType, int PageNo, int Items, ref int Total)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[]
                {
                    new SqlParameter("@Country",Country),
                    new SqlParameter("@Search",Search),
                    new SqlParameter("@Sort",Sort),
                    new SqlParameter("@StartDate",StartDate),
                    new SqlParameter("@EndDate",EndDate),
                    new SqlParameter("@IsActive",IsActive),
                    new SqlParameter("@PageNo",PageNo),
                    new SqlParameter("@Items",Items),
                    new SqlParameter("@Total",0),
                    new SqlParameter("@EType",EType)
                };

                _sqlP[8].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("PrebookEnquiresGetListByVariable", ref _sqlP);
                Total = Convert.ToInt32(_sqlP[8].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public DataTable PrebookEnquiresExport(string Country, string Search, string Sort, string StartDate, string EndDate, string IsActive, string EType, ref int status)
        {
            DataTable dt = null;
            try
            {
                _sqlP = new[] 
                {
                    new SqlParameter("@Country",Country),
                    new SqlParameter("@Search",Search),
                    new SqlParameter("@Sort",Sort),
                    new SqlParameter("@StartDate",StartDate),
                    new SqlParameter("@EndDate",EndDate),
                    new SqlParameter("@IsActive",IsActive),
                    new SqlParameter("@Qstatus",0),
                    new SqlParameter("@EType",EType)
                };

                _sqlP[6].Direction = System.Data.ParameterDirection.Output;
                dt = _dbAccess.GetDataTable("PrebookEnquiresExport", ref _sqlP);
                status = Convert.ToInt32(_sqlP[6].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        #region BeddingSolution

        public Int64 InsertEnquiryBeddingSolutions(Entities.Enquires objEnquires, ref Int64 EnquiryId)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[]
                         {
                            new SqlParameter("@EnquiryId",objEnquires.EnquiryId),
                            new SqlParameter("@Type",(objEnquires.Type==null?(object)DBNull.Value:objEnquires.Type.ToString())),
                            new SqlParameter("@Name",(objEnquires.Name==null?(object)DBNull.Value:objEnquires.Name.ToString())),
                            new SqlParameter("@Email",(objEnquires.Email==null?(object)DBNull.Value:objEnquires.Email.ToString())),
                            new SqlParameter("@PhoneNo",(objEnquires.PhoneNo==null?(object)DBNull.Value:objEnquires.PhoneNo.ToString())),
                            new SqlParameter("@Iam",(objEnquires.Iam ==null?(object)DBNull.Value:objEnquires.Iam.ToString())),
                            new SqlParameter("@Country",(objEnquires.Country==null?(object)DBNull.Value:objEnquires.Country.ToString())),
                            new SqlParameter("@LookingFor",(objEnquires.LookingFor==null?(object)DBNull.Value:objEnquires.LookingFor.ToString())),
                            new SqlParameter("@VisitingMonth",(objEnquires.VisitingMonth==null?(object)DBNull.Value:objEnquires.VisitingMonth.ToString())),
                            new SqlParameter("@HeardAbtUs",(objEnquires.HeardAbtUs==null?(object)DBNull.Value:objEnquires.HeardAbtUs.ToString())),
                            new SqlParameter("@FriendName",(objEnquires.FriendName ==null?(object)DBNull.Value:objEnquires.FriendName.ToString())),
                            new SqlParameter("@FriendEmail",(objEnquires.FriendEmail==null?(object)DBNull.Value:objEnquires.FriendEmail.ToString())),
                            new SqlParameter("@FriendPhone",(objEnquires.FriendPhone==null?(object)DBNull.Value:objEnquires.FriendPhone.ToString())),
                            new SqlParameter("@FriendFrom",(objEnquires.FriendFrom==null?(object)DBNull.Value:objEnquires.FriendFrom.ToString())),
                            new SqlParameter("@FriendVisitingMonth",(objEnquires.FriendVisitingMonth==null?(object)DBNull.Value:objEnquires.FriendVisitingMonth.ToString())),
                            new SqlParameter("@MyNewHomes",(objEnquires.MyNewHomes==null?(object)DBNull.Value:objEnquires.MyNewHomes.ToString())),
                            new SqlParameter("@IsActive",objEnquires.IsActive),
                            new SqlParameter("@QStatus",0),
                            new SqlParameter("@ArchitectsWorkingIn",(objEnquires.ArchitectsWorkingIn==null?(object)DBNull.Value:objEnquires.ArchitectsWorkingIn.ToString())),
                            new SqlParameter("@SpecialiseIn",(objEnquires.SpecialiseIn==null?(object)DBNull.Value:objEnquires.SpecialiseIn.ToString())),
                            new SqlParameter("@RegisteredMember",(objEnquires.RegisteredMember==null?(object)DBNull.Value:objEnquires.RegisteredMember.ToString())),
                            new SqlParameter("@ZipCode",(objEnquires.ZipCode==null?(object)DBNull.Value:objEnquires.ZipCode.ToString())),
                            new SqlParameter("@Field1",(objEnquires.Field1==null?(object)DBNull.Value:objEnquires.Field1.ToString())),
                            new SqlParameter("@Field2",(objEnquires.Field2==null?(object)DBNull.Value:objEnquires.Field2.ToString())),
                            new SqlParameter("@Field3",(objEnquires.Field3==null?(object)DBNull.Value:objEnquires.Field3.ToString())),
                            new SqlParameter("@Field4",(objEnquires.Field4==null?(object)DBNull.Value:objEnquires.Field4.ToString())),
                         };

                _sqlP[0].Direction = System.Data.ParameterDirection.InputOutput;

                _sqlP[17].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("EnquiresInsertBeddingSolutions", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[17].Value);

                EnquiryId = Convert.ToInt64(_sqlP[0].Value);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return _status;
        }

        #endregion


        #region BeddingSolution

        public Int64 InsertEnquirybedsheetsoffers(Entities.Enquires objEnquires, ref Int64 EnquiryId)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[]
                         {
                            new SqlParameter("@EnquiryId",objEnquires.EnquiryId),
                            new SqlParameter("@Type",(objEnquires.Type==null?(object)DBNull.Value:objEnquires.Type.ToString())),
                            new SqlParameter("@Name",(objEnquires.Name==null?(object)DBNull.Value:objEnquires.Name.ToString())),
                            new SqlParameter("@Email",(objEnquires.Email==null?(object)DBNull.Value:objEnquires.Email.ToString())),
                            new SqlParameter("@PhoneNo",(objEnquires.PhoneNo==null?(object)DBNull.Value:objEnquires.PhoneNo.ToString())),
                            new SqlParameter("@Iam",(objEnquires.Iam ==null?(object)DBNull.Value:objEnquires.Iam.ToString())),
                            new SqlParameter("@Country",(objEnquires.Country==null?(object)DBNull.Value:objEnquires.Country.ToString())),
                            new SqlParameter("@LookingFor",(objEnquires.LookingFor==null?(object)DBNull.Value:objEnquires.LookingFor.ToString())),
                            new SqlParameter("@VisitingMonth",(objEnquires.VisitingMonth==null?(object)DBNull.Value:objEnquires.VisitingMonth.ToString())),
                            new SqlParameter("@HeardAbtUs",(objEnquires.HeardAbtUs==null?(object)DBNull.Value:objEnquires.HeardAbtUs.ToString())),
                            new SqlParameter("@FriendName",(objEnquires.FriendName ==null?(object)DBNull.Value:objEnquires.FriendName.ToString())),
                            new SqlParameter("@FriendEmail",(objEnquires.FriendEmail==null?(object)DBNull.Value:objEnquires.FriendEmail.ToString())),
                            new SqlParameter("@FriendPhone",(objEnquires.FriendPhone==null?(object)DBNull.Value:objEnquires.FriendPhone.ToString())),
                            new SqlParameter("@FriendFrom",(objEnquires.FriendFrom==null?(object)DBNull.Value:objEnquires.FriendFrom.ToString())),
                            new SqlParameter("@FriendVisitingMonth",(objEnquires.FriendVisitingMonth==null?(object)DBNull.Value:objEnquires.FriendVisitingMonth.ToString())),
                            new SqlParameter("@MyNewHomes",(objEnquires.MyNewHomes==null?(object)DBNull.Value:objEnquires.MyNewHomes.ToString())),
                            new SqlParameter("@IsActive",objEnquires.IsActive),
                            new SqlParameter("@QStatus",0),
                            new SqlParameter("@ArchitectsWorkingIn",(objEnquires.ArchitectsWorkingIn==null?(object)DBNull.Value:objEnquires.ArchitectsWorkingIn.ToString())),
                            new SqlParameter("@SpecialiseIn",(objEnquires.SpecialiseIn==null?(object)DBNull.Value:objEnquires.SpecialiseIn.ToString())),
                            new SqlParameter("@RegisteredMember",(objEnquires.RegisteredMember==null?(object)DBNull.Value:objEnquires.RegisteredMember.ToString())),
                            new SqlParameter("@ZipCode",(objEnquires.ZipCode==null?(object)DBNull.Value:objEnquires.ZipCode.ToString())),
                            new SqlParameter("@Field1",(objEnquires.Field1==null?(object)DBNull.Value:objEnquires.Field1.ToString())),
                            new SqlParameter("@Field2",(objEnquires.Field2==null?(object)DBNull.Value:objEnquires.Field2.ToString())),
                            new SqlParameter("@Field3",(objEnquires.Field3==null?(object)DBNull.Value:objEnquires.Field3.ToString())),
                            new SqlParameter("@Field4",(objEnquires.Field4==null?(object)DBNull.Value:objEnquires.Field4.ToString())),
                         };

                _sqlP[0].Direction = System.Data.ParameterDirection.InputOutput;

                _sqlP[17].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("EnquiresInsertBeddingSolutions", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[17].Value);

                EnquiryId = Convert.ToInt64(_sqlP[0].Value);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return _status;
        }

        #endregion



        #region BookHomeVisit

        public Int64 InsertEnquiryBookHomeVisit(Entities.Enquires objEnquires, ref Int64 EnquiryId)
        {
            Int64 _status = 0;
            try
            {
                _sqlP = new[]
                         {
                            new SqlParameter("@EnquiryId",objEnquires.EnquiryId),
                            new SqlParameter("@Type",(objEnquires.Type==null?(object)DBNull.Value:objEnquires.Type.ToString())),
                            new SqlParameter("@Name",(objEnquires.Name==null?(object)DBNull.Value:objEnquires.Name.ToString())),
                            new SqlParameter("@Email",(objEnquires.Email==null?(object)DBNull.Value:objEnquires.Email.ToString())),
                            new SqlParameter("@PhoneNo",(objEnquires.PhoneNo==null?(object)DBNull.Value:objEnquires.PhoneNo.ToString())),
                            new SqlParameter("@Iam",(objEnquires.Iam ==null?(object)DBNull.Value:objEnquires.Iam.ToString())),
                            new SqlParameter("@Country",(objEnquires.Country==null?(object)DBNull.Value:objEnquires.Country.ToString())),
                            new SqlParameter("@LookingFor",(objEnquires.LookingFor==null?(object)DBNull.Value:objEnquires.LookingFor.ToString())),
                            new SqlParameter("@VisitingMonth",(objEnquires.VisitingMonth==null?(object)DBNull.Value:objEnquires.VisitingMonth.ToString())),
                            new SqlParameter("@HeardAbtUs",(objEnquires.HeardAbtUs==null?(object)DBNull.Value:objEnquires.HeardAbtUs.ToString())),
                            new SqlParameter("@FriendName",(objEnquires.FriendName ==null?(object)DBNull.Value:objEnquires.FriendName.ToString())),
                            new SqlParameter("@FriendEmail",(objEnquires.FriendEmail==null?(object)DBNull.Value:objEnquires.FriendEmail.ToString())),
                            new SqlParameter("@FriendPhone",(objEnquires.FriendPhone==null?(object)DBNull.Value:objEnquires.FriendPhone.ToString())),
                            new SqlParameter("@FriendFrom",(objEnquires.FriendFrom==null?(object)DBNull.Value:objEnquires.FriendFrom.ToString())),
                            new SqlParameter("@FriendVisitingMonth",(objEnquires.FriendVisitingMonth==null?(object)DBNull.Value:objEnquires.FriendVisitingMonth.ToString())),
                            new SqlParameter("@MyNewHomes",(objEnquires.MyNewHomes==null?(object)DBNull.Value:objEnquires.MyNewHomes.ToString())),
                            new SqlParameter("@IsActive",objEnquires.IsActive),
                            new SqlParameter("@QStatus",0),
                            new SqlParameter("@ArchitectsWorkingIn",(objEnquires.ArchitectsWorkingIn==null?(object)DBNull.Value:objEnquires.ArchitectsWorkingIn.ToString())),
                            new SqlParameter("@SpecialiseIn",(objEnquires.SpecialiseIn==null?(object)DBNull.Value:objEnquires.SpecialiseIn.ToString())),
                            new SqlParameter("@RegisteredMember",(objEnquires.RegisteredMember==null?(object)DBNull.Value:objEnquires.RegisteredMember.ToString())),
                            new SqlParameter("@ZipCode",(objEnquires.ZipCode==null?(object)DBNull.Value:objEnquires.ZipCode.ToString())),
                            new SqlParameter("@Field1",(objEnquires.Field1==null?(object)DBNull.Value:objEnquires.Field1.ToString())),
                            new SqlParameter("@Field2",(objEnquires.Field2==null?(object)DBNull.Value:objEnquires.Field2.ToString())),
                            new SqlParameter("@Field3",(objEnquires.Field3==null?(object)DBNull.Value:objEnquires.Field3.ToString())),
                            new SqlParameter("@Field4",(objEnquires.Field4==null?(object)DBNull.Value:objEnquires.Field4.ToString())),
                            new SqlParameter("@UpdatedBy",(objEnquires.UpdatedBy==null?(object)DBNull.Value:objEnquires.UpdatedBy.ToString())),
                            new SqlParameter("@UpdatedDate",(objEnquires.UpdatedDate==DateTime.MinValue?(object)DBNull.Value:objEnquires.UpdatedDate)),
                         };

                _sqlP[0].Direction = System.Data.ParameterDirection.InputOutput;

                _sqlP[17].Direction = System.Data.ParameterDirection.Output;
                _dbAccess.SP_ExecuteScalar("EnquiresInsertBookHomeVisit", ref _sqlP);
                _status = Convert.ToInt64(_sqlP[17].Value);

                EnquiryId = Convert.ToInt64(_sqlP[0].Value);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return _status;
        }

        #endregion
    }
}