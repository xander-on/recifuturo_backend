using Api.Modules.Shared.Domain;

namespace Api.Modules.Recyclers.Application.Dtos;

public record RecyclerResponse(Guid Id, string? Ci, string Name, string? Alias, Gender Gender);
