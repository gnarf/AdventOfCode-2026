using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AoC2026;

class Day4 : Puzzle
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

    bool Check(string spec, string line)
    {
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] != spec[i % spec.Length] && line[i] != '?') return false;
        }

        return true;
    }

    
    int GetLength(string line, char[] lineChars = null, int i = 0, int minLength = int.MaxValue)
    {
        var toCheck = new Queue<string>();
        toCheck.Enqueue("");

        while (toCheck.Count > 0)
        {
            var start = toCheck.Dequeue();

            if (start.Length > line.Length) continue;
            // Console.WriteLine($"Checking {start.Length} {start}");
            if (start.Length > 0 && Check(start, line)) return start.Length;
            i = start.Length;
            var next = line[start.Length];
            if (next == '?')
            {
                foreach (var color in colors.Keys)
                {
                    toCheck.Enqueue(start + color);
                }
            }
            else 
            {
                toCheck.Enqueue(start + next);
            }
        }

        return line.Length;
    }

    public override void Part1()
    {
        int total = 0;
        foreach (var line in lines)
        {
            Console.WriteLine(line);
            total += GetLength(line);
        }
        Console.WriteLine("Total total: " + total);
    }


    bool LooseCheck(ReadOnlySpan<char> spec, ReadOnlySpan<char> line)
    {
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] != spec[i % spec.Length] && line[i] != '?' && spec[i % spec.Length] != '?') return false;
        }

        return true;
    }    
    public override void Part2()
    {
        var line = string.Join("", lines);
        // Console.WriteLine(line.Length);
        // Console.WriteLine(line);

        for (int i = 1; i <= line.Length; i++)
        {
            // loop over all the length i segments of the code and test them as barcodes - abort at the first failure
            bool good = true;
            for (int s = 0; good && s < line.Length - i; s+= i)
            {
                if (!LooseCheck(line.AsSpan(s, i), line))
                {
                    good = false;
                }
            }
            if (good)
            {
                Console.WriteLine($"Line {i} seems good for start");
                return;
            }
        }
        
        // Console.WriteLine($"Total total: {GetLength(line)}");
    }
}