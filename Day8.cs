using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace AoC2026;

class Day8 : Puzzle
{

    public string Seed;
    public int Start;
    public int Length;
    public const long SECURE_CODE = 100000000000000;

    
    public override void Parse(string filename)
    {
        base.Parse(filename);
        Seed = lines[0].Split(": ")[1];
        Start = int.Parse(lines[1].Split(": ")[1]);
        Length = int.Parse(lines[2].Split(": ")[1]);
    }

    public override void Part1()
    {
        char[] buffer = new char[(Start + Length) * 2];
        int bufferLen = Seed.Length;
        Seed.CopyTo(buffer);
        int size = 1;
        while (bufferLen < Start + Length)
        {
            var span = buffer[(size-1)..(size+size-1)];
            for (int x = size - 1; x >= 0; x--)
            {
                buffer[bufferLen++] = span[x];
            }

            // Console.WriteLine($"Size {size} is {buffer.AsSpan(0, bufferLen - size)} {buffer.AsSpan(bufferLen - size,  size)}");
            size++;
        }
        Console.WriteLine(buffer.AsSpan().Slice(Start-1, Length).ToString());
    }

    /// <summary>
    /// Basically generatedPassword[position] - zero indexed "position"
    /// </summary>
    public char CharAt(long position)
    {
        if (position < Seed.Length) return Seed[(int)position];
        var offset = position - Seed.Length;
        
        // Reverse calculate the cycle number of the chuck at the offset index:
        // when I first submitted, I hadn't figured this out yet... Invert the triangular number formula
        // x <= Triangular(n)
        // x <= n(n+1) / 2
        // 2x <= n(n+1)
        // 0 <= n*n + n - 2x
        // n = (+-1 + sqrt(1 + 8x))/2 are the zeros -- minus is the one we want
        
        // offset+1 to go back to 1-indexed to calculate the cycle boundaries correctly 
        var cycle = (long)(Math.Ceiling((-1d + Math.Sqrt(1 + 8 * (offset + 1))) / 2d) );
        // Console.WriteLine($"Test Cycle {cycle}");
        
        // keeping this old way around to remind me of the crimes I committed to solve this quickly
        // while (offset + 1 > Triangular(cycle))
        // {
        //     cycle++;
        // }

        // Cycle 3 sources its characters from [(3-1)] with a length of 3 (in reverse ourder)
        //
        // Cycle 3 outputs its characters backwards from [Seed.Length + Triangular(cycle) - 1]
        //                                          to   [Seed.Length + Triangular(cycle) - 1 - cycle]
        // 
        // Try to debug the math for the actual index to copy this char from.
        // tested by doing a loop for 0-50 and making sure the right index was selected for each
        //
        // In the end - just looking at the output here and adjusting the formula landed me with this:
        // Console.WriteLine($"Index {position} ({offset} past seed) is cycle {cycle} == [{cycle + Triangular(cycle) - offset - 2}]");
        
        
        // even with the SECURE_CODE offset - this still resolves in ~6 or 7 recursions, this should be fine???
        return CharAt(cycle + Triangular(cycle) - offset - 2);
    }

    public long Triangular(long n)
    {
        return n * (n + 1) / 2;
    }

    public override void Part2()
    {
        // test the char algo's WriteLine output to make sure the indexes are correctly calculated
        // for (long x = 0; x < 50; x++) CharAt(x);
        
        char[] buffer = new char[Length];
        for (long x = 0; x < Length; x++)
        {
            buffer[x] = CharAt(x + Start + SECURE_CODE - 1);
        }

        Console.WriteLine(buffer);
    }
}