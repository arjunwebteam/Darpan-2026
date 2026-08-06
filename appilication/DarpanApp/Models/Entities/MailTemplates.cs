using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DarpanApp.Entities
{
    public class MailTemplates
    {
        public Int64 RId { get; set; }

        public Int64 MailTemplateId { get; set; }

        public string Heading { get; set; }

        public string Subject { get; set; }

        public string Description { get; set; }

        public string MailType { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedTime { get; set; }
    }
}