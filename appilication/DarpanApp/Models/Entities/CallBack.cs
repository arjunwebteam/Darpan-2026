using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DarpanApp.Entities
{
    public class CallBack
    {
        public Int64 RId { get; set; }

        public Int64 CallBackId { get; set; }

        public string Name { get; set; }

        public string PhoneNo { get; set; } 

        public bool IsActive { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}