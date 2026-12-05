using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using Newtonsoft.Json;
namespace AoC2026;

class Day5 : Puzzle
{

    public override void Parse(string filename)
    {
        base.Parse(filename);
        var words = lines[0].Split(' ');
        
        Buttons.AddRange(words.Select(x => new Button(x)));

    }

    public class Button
    {
        public string Name { get; init; }
        public Func<long, long> Action { get; init; }

        public Button(string word)
        {
            Name = word;
            if (word[0] != '[' || word[^1] != ']') throw new ArgumentException($"Invalid button spec: {word}");
            word = word[1..^1];
            if (word == "bksp")
            {
                Action = x => x / 10;
            }
            else if (word == "oct")
            {
                Action = x => long.Parse(Convert.ToString(x, 8));
            }
            else if (word[0] == '*')
            {
                Action = x => x * long.Parse(word[1..]);
            }
            else if (word[0] == '/')
            {
                Action = x => x / long.Parse(word[1..]);
            }
            else if (word.Length == 4 && word[1] == '-' && word[2] == '>')
            {
                Action = x => long.Parse(x.ToString().Replace(word[0], word[3]));
            }
            else if (long.TryParse(word, out var append))
            {
                Action = x => x * 10 + append;
            }
            else
            {
                throw new NotImplementedException($"Button {word} not implemented");
            }
        }
        
        public override string ToString() => $"{Name}";
    }
    
    
    public List<Button> Buttons = new();

    public void CountReach(long value, long depth, long maxDepth, Dictionary<long, long> reachable)
    {
        if (reachable.TryGetValue(value, out var oldDepth) &&
            (maxDepth == int.MaxValue || oldDepth <= depth))
        {
            return;
        }
        reachable[value] = depth;
        if (depth <= maxDepth)
        {
            foreach (var button in Buttons)
            {
                var reach = button.Action(value);
                if (reach > 9999) continue;
                Console.WriteLine($"{reach}: {value} {button} {reach}");
                CountReach(button.Action(value), depth + 1, maxDepth, reachable);
            }
        }
    }
    
    public override void Part1()
    {
        Dictionary<long, long> reachable = new();
        CountReach(0, 1, 3, reachable);
        // 7881
        Console.WriteLine($"Part 1: {reachable.Keys.Sum()}");
    }

    public override void Part2()
    {
        Dictionary<long, long> reachable = new();
        CountReach(0, 1, int.MaxValue, reachable);
        // 7881
        Console.WriteLine($"Part 2: {reachable.Keys.Sum()}");
    }
}