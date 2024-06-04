using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Entities.Queries
{
    public class SpGetEventContactEventsResult
    {
        public virtual int? ID { get; set; }
        public virtual int? MemberEventID { get; set; }
        public virtual DateTime? EventDate { get; set; }
        public virtual string? CourseTitle { get; set; }
        public virtual DateTime? CourseDate { get; set; }
        public virtual string? Location { get; set; }
        public virtual string? EventName { get; set; }
        public virtual int? EventID { get; set; } 
        public SpGetEventContactEventsResult() { }
    }
}
