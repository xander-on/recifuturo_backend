using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Recyclers.Domain;
using Api.Modules.Shared.Application.Contracts;

namespace Api.Modules.Recyclers.Application.Contracts;

public interface IRecyclerRepository:IRepository<Recycler>
{
    Task<bool> ExistsByNameAsync(
        string name, 
        Guid? excludeId, 
        CancellationToken ct
    );

    Task<bool> CiExistsAsync(
        string ci, 
        Guid? excludeId, 
        CancellationToken ct
    );

    Task<(List<Recycler> Data, int Total)> GetFilteredAsync(
        Guid? id, 
        int page, 
        int size, 
        CancellationToken ct
    );
}
