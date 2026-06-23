using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Data.Configurations;

public class WorkoutTemplateExerciseConfiguration : BaseEntityConfiguration<WorkoutTemplateExercise>
{
    public override void Configure(EntityTypeBuilder<WorkoutTemplateExercise> builder)
    {
        base.Configure(builder);
        builder.ToTable("WorkoutTemplateExercises");
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Notes).HasMaxLength(1000);
        builder.Property(e => e.TargetWeight).HasPrecision(10, 2);
    }
}
