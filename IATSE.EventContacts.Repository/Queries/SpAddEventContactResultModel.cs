using IATSE.EventContacts.Entities.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Repository.Queries
{
    public class SpAddEventContactResultModel
    {
        public static void Build(ModelBuilder builder)
        {
            var entity = builder.Entity<SpAddEventContactResult>();
            entity.HasNoKey();
            entity.Property(e => e.EventContactID).HasColumnName("EventContactID"); 
        }
    }
}
