using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AoC2026;

class Day4 : Puzzle
{
    bool LooseCheck(Span<char> spec, ReadOnlySpan<char> line)
    {
        for (int index = spec.Length; index < line.Length; index++)
        {
            if (line[index] == '?') continue;
            var specIndex = index % spec.Length;
            if (spec[specIndex] != line[index])
            {
                if (spec[specIndex] == '?') spec[specIndex] = line[index];
                else return false;
            }
        }
        return true;
    }    
    
    int GetLength(string line)
    {
        char[] buffer = new char[line.Length];
        for (int specLength = 1; specLength <= line.Length; specLength++)
        {
            line.AsSpan(0, specLength).CopyTo(buffer);
            var subBuffer = buffer.AsSpan(0, specLength);
            if (LooseCheck(subBuffer, line))
            {
                // Console.WriteLine($"{line}:\n{subBuffer} {subBuffer.Length}");
                return specLength;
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