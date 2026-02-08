namespace GamificationSystem.Shared.DTOs
{

    public class UserDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int TotalPoints { get; set; }
        public int Level { get; set; }
        public DateTime LastActiveAt { get; set; }
        public string? AvatarUrl { get; set; }
        public int AchievementCount { get; set; }
        public int BadgeCount { get; set; }
    }

    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
    }

    public class UpdateUserDto
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
    }

    public class UserLeaderboardDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public int TotalPoints { get; set; }
        public int Level { get; set; }
        public int Rank { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
