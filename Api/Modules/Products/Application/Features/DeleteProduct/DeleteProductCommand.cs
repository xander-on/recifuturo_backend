using MediatR;

namespace Api.Modules.Products.Application.Features.DeleteProduct;

public record DeleteProductCommand(Guid Id) : IRequest<Guid>;
