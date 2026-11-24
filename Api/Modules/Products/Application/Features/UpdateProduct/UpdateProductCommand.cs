using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProduct;

public record UpdateProductRequest(string? Name, bool? IsActive);

public record UpdateProductCommand(Guid Id, UpdateProductRequest Product)
    : IRequest<Guid>;
