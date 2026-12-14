using TavernSimulator.Models;

namespace TavernSimulator.Service;

/// <summary>
/// Предоставляет методы для регистрации, авторизации и управления игроками.
/// </summary>
public static class PlayerService
{
    public static Player CreateNewPlayer()
    {
        var player = new Player();
        player.Id = 1;
        Console.WriteLine("Введите логин:");
        player.Login = Console.ReadLine();
        Console.WriteLine("Введите пароль:");
        player.PasswordHash = Console.ReadLine();
        var tavern = new Tavern();
        tavern.CreateTavern();
        tavern.Id = 1;
        tavern.PlayerId = player.Id;
        player.TavernId = tavern.Id;
        player.Tavern = tavern;
        return player;
    }
}