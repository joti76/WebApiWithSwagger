namespace WebApiWithSwagger.Exceptions
{
    public class CustomerAlreadyActiveException : Exception
    {
        public CustomerAlreadyActiveException(int id)
        : base($"Customer with id {id} is already active.")
        {
        }


    }
}
