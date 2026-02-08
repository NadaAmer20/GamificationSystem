using AutoMapper;
using GamificationSystem.Shared.DTOs;
using GamificationSystem.Core.Entities;

namespace GamificationSystem.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>()
                .ForMember(d => d.AchievementCount, opt => opt.MapFrom(s => s.UserAchievements.Count))
                .ForMember(d => d.BadgeCount, opt => opt.MapFrom(s => s.UserBadges.Count));
            CreateMap<CreateUserDto, User>();
            CreateMap<User, UserLeaderboardDto>();

            // Achievement mappings
            CreateMap<Achievement, AchievementDto>()
                .ForMember(d => d.Category, opt => opt.MapFrom(s => s.Category.ToString()))
                .ForMember(d => d.Type, opt => opt.MapFrom(s => s.Type.ToString()))
                .ForMember(d => d.IsUnlocked, opt => opt.Ignore())
                .ForMember(d => d.UnlockedAt, opt => opt.Ignore())
                .ForMember(d => d.Progress, opt => opt.Ignore());
            CreateMap<CreateAchievementDto, Achievement>()
                .ForMember(d => d.Category, opt => opt.Ignore());

            // Badge mappings
            CreateMap<Badge, BadgeDto>()
                .ForMember(d => d.Tier, opt => opt.MapFrom(s => s.Tier.ToString()))
                .ForMember(d => d.IsEarned, opt => opt.Ignore())
                .ForMember(d => d.EarnedAt, opt => opt.Ignore());
            CreateMap<CreateBadgeDto, Badge>();

            CreateMap<AchievementRule, AchievementRuleDto>()
                .ForMember(d => d.ConditionType, opt => opt.MapFrom(s => s.ConditionType.ToString()));
            CreateMap<CreateAchievementRuleDto, AchievementRule>();

            // Points Transaction mappings
            CreateMap<PointsTransaction, PointsTransactionDto>();
            CreateMap<AddPointsDto, PointsTransaction>()
                .ForMember(d => d.TransactionDate, opt => opt.MapFrom(s => DateTime.UtcNow));
        }
    }
}