using System;
using TavernSimulator.Game;
using TavernSimulator.Menus;
using TavernSimulator.Models;
using TavernSimulator.Service;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Player player = PlayerService.CreateNewPlayer();
        Game.Start(player);
    }
}