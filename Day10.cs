using NUnit.Framework;
using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using Newtonsoft.Json;
namespace AoC2026;

class Day10 : Puzzle
{

    enum BoardState
    {
        Crystal,
        Path,
        Robot,
        Shelter,
        ShelteredRobot
    }

    private List<Dictionary<Point2D, BoardState>> Regions = new(); 
    
    public override void Parse(string filename)
    {
        base.Parse(filename);
        int regionNumber = 0;
        long y = 0;
        Regions.Add(new());
        foreach (var line in lines)
        {
            // Console.WriteLine(line);
            if (line.Length == 0)
            {
                // PrintRegion(Regions[regionNumber]);
                regionNumber++;
                y = 0;
                Regions.Add(new());
                continue;
            }

            for (var x = 0; x < line.Length; x++)
            {
                Regions[regionNumber][new Point2D(x, y)] = line[x] switch
                {
                    '#' => BoardState.Crystal,
                    '@' => BoardState.Robot,
                    '.' => BoardState.Path,
                    'S' => BoardState.Shelter,
                    _ => throw new Exception($"Invalid char {line[x]} while parsing")
                };
                // Console.WriteLine($"{line[x]} at {x}, {y}");
            }
            y++;
        }
    }

    void PrintRegion(Dictionary<Point2D, BoardState> region)
    {
        char CharAt(Point2D point)
        {
            if (region.TryGetValue(point, out var result))
            {
                return result switch
                {
                    BoardState.Crystal => '#',
                    BoardState.Path => '.',
                    BoardState.Robot => '@',
                    BoardState.Shelter => 'S',
                    _ => throw new Exception($"unknown board state {result}")
                };
            }

            return ' ';
        }
        Point2D.PrintGrid(region.Keys, CharAt);
    }

    void PrintRegion(Dictionary<Point2D, BoardState> region, Robot[] state)
    {
        char CharAt(Point2D point)
        {
            if (region.TryGetValue(point, out var result))
            {
                var bot = state.Any(r => r.Position == point);
                return (bot, result) switch
                {
                    (true, _) => '@',
                    (_, BoardState.Crystal) => '#',
                    (_, BoardState.Path) => '.',
                    (_, BoardState.Robot) => '.',
                    (_, BoardState.Shelter) => 'S',
                    _ => throw new Exception($"unknown board state {result}")
                };
            }

            return ' ';
        }
        Point2D.PrintGrid(region.Keys, CharAt);
    }

    public record Robot(Point2D Position, int MoveCount = 0, Point2D? OriginalPosition = null)
    {
        public Robot Move(Point2D direction)
        {
            return new Robot(Position + direction, MoveCount + 1, OriginalPosition);
        }
    }

    private List<List<Point2D>> Targets = new();
    
    int SolveShortestPaths(Dictionary<Point2D, BoardState> region)
    {
        var t = new List<Point2D>();
        Targets.Add(t);
        PrintRegion(region);
        var allRobots = region.Where(kv => kv.Value == BoardState.Robot).Select(kv => new Robot(kv.Key, 0, kv.Key)).ToArray();
        // during traversal, we will use the robots position from this list,
        // we will treat the "robot" in the maze as any other empty space
        int answer = 0;
        foreach (var robot in allRobots)
        {
            var (dist, point) = FindRobotsDistance(region, robot);
            Console.WriteLine($"Robot: {robot} {dist} {point}");
            t.Add(point);
            answer += dist;
        }
        
        return answer;
    }

    private (int, Point2D) FindRobotsDistance(Dictionary<Point2D, BoardState> region, Robot robot)
    {
        var set =  new HashSet<Point2D>();
        var queue = new Queue<Robot>();
        queue.Enqueue(robot);
        long iterations = 0;
        while (queue.Count > 0)
        {
            var state =  queue.Dequeue();
            // var ps = state.Select(r => r.Position).ToArray();
            if (set.Contains(state.Position)) continue;
            
            if (iterations++ % 100000 == 0)
            {
                Console.WriteLine($"Iter: {iterations} - {state.MoveCount} {queue.Count}");
                Console.WriteLine(JsonConvert.SerializeObject(state));
            }
            set.Add(state.Position);
            // PrintRegion(region, state);

            var possibleMoves = new List<Point2D>();
            int ShelterCount = 0;
            
            foreach (var dir in state.Position.CardinalCells())
            {
                if (region.TryGetValue(dir, out var regionState) && regionState != BoardState.Crystal)
                {
                    possibleMoves.Add(dir - state.Position);
                }
            }

            foreach (var move in possibleMoves)
            {
                // Console.WriteLine(JsonConvert.SerializeObject(combo));
                var newPosition = robot;
                newPosition = state.Move(move);
                if (region.TryGetValue(newPosition.Position, out var regionState) &&
                        regionState == BoardState.Shelter)
                {
                    Console.WriteLine($"Found a shelter for {newPosition}!");
                    return (newPosition.MoveCount, newPosition.Position);
                    // newPosition = newPosition.Shelter();
                        
                }
                queue.Enqueue(newPosition);
                    
            }


            // Console.WriteLine(JsonConvert.SerializeObject(state, Formatting.Indented));
        }

        return (-1, Point2D.Zero);
    }

    public override void Part1()
    {
        long result = 1;
        for (int regionNum = 0; regionNum < Regions.Count; regionNum++)
        {
            var region = Regions[regionNum];
            var r = SolveShortestPaths(region);
            Console.WriteLine($"Region #{regionNum}: {r}");
            result *= r;
        }
        Console.WriteLine(JsonConvert.SerializeObject(Targets));
        Console.WriteLine($"Part 1: {result}");
    }

    Dictionary<Point2D, int> CalcDistFromS(Dictionary<Point2D, BoardState> region)
    {
        Queue<(Point2D, int)> queue = new ();
        foreach (var p in region.Where(kv => kv.Value == BoardState.Shelter).Select(kv => kv.Key))
        {
            queue.Enqueue((p, 0));
        }
        
        Dictionary<Point2D, int> dist = new Dictionary<Point2D, int>();

        while (queue.Count > 0)
        {
            var (p, d) = queue.Dequeue();
            dist[p] = d;
            foreach (var dir in Point2D.FacingToPointVector.Values)
            {
                var newPos = p + dir;
                if (region.TryGetValue(newPos, out var regionState) 
                    && regionState != BoardState.Crystal
                    && !dist.ContainsKey(newPos))
                {
                    dist[newPos] = d + 1;
                    queue.Enqueue((newPos, d + 1));
                }
            }
        }

        return dist;
    }

    int SolveShortestPathCombo2(Dictionary<Point2D, BoardState> region, int regionNum)
    {
        var h_value_per_point = CalcDistFromS(region);
        int h_value(Point2D[] points)
        {
            int total = 0;
            for (int x = 0; x < points.Length; x++)
            {
                total = Math.Max(total, h_value_per_point[points[x]]);
            }

            return total;
        }

        var regionSize = region.Keys.Aggregate(Point2D.Max);
        long g_hash(Point2D[] points)
        {
            long hash = 0;
            for (int x = 0; x < points.Length; x++)
            {
                hash *= regionSize.y;
                hash += points[x].x;
                hash *= regionSize.x;
                hash += points[x].y;
            }

            return hash;
        }
        Dictionary<long, string> g_value = new ();
        
        
        // shortest direction string to get to this state
        var openSet = new PriorityQueue<Point2D[], int>();
        var robots = region.Where(kv => kv.Value == BoardState.Robot).Select(kv => kv.Key).ToArray();
        openSet.Enqueue(robots, int.MaxValue);
        g_value[g_hash(robots)] = "";
        
        while (openSet.Count > 0)
        {
            var currentState = openSet.Dequeue();
            var directions = g_value[g_hash(currentState)];
            foreach (var d in "UDLR")
            {
                var dir =  Point2D.CharToDirection(d);
                var newPath = directions + d;
                var newState = new Point2D[robots.Length];
                
                // evolve the current state to the new state
                currentState.CopyTo(newState, 0);
                for (int r = 0; r < robots.Length; r++)
                {
                    var p = currentState[r] + dir;
                    if (IsNotCrystal(region, p))
                    {
                        newState[r] = p;
                    }
                }

                if (!g_value.TryGetValue(g_hash(newState), out var prevPath) || prevPath.Length > newPath.Length)
                {
                    g_value[g_hash(newState)] = newPath;
                    var f_score = h_value(newState) + newPath.Length;
                    
                    if (f_score == directions.Length + 1)
                    {
                        Console.WriteLine($"Found winner {newPath.Length}: {newPath}");
                        return newPath.Length;
                    }
                    else
                    {
                        openSet.Enqueue(newState, f_score);
                    }

                    // Console.WriteLine($"ShortestPathTo {result} {JsonConvert.SerializeObject(state)}: {directions+d}");
                }
            }
        }
        return -1;
    }

    private static bool IsNotCrystal(Dictionary<Point2D, BoardState> region, Point2D d)
    {
        return region.TryGetValue(d, out var regionState) && regionState != BoardState.Crystal;
    }

    public override void Part2()
    {
        long result = 1;
        for (int regionNum = 0; regionNum < Regions.Count; regionNum++)
        {
            var region = Regions[regionNum];
            var r = SolveShortestPathCombo2(region, regionNum);
            Console.WriteLine($"Region {regionNum}: {r}");
            result *= r;
        }
        Console.WriteLine($"Part 2: {result}");
        
        // Region 0: 28 DRURRRRDRRDDDDLLLLDDRRRRRRDD
        // Region 1: 23 RRRRLLDDRRDDRRDLLDDRRRR
        // Region 2: 34 DDRUURRRDDRRUURRDDLLDDLLDDRRDDRRRR
        // Region 3: 103>
    }
}