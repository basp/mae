namespace Mae.Data.Configuration;

using Apex.TypedIds.EntityFrameworkCore;
using Mae.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class MessageConfig : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasTypeIdToStringConversion();

        builder.Property(x => x.SessionId)
            .HasColumnName("session_id")
            .HasTypeIdToStringConversion()
            .IsRequired();

        builder.Property(x => x.Text)
            .HasMaxLength(16 * 1024)
            .HasColumnName("text");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.HasKey(x => x.Id);

        builder.ToTable("messages");
    }
}
