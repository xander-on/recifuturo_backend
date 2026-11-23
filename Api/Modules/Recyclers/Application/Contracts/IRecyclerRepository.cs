using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Recyclers.Domain;

namespace Api.Modules.Recyclers.Application.Contracts;

public interface IRecyclerRepository
{
    Task<bool> NameExistsAsync(string name, Guid? excludeId, CancellationToken ct);
    Task<bool> CiExistsAsync(string ci, Guid? excludeId, CancellationToken ct);
    Task<Recycler?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Recycler> AddAsync(Recycler recycler, CancellationToken ct);
    Task<Recycler> UpdateAsync(Recycler recycler, CancellationToken ct);
    Task<Recycler> DeleteAsync(Recycler recycler, CancellationToken ct);
    Task<List<RecyclerResponse>> GetAllAsync(CancellationToken ct);
}
