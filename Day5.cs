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
        Buttons.AddRange(words.Select(x => new Button(x)));
    }

    public class Button
    {
        public string Name { get; init; }
        public Func<long, long> Action { get; init; }

        private int num1, num2;
        public Button(string word)
        {
            Name = word;
            if (word[0] != '[' || word[^1] != ']') throw new ArgumentException($"Invalid button spec: {word}");
            word = word[1..^1];
            if (word == "bksp")
            {
                Action = Backspace;
            }
            else if (word == "oct")
            {
                Action = Octal;
            }
            else if (word[0] == '*')
            {
                num1 = int.Parse(word[1..]);
                Action = Times;
            }
            else if (word[0] == '/')
            {
                num1 = int.Parse(word[1..]);
                Action = Divide;
            }
            else if (word.Length == 4 && word[1] == '-' && word[2] == '>')
            {
                num1 = int.Parse(word[0].ToString());
                num2 = int.Parse(word[3].ToString());
                Action = Replace;
            }
            else if (int.TryParse(word, out var append))
            {
                num1 = append;
                Action = Add;
            }
            else
            {
                throw new NotImplementedException($"Button {word} not implemented");
            }
        }

        long Backspace(long i) => i / 10;
        long Octal(long x) => long.Parse(Convert.ToString(x, 8));
        long Times(long x) => x * num1;
        long Divide(long x) => x / num1;
        long Replace(long x) => long.Parse(x.ToString().Replace(num1.ToString(), num2.ToString()));
        long Add(long x) => x * 10 + num1;
        
        public override string ToString() => $"{Name}";
    }
    
    
    public List<Button> Buttons = new();

    public void CountReach(long value, long depth, int maxDepth, Dictionary<long, long> reachable)
    {
        // if we already scanned this at this depth or lower - ignore it.
        if (reachable.TryGetValue(value, out var oldDepth) && oldDepth <= depth) return;
        reachable[value] = depth;
        if (depth < maxDepth)
        {
            foreach (var button in Buttons)
            {
                var reach = button.Action(value);
                if (reach > 9999) continue;
                // Console.WriteLine($"{depth}: {value} {button} {reach}");
                CountReach(button.Action(value), depth + 1, maxDepth, reachable);
            }
        }
    }
    
    public override void Part1()
    {
        Dictionary<long, long> reachable = new();
        CountReach(value: 0, depth: 0, maxDepth: 3, reachable: reachable);
        // 7881
        Console.WriteLine($"Part 1: {reachable.Keys.Sum()}");
    }

    public override void Part2()
    {
        HashSet<long> reachable = new();
        
        // tried rewriting this one as a queue just to see if it was any faster
        // than the recursive method.  It wasn't.
        Queue<long> queue = new();
        queue.Enqueue(0);
        while (queue.Count > 0)
        {
            var value = queue.Dequeue();
            if (reachable.Contains(value) || value > 9999) continue;
            reachable.Add(value);
            foreach (var button in Buttons)
            {
                queue.Enqueue(button.Action(value));
            }
        }
        
        // I was curious if the time I solved in (30:40) was a reachable number
        // on my fancy microwave.  It is!
        Console.WriteLine($"3040 Reachable? {reachable.Contains(3040)}");

        Console.WriteLine($"Part 2: {reachable.Sum()}");
    }
}