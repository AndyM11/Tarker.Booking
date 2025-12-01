namespace Tarker.Booking.Application.DataBase.User.Comands.CreateUser
{
    public interface ICreateUserCommand
    {
        Task<CreateUserModel> Execute(CreateUserModel model);
    }
}
