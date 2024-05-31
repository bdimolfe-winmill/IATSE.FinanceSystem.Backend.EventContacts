using IATSE.EventContacts.Entities.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Repository.Queries
{
    public class SpEventContactResultModel
    {
        public static void Build(ModelBuilder builder)
        {
            var entity = builder.Entity<SpEventContactResult>();
            entity.HasNoKey();
            entity.Property(e => e.ID).HasColumnName("ID");
            entity.Property(e => e.FirstName).HasColumnName("FirstName");
            entity.Property(e => e.MiddleName).HasColumnName("MiddleName");
            entity.Property(e => e.LastName).HasColumnName("LastName");
            entity.Property(e => e.Email).HasColumnName("Email");
            entity.Property(e => e.Address1).HasColumnName("Address1");
            entity.Property(e => e.Address2).HasColumnName("Address2");
            entity.Property(e => e.City).HasColumnName("City");
            entity.Property(e => e.Abbrev).HasColumnName("Abbrev");
            entity.Property(e => e.StateRegionID).HasColumnName("stateOrRegion_id");
            entity.Property(e => e.ZipPostalCode).HasColumnName("ZipPostalCode");
            entity.Property(e => e.CountryID).HasColumnName("CountryID");
            entity.Property(e => e.DOB).HasColumnName("DOB");
            entity.Property(e => e.Phone).HasColumnName("Phone");
            entity.Property(e => e.Mobile).HasColumnName("Mobile");
            entity.Property(e => e.Fax).HasColumnName("Fax");
            entity.Property(e => e.Active).HasColumnName("Active");
            entity.Property(e => e.LocalsIncluded).HasColumnName("LocalsIncluded");
        }
    }
}
