namespace Tarker.Booking.Application.DataBase.User.Comands.DeleteUser
{
    public interface IDeleteUserCommand
    {
        Task<bool> Execute(int userId);
    }
}
