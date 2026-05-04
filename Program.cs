
using System;
using System.Collections.Generic;
using System.Linq;

static void TypeText(string text)
{
    foreach (char c in text)
    {
        Console.Write(c);
        Thread.Sleep(60);
    }
    Console.WriteLine();
}

public class Program
{

    static void Main(string[] args)
    {
        var player = new Player();
        Console.WriteLine("");
        TypeText("What is your name?");
        player.Name = Console.ReadLine();
        TypeText("Welcome ", player.Name);
        TypeText("What kind of Game you want to play today?");
        var deck = new Deck();
    }
}