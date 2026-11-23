using Api.Modules.Recyclers.Application.Dtos;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.GetRecyclers;

public record GetRecyclersQuery() : IRequest<List<RecyclerResponse>>;
