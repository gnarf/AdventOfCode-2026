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
        foreach (var point in points)
        {
            // Console.WriteLine($"scan {point}");
            for (var x2 = point.x + 1; x2 <= size.x; x2++)
            {
                var point2 = new Point2D(x2, point.y);
                var diff2 = (point2 - point).Turn(Turn2D.Clockwise);
                if (points.Contains(point2) && points.Contains(point2 + diff2) && points.Contains(point + diff2))
                {
                    squarecount++;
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
                    var diff2 = (point2 - point).Turn(Turn2D.Clockwise);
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