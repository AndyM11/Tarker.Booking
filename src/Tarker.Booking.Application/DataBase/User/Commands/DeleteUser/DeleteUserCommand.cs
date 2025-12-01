using Microsoft.EntityFrameworkCore;

namespace Tarker.Booking.Application.DataBase.User.Comands.DeleteUser
{
    public class DeleteUserCommand: IDeleteUserCommand
    {
        private readonly IDataBaseService _dataBaseService;

        public DeleteUserCommand(IDataBaseService dataBaseService)
        {
            _dataBaseService = dataBaseService;
        }

        public async Task<bool> Execute(int userId)
        {
            var entiy = await _dataBaseService.User.FirstOrDefaultAsync(x => x.UserId == userId);

            if (entiy == null)
                return false;

            _dataBaseService.User.Remove(entiy);
            return await _dataBaseService.SaveAsync();
        }

    }
}
