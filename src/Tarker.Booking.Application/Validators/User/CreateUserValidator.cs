using FluentValidation;
using Tarker.Booking.Application.DataBase.User.Comands.CreateUser;

namespace Tarker.Booking.Application.Validators.User
{
    public class CreateUserValidator:AbstractValidator<CreateUserModel>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.FirstName).NotNull().NotEmpty().MaximumLength(50);
            RuleFor(x => x.LastName).NotNull().NotEmpty().MaximumLength(50);
            RuleFor(x => x.UserName).NotNull().NotEmpty().MaximumLength(50);
            RuleFor(x => x.Password).NotNull().NotEmpty().MinimumLength(6).MaximumLength(10)
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$")
                .WithMessage("La contraseña debe tener al menos una letra mayúscula, una letra minúscula, un número y un carácter especial.");
        }
    }
}
