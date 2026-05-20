namespace LibraryManagement.Exceptions
{
    public class MemberNotFoundException : NotFoundException
    {
        public MemberNotFoundException(int id) : base($"Member with Id {id} not found")
        {
        }
    }
}
