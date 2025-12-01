namespace Tarker.Booking.Application.DataBase.User.Queries.GetAllUserByUserNameAndPassword
{
    public class GetAllUserByUserNameAndPasswordModel
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
