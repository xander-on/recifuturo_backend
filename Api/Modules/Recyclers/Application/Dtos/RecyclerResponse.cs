using Api.Modules.Shared.Domain;

namespace Api.Modules.Recyclers.Application.Dtos;

public record CreateRecyclerResponse(Guid Id, string? Ci, string Name, string? Alias, Gender Gender);

public record RecyclerResponse(Guid Id, string? Ci, string Name, string? Alias, Gender Gender);

public record UpdateRecyclerResponse(Guid Id, string? Ci, string Name, string? Alias, Gender? Gender);

public record DeleteRecyclerResponse(Guid Id);
