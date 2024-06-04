using IATSE.EventContacts.Entities.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Repository.Queries
{
    public class SpDeleteEventContactEventResultModel
    {
        public static void Build(ModelBuilder builder)
        {
            var entity = builder.Entity<SpDeleteEventContactEventResult>();
            entity.HasNoKey();
            entity.Property(e => e.Message).HasColumnName("Message");
        }
    }
}
