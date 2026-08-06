using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace DarpanApp.BLL
{
    public class Users
    {
        DAL.Users _users = new DAL.Users();

        public Int64 ChangePassword(Int64 UserId, string Password)
        {
            Int64 _status = 0;
            if (UserId != 0 && Password != null && Password.Trim() != "")
            {
                _status = _users.ChangePassword(UserId, Password);
            }
            return _status;
        }

        public Entities.Users GetUserById(Int64 UserId)
        {
            Entities.Users _objuser = new Entities.Users();
            DataTable dt = new DataTable();

            if (UserId != 0)
            {
                dt = _users.GetUserById(UserId);
                if (dt.Rows.Count == 1)
                {
                    _objuser.UserId = Convert.ToInt64(dt.Rows[0]["UserId"]);
                    _objuser.UserName = dt.Rows[0]["UserName"].ToString();
                    _objuser.Password = dt.Rows[0]["Password"].ToString();
                    _objuser.Email = dt.Rows[0]["Email"].ToString();
                }
            }
            return _objuser;
        }

        public Entities.Users GetUserByUserName(string UserName, ref int status)
        {
            Entities.Users _objuser = new Entities.Users();
            DataTable dt = new DataTable();

            if (UserName != null && UserName.Trim() != "")
            {
                dt = _users.GetUserByUserName(UserName, ref status);
                if (dt.Rows.Count == 1)
                {
                    _objuser.UserId = Convert.ToInt64(dt.Rows[0]["UserId"]);
                    _objuser.UserName = dt.Rows[0]["UserName"].ToString();
                    _objuser.Password = dt.Rows[0]["Password"].ToString();
                    _objuser.Email = dt.Rows[0]["Email"].ToString();
                }
            }
            return _objuser;
        }

        public Entities.Users GetUserByEmail(string Email, ref int status)
        {
            Entities.Users _objuser = new Entities.Users();
            DataTable dt = new DataTable();

            if (Email != null && Email.Trim() != "")
            {
                dt = _users.GetUserByEmail(Email, ref status);
                if (dt.Rows.Count == 1)
                {
                    _objuser.UserId = Convert.ToInt64(dt.Rows[0]["UserId"]);
                    _objuser.UserName = dt.Rows[0]["UserName"].ToString();
                    _objuser.Password = dt.Rows[0]["Password"].ToString();
                    _objuser.Email = dt.Rows[0]["Email"].ToString();
                }
            }
            return _objuser;
        }
    }
}