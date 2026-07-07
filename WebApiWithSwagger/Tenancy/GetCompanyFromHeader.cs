namespace WebApiWithSwagger.Tenancy
{
    public class GetCompanyFromHeader : ITenantContext
    {
        public int CompanyId { get; }

        public GetCompanyFromHeader(IHttpContextAccessor httpContextAccessor)
        {
            var header = httpContextAccessor.HttpContext?.Request.Headers["Company-Id"];

            if (string.IsNullOrEmpty(header) || !int.TryParse(header, out var companyId))
            {
                throw new InvalidOperationException("Missing Company-Id in request header.");
            }

            CompanyId = companyId;
        }
    }
}
