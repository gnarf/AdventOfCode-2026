using NUnit.Framework;
using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace AoC2026;

class Day6 : Puzzle
{

    HashSet<(long, long)> Links = new ();
    Dictionary<long, HashSet<long>> Connections = new ();
    Dictionary<long, long> DistanceToCorner = new();
    public override void Parse(string filename)
    {
        base.Parse(filename);
        foreach (var line in lines)
        {
            var parts = line.Split('-');
            var part2s = parts[1].Split(',');
            foreach (var l2 in part2s)
            {
                Links.Add((long.Parse(l2), long.Parse(parts[0])));
                Links.Add((long.Parse(parts[0]), long.Parse(l2)));
            }
        }

        foreach (var link in Links)
        {
            if (!Connections.TryGetValue(link.Item1, out var connections))
            {
                connections = new ();
                Connections.Add(link.Item1, connections);
            }
            connections.Add(link.Item2);
        }
    }

    public override void Part1()
    {
        var corners = Connections.Where(kv => kv.Value.Count() == 2).Select(kv => kv.Key).ToHashSet();

        var loop = corners;
        var counted = new HashSet<long>(loop);
        var nextLoop = new HashSet<long>();
        int distance = 0;
        while (loop.Count > 0)
        {
            foreach (var point in loop)
            {
                DistanceToCorner.Add(point, distance);
                nextLoop.AddRange(Connections[point].Where(connection => !counted.Contains(connection)));
            }

            counted.AddRange(nextLoop);
            distance++;
            (loop, nextLoop) = (nextLoop, loop);
            nextLoop.Clear();
        }
        
        Console.WriteLine($"{DistanceToCorner.First(kv => kv.Value == distance - 1).Key} : {(distance - 1)}");

        Console.WriteLine();
    }

    public IEnumerable<(long, int)> EmitDistance(long startPoint, int distance = 0, HashSet<long> discovered = null)
    {
        discovered ??= new();
        var queue = new Queue<(long, int)>();
        queue.Enqueue((startPoint, distance));
        while (queue.Count > 0)
        {
            var (point, dist) = queue.Dequeue();
            if (discovered.Contains(point)) continue;
            discovered.Add(point);
            yield return (point, dist);
            foreach (var link in Connections[point])
            {
                queue.Enqueue((link, dist + 1));
            }
        }
    }

    public override void Part2()
    {
        // Console.WriteLine(DistanceToCorner[1]); // 47,30 // 13   
        // Console.WriteLine(DistanceToCorner[2]); // 29,59 // 34
        // Console.WriteLine(DistanceToCorner[3]); // 56,35 // 17
        
        List<Dictionary<long, int>> distanced = new()
        {
            new(),
            new(),
            new()
        };
        
        for (int x = 1; x <= 3; x++)
        {
            distanced[x - 1] = EmitDistance(x).ToDictionary(kv => kv.Item1, kv => kv.Item2);
            // Console.WriteLine(distanced[x-1][2026]); // ??,??
        }

        for (int x = 0; x <= 100; x++)
        {
            for (int y = 0; y <= 100; y++)
            {
                var point = new Point2D(x, y);

                if (
                    point.Manhattan(new(47, 30)) == distanced[0][2026]
                    && point.Manhattan(new(29, 59)) == distanced[1][2026]
                    && point.Manhattan(new(56, 35)) == distanced[2][2026]
                )
                {
                    Console.WriteLine($"{x},{y}");
                    // return;
                }
            }
        }
        // 39,35
        // 40,36
        // 43,39
        // 41,37
        // kinda cheated, I found a line and tested points until it went, now to figure out why it works
    }
}