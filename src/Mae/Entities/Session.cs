namespace Mae.Entities;

using Apex.TypedIds;

public class Session
{
    public TypeId<Session> Id { get; } = TypeId.New<Session>();

    public required DateTime CreatedAt { get; init; }

    public ICollection<Message> Messages { get; init; } = [];
}
