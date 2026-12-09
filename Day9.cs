using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace AoC2026;

class Day9 : Puzzle
{
    [Flags]
    enum BoardState
    {
        Unknown = 0,
        Broken = -1,
        Up = 1,
        Right = 2,
        UpRight = Up | Right,
        Down = 4,
        UpDown = Up | Down,
        DownRight = Right | Down,
        Left = 8,
        UpLeft = Left | Up,
        LeftRight = Left | Right,
        DownLeft = Down | Left,
    }

    BoardState CharToState(char c) => c switch
    {
        '.' => BoardState.Unknown,
        '#' => BoardState.Broken,
        '-' => BoardState.LeftRight,
        '|' => BoardState.UpDown,
        'F' => BoardState.DownRight,
        'L' => BoardState.UpRight,
        'J' => BoardState.UpLeft,
        '7' => BoardState.DownLeft,
        '░' => BoardState.Unknown ,
        '╳' => BoardState.Broken ,
        '┃' => BoardState.UpDown ,
        '━' => BoardState.LeftRight ,
        '┏' => BoardState.DownRight ,
        '┓' => BoardState.DownLeft ,
        '┗' => BoardState.UpRight ,
        '┛' => BoardState.UpLeft ,
        '║' => BoardState.UpDown,
        '═' => BoardState.LeftRight,
        '╔' => BoardState.DownRight ,
        '╗' => BoardState.DownLeft ,
        '╚' => BoardState.UpRight ,
        '╝' => BoardState.UpLeft ,

        _ => throw new Exception($"Unknown character to interpret: {c}"),
    };

    Dictionary<Point2D, BoardState> Mainboard = new ();
    private Point2D Size;
    
    public override void Parse(string filename)
    {
        base.Parse(filename);
        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                Mainboard[new Point2D(x, y)] = CharToState(lines[y][x]);
            }
        }

        Size = Mainboard.Keys.Aggregate(Point2D.Max);
    }

    long Cost(KeyValuePair<Point2D, BoardState> KV)
    {
        var (pos, state) = KV;
        var cost = pos.x * 1000 + pos.y + 1;
        long baseCost = state switch
        {
            BoardState.Unknown => 0,
            BoardState.Broken => 0,
            BoardState.UpDown => 2,
            BoardState.LeftRight => 3,
            BoardState.DownRight => 5,
            BoardState.DownLeft => 7,
            BoardState.UpRight => 11,
            BoardState.UpLeft => 13,
            _ => throw new Exception($"Invalid board state at {pos}"),
        };
        // Console.WriteLine($"{pos} {state} = {baseCost} * {cost}");
        return baseCost * cost;
    }

    public void Print(bool format = false)
    {
        Point2D.PrintGrid(Mainboard.Keys, p =>
        {
            return Mainboard[p] switch
            {
                BoardState.Unknown => '░',
                BoardState.Broken => '╳',
                BoardState.UpDown => '┃',
                BoardState.LeftRight => '━',
                BoardState.DownRight => '┏',
                BoardState.DownLeft => '┓',
                BoardState.UpRight => '┗',
                BoardState.UpLeft => '┛',
                _ => throw new Exception($"Invalid board state at {p}"),
            };
        } );
        if (format)
        {
            File.WriteAllText("input/9.out.txt", Point2D.StringGrid(Mainboard.Keys, p =>
            {
                if (MainLine.TryGetValue(p, out var l) && l % 10 == 1)
                {
                    return Mainboard[p] switch
                    {
                        BoardState.Unknown => '░',
                        BoardState.Broken => '╳',
                        BoardState.UpDown => '║',
                        BoardState.LeftRight => '═',
                        BoardState.DownRight => '╔',
                        BoardState.DownLeft => '╗',
                        BoardState.UpRight => '╚',
                        BoardState.UpLeft => '╝',
                        _ => throw new Exception($"Invalid board state at {p}"),
                    };
                }
                return Mainboard[p] switch
                {
                    BoardState.Unknown => '░',
                    BoardState.Broken => '╳',
                    BoardState.UpDown => '┃',
                    BoardState.LeftRight => '━',
                    BoardState.DownRight => '┏',
                    BoardState.DownLeft => '┓',
                    BoardState.UpRight => '┗',
                    BoardState.UpLeft => '┛',
                    _ => throw new Exception($"Invalid board state at {p}"),
                };
            } ));
            
        }
    }

    public override void Part1()
    {
        // try our best to repair the mainboard

        SimplePass();

        Console.WriteLine($"Sum of Mainboard Cost: {Mainboard.Sum(Cost)}");
    }

    private void SimplePass()
    {
        bool AnyRepaired = true;
        while (AnyRepaired)
        {
            AnyRepaired = false;
            // Print();

            foreach (var (point, _) in Mainboard.Where(kv => kv.Value == BoardState.Unknown))
            {
                int totalAvailable = 0;
                int requiredAvailable = 0;

                BoardState state = BoardState.Unknown;
                BoardState required = BoardState.Unknown;

                foreach (var dir in Point2D.Zero.CardinalCells())
                {
                    if (Mainboard.TryGetValue(dir + point, out var neighbor))
                    {
                        if (neighbor == BoardState.Broken) continue;
                        // Console.WriteLine($"Testing state {neighbor} to the {dir} of {point} for {CardinalToState(dir.Turn(Turn2D.Around))}");
                        if (neighbor != BoardState.Unknown && (neighbor & CardinalToState(dir.Turn(Turn2D.Around))) == 0) continue;
                        state |= CardinalToState(dir);
                        totalAvailable++;
                        if (neighbor != BoardState.Unknown)
                        {
                            required |= CardinalToState(dir);
                            requiredAvailable++;
                        }
                        // Console.WriteLine($"{point} + {dir} {neighbor} {totalAvailable} {state} required: {requiredAvailable} {required}");
                    }
                }

                if (requiredAvailable == 2)
                {
                    // Console.WriteLine($"{point} must be {state}");
                    Mainboard[point] = required;
                    AnyRepaired = true;
                }
                else if (totalAvailable == 2)
                {
                    // Console.WriteLine($"{point} must be {state}");
                    Mainboard[point] = state;
                    AnyRepaired = true;
                }
            }

        }
    }

    private static BoardState CardinalToState(Point2D dir)
    {
        return dir switch
        {
            { x: 1, y: 0 } => BoardState.Right,
            { x: 0, y: 1 } => BoardState.Down, 
            { x: -1, y: 0 }=> BoardState.Left,
            { x: 0, y: -1} => BoardState.Up,
            _ => throw new Exception("Invalid direction???")
        };
    }

    IEnumerable<Point2D> RequiredConnections(Point2D point)
    {
        if (Mainboard[point] != BoardState.Unknown) throw new Exception($"Invalid board state at {point} for required connections ${Mainboard[point]}");
        foreach (var dir in Point2D.Zero.CardinalCells())
        {
            if (Mainboard.TryGetValue(point + dir, out var neighbor) && (neighbor & CardinalToState(dir.Turn(Turn2D.Around))) != 0 && neighbor != BoardState.Broken)
                yield return point + dir;
        }
    }

    IEnumerable<Point2D> PossibleConnections(Point2D point)
    {
        if (Mainboard[point] != BoardState.Unknown) throw new Exception($"Invalid board state at {point} for required connections ${Mainboard[point]}");
        foreach (var dir in Point2D.Zero.CardinalCells())
        {
            if (Mainboard.TryGetValue(point + dir, out var neighbor) && neighbor != BoardState.Broken && 
                ((neighbor & CardinalToState(dir.Turn(Turn2D.Around))) != 0 || neighbor == BoardState.Unknown))
                yield return point + dir;
        }
    }

    private Dictionary<Point2D, int> MainLine = new();
    public override void Part2()
    {
        var line = 0;
        while (line != 1)
        {
            Print();
            line = FancyPass();
            SimplePass();
        }

        Print(true);
        Console.WriteLine($"Lines: {line}");
        Console.WriteLine($"Count of Unknown {Mainboard.Values.Count(s => s == BoardState.Unknown)}");
        Console.WriteLine($"Sum of Mainboard Cost: {Mainboard.Sum(Cost)}");
    }

    private int FancyPass()
    {
        var q = new Queue<Point2D>();
        
        int line = 0;
        MainLine.Clear();
        while (Mainboard.FirstOrDefault(s => 
                   s.Value != BoardState.Unknown && s.Value != BoardState.Broken && !MainLine.ContainsKey(s.Key)) is KeyValuePair<Point2D, BoardState> KV && KV.Value != default)
        {
            line++;
            q.Enqueue(KV.Key);
            while (q.Count > 0)
            {
                var pos = q.Dequeue();
                if (MainLine.ContainsKey(pos)) continue;
                MainLine.Add(pos, line);
                var state = Mainboard[pos];
                BoardState neighbor;
                if ((state & BoardState.Right) != 0)
                {
                    if (Mainboard.TryGetValue(pos + Point2D.Right, out neighbor) && neighbor != BoardState.Unknown && neighbor != BoardState.Broken)
                    {
                        q.Enqueue(pos + Point2D.Right);
                    }
                }
                if ((state & BoardState.Left) != 0)
                {
                    if (Mainboard.TryGetValue(pos + Point2D.Left, out neighbor) && neighbor != BoardState.Unknown && neighbor != BoardState.Broken)
                    {
                        q.Enqueue(pos + Point2D.Left);
                    }
                }
                if ((state & BoardState.Down) != 0)
                {
                    if (Mainboard.TryGetValue(pos + Point2D.Down, out neighbor) && neighbor != BoardState.Unknown && neighbor != BoardState.Broken)
                    {
                        q.Enqueue(pos + Point2D.Down);
                    }
                }
                if ((state & BoardState.Up) != 0)
                {
                    if (Mainboard.TryGetValue(pos + Point2D.Up, out neighbor) && neighbor != BoardState.Unknown && neighbor != BoardState.Broken)
                    {
                        q.Enqueue(pos + Point2D.Up);
                    }
                }

            }
        }

        foreach (var (point, _) in Mainboard.Where(kv => kv.Value == BoardState.Unknown))
        {
            var required = RequiredConnections(point).ToArray();
            var possible = PossibleConnections(point).Except(required).ToArray();
            // Console.WriteLine($"Checking {point} {required.Length} {possible.Length}");

            if (possible.Length == 2 && required.Length == 1)
            {
                var connection = required[0];
                var lineId = MainLine[connection];
                Console.WriteLine($"{point} Requires Connection to {connection} => {lineId} {CardinalToState(connection - point)}");
                var reallyPossible = possible.Where(p =>
                {
                    var possibles = RequiredConnections(p).ToArray();
                    return possibles.Length == 0 || !possibles.Any(p => MainLine[p] == lineId);
                }).ToArray();
                if (reallyPossible.Length == 1)
                {
                    BoardState newState = BoardState.Unknown;
                    newState |= CardinalToState(connection - point);
                    newState |= CardinalToState(reallyPossible[0] - point);
                    Console.WriteLine($" --- Only one REALLY possible (other closes loop) {reallyPossible[0]} {CardinalToState(reallyPossible[0] - point)} {newState}");
                    Mainboard[point] = newState;
                    MainLine[point] = lineId;
                    // break;
                }
            }
        }

        return line;
    }
}