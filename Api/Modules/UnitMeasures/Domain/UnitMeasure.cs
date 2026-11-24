using Api.Modules.Shared.Domain;

namespace Api.Modules.UnitMeasures.Domain;

public class UnitMeasure : Base
{
    public string Name { get; private set; } = string.Empty;
    public string? Abbreviation { get; private set; }

    public UnitMeasure() { }

    public UnitMeasure(string name, string? abbreviation)
    {
        Name = name.Trim().ToUpper();

        Abbreviation = string.IsNullOrWhiteSpace(abbreviation)
            ? null
            : abbreviation.Trim().ToUpper();
    }

    public void Update(string? name, string? abbreviation, bool? isActive)
    {
        if (name is not null)
            Name = name.Trim().ToUpper();

        if (abbreviation is not null)
            Abbreviation = string.IsNullOrWhiteSpace(abbreviation)
                ? null
                : abbreviation.Trim().ToUpper();

        if (isActive is not null)
        {
            if (isActive.Value)
                Activate();
            else
                Deactivate();
        }
    }
}
