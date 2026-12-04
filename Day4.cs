using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AoC2026;

class Day4 : Puzzle
{
    bool LooseCheck(int length, ReadOnlySpan<char> line)
    {
        var lineLength = line.Length;
        for (int position = 0; position < length; position++)
        {
            var spec = '?';
            for (int index = position; index < lineLength; index += length)
            {
                if (line[index] == '?') continue;
                if (spec != line[index])
                {
                    if (spec == '?') spec = line[index];
                    else return false;
                }
            }
        }
        return true;
    }    
    
    int GetLength(string line)
    {
        for (int specLength = 1; specLength <= line.Length; specLength++)
        {
            if (LooseCheck(specLength, line))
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