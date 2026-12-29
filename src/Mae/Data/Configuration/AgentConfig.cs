namespace Mae.Data.Configuration;

using Apex.TypedIds.EntityFrameworkCore;
using Mae.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class AgentConfig : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasTypeIdToStringConversion();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.HasKey(x => x.Id);

        builder.ToTable("agents");
    }
}
