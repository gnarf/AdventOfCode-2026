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
    
    /// <returns></returns>
    bool LooseCheck(Span<char> spec, ReadOnlySpan<char> line)
    {
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '?') continue;
            var si = i % spec.Length;
            if (spec[si] != line[i])
            {
                if (spec[si] == '?') spec[si] = line[i];
                else return false;
            }
        }

        return true;
    }    
    
    int GetLength(string line)
    {
        char[] buffer = new char[line.Length];
        for (int i = 1; i <= line.Length; i++)
        {
            line.AsSpan(0, i).CopyTo(buffer);
            var subBuffer = buffer.AsSpan(0, i);
            if (LooseCheck(subBuffer, line))
            {
                // Console.WriteLine($"{line}:\n{subBuffer} {subBuffer.Length}");
                return i;
            }
        }
        return line.Length;
    }

    public override void Part1()
    {
        int total = 0;
        foreach (var line in lines)
        {
            // Console.WriteLine(line);
            total += GetLength(line);
        }
        Console.WriteLine("Total total: " + total);
    }

    public override void Part2()
    {
        var line = string.Join("", lines);
        Console.WriteLine($"{GetLength(line)} seems good for start");
    }
}