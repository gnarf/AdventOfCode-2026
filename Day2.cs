using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace AoC2026;

class Day2 : Puzzle
{
    private Dictionary<char, int> colors = new Dictionary<char, int>()
    {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 },
    };

    public override void Parse(string filename)
    {
        base.Parse(filename);
    }

    public override void Part1()
    {
        foreach (var line in lines)
        {
            Console.WriteLine(line);
            int current = 0;
            Console.WriteLine(line.Aggregate(0, (memo, c) =>
            {
                var dist = (colors[c] + 6 - current) % 6;
                if (dist == 0) dist = 6;
                current = colors[c];
                return memo + dist;
            }));
        }
    }

    public override void Part2()
    {
        List<char> instructions = new List<char>(lines[0].Length);
        foreach (var line in lines)
        {
            Console.WriteLine(line);
            var counts = line.CountBy(c => c).ToDictionary(c => c.Key, c => c.Value);
            Console.WriteLine(JsonConvert.SerializeObject(counts));
            int total = 0;
            int current = 0;

            var order = new char[] { 'r', 'v', 'b', 'g', 'y', 'o',  };
            foreach (var c in order)
            {
                if (counts.ContainsKey(c))
                {
                    var dist = (colors[c] + 6 - current) % 6;
                    if (dist == 0) dist = 6;
                    current = colors[c];
                    total += dist;
                    total += (counts[c] - 1) * 6;

                }

            }
            Console.WriteLine(total);
        }
    }
}