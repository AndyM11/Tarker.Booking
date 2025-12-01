namespace Tarker.Booking.Application.DataBase.User.Queries.GetAllUserByUserNameAndPassword
{
    public interface IGetAllUserByUserNameAndPasswordQuery
    {
        Task<GetAllUserByUserNameAndPasswordModel> Execute(string userName, string password);
    }
}
