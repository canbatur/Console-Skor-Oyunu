using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

class Program
{
    // Oyun Ayarları
    static int width = 30;
    static int height = 20;
    static int playerX = 15;
    static int playerY = 18;
    static int score = 0;
    static bool isRunning = true;
    static List<Item> items = new List<Item>();
    static Random rnd = new Random();
    static string logFile = "game_log.txt";

    static void Main()
    {
        // Konsol Penceresini Ayarla (Hata almamak için sabitliyoruz)
        try
        {
            Console.SetWindowSize(width + 5, height + 5);
            Console.CursorVisible = false;
        }
        catch { }

        // Log dosyasını başlat
        File.WriteAllText(logFile, $"--- OYUN BASLADI: {DateTime.Now} ---\n");

        while (isRunning && score < 15)
        {
            // 1. INPUT 
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                Log("INPUT", $"key={key} playerX={playerX} playerY={playerY}");

                if (key == ConsoleKey.LeftArrow && playerX > 1) playerX--;
                if (key == ConsoleKey.RightArrow && playerX < width - 2) playerX++;
                if (key == ConsoleKey.Escape) isRunning = false;

                // Oyuncu konumu değişimi
                Log("UPDATE", $"PlayerPositionChanged x={playerX} y={playerY}");
            }

            
            if (rnd.Next(0, 100) < 15)
            {
                int newX = rnd.Next(1, width - 1);
                items.Add(new Item { x = newX, y = 0 });
                Log("UPDATE", $"itemSpawned x={newX} y=0");
            }

            for (int i = items.Count - 1; i >= 0; i--)
            {
                items[i].y++; // Obje hareketi
                Log("UPDATE", $"ItemMove x={items[i].x} y={items[i].y}");

                // Çarpışma Kontrolü 
                if (items[i].x == playerX && items[i].y == playerY)
                {
                    score++;
                    Log("COLLISION", $"score={score}"); 
                    items.RemoveAt(i);
                }
                else if (items[i].y >= height - 1)
                {
                    items.RemoveAt(i);
                }
            }

            
            Render();
            Thread.Sleep(100);
        }

        // Oyun Bitişi 
        Log("FINISH", $"GameOver finalScore={score}");
        Console.Clear();
        Console.SetCursorPosition(10, 10);
        Console.WriteLine("TEBRİKLER! SKOR: " + score);
        Console.WriteLine("Loglar kaydedildi. Çıkmak için bir tuşa basın.");
        Console.ReadKey();
    }

    static void Render()
    {
        Console.SetCursorPosition(0, 0);
        Console.WriteLine($" SKOR: {score} | Hedef: 15 | ESC: Cikis");

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Kenarlıklar
                if (y == 0 || y == height - 1 || x == 0 || x == width - 1)
                {
                    Console.SetCursorPosition(x, y + 1);
                    Console.Write("#");
                }
                // Oyuncu
                else if (x == playerX && y == playerY)
                {
                    Console.SetCursorPosition(x, y + 1);
                    Console.Write("@");
                }
                else
                {
                    // Boşluk temizliği (Eski karakterlerin kalmaması için)
                    Console.SetCursorPosition(x, y + 1);
                    Console.Write(" ");
                }
            }
        }

        // Nesneleri çiz
        foreach (var item in items)
        {
            if (item.y < height - 1)
            {
                Console.SetCursorPosition(item.x, item.y + 1);
                Console.Write("*");
            }
        }
    }

    static void Log(string tag, string message)
    {
        try { File.AppendAllText(logFile, $"{tag} → {message}\n"); } catch { }
    }
}

class Item { public int x, y; }
