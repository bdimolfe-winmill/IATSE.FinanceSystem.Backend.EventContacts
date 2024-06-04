using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IATSE.EventContacts.Repository
{
    public class GlobalModel
    {
        public static void Build(ModelBuilder modelBuilder)
        {
            Queries.SpEventContactSearchResultModel.Build(modelBuilder); 
            Queries.SpEventContactResultModel.Build(modelBuilder); 
            Queries.SpAddEventContactResultModel.Build(modelBuilder);
            Queries.SpUpdateEventContactResultModel.Build(modelBuilder);
            Queries.SpGetEventContactEventsResultModel.Build(modelBuilder);
            Queries.SpAddEventContactEventResultModel.Build(modelBuilder);
            Queries.SpUpdateEventContactEventResultModel.Build(modelBuilder);
            Queries.SpDeleteEventContactEventResultModel.Build(modelBuilder);
        }
    }
}
