using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Entities.Queries
{
    public class SpAddEventContactEventRequest
    {
        public virtual int? EventContactID { get; set; }
        public virtual int? MemberEventID { get; set; }
        public virtual DateTime? EventDate { get; set; }
        public virtual string? Location { get; set; }
        public virtual string? CourseTitle { get; set; }
        public virtual DateTime? CourseDate { get; set; }
        public SpAddEventContactEventRequest() { }
    }
}
