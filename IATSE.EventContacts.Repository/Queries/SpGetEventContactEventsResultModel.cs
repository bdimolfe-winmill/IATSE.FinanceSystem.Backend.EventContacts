using IATSE.EventContacts.Entities.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Repository.Queries
{
    public class SpGetEventContactEventsResultModel
    {
        public static void Build(ModelBuilder builder)
        {
            var entity = builder.Entity<SpGetEventContactEventsResult>();
            entity.HasNoKey();
            entity.Property(e => e.ID).HasColumnName("ID");
            entity.Property(e => e.MemberEventID).HasColumnName("MemberEvent_ID");
            entity.Property(e => e.EventDate).HasColumnName("Event_Date");
            entity.Property(e => e.CourseTitle).HasColumnName("Course_Title");
            entity.Property(e => e.CourseDate).HasColumnName("Course_Date");
            entity.Property(e => e.Location).HasColumnName("Location");
            entity.Property(e => e.EventName).HasColumnName("EventName");
            entity.Property(e => e.EventID).HasColumnName("Event_ID");
        }
    }
}
