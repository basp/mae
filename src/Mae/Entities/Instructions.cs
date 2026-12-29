namespace Mae.Entities;

using Apex.TypedIds;

public class Instruction
{
    public TypeId<Instruction> Id { get; } = TypeId.New<Instruction>();

    public required TypeId<Agent> AgentId { get; init; }

    public required string Text { get; set; }

    public required DateTime CreatedAt { get; init; }
}
