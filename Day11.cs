using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
namespace AoC2026;

class Day11 : Puzzle
{

    public abstract record Operation()
    {
        public abstract long EvaluateInner(long accumulator);

        public long Evaluate(long accumulator)
        {
            if (Condition?.Evaluate(accumulator) ?? true)
                return EvaluateInner(accumulator);
            return accumulator;
        }

        public Conditional? Condition;
    }

    public abstract record Conditional(long Value)
    {
        public abstract bool Evaluate(long accumulator);
    }

    public record LTConditional(long Value) : Conditional(Value)
    {
        public override bool Evaluate(long accumulator)
        {
            return accumulator < Value;
        }
    }
    public record GTConditional(long Value) : Conditional(Value)
    {
        public override bool Evaluate(long accumulator)
        {
            return accumulator > Value;
        }
    }
    
    

    public record AddOperation(long Value) : Operation
    {
        public override long EvaluateInner(long accumulator)
        {
            return accumulator + Value;
        }
        
    }
    public record SubOperation(long Value) : Operation
    {
        public override long EvaluateInner(long accumulator)
        {
            return Value - accumulator;
        }
        
    }
    
    public List<Operation> Operations = new();

    public Conditional? ParseCondition(string line)
    {
        if (Regex.Matches(line, @"if acc < (-?\d+)") is MatchCollection matches && matches.Count > 0)
        {
            return new LTConditional(long.Parse(matches[0].Groups[1].Value));
        }
        if (Regex.Matches(line, @"if acc > (-?\d+)") is MatchCollection matches2 && matches2.Count > 0)
        {
            return new GTConditional(long.Parse(matches2[0].Groups[1].Value));
        }
        throw new Exception($"Unhandled condition ${line}");

        return null;
    }
    
    public override void Parse(string filename)
    {
        base.Parse(filename);
        foreach (var line in File.ReadLines(filename))
        {

            Operation? operation = null;
            if (Regex.Matches(line, @"acc = acc \+ (-?\d+)(.*)") is MatchCollection matches && matches.Count > 0)
            {
                operation = new AddOperation(long.Parse(matches[0].Groups[1].Value));
                if (matches[0].Groups[2].Length > 0)
                {
                    operation.Condition = ParseCondition(matches[0].Groups[2].Value);
                }
            }
            if (Regex.Matches(line, @"acc = (-?\d+) - acc(.*)") is MatchCollection matches2 && matches2.Count > 0)
            {
                operation = new SubOperation(long.Parse(matches2[0].Groups[1].Value));
                if (matches2[0].Groups[2].Length > 0)
                {
                    operation.Condition = ParseCondition(matches2[0].Groups[2].Value);
                }
            }
            
            if (operation == null) throw new Exception("Unhandled line ${line}");
            Operations.Add(operation);
            
        }
    }

    public override void Part1()
    {
        long accumulator = 2026;
        foreach (var op in Operations)
        {
            accumulator = op.Evaluate(accumulator);
        }
        Console.WriteLine(accumulator);
    }

    // inclusive
    public record LongRange(long Min, long Max)
    {
        public long Length => Max - Min + 1;
        public bool Contains(long n) => n >= Min && n <= Max;
    }

    public class RangeStorage
    {
        public List<LongRange> ranges = new();
        public RangeStorage()
        {
            ranges = new List<LongRange>();
        }

        public void Clear()
        {
            ranges.Clear();
        }

        public long Count() => ranges.Sum(range => range.Length);

        public IEnumerable<LongRange> Ranges
        {
            get
            {
                Compress();
                return ranges;
            }
        }

        public IEnumerable<long> Numbers()
        {
            Compress();
            foreach (var range in ranges)
            {
                for (long x = range.Min; x <= range.Max; x++)
                    yield return x;
            }
        }

        public bool Compressed = true;

        public RangeStorage Compress()
        {
            if (Compressed) return this;
            ranges.Sort((a, b) => a.Min.CompareTo(b.Min));
            for (int x = 0; x < ranges.Count-1; x++)
            {
                if (ranges[x].Max + 1 >= ranges[x+1].Min)
                {
                    ranges[x] = new(Math.Min(ranges[x].Min, ranges[x+1].Min), Math.Max(ranges[x+1].Max, ranges[x].Max));
                    ranges.RemoveAt(x + 1);
                }
            }

            Compressed = true;

            return this;
        }
        
        public void Add(long value)
        {
            // int index = 0;
            // for (; index < ranges.Count && value > ranges[index].Min; index++)
            // {
            //     // if (value == ranges[index].Min - 1)
            //     // {
            //     //     ranges[index] = new LongRange(ranges[index].Min - 1, ranges[index].Max);
            //     //     Compress();
            //     //     return;
            //     // }
            //     //
            //     // if (value == ranges[index].Max + 1)
            //     // {
            //     //     ranges[index] = new LongRange(ranges[index].Min, ranges[index].Max + 1);
            //     //     Compress();
            //     //     return;
            //     // }
            //     //
            //     // if (index + 1 == ranges.Count || ranges[index+1].Min > value)
            //     // {
            //     //     ranges.Insert(index + 1, new(value, value));
            //     //     Compress();
            //     //     return;
            //     // }
            // }
            ranges.Insert(0, new(value, value));
            Compressed = false;
        }

        public void MergeWith(RangeStorage other)
        {
            int x = 0;
            int y = 0;
            for (; x < other.ranges.Count; x++)
            {
                ranges.Insert(y, other.ranges[x]);
            }

            Compressed = false;
        }

        public void Add(LongRange range)
        {
            int x = 0;
            // for (; x < ranges.Count && ranges[x].Min < range.Min && ranges[x].Max < range.Min; x++)
            // {
            // }
            ranges.Insert(x, range);
            Compressed = false;
        }

        public override string ToString()
        {
            return ranges.Aggregate("", (memo, r) => memo + $"[{r.Min}..{r.Max}]");
        }
    }

    public override void Part2()
    {
        RangeStorage targetRange = new();
        targetRange.Add(2026);
        RangeStorage nextRange = new();
        for (int index = Operations.Count - 1; index >= 0; index--)
        {
            nextRange.Clear();
            Console.WriteLine($"Reversing {targetRange.Count()} numbers over {targetRange.ranges.Count()} ranges.");
            // Console.WriteLine(targetRange);
            foreach (var range in targetRange.Ranges)
            {
                ReverseOpOverRange(Operations[index], range, nextRange);
            }
            nextRange.Compress();
            (targetRange, nextRange) = (nextRange, targetRange);
            TimeCheck($"{index}: {targetRange.Count()}");
        }
        
        // targetRange.Sort();
        Console.WriteLine($"Possible numbers {targetRange.Count()}");
    }

    private static long ReverseOpUnconditional(Operation op, long range)
    {
        if (op is AddOperation add)
        {
            range = range - add.Value;
        }
        else if (op is SubOperation sub)
        {
            range = sub.Value - range;
        }

        return range;
    }

    private static LongRange ReverseOpUnconditional(Operation op, LongRange range)
    {
        var (min, max) = (range.Min, range.Max);
        if (op is AddOperation add)
        {
            min -= add.Value;
            max -= add.Value;
            return new LongRange(min, max);
        }
        
        if (op is SubOperation sub)
        {
            (min, max) = (sub.Value - min, sub.Value - max);
            return new LongRange(Math.Min(min, max), Math.Max(min, max));
        }

        return range;
    }

    public RangeStorage ReverseOpOverRange(Operation op, LongRange range, RangeStorage? output = null)
    {
        output ??= new();
        var reversedRange = ReverseOpUnconditional(op, range);
        switch(op)
        {
            case {Condition: null}:
                output.Add(reversedRange);
                return output;
            case {Condition: Conditional cond}:
                var (passMin, passMax) = range;
                var (revMin, revMax) = reversedRange;

                if (cond is GTConditional gt)
                {
                    // keep the numbers that fail GT from the original
                    passMax = long.Min(passMax, gt.Value);
                    
                    // cut off the reversed numbers that are lower than the GT
                    revMin = long.Max(revMin, gt.Value + 1);
                }
                else if (cond is LTConditional lt)
                {
                    // keep the only numbers that fail LT from the original
                    passMin = long.Max(passMin, lt.Value);
                    
                    // cut off the reversed numbers that are above our LT
                    revMax = long.Min(revMax, lt.Value - 1);
                }
                
                // add either or both ranges if they have any numbers in them
                if (revMin <= revMax)
                {
                    output.Add(new LongRange(revMin, revMax));
                }
                if (passMin <= passMax)
                {
                    output.Add(new LongRange(passMin, passMax));
                }
                return output;
        }
        return output;
    }

    [TestCase(1000, 2000, 5000)]
    [TestCase(1000, 2000, 4000)]
    [TestCase(1000, 2000, 1500)]
    [TestCase(1000, 2000, 1001)]
    public void TestReverseSub(long start, long end, long sub)
    {
        var op = new SubOperation(sub);
        var testRange = new LongRange(start, end);

        var (lameway, funway) = ReverseRangeLogicTest(testRange, op);
        Console.WriteLine($"Funway: {funway}");
        Assert.AreEqual(lameway.ToString(), funway.ToString());
    }
    
    [TestCase(1000, 2000, 5000)]
    [TestCase(1000, 2000, 4000)]
    public void TestReverseAdd(long start, long end, long add)
    {
        var op = new AddOperation(add);
        var testRange = new LongRange(start, end);

        var (lameway, funway) = ReverseRangeLogicTest(testRange, op);
        Assert.AreEqual(lameway.ToString(), funway.ToString());
    }

    
    [TestCase(1000, 2000, 2000, 5000)]
    [TestCase(1000, 2000, 1500, 4000)]
    public void TestReverseSubGT(long start, long end, long gt, long sub)
    {
        var op = new SubOperation(sub);
        var condition = new GTConditional(gt);
        op.Condition = condition;
    
        var testRange = new LongRange(start, end);
    
        var (lameway, funway) = ReverseRangeLogicTest(testRange, op);
        Assert.AreEqual(lameway.ToString(), funway.ToString());
    }

    [TestCase(2385, 2385, 2385, 4769)]
    [TestCase(1000, 2000, 1500, 4000)]
    public void TestReverseSubLt(long start, long end, long lt, long sub)
    {
        var op = new SubOperation(sub);
        var condition = new LTConditional(lt);
        op.Condition = condition;
    
        var testRange = new LongRange(start, end);
    
        var (lameway, funway) = ReverseRangeLogicTest(testRange, op);
        Assert.AreEqual(lameway.ToString(), funway.ToString());
    }
    
    
    /// <summary>
    /// Compare the output of doing the range based "optimized" solution to the expected
    /// values of doing each number in the given range individually (known to be accurate).
    /// </summary>
    private (RangeStorage lameway, RangeStorage funway) ReverseRangeLogicTest(LongRange testRange, Operation op)
    {
        Conditional? condition = op.Condition;
        var targetRange = new RangeStorage();
        targetRange.Add(testRange);


        var lameway = new RangeStorage();

        foreach (var number in targetRange.Numbers())
        {
            var numberReversed = ReverseOpUnconditional(op, number);

            bool wouldOperate = condition?.Evaluate(number) ?? true;
            bool wouldOperateReversed = condition?.Evaluate(numberReversed) ?? true;
            if (wouldOperateReversed)
            {
                // Console.WriteLine($"{numberReversed} => {op.Evaluate(numberReversed)}");
                lameway.Add(numberReversed);
            }

            if (!wouldOperate)
            {
                // Console.WriteLine($"{number} => {op.Evaluate(number)}");
                // wouldn't translate this number
                lameway.Add(number);
            }

            // Console.WriteLine($"Testing conditional {condition} {targetRange[r]} - {wouldOperate} {wouldOperateReversed}");
        }
        
        var funway = ReverseOpOverRange(op, testRange);
        lameway.Compress();
        return (lameway, funway);
    }
}