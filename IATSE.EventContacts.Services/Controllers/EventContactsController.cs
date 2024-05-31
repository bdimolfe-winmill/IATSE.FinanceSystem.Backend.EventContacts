using IATSE.EventContacts.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace IATSE.EventContacts.Services.Controllers
{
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
                string sql = "EXEC sp_s_EventContactSearch @FirstName, @MiddleName, @LastName, @Email, @Address1, @Address2, @City, @StateRegionID, @ZipPostalCode, @CountryID, @DOB, @Phone, @Mobile, @Fax, @LocalsIncluded, @Deactivated";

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

    }
}
