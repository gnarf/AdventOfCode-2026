using NUnit.Framework;
using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices.ComTypes;
using Newtonsoft.Json;
namespace AoC2026;

class Day6 : Puzzle
{

    HashSet<(int, int)> Links = new ();
    Dictionary<int, List<int>> Connections = new ();
    Dictionary<int, int> DistanceToCorner = new();
    private int Center = -1;
    public override void Parse(string filename)
    {
        base.Parse(filename);
        foreach (var line in lines)
        {
            var parts = line.Split('-');
            var part2s = parts[1].Split(',');
            foreach (var l2 in part2s)
            {
                Links.Add((int.Parse(l2), int.Parse(parts[0])));
                Links.Add((int.Parse(parts[0]), int.Parse(l2)));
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
        // Console.WriteLine($"{corners.Count} corners : {string.Join(", ", corners)}");
        var loop = corners;
        var counted = new HashSet<int>(loop);
        var nextLoop = new HashSet<int>();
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

        Center = DistanceToCorner.First(kv => kv.Value == distance - 1).Key;
        Console.WriteLine($"{Center} : {(distance - 1)}");

        Console.WriteLine();
    }

    public IEnumerable<(int, int)> EmitDistance(int startPoint, int distance = 0, HashSet<long> discovered = null)
    {
        discovered ??= new();
        var queue = new Queue<(int, int)>();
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
        var corners = Connections.Where(kv => kv.Value.Count() == 2).Select(kv => kv.Key).ToList();
        Dictionary<int, Point2D> actualGrid = new();

        // we know a corner point, so lets make that 0,0
        var startCorner = corners[0];
        var queue = new Queue<int>();
        actualGrid[startCorner] = Point2D.Zero;
        // and assign its two connections arbitrarily a right and down vector
        actualGrid[Connections[startCorner][0]] = Point2D.Right;
        actualGrid[Connections[startCorner][1]] = Point2D.Down;
        
        queue.Enqueue(Connections[startCorner][0]);
        queue.Enqueue(Connections[startCorner][1]);
        
        // Console.WriteLine(JsonConvert.SerializeObject(actualGrid));
        
        while (queue.Count > 0)
        {
            var pnum =  queue.Dequeue();
            var point = actualGrid[pnum];
            // Console.WriteLine($"pnum {pnum}@{point}");

            // we can see an already known point, so we can calculate it's x and y (should be max 1 of these per point)
            var neighbor = Connections[pnum].FirstOrDefault(p => !actualGrid.ContainsKey(p) && Connections[p].Any(v => v != pnum && actualGrid.ContainsKey(v)));
            if (neighbor != 0)
            {
                var neighborsAnchor = Connections[neighbor].Where(p => p != pnum && actualGrid.ContainsKey(p)).FirstOrDefault();
                if (neighborsAnchor == 0) continue;
                // Console.WriteLine($"-> neighbor {JsonConvert.SerializeObject(neighbor)} anchor {neighborAncor}@{actualGrid[neighborAncor]}");
                var used = Point2D.Zero;
                if (point == actualGrid[neighborsAnchor] + Point2D.Right + Point2D.Up)
                {
                    actualGrid[neighbor] = Point2D.Down + point;
                }
                else if (point == actualGrid[neighborsAnchor] + Point2D.Down + Point2D.Left)
                {
                    actualGrid[neighbor] = Point2D.Right + point;
                }
                else
                {
                    throw new Exception("Panic");
                }
                // Console.WriteLine($" -> {neighbor}@{actualGrid[neighbor]}");
                queue.Enqueue(neighbor);
            }
            
            // there should only be max one of these left per point here
            var unknown = Connections[pnum].FirstOrDefault(p => !actualGrid.ContainsKey(p));
            if (unknown != 0)
            {
                // figure out which of right/down we didn't find with the neighbor
                var unk = point + (new Point2D[] { Point2D.Right, Point2D.Down }).First(p => !actualGrid.ContainsValue(point + p));
                // Console.WriteLine($"-> unknown {unknown}@{unk}");
                actualGrid[unknown] = unk;
                queue.Enqueue(unknown);
            }

        }

        // Really want to find a better way to handle this, but this should work to align the grid to the given diffTests
        Func<Point2D, long> x, y;

        var diffTest1 = new Point2D(47, 30);
        var diffTest2 = new Point2D(29, 59);
        var diffTest3 = new Point2D(56, 35);

        // for either x or y - the grid points should become axis aligned with +/- x or y of their current position
        var possibleOrients = new Func<Point2D, long>[] { p => p.x, p => -p.x, p => p.y, p => -p.y };

        // figure out which aligns with x
        var innerX = possibleOrients.First(tx =>
        {
            return tx(actualGrid[1]) - diffTest1.x == tx(actualGrid[2]) - diffTest2.x &&
                   tx(actualGrid[1]) - diffTest1.x == tx(actualGrid[3]) - diffTest3.x;
        });
        var dx = diffTest1.x - innerX(actualGrid[1]);
        // we now know the offset/rotation for x
        x = p => dx + innerX(p);

        var innerY = possibleOrients.First(tx =>
        {
            return tx(actualGrid[1]) - diffTest1.y == tx(actualGrid[2]) - diffTest2.y &&
                   tx(actualGrid[1]) - diffTest1.y == tx(actualGrid[3]) - diffTest3.y;
        });
        var dy = diffTest1.y - innerY(actualGrid[1]);
        // we now know the offset/rotation for y
        y = p => dy + innerY(p);

        // Console.WriteLine($"{x(new (1, 2))}, {y(new (1, 2))}");
        
        Point2D trans(Point2D p) => new(x(p), y(p)); 
        
        // transform the whole grid
        actualGrid = actualGrid.Select(kv => new KeyValuePair<int, Point2D>(kv.Key, trans(kv.Value)))
            .ToDictionary(kv => kv.Key, kv => kv.Value);
        
        
        Console.WriteLine($"1: diff {actualGrid[1] - diffTest1}");
        Console.WriteLine($"2: diff {actualGrid[2] - diffTest2}");
        Console.WriteLine($"3: diff {actualGrid[3] - diffTest3}");
        
        Console.WriteLine($"2026: {actualGrid[2026]}");
    }
}