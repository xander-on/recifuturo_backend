namespace Api.Modules.Shared.Application.Dtos;


public record Paginated<T>(
    List<T> Data,
    int Page,
    int Size,
    int Total
);