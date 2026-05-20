namespace LibraryManagement.Exceptions
{
    public class BookNotFoundException : NotFoundException
    {
        public BookNotFoundException(int id) : base($"Book with Id {id} not found")
        {
        }
    }
}
