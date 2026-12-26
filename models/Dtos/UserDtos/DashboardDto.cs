namespace models.Dtos.UserDtos;

public sealed record DashboardDto(string? Username, int CompletedCount, int StreakDays, int Energy, int Level);
