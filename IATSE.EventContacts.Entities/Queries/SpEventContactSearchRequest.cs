using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Entities.Queries
{
    public class SpEventContactSearchRequest
    {
        public virtual string? FirstName { get; set; }
        public virtual string? MiddleName { get; set; }
        public virtual string? LastName { get; set; }
        public virtual string? Email { get; set; }
        public virtual string? EventTitle { get; set; }
        public virtual string? Address1 { get; set; }
        public virtual string? Address2 { get; set; }
        public virtual string? City { get; set; }
        public virtual int? StateRegionID { get; set; }
        public virtual string? ZipPostalCode { get; set; }
        public virtual int? CountryID { get; set; }
        public virtual DateTime? DOB { get; set; }
        public virtual string? Phone { get; set; }
        public virtual string? Mobile { get; set; }
        public virtual string? Fax { get; set; }
        public virtual string? LocalsIncluded { get; set; }
        public virtual bool? Deactivated { get; set; }

        public SpEventContactSearchRequest() { }

    }
}
