using System.Globalization;
using Api.Modules.Shared.Domain;

namespace Api.Modules.Recyclers.Domain;

public class Recycler : Base
{
    public string? Ci { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Alias { get; private set; }
    public Gender Gender { get; private set; }
    public RecyclerCategory Category { get; private set; }

    private Recycler() { }

    private Recycler(
        Guid id,
        string? ci,
        string name,
        string? alias,
        Gender gender,
        RecyclerCategory category
    )
    {
        if (!Enum.IsDefined(category))
            throw new ArgumentException("La categoría no es válida.", nameof(category));

        Id = id;
        Ci = ci;
        Name = name;
        Alias = alias;
        Gender = gender;
        Category = category;
    }

    public static Recycler Create(
        string? ci,
        string name,
        string? alias,
        Gender gender,
        RecyclerCategory category
    )
    {
        return new(
            Guid.NewGuid(),
            ci,
            name,
            alias,
            gender,
            category
        );
    }

    public void Update(
        string? ci,
        string? name,
        string? alias,
        Gender? gender,
        RecyclerCategory? category
    )
    {
        if (ci is not null)
            Ci = ci;

        if (name is not null)
            Name = CultureInfo.CurrentCulture.TextInfo.ToUpper(name);

        if (alias is not null)
            Alias = alias;

        if (gender is not null)
            Gender = gender.Value;

        if (category is not null)
        {
            if (!Enum.IsDefined(category.Value))
                throw new ArgumentException("La categoría no es válida.", nameof(category));

            Category = category.Value;
        }
    }
}
