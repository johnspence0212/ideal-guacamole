using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Data.Configurations;

public class WorkoutPlanTemplateConfiguration : IEntityTypeConfiguration<WorkoutPlanTemplate>
{
    public void Configure(EntityTypeBuilder<WorkoutPlanTemplate> builder)
    {
        builder.ToTable("WorkoutPlanTemplates");
        builder.HasKey(pt => new { pt.WorkoutPlanId, pt.WorkoutTemplateId });
        builder.HasOne(pt => pt.Template)
            .WithMany(t => t.PlanTemplates)
            .HasForeignKey(pt => pt.WorkoutTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
