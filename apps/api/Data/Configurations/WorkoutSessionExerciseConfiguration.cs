using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Data.Configurations;

public class WorkoutSessionExerciseConfiguration : BaseEntityConfiguration<WorkoutSessionExercise>
{
    public override void Configure(EntityTypeBuilder<WorkoutSessionExercise> builder)
    {
        base.Configure(builder);
        builder.ToTable("WorkoutSessionExercises");
        builder.Property(e => e.ExerciseName).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Notes).HasMaxLength(1000);
        builder.Property(e => e.TargetWeight).HasPrecision(10, 2);
        builder.Property(e => e.ActualWeight).HasPrecision(10, 2);
    }
}
