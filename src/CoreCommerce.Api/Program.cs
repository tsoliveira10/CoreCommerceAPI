using CoreCommerce.Application.Orders;
using CoreCommerce.Application.Orders.Dtos;
using CoreCommerce.Infrastructure;
using CoreCommerce.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<CreateOrderService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/orders", async (
    [FromBody] CreateOrderRequest request,
    CreateOrderService service,
    CancellationToken ct) =>
{
    try
    {
        var result = await service.CreateAsync(request, ct);
        return Results.Created($"/orders/{result.Id}", result);
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(title: "Validation error", detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
    }
    catch (InvalidOperationException ex)
    {
        return Results.Problem(title: "Business rule error", detail: ex.Message, statusCode: StatusCodes.Status422UnprocessableEntity);
    }
})
.WithName("CreateOrder");
app.MapGet("/orders/{id:guid}", async (Guid id, CoreCommerceDbContext db, CancellationToken ct) =>
{
    var order = await db.OrderSet
        .AsNoTracking()
        .Include(o => o.Items)
        .FirstOrDefaultAsync(o => o.Id == id, ct);

    if (order is null) return Results.NotFound();

    var response = new OrderResponse(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.TotalAmount(),
        order.CreatedAt,
        order.Items.Select(i => new OrderItemResponse(i.ProductId, i.Quantity, i.UnitPrice, i.Total())).ToList()
    );

    return Results.Ok(response);
})
.WithName("GetOrderById");

app.MapGet("/orders", async (int page, int pageSize, CoreCommerceDbContext db, CancellationToken ct) =>
{
    page = page <= 0 ? 1 : page;
    pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

    var query = db.OrderSet.AsNoTracking().Include(o => o.Items).OrderByDescending(o => o.CreatedAt);

    var total = await query.CountAsync(ct);
    var orders = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

    var response = orders.Select(order => new OrderResponse(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.TotalAmount(),
        order.CreatedAt,
        order.Items.Select(i => new OrderItemResponse(i.ProductId, i.Quantity, i.UnitPrice, i.Total())).ToList()
    )).ToList();

    return Results.Ok(new { page, pageSize, total, data = response });
})
.WithName("ListOrders");

app.MapGet("/", () => Results.Ok(new { name = "CoreCommerce API", status = "running" }));

app.Run();
