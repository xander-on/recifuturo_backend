using Api.Modules.Recyclers.Domain;
using Api.Modules.Shared.Domain;

namespace Api.Modules.Recyclers.Application.Dtos;

public record RecyclerResponse(
    Guid Id, 
    string? Ci, 
    string Name, 
    string? Alias,
    Gender Gender,
    RecyclerCategory Category
);


public static class RecyclerMapper
{
    public static RecyclerResponse ToResponse(this Recycler recycler)
    {
        return new(
            recycler.Id,
            recycler.Ci,
            recycler.Name,
            recycler.Alias,
            recycler.Gender,
            recycler.Category
        );
    }
}
