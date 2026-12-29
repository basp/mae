namespace Mae.Data.Configuration;

using Apex.TypedIds.EntityFrameworkCore;
using Mae.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class InstructionConfig : IEntityTypeConfiguration<Instruction>
{
    public void Configure(EntityTypeBuilder<Instruction> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasTypeIdToStringConversion();

        builder.Property(x => x.AgentId)
            .HasColumnName("agent_id")
            .HasTypeIdToStringConversion();

        builder.Property(x => x.Text)
            .HasMaxLength(2 * 1024)
            .HasColumnName("text")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.HasKey(x => x.Id);

        builder.ToTable("instructions");
    }
}
