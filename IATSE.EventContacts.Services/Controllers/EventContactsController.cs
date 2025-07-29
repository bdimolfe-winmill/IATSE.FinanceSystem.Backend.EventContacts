using IATSE.Common.Library;
using IATSE.EventContacts.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace IATSE.EventContacts.Services.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class EventContactsController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private ApplicationDbContext db = new ApplicationDbContext("");
        private readonly ILogger<EventContactsController> _logger;

        public EventContactsController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost("queries/EventContactsSearch")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IEnumerable<Entities.Queries.SpEventContactSearchResult> EventContactsSearch([FromQuery(Name = "$top")] int top, [FromQuery(Name = "$skip")] int skip, [FromBody] Entities.Queries.SpEventContactSearchRequest entity)
        {
            List<Entities.Queries.SpEventContactSearchResult> list;
            try
            {
                string sql = "EXEC sp_s_EventContactSearch2 @FirstName, @MiddleName, @LastName, @Email, @EventTitle, @Address1, @Address2, @City, @StateRegionID, @ZipPostalCode, @CountryID, @DOB, @Phone, @Mobile, @Fax, @LocalsIncluded, @Deactivated";

                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter { ParameterName = "FirstName", Value = entity.FirstName != null ? entity.FirstName : null, IsNullable = true, SqlValue = entity.FirstName != null ? entity.FirstName : DBNull.Value });

                parameters.Add(new SqlParameter { ParameterName = "MiddleName", Value = entity.MiddleName != null ? entity.MiddleName : null, IsNullable = true, SqlValue = entity.MiddleName != null ? entity.MiddleName : DBNull.Value });

                parameters.Add(new SqlParameter { ParameterName = "LastName", Value = entity.LastName != null ? entity.LastName : null, IsNullable = true, SqlValue = entity.LastName != null ? entity.LastName : DBNull.Value });

                parameters.Add(new SqlParameter { ParameterName = "Email", Value = entity.Email != null ? entity.Email : null, IsNullable = true, SqlValue = entity.Email != null ? entity.Email : DBNull.Value });

                parameters.Add(new SqlParameter { ParameterName = "EventTitle", Value = entity.EventTitle != null ? entity.EventTitle : "", IsNullable = true, SqlValue = entity.EventTitle != null ? entity.EventTitle : "" });
                parameters.Add(new SqlParameter { ParameterName = "Address1", Value = entity.Address1 != null ? entity.Address1 : null, IsNullable = true, SqlValue = entity.Address1 != null ? entity.Address1 : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Address2", Value = entity.Address2 != null ? entity.Address2 : null, IsNullable = true, SqlValue = entity.Address2 != null ? entity.Address2 : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "City", Value = entity.City != null ? entity.City : null, IsNullable = true, SqlValue = entity.City != null ? entity.City : DBNull.Value });

                parameters.Add(new SqlParameter { ParameterName = "StateRegionID", Value = entity.StateRegionID.HasValue ? entity.StateRegionID : 0, IsNullable = true, SqlValue = entity.StateRegionID.HasValue ? entity.StateRegionID : 0 });
                parameters.Add(new SqlParameter { ParameterName = "ZipPostalCode", Value = entity.ZipPostalCode != null ? entity.ZipPostalCode : null, IsNullable = true, SqlValue = entity.ZipPostalCode != null ? entity.ZipPostalCode : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "CountryID", Value = entity.CountryID.HasValue ? entity.CountryID : 0, IsNullable = true, SqlValue = entity.CountryID.HasValue ? entity.CountryID : 0 });
                parameters.Add(new SqlParameter
                {
                    ParameterName = "DOB",
                    Value = entity.DOB.HasValue ? entity.DOB : null,
                    IsNullable = true,
                    SqlValue = entity.DOB.HasValue ? entity.DOB : DBNull.Value
                });
                parameters.Add(new SqlParameter { ParameterName = "Phone", Value = entity.Phone != null ? entity.Phone : null, IsNullable = true, SqlValue = entity.Phone != null ? entity.Phone : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Mobile", Value = entity.Mobile != null ? entity.Mobile : null, IsNullable = true, SqlValue = entity.Mobile != null ? entity.Mobile : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Fax", Value = entity.Fax != null ? entity.Fax : null, IsNullable = true, SqlValue = entity.Fax != null ? entity.Fax : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "LocalsIncluded", Value = entity.LocalsIncluded != null ? entity.LocalsIncluded : null, IsNullable = true, SqlValue = entity.LocalsIncluded != null ? entity.LocalsIncluded : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Deactivated", Value = entity.Deactivated != null ? entity.Deactivated : null, IsNullable = true, SqlValue = entity.Deactivated != null ? entity.Deactivated : DBNull.Value });

                var queryable = db.SpEventContactSearchResults.FromSqlRaw<Entities.Queries.SpEventContactSearchResult>(sql, parameters.ToArray()).AsNoTracking();
                IEnumerable<Entities.Queries.SpEventContactSearchResult> enumerable = queryable.ToList();
                int totalCount = enumerable.Count();
                int filteredCount = totalCount;
                int itemCount = filteredCount;

                int remainingRecords = totalCount - skip;
                if (remainingRecords < top) { itemCount = remainingRecords; }
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-total-count", totalCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-filtered-count", filteredCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-top", top.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-skip", skip.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-item-count", itemCount.ToString());

                return enumerable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpPost("queries/GetEventContactDetails")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public Entities.Queries.SpEventContactResult GetEventContactDetails([FromQuery(Name = "$top")] int top, [FromQuery(Name = "$skip")] int skip, [FromBody] Entities.Queries.SpEventContactRequest entity)
        {
            List<Entities.Queries.SpEventContactResult> list;
            try
            {
                string sql = "EXEC sp_s_EventContact @ID";

                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter { ParameterName = "ID", Value = entity.ID.HasValue ? entity.ID : 0, IsNullable = true, SqlValue = entity.ID.HasValue ? entity.ID : 0 });

                var queryable = db.SpEventContactResults.FromSqlRaw<Entities.Queries.SpEventContactResult>(sql, parameters.ToArray()).AsNoTracking();
                Entities.Queries.SpEventContactResult enumerable = queryable.ToList().FirstOrDefault();
                int totalCount = 1;
                int filteredCount = totalCount;
                int itemCount = filteredCount;

                int remainingRecords = totalCount - skip;
                if (remainingRecords < top) { itemCount = remainingRecords; }
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-total-count", totalCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-filtered-count", filteredCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-top", top.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-skip", skip.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-item-count", itemCount.ToString());

                return enumerable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpPost("queries/AddEventContact")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IEnumerable<Entities.Queries.SpAddEventContactResult> AddEventContact([FromQuery(Name = "$top")] int top, [FromQuery(Name = "$skip")] int skip, [FromBody] Entities.Queries.SpAddEventContactRequest entity)
        {
            List<Entities.Queries.SpAddEventContactResult> list;
            try
            {
                string sql = "EXEC sp_i_EventContact2 @FirstName, @MiddleName, @LastName, @Email, @Address1, @Address2, @City, @StateRegionID, @ZipPostalCode, @CountryID, @Phone, @Mobile, @Fax, @LocalsIncluded, @Active";

                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter { ParameterName = "FirstName", Value = entity.FirstName != null ? entity.FirstName : null, IsNullable = true, SqlValue = entity.FirstName != null ? entity.FirstName : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "MiddleName", Value = entity.MiddleName != null ? entity.MiddleName : null, IsNullable = true, SqlValue = entity.MiddleName != null ? entity.MiddleName : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "LastName", Value = entity.LastName != null ? entity.LastName : null, IsNullable = true, SqlValue = entity.LastName != null ? entity.LastName : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Email", Value = entity.Email != null ? entity.Email : null, IsNullable = true, SqlValue = entity.Email != null ? entity.Email : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Address1", Value = entity.Address1 != null ? entity.Address1 : null, IsNullable = true, SqlValue = entity.Address1 != null ? entity.Address1 : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Address2", Value = entity.Address2 != null ? entity.Address2 : null, IsNullable = true, SqlValue = entity.Address2 != null ? entity.Address2 : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "City", Value = entity.City != null ? entity.City : null, IsNullable = true, SqlValue = entity.City != null ? entity.City : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "StateRegionID", Value = entity.StateRegionID.HasValue ? entity.StateRegionID : 0, IsNullable = true, SqlValue = entity.StateRegionID.HasValue ? entity.StateRegionID : 0 });
                parameters.Add(new SqlParameter { ParameterName = "ZipPostalCode", Value = entity.ZipPostalCode != null ? entity.ZipPostalCode : null, IsNullable = true, SqlValue = entity.ZipPostalCode != null ? entity.ZipPostalCode : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "CountryID", Value = entity.CountryID.HasValue ? entity.CountryID : 0, IsNullable = true, SqlValue = entity.CountryID.HasValue ? entity.CountryID : 0 });
                parameters.Add(new SqlParameter { ParameterName = "Phone", Value = entity.Phone != null ? entity.Phone : null, IsNullable = true, SqlValue = entity.Phone != null ? entity.Phone : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Mobile", Value = entity.Mobile != null ? entity.Mobile : null, IsNullable = true, SqlValue = entity.Mobile != null ? entity.Mobile : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Fax", Value = entity.Fax != null ? entity.Fax : null, IsNullable = true, SqlValue = entity.Fax != null ? entity.Fax : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "LocalsIncluded", Value = entity.LocalsIncluded != null ? entity.LocalsIncluded : null, IsNullable = true, SqlValue = entity.LocalsIncluded != null ? entity.LocalsIncluded : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Active", Value = entity.Active.HasValue ? entity.Active : 0, IsNullable = true, SqlValue = entity.Active.HasValue ? entity.Active : 0 });

                var queryable = db.SpAddEventContactResults.FromSqlRaw<Entities.Queries.SpAddEventContactResult>(sql, parameters.ToArray()).AsNoTracking();
                IEnumerable<Entities.Queries.SpAddEventContactResult> enumerable = queryable.ToList();
                int totalCount = enumerable.Count();
                int filteredCount = totalCount;
                int itemCount = filteredCount;

                int remainingRecords = totalCount - skip;
                if (remainingRecords < top) { itemCount = remainingRecords; }
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-total-count", totalCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-filtered-count", filteredCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-top", top.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-skip", skip.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-item-count", itemCount.ToString());

                return enumerable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpPost("queries/UpdateEventContact")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IEnumerable<Entities.Queries.SpUpdateEventContactResult> UpdateEventContact([FromQuery(Name = "$top")] int top, [FromQuery(Name = "$skip")] int skip, [FromBody] Entities.Queries.SpUpdateEventContactRequest entity)
        {
            List<Entities.Queries.SpUpdateEventContactResult> list;
            try
            {
                string sql = "EXEC sp_u_EventContact2 @ID, @FirstName, @MiddleName, @LastName, @Email, @Address1, @Address2, @City, @StateRegionID, @ZipPostalCode, @CountryID, @Phone, @Mobile, @Fax, @LocalsIncluded, @Active";

                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter { ParameterName = "ID", Value = entity.ID.HasValue ? entity.ID : 0, IsNullable = true, SqlValue = entity.ID.HasValue ? entity.ID : 0 });
                parameters.Add(new SqlParameter { ParameterName = "FirstName", Value = entity.FirstName != null ? entity.FirstName : null, IsNullable = true, SqlValue = entity.FirstName != null ? entity.FirstName : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "MiddleName", Value = entity.MiddleName != null ? entity.MiddleName : null, IsNullable = true, SqlValue = entity.MiddleName != null ? entity.MiddleName : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "LastName", Value = entity.LastName != null ? entity.LastName : null, IsNullable = true, SqlValue = entity.LastName != null ? entity.LastName : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Email", Value = entity.Email != null ? entity.Email : null, IsNullable = true, SqlValue = entity.Email != null ? entity.Email : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Address1", Value = entity.Address1 != null ? entity.Address1 : null, IsNullable = true, SqlValue = entity.Address1 != null ? entity.Address1 : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Address2", Value = entity.Address2 != null ? entity.Address2 : null, IsNullable = true, SqlValue = entity.Address2 != null ? entity.Address2 : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "City", Value = entity.City != null ? entity.City : null, IsNullable = true, SqlValue = entity.City != null ? entity.City : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "StateRegionID", Value = entity.StateRegionID.HasValue ? entity.StateRegionID : 0, IsNullable = true, SqlValue = entity.StateRegionID.HasValue ? entity.StateRegionID : 0 });
                parameters.Add(new SqlParameter { ParameterName = "ZipPostalCode", Value = entity.ZipPostalCode != null ? entity.ZipPostalCode : null, IsNullable = true, SqlValue = entity.ZipPostalCode != null ? entity.ZipPostalCode : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "CountryID", Value = entity.CountryID.HasValue ? entity.CountryID : 0, IsNullable = true, SqlValue = entity.CountryID.HasValue ? entity.CountryID : 0 });
                parameters.Add(new SqlParameter { ParameterName = "Phone", Value = entity.Phone != null ? entity.Phone : null, IsNullable = true, SqlValue = entity.Phone != null ? entity.Phone : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Mobile", Value = entity.Mobile != null ? entity.Mobile : null, IsNullable = true, SqlValue = entity.Mobile != null ? entity.Mobile : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Fax", Value = entity.Fax != null ? entity.Fax : null, IsNullable = true, SqlValue = entity.Fax != null ? entity.Fax : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "LocalsIncluded", Value = entity.LocalsIncluded != null ? entity.LocalsIncluded : null, IsNullable = true, SqlValue = entity.LocalsIncluded != null ? entity.LocalsIncluded : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Active", Value = entity.Active.HasValue ? entity.Active : 0, IsNullable = true, SqlValue = entity.Active.HasValue ? entity.Active : 0 });

                var queryable = db.SpUpdateEventContactResults.FromSqlRaw<Entities.Queries.SpUpdateEventContactResult>(sql, parameters.ToArray()).AsNoTracking();
                IEnumerable<Entities.Queries.SpUpdateEventContactResult> enumerable = queryable.ToList();
                int totalCount = enumerable.Count();
                int filteredCount = totalCount;
                int itemCount = filteredCount;

                int remainingRecords = totalCount - skip;
                if (remainingRecords < top) { itemCount = remainingRecords; }
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-total-count", totalCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-filtered-count", filteredCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-top", top.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-skip", skip.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-item-count", itemCount.ToString());

                return enumerable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpPost("queries/GetEventContactEvents")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IEnumerable<Entities.Queries.SpGetEventContactEventsResult> GetEventContactEvents([FromQuery(Name = "$top")] int top, [FromQuery(Name = "$skip")] int skip, [FromBody] Entities.Queries.SpGetEventContactEventsRequest entity)
        {
            List<Entities.Queries.SpGetEventContactEventsResult> list;
            try
            {
                string sql = "EXEC sp_s_EventContactEvents @EventContact_id";

                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter
                {
                    ParameterName = "EventContact_id",
                    Value = entity.EventContactID.HasValue ? entity.EventContactID : null,
                    IsNullable = true,
                    SqlValue = entity.EventContactID.HasValue ? entity.EventContactID : DBNull.Value
                });
                var queryable = db.SpGetEventContactEventsResults.FromSqlRaw<Entities.Queries.SpGetEventContactEventsResult>(sql, parameters.ToArray()).AsNoTracking();
                IEnumerable<Entities.Queries.SpGetEventContactEventsResult> enumerable = queryable.ToList();
                int totalCount = enumerable.Count();
                int filteredCount = totalCount;
                int itemCount = filteredCount;

                int remainingRecords = totalCount - skip;
                if (remainingRecords < top) { itemCount = remainingRecords; }
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-total-count", totalCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-filtered-count", filteredCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-top", top.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-skip", skip.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-item-count", itemCount.ToString());

                return enumerable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
         
        [HttpPost("queries/AddEventContactEvent")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IEnumerable<Entities.Queries.SpAddEventContactEventResult> AddEventContactEvent([FromQuery(Name = "$top")] int top, [FromQuery(Name = "$skip")] int skip, [FromBody] Entities.Queries.SpAddEventContactEventRequest entity)
        {
            List<Entities.Queries.SpAddEventContactEventResult> list;
            try
            {
                string sql = "EXEC sp_i_EventContactEvent2 @EventContact_ID, @MemberEvent_ID, @Event_Date, @Location, @Course_Title, @Course_Date";

                List<SqlParameter> parameters = new List<SqlParameter>();
                  
                parameters.Add(new SqlParameter { ParameterName = "EventContact_ID", Value = entity.EventContactID != null ? entity.EventContactID : null, IsNullable = true, SqlValue = entity.EventContactID != null ? entity.EventContactID : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "MemberEvent_ID", Value = entity.MemberEventID != null ? entity.MemberEventID : null, IsNullable = true, SqlValue = entity.MemberEventID != null ? entity.MemberEventID : DBNull.Value }); 
                parameters.Add(new SqlParameter { ParameterName = "Event_Date", Value = entity.EventDate != null ? entity.EventDate : null, IsNullable = true, SqlValue = entity.EventDate != null ? entity.EventDate : DBNull.Value }); 
                parameters.Add(new SqlParameter { ParameterName = "Location", Value = entity.Location != null ? entity.Location : null, IsNullable = true, SqlValue = entity.Location != null ? entity.Location : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Course_Title", Value = entity.CourseTitle != null ? entity.CourseTitle : null, IsNullable = true, SqlValue = entity.CourseTitle != null ? entity.CourseTitle : DBNull.Value }); 
                parameters.Add(new SqlParameter { ParameterName = "Course_Date", Value = entity.CourseDate != null ? entity.CourseDate : null, IsNullable = true, SqlValue = entity.CourseDate != null ? entity.CourseDate : DBNull.Value }); 
                var queryable = db.SpAddEventContactEventResults.FromSqlRaw<Entities.Queries.SpAddEventContactEventResult>(sql, parameters.ToArray()).AsNoTracking();
                IEnumerable<Entities.Queries.SpAddEventContactEventResult> enumerable = queryable.ToList();
                int totalCount = enumerable.Count();
                int filteredCount = totalCount;
                int itemCount = filteredCount;

                int remainingRecords = totalCount - skip;
                if (remainingRecords < top) { itemCount = remainingRecords; }
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-total-count", totalCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-filtered-count", filteredCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-top", top.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-skip", skip.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-item-count", itemCount.ToString());

                return enumerable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
         
        [HttpPost("queries/UpdateEventContactEvent")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IEnumerable<Entities.Queries.SpUpdateEventContactEventResult> UpdateEventContactEvent([FromQuery(Name = "$top")] int top, [FromQuery(Name = "$skip")] int skip, [FromBody] Entities.Queries.SpUpdateEventContactEventRequest entity)
        {
            List<Entities.Queries.SpUpdateEventContactEventResult> list;
            try
            {
                string sql = "EXEC sp_u_EventContactEvent2 @ID, @Event_Date, @Location, @Course_Title, @Course_Date";

                List<SqlParameter> parameters = new List<SqlParameter>();
                 
                parameters.Add(new SqlParameter { ParameterName = "ID", Value = entity.ID != null ? entity.ID : null, IsNullable = true, SqlValue = entity.ID != null ? entity.ID : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Event_Date", Value = entity.EventDate != null ? entity.EventDate : null, IsNullable = true, SqlValue = entity.EventDate != null ? entity.EventDate : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Location", Value = entity.Location != null ? entity.Location : null, IsNullable = true, SqlValue = entity.Location != null ? entity.Location : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Course_Title", Value = entity.CourseTitle != null ? entity.CourseTitle : null, IsNullable = true, SqlValue = entity.CourseTitle != null ? entity.CourseTitle : DBNull.Value });
                parameters.Add(new SqlParameter { ParameterName = "Course_Date", Value = entity.CourseDate != null ? entity.CourseDate : null, IsNullable = true, SqlValue = entity.CourseDate != null ? entity.CourseDate : DBNull.Value });
                var queryable = db.SpUpdateEventContactEventResults.FromSqlRaw<Entities.Queries.SpUpdateEventContactEventResult>(sql, parameters.ToArray()).AsNoTracking();
                IEnumerable<Entities.Queries.SpUpdateEventContactEventResult> enumerable = queryable.ToList();
                int totalCount = enumerable.Count();
                int filteredCount = totalCount;
                int itemCount = filteredCount;

                int remainingRecords = totalCount - skip;
                if (remainingRecords < top) { itemCount = remainingRecords; }
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-total-count", totalCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-filtered-count", filteredCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-top", top.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-skip", skip.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-item-count", itemCount.ToString());

                return enumerable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpPost("queries/DeleteEventContactEvent")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public IEnumerable<Entities.Queries.SpDeleteEventContactEventResult> DeleteEventContactEvent([FromQuery(Name = "$top")] int top, [FromQuery(Name = "$skip")] int skip, [FromBody] Entities.Queries.SpDeleteEventContactEventRequest entity)
        {
            List<Entities.Queries.SpDeleteEventContactEventResult> list;
            try
            {
                string sql = "EXEC sp_d_EventContactEvent2 @ID";

                List<SqlParameter> parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter { ParameterName = "ID", Value = entity.ID != null ? entity.ID : null, IsNullable = true, SqlValue = entity.ID != null ? entity.ID : DBNull.Value }); 

                var queryable = db.SpDeleteEventContactEventResults.FromSqlRaw<Entities.Queries.SpDeleteEventContactEventResult>(sql, parameters.ToArray()).AsNoTracking();
                IEnumerable<Entities.Queries.SpDeleteEventContactEventResult> enumerable = queryable.ToList();
                int totalCount = enumerable.Count();
                int filteredCount = totalCount;
                int itemCount = filteredCount;

                int remainingRecords = totalCount - skip;
                if (remainingRecords < top) { itemCount = remainingRecords; }
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-total-count", totalCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-filtered-count", filteredCount.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-top", top.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-skip", skip.ToString());
                this.ControllerContext.HttpContext.Response.Headers.Add("x-odata-item-count", itemCount.ToString());

                return enumerable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //[HttpPost("queries/AzureKeyTest")]
        //[EnableQuery(MaxExpansionDepth = 5)]
        //public ActionResult<String> AzureKeyTest()
        //{
        //    AzureSecretHelper secretHelper = new AzureSecretHelper(
        //        ServiceHelper.GetAppSetting("keyVaultName"),
        //        ServiceHelper.GetAppSetting("Tenant"),
        //        ServiceHelper.GetAppSetting("ClientId"),
        //        ServiceHelper.GetAppSetting("ClientSecret")
        //        );

        //    try
        //    {
        //        return Ok(secretHelper.GetSecret("TestKey"));
        //    }
        //    catch (Exception ex) 
        //    {
        //        return Ok(ex.ToString());
        //    }
        //}

    }
}
