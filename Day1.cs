using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
namespace AoC2026;

class Day1 : Puzzle
{
    private List<int> numbers = new();
    private List<KeyValuePair<int, int>> _count;

    public override void Parse(string filename)
    {
        base.Parse(filename);
        numbers = lines.Select(int.Parse).ToList();
        numbers.Sort();
        _count = numbers.CountBy(s => s).ToList();
        _count.Sort((a, b) => a.Value.CompareTo(b.Value));
    }

    public override void Part1()
    {
        int x = 1;
        foreach (var number in _count.TakeLast(3))
        {
            x *= number.Key;
            Console.WriteLine(number.Key);
        }
        Console.WriteLine(x);
    }

    public override void Part2()
    {
        int x = 1;
        foreach (var number in _count.Take(3))
        {
            x *= number.Key;
            Console.WriteLine(number.Key);
        }
        Console.WriteLine(x);
    }
}