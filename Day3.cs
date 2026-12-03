using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;

namespace AoC2026;
using Newtonsoft.Json;

class Day3 : Puzzle
{
    public HashSet<Point2D> points = new();
    public Point2D size;

    public override void Parse(string filename)
    {
        base.Parse(filename);
        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                if (lines[y][x] == '#')
                {
                    points.Add(new Point2D(x, y));
                }
            }
        }

        size = points.Aggregate(Point2D.Zero, Point2D.Max);
    }

    public override void Part1()
    {
        int squarecount = 0;
        // Console.WriteLine(JsonConvert.SerializeObject(points));
        for (int x = 0; x <= size.x; x++)
        {
            for (int y = 0; y <= size.y; y++)
            {
                var point = new Point2D(x, y);
                if (points.Contains(point))
                {
                    // Console.WriteLine($"scan {point}");
                    for (int x2 = x + 1; x2 <= size.x; x2++)
                    {
                        var diff = x2 - x;
                        var y2 = y + diff;
                        if (points.Contains(new Point2D(x2, y)) && points.Contains(new Point2D(x2, y2)) && points.Contains(new Point2D(x, y2)))
                        {
                            squarecount++;
                            Console.WriteLine($"square {squarecount}: {x}, {y} - {x2},{y2}");
                        }
                    }
                }
            }
        }
        Console.WriteLine(squarecount);
    }

    public override void Part2()
    {
        int squarecount = 0;
        foreach (var point in points)
        {
            for (long x2 = point.x + 1; x2 <= size.x; x2++)
            {
                for (long y2 = point.y ; y2 <= size.y; y2++)
                {
                    var point2 = new Point2D(x2, y2);
                    var diff = point2 - point;
                    var diff2 = new Point2D(diff.y, -diff.x);
                    if (points.Contains(point2) && points.Contains(point2 + diff2) && points.Contains(point + diff2))
                    {
                        squarecount++;
                    }
                }
            }
        }
        Console.WriteLine(squarecount);
        
    }
}