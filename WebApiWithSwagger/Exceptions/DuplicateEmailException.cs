namespace WebApiWithSwagger.Exceptions
{
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email): base($"A customer with email '{email}' already exists for this company.")
        {
        }
    }
}
