using FluentValidation;
using ToDo_VB_API.Model;

namespace ToDo_VB_API.Validators;

public abstract class ToDoItemValidator : AbstractValidator<ToDoItem>
{
    public ToDoItemValidator()
    {
        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.Title).Length(10, 200); //min 10, max 200
        
        RuleFor(x => x.Description).NotEmpty();
    }
}