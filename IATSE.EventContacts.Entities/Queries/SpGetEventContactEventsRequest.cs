using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Entities.Queries
{
    public class SpGetEventContactEventsRequest
    {
        public virtual int? EventContactID { get; set; }
        public SpGetEventContactEventsRequest() { }
    }
}
