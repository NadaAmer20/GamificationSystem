using GamificationSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamificationSystem.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Username).IsRequired().HasMaxLength(50);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100);
            
            builder.HasMany(u => u.UserAchievements)
                   .WithOne(ua => ua.User)
                   .HasForeignKey(ua => ua.UserId);

            builder.HasMany(u => u.UserBadges)
                   .WithOne(ub => ub.User)
                   .HasForeignKey(ub => ub.UserId);
        }
    }
}
