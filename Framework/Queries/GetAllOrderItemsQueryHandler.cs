using Domain.Queries;
using Framework.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Framework.Queries;

public class GetAllOrderItemsQueryHandler : IQueryHandler<GetAllOrderItemsQuery, List<OrderItemDto>>
{
    private readonly OrderingDbContext _context;

    public GetAllOrderItemsQueryHandler(OrderingDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderItemDto>> HandleAsync(GetAllOrderItemsQuery query)
    {
        var orderItems = await _context.OrderItems
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orderItems.Select(o => new OrderItemDto
        {
            Id = o.Id,
            ProductName = o.ProductName,
            Quantity = o.Quantity,
            Price = o.Price,
            TotalAmount = o.TotalAmount,
            OrderDate = o.OrderDate
        }).ToList();
    }
}
