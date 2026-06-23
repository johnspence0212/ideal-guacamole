using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Data.Configurations;

public class WorkoutPlanConfiguration : BaseEntityConfiguration<WorkoutPlan>
{
    public override void Configure(EntityTypeBuilder<WorkoutPlan> builder)
    {
        base.Configure(builder);
        builder.ToTable("WorkoutPlans");
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.Notes).HasMaxLength(2000);
        builder.HasMany(p => p.PlanTemplates)
            .WithOne(pt => pt.Plan)
            .HasForeignKey(pt => pt.WorkoutPlanId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(p => p.Sessions)
            .WithOne(s => s.Plan)
            .HasForeignKey(s => s.WorkoutPlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
