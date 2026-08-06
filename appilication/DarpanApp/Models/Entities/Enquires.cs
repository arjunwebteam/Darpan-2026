using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DarpanApp.Entities
{
    public class Enquires
    {
        public Int64 RId { get; set; }

        public Int64 EnquiryId { get; set; }

        public string Type { get; set; }
        
        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNo { get; set; }

        public string Iam { get; set; }

        public string Country { get; set; }

        public string LookingFor { get; set; }

        public string VisitingMonth { get; set; }

        public string HeardAbtUs { get; set; }

        public string FriendName { get; set; }

        public string FriendEmail { get; set; }

        public string FriendPhone { get; set; }

        public string FriendFrom { get; set; }

        public string FriendVisitingMonth { get; set; }

        public string MyNewHomes { get; set; }

        public bool IsActive { get; set; } 
        
        public string UpdatedBy { get; set; }
        
        public DateTime UpdatedDate { get; set; }

        public DateTime UpdatedDate2 { get; set; }

        public DateTime UpdatedDate3 { get; set; }

        public string ArchitectsWorkingIn { get; set; }

        public string SpecialiseIn { get; set; }

        public string RegisteredMember { get; set; }
        public string returnurl { get; set; }
        public string ZipCode { get; set; }
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
    }
}