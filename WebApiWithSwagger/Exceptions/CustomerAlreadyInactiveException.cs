namespace WebApiWithSwagger.Exceptions
{
    public class CustomerAlreadyInactiveException : Exception
    {
        public CustomerAlreadyInactiveException(int id)
            : base($"Customer with id {id} is already inactive.")
        {
        }
    }
}
