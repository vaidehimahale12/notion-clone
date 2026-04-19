using FluentValidation;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Validations;

public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Status).IsEnumName(typeof(Models.TaskStatus), caseSensitive: false);
        RuleFor(x => x.Priority).IsEnumName(typeof(TaskPriority), caseSensitive: false);
    }
}

public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
{
    public UpdateTaskDtoValidator()
    {
        RuleFor(x => x.Title).MaximumLength(200).When(x => x.Title != null);
        RuleFor(x => x.Status).IsEnumName(typeof(Models.TaskStatus), caseSensitive: false).When(x => x.Status != null);
        RuleFor(x => x.Priority).IsEnumName(typeof(TaskPriority), caseSensitive: false).When(x => x.Priority != null);
    }
}
