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

    public char CharAt(long position)
    {
        // there is probably an even more mathy way to solve this but it works quick enough to generate 16 chars
        if (position < Seed.Length) return Seed[(int)position];
        var offset = position - Seed.Length;
        
        // x <= Triangular Number (n)
        // x <= n(n+1) / 2
        // 2x <= n(n+1)
        // 0 <= n*n + n - 2x
        // n = (+-1 + sqrt(1 + 8x))/2 are the zeros -- minus is the one we want

        var cycle = (long)(Math.Ceiling((-1d + Math.Sqrt(1 + 8 * (offset + 1))) / 2d) );
        // Console.WriteLine($"Test Cycle {cycle}");
        
        // keeping this old way around to remind me of the crimes I committed to solve this quickly
        // while (offset + 1 > Triangular(cycle))
        // {
        //     cycle++;
        // }

        // Try to debug the math for the actual index to copy this char from
        // tested by doing a loop for 0-50 and making sure the right index was selected for each
        Console.WriteLine($"Index {position} ({offset} past seed) is cycle {cycle} == [{cycle + Seed.Length + Triangular(cycle) - position - 2}]");

        // even with the crazy offset - this still resolves in ~6 or 7 loops, this should be fine???
        return CharAt(cycle + Seed.Length + Triangular(cycle) - position - 2);
        return (char)0;
    }

    public long Triangular(long n)
    {
        return n * (n + 1) / 2;
    }

    public override void Part2()
    {
        // test the char algo
        // for (long x = 0; x < 50; x++) CharAt(x);
        char[] buffer = new char[Length];
        for (long x = 0; x < Length; x++)
        {
            buffer[x] = CharAt(x + Start + SECURE_CODE - 1);
        }

        Console.WriteLine(buffer);
    }
}