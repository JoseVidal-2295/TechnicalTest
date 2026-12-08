namespace CustomerManagement.UnitTests.Fakes;

/// <summary>
/// Simulates the database assigning an identity value to a new entity.
/// </summary>
internal static class EntityId
{
    public static void Assign(object entity, int id)
    {
        var property = entity.GetType().GetProperty("Id")
            ?? throw new InvalidOperationException($"{entity.GetType().Name} has no Id property.");

        property.SetValue(entity, id);
    }
}
