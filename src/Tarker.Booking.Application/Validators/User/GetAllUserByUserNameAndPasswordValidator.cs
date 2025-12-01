using FluentValidation;

namespace Tarker.Booking.Application.Validators.User
{
    public class GetAllUserByUserNameAndPasswordValidator:AbstractValidator<(string UserName, string Password)>
    {
        public GetAllUserByUserNameAndPasswordValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().NotEmpty().MaximumLength(50);
            RuleFor(x => x.Password).NotNull().NotEmpty().MinimumLength(6).MaximumLength(10)
               .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$")
               .WithMessage("La nueva contraseña debe tener al menos una letra mayúscula, una letra minúscula, un número y un carácter especial.");
        }
    }
}
