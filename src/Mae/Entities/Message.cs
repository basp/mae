namespace Mae.Entities;

using Apex.TypedIds;

public class Message
{
    public TypeId<Message> Id { get; } = TypeId.New<Message>();

    public required TypeId<Session> SessionId { get; init; }

    public required string Text { get; set; }

    public required DateTime CreatedAt { get; init; }

    public required Session Session { get; init; }
}
