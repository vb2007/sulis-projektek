using FluentValidation;
using ToDo_VB_API.Model;

namespace ToDo_VB_API.Validators;

public abstract class UserValidator : AbstractValidator<User>
{
    public UserValidator(IDataStore dataStore)
    {
        RuleFor(x => x.Email).EmailAddress();

        RuleFor(x => x.UserName).Length(3, 40);
        RuleFor(x => x.UserName)
            .Must(x => ((IItemStore<User>)dataStore)
                .GetAll()
                .All(y => y.UserName != x))
            .WithMessage("Username already exists.");
        RuleFor(x => x.UserName)
            .Must(x => x.All(char.IsAsciiLetterOrDigit))
            .WithMessage("Username should only contain alphanumeric characters.");
    }
}