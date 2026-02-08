using GamificationSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamificationSystem.Infrastructure.Data.Configurations
{
    public class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
    {
        public void Configure(EntityTypeBuilder<Achievement> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Name).IsRequired().HasMaxLength(100);
            
            builder.HasMany(a => a.Rules)
                   .WithOne(r => r.Achievement)
                   .HasForeignKey(r => r.AchievementId);

            builder.HasOne(a => a.Category)
                   .WithMany(c => c.Achievements)
                   .HasForeignKey(a => a.CategoryId);
        }
    }
}
