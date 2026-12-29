namespace Mae.Entities;

using Apex.TypedIds;

public class Agent
{
    public TypeId<Agent> Id { get; } = TypeId.New<Agent>();

    public required string Name { get; init; }

    public required DateTime CreatedAt { get; init; }

    public ICollection<Instruction> Instructions { get; init; } = [];
}
