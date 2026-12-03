using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;

namespace AoC2026;
using Newtonsoft.Json;

class Day3 : Puzzle
{
    public List<Point2D> points = new();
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
        var squares = new HashSet<(Point2D, Point2D)>();
        for (int i = 0; i < points.Count; i++)
        {
            var point = points[i];
            for (int i2 = i + 1; i2 < points.Count; i2++)
            {
                var point2 = points[i2];
                var diff = point2 - point;
                var point3 = point + new Point2D(diff.y, -diff.x);
                var point4 = point2 + new Point2D(diff.y, -diff.x);
                if (points.Contains(point3) && points.Contains(point4))
                {
                    squares.Add((Point2D.Min(point, point4), diff));
                    Console.WriteLine($"square {squarecount++}: {point}, {point4}");
                }
            }
        }
        Console.WriteLine(JsonConvert.SerializeObject(squares));
        Console.WriteLine(squarecount / 2);
        Console.WriteLine(squares.Count());
        
    }
}