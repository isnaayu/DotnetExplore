using Application.Common.Response;
using Application.Interfaces;
using Infrastructure.Persistance.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Api.Features.Order.GetOrderDetail
{
    public sealed record OrderDetailResponse
    {
        public long Id { get; set; }
        public string Username { get; set; } 
        public string TicketType { get; set; }

    }
    public class GetOrderDetail : IEndpoint
    {
        public void MapEndpoint(WebApplication app)
        {
            app.MapGet("/order-details", Handle)
                .WithName("GetOrdersDetail")
                .WithOpenApi();
        }

        public static async Task<IResult> Handle(
            ILogger<GetOrderDetail> logger,
            IOrdersRepository ordersRepository,
            [FromQuery] int? Id,
            CancellationToken cancellationToken
        ) {
            var sqlParameter = new List<SqlParameter>
                {
                new SqlParameter("Id", (object?)Id??DBNull.Value)
            };
            var ordersDetail = await ordersRepository.QueryProcedure<OrderDetailResponse>("GetOrderDetail", cancellationToken, sqlParameter.ToArray());

            var response = new SuccessResponse<IEnumerable<OrderDetailResponse>>(ordersDetail);
            return Results.Ok(response);

        }


    }
}
