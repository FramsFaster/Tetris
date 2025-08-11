using System;
using System.Threading;
using System.Collections.Generic;

class Tetris
{
    static int width = 10;
    static int height = 20;
    static int[,] field = new int[height, width];
    static (int x, int y) position;
    static int[,] tetromino;
    static Random rnd = new Random();
    static bool gameover = false;

    static List<int[,]> Tetrominoes = new List<int[,]>()
    {
        new int[,] { {1,1,1,1} }, // I
        new int[,] { {1,1},{1,1} }, // O
        new int[,] { {0,1,0},{1,1,1} }, // T
        new int[,] { {1,1,0},{0,1,1} }, // S
        new int[,] { {0,1,1},{1,1,0} }, // Z
        new int[,] { {1,0,0},{1,1,1} }, // J
        new int[,] { {0,0,1},{1,1,1} }, // L
    };

    static void Main()
    {
        Console.CursorVisible = false;
        Spawn();
        Thread inputThread = new Thread(ReadInput);
        inputThread.Start();

        int delay = 400;
        while (!gameover)
        {
            Draw();
            Thread.Sleep(delay);
            if (!Move(0, 1))
            {
                PlaceTetromino();
                ClearLines();
                Spawn();
                if (!IsValid(tetromino, position.x, position.y))
                    break;
            }
        }
        Console.SetCursorPosition(0, height + 3);
        Console.WriteLine("Игра окончена!");
    }

    static void ReadInput()
    {
        while (!gameover)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.LeftArrow) Move(-1, 0);
                else if (key.Key == ConsoleKey.RightArrow) Move(1, 0);
                else if (key.Key == ConsoleKey.DownArrow) Move(0, 1);
                else if (key.Key == ConsoleKey.UpArrow) Rotate();
                else if (key.Key == ConsoleKey.Spacebar) while (Move(0, 1)) ;
            }
        }
    }

    static void Spawn()
    {
        tetromino = Tetrominoes[rnd.Next(Tetrominoes.Count)];
        position = (width / 2 - tetromino.GetLength(1) / 2, 0);
    }

    static bool Move(int dx, int dy)
    {
        int newX = position.x + dx;
        int newY = position.y + dy;
        if (IsValid(tetromino, newX, newY))
        {
            position = (newX, newY);
            return true;
        }
        return false;
    }

    static void Rotate()
    {
        int h = tetromino.GetLength(0);
        int w = tetromino.GetLength(1);
        int[,] rotated = new int[w, h];
        for (int y = 0; y < h; ++y)
            for (int x = 0; x < w; ++x)
                rotated[x, h - 1 - y] = tetromino[y, x];
        if (IsValid(rotated, position.x, position.y))
            tetromino = rotated;
    }

    static bool IsValid(int[,] fig, int px, int py)
    {
        int h = fig.GetLength(0);
        int w = fig.GetLength(1);
        for (int y = 0; y < h; ++y)
            for (int x = 0; x < w; ++x)
                if (fig[y, x] != 0)
                {
                    int fx = px + x, fy = py + y;
                    if (fx < 0 || fx >= width || fy < 0 || fy >= height)
                        return false;
                    if (field[fy, fx] != 0)
                        return false;
                }
        return true;
    }

    static void PlaceTetromino()
    {
        int h = tetromino.GetLength(0);
        int w = tetromino.GetLength(1);
        for (int y = 0; y < h; ++y)
            for (int x = 0; x < w; ++x)
                if (tetromino[y, x] != 0)
                {
                    int fx = position.x + x, fy = position.y + y;
                    if (fy >= 0 && fy < height && fx >= 0 && fx < width)
                        field[fy, fx] = 1;
                }
    }

    static void ClearLines()
    {
        for (int y = height - 1; y >= 0; y--)
        {
            bool full = true;
            for (int x = 0; x < width; x++)
                if (field[y, x] == 0) full = false;
            if (full)
            {
                for (int yy = y; yy > 0; yy--)
                    for (int x = 0; x < width; x++)
                        field[yy, x] = field[yy - 1, x];
                for (int x = 0; x < width; x++)
                    field[0, x] = 0;
                y++; // Проверить ту же строку ещё раз
            }
        }
    }

    static void Draw()
    {
        Console.SetCursorPosition(0, 0);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool tetroBlock = false;
                int h = tetromino.GetLength(0);
                int w = tetromino.GetLength(1);

                if (y >= position.y && y < position.y + h && x >= position.x && x < position.x + w)
                {
                    if (tetromino[y - position.y, x - position.x] != 0)
                        tetroBlock = true;
                }
                Console.Write(tetroBlock || field[y, x] != 0 ? "█" : " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine("Управление: < > ↓ — перемещение, ^ — поворот, Пробел — уронить");
    }
}
