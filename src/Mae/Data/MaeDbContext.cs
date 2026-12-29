namespace Mae.Data;

using Mae.Data.Configuration;
using Mae.Entities;
using Microsoft.EntityFrameworkCore;

internal class MaeDbContext(DbContextOptions<MaeDbContext> options) 
    : DbContext(options)
{
    public DbSet<Session> Sessions { get; set; }

    public DbSet<Message> Messages { get; set; }

    public DbSet<Agent> Agents { get; set; }

    public DbSet<Instruction> Instructions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SessionConfig());
        modelBuilder.ApplyConfiguration(new MessageConfig());
        modelBuilder.ApplyConfiguration(new AgentConfig());
        modelBuilder.ApplyConfiguration(new InstructionConfig());
    }
}
