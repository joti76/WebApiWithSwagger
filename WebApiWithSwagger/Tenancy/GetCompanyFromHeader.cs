namespace WebApiWithSwagger.Tenancy
{
    public class GetCompanyFromHeader : ITenantContext
    {
        public int CompanyId { get; }

        public GetCompanyFromHeader(IHttpContextAccessor httpContextAccessor)
        {
            var header = httpContextAccessor.HttpContext?.Request.Headers["X-Company-Id"];

            if (string.IsNullOrEmpty(header) || !int.TryParse(header, out var companyId))
            {
                throw new InvalidOperationException("Missing or invalid X-Company-Id header.");
            }

            CompanyId = companyId;
        }
    }
}
