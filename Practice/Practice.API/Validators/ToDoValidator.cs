using DTO;
using FluentValidation;
using System.Data;

namespace Practice.API.Validators
{
    public class ToDoValidator : AbstractValidator<ToDoDTO>
    {
        public ToDoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required");

            RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .Length(5, 50).WithMessage("Title must be between 5 and 50 characters");

            
            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");

           
            RuleFor(x => x.Status)
                .Must(s => s == "Pending" || s == "Completed")
                .WithMessage("Status must be either Pending or Completed");
        }
    }
}
