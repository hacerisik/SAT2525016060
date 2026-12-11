namespace Entities;

public class Course : BaseEntityCreated, IBaseEntity, IBaseEntityName
{
    // Skaler özellikler
    public int Id { get; set; }
    public string? Name { get; set; }
    public int ECTS { get; set; } = 1;

    // Metotlar
    public override string ToString() => $"{Id} - {Name}";
}
