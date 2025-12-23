using Api.Extensions;
using Application.Common.Response;
using Application.Interfaces;
using Domain.Entities;
using FluentValidation;
using Infrastructure.Persistance.Repositories;

namespace Api.Features.Order.CreateOrder
{
    public sealed record CreateOrderRequest
    (
        string username,
        string ticketType
    );
    public class CreateOrder : IEndpoint
    {
        public void MapEndpoint(WebApplication app)
        {
            app.MapPost("/api/v1/orders", Handle)
                .WithName("CreateOrder")
                .WithOpenApi();
        }

        public async Task<IResult> Handle(
            HttpContext context,
            IOrdersRepository ordersRepository,
            ITicketRepository ticketRepository,
            IUsersRepository usersRepository,
            IValidator<CreateOrderRequest> validator,
            CreateOrderRequest request,
            ILogger<CreateOrder> logger,
            CancellationToken cancellationToken
            )
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if(!validationResult.IsValid)
            {
                return validationResult.ToDictionary().ToProblem(context);
            }

            var users = new Users();
            users.Name = request.username;
            var savedUser = usersRepository.Add(users);
            var ticket = new Ticket();
            ticket.TicketType = request.ticketType;
            var savedTicket = ticketRepository.Add(ticket);
            var order = new Orders();
            order.User = savedUser;
            //order.UserId = savedUser.Id;
            order.Ticket = savedTicket;
            ordersRepository.Add(order);
            await ordersRepository.SaveChangesAsync(cancellationToken);
            //await usersRepository.UnitOfWork.SaveChangesAsync();
            var response = new SuccessResponse<string>("Order created successfully");
            return Results.Ok(response); 
        }
    }
}
