using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Data.Configurations;

public class WorkoutTemplateConfiguration : BaseEntityConfiguration<WorkoutTemplate>
{
    public override void Configure(EntityTypeBuilder<WorkoutTemplate> builder)
    {
        base.Configure(builder);
        builder.ToTable("WorkoutTemplates");
        builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Description).HasMaxLength(1000);
        builder.Property(t => t.Notes).HasMaxLength(2000);
        builder.HasMany(t => t.Exercises)
            .WithOne(e => e.Template)
            .HasForeignKey(e => e.WorkoutTemplateId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
