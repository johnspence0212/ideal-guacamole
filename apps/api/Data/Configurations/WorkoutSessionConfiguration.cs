using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Data.Configurations;

public class WorkoutSessionConfiguration : BaseEntityConfiguration<WorkoutSession>
{
    public override void Configure(EntityTypeBuilder<WorkoutSession> builder)
    {
        base.Configure(builder);
        builder.ToTable("WorkoutSessions");
        builder.Property(s => s.Notes).HasMaxLength(2000);
        builder.Property(s => s.Status).IsRequired();
        builder.Property(s => s.StartedAt).IsRequired();
        builder.HasOne(s => s.Template)
            .WithMany()
            .HasForeignKey(s => s.WorkoutTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(s => s.Exercises)
            .WithOne(e => e.Session)
            .HasForeignKey(e => e.WorkoutSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
