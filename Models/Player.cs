using TavernSimulator.Enums;

namespace TavernSimulator.Models;

/// <summary>
/// Представляет игрока, его учётные данные и роль в игре.
/// </summary>
public class Player
{
    public int Id { get; set; }
    public int TavernId { get; set; }
    public Tavern Tavern { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public PlayerRole Role { get; set; } = PlayerRole.Player;
}