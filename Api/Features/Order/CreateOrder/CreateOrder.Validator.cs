using FluentValidation;

namespace Api.Features.Order.CreateOrder
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(x => x.ticketType)
                .NotEmpty().WithMessage("Ticket type is required.")
                .MaximumLength(50).WithMessage("Ticket type must not exceed 50 characters.");
            RuleFor(x => x.username)
                .NotEmpty().WithMessage("Username is required.")
                .MaximumLength(100).WithMessage("Username must not exceed 100 characters.");
        }
    }
}
