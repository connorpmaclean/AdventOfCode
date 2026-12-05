using AocHelper;

internal class Program
{
    // 8260 too low
    private static void Main(string[] args)
    {
        var lines = File.ReadAllLines("input.aoc").ToList();
        int lineLen = lines[0].Length;

        var lines2 = new List<string>();
        var allDots = new string(Enumerable.Repeat('.', lineLen + 4).ToArray());
        lines2.Add(allDots);
        lines2.Add(allDots);
        foreach (var line in lines)
        {
            lines2.Add(".." + line + "..");
        }

        lines2.Add(allDots);
        lines2.Add(allDots);

        var map = lines2.ToArray().GetMap<char>(out var xLength, out var yLength);

        var score = new int[xLength, yLength];


        for (int y = 0; y < xLength; y++)
        {
            int scoreCounter = 0;
            for (int x = 0; x < yLength; x++)
            {
                if (map[x, y] == '@')
                {
                    scoreCounter++;
                }

                if (y >= 1)
                {
                    score[x, y] = scoreCounter + score[x, y - 1];
                }
                else
                {
                    score[x, y] = scoreCounter;
                }

                //Console.Write("\t" + score[x, y]);
            }


            //Console.WriteLine();
        }

        int result = 0;
        for (int y = 0; y < xLength; y++)
        {
            for (int x = 0; x < yLength; x++)
            {
                if (map[x, y] == '@')
                {
                    var bigBox = score[x + 1, y + 1];

                    var littleBox = score[x - 2, y - 2];

                    int leftBox = score[x - 2, y + 1];

                    var upBox = score[x + 1, y - 2];

                    int curr = bigBox + littleBox - leftBox - upBox;

                    if (curr <= 4)
                    {
                        result++;
                        map[x, y] = '.';
                        for (int j = y; j < yLength; j++)
                        {
                            for (int i = x; i < xLength; i++)
                            {
                                score[i, j] = score[i, j] - 1;
                            }
                        }

                        x -= 2;
                        y -= 2;
                        //Console.Write('x');
                    }
                    else
                    {
                        //Console.Write('@');
                    }
                }
                else
                {
                    //Console.Write('.');
                }
            }
            //Console.WriteLine();
        }

        Console.WriteLine(result);
    }

    private static void P1(string[] args)
    {
        var lines = File.ReadAllLines("input.aoc").ToList();
        int lineLen = lines[0].Length;

        var lines2 = new List<string>();
        var allDots = new string(Enumerable.Repeat('.', lineLen + 4).ToArray());
        lines2.Add(allDots);
        lines2.Add(allDots);
        foreach ( var line in lines)
        {
            lines2.Add(".." + line + "..");
        }

        lines2.Add(allDots);
        lines2.Add(allDots);

        var map = lines2.ToArray().GetMap<char>(out var xLength, out var yLength);

        var score = new int[xLength, yLength];

        
        for(int y = 0; y < xLength; y++)
        {
            int scoreCounter = 0;
            for (int x = 0; x < yLength; x++)
            {
                if (map[x, y] == '@')
                {
                    scoreCounter++;
                }

                if (y >= 1)
                {
                    score[x, y] = scoreCounter + score[x, y - 1];
                }
                else
                {
                    score[x, y] = scoreCounter;
                }

                //Console.Write("\t" + score[x, y]);
            }


            //Console.WriteLine();
        }

        int result = 0;
        for (int y = 0; y < xLength; y++)
        {
            for (int x = 0; x < yLength; x++)
            {
                if (map[x, y] == '@')
                {
                    var bigBox = score[x + 1, y + 1];

                    var littleBox = score[x - 2, y - 2];

                    int leftBox = score[x - 2, y + 1];

                    var upBox = score[x + 1, y - 2];

                    int curr = bigBox + littleBox - leftBox - upBox;
                    
                    if (curr <= 4)
                    {
                        result++;
                        //Console.Write('x');
                    }
                    else
                    {
                        //Console.Write('@');
                    }
                }
                else
                {
                    //Console.Write('.');
                }
            }
            //Console.WriteLine();
        }

        Console.WriteLine(result);
    }

    //private static int CheckBundle(bool[,] visited, char[,] map, int x, int y)
    //{
    //    visited[x, y] = true;

    //    int count = 0;
    //    if (map[x, y] == '@')
    //    {
    //        count += CheckBundle(visited, map, x + 1, y)
    //    }
    //}
}