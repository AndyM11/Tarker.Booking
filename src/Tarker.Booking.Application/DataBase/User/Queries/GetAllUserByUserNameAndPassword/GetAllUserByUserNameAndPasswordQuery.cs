using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Tarker.Booking.Application.DataBase.User.Queries.GetAllUserByUserNameAndPassword
{
    public class GetAllUserByUserNameAndPasswordQuery: IGetAllUserByUserNameAndPasswordQuery
    {
        private readonly IDataBaseService _dataBaseService;
        private readonly IMapper _mapper;

        public GetAllUserByUserNameAndPasswordQuery(IDataBaseService dataBaseService, IMapper mapper)
        {
            _dataBaseService = dataBaseService;
            _mapper = mapper;
        }

        public async Task<GetAllUserByUserNameAndPasswordModel> Execute(string userName, string password)
        { 
            var entity = await _dataBaseService.User
                .FirstOrDefaultAsync(x=> x.UserName == userName && x.Password == password);

            return _mapper.Map<GetAllUserByUserNameAndPasswordModel>(entity);
        }
    }
}
