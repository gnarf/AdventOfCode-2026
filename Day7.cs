using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using NUnit.Framework.Constraints;

namespace AoC2026;

class Day7 : Puzzle
{

    public static Dictionary<string, NodeData> AllNodes = new();

    public static NodeData GetNodeData(string Name)
    {
        if (AllNodes.TryGetValue(Name, out var node)) return node;
        node = new NodeData(Name);
        AllNodes.Add(Name, node);
        return node;
    }
    
    public override void Parse(string filename)
    {
        base.Parse(filename);
        foreach (var line in lines)
        {
            if (Regex.Matches(line, @"(\w+) is at (-?\d+),(-?\d+)") is MatchCollection matches && matches.Count > 0)
            {
                var data = GetNodeData(matches[0].Groups[1].Value);
                data.Known = true;
                data.Position = new(int.Parse(matches[0].Groups[2].Value), int.Parse(matches[0].Groups[3].Value));
            }
            else if (Regex.Matches(line, @"(\w+) is ([+-]\d+),([+-]?\d+) from (\w+)") is MatchCollection omatches && omatches.Count > 0)
            {
                var result = new OffsetNode(omatches[0].Groups[1].Value, omatches[0].Groups[4].Value, new(int.Parse(omatches[0].Groups[2].Value), int.Parse(omatches[0].Groups[3].Value)));
            }
            else if (Regex.Matches(line, @"(\w+) is between (\w+) and (\w+)") is MatchCollection bmatches && bmatches.Count > 0)
            {
                var result = new BetweenNodes(bmatches[0].Groups[1].Value, bmatches[0].Groups[2].Value, bmatches[0].Groups[3].Value);
            }
            else
            {
                throw new Exception($"Unhandled input case: {line}");
            }
        }
    }

    public class NodeData
    {
        public string Name;
        public Point2D Position;

        public List<Constraint> Constraints = new();
        
        public bool Known = false;

        public NodeData(string Name, Point2D Position)
        {
            this.Name = Name;
            this.Position = Position;
            Known = true;
        }

        public NodeData(string Name)
        {
            this.Name = Name;
            this.Position = new(-1, -1);
            Known = false;
        }

        public override string ToString() => Known ? $"{Name}: {Position}" : $"{Name}: (?,?)";

        public void Report()
        {
            Console.WriteLine(this);
            foreach (var constraint in Constraints)
                Console.WriteLine($"  {constraint.ToString()}");
        }
    }

    public abstract class Constraint
    {
        public virtual bool Calculate() => true;
        public bool Known = false;
        public abstract IEnumerable<NodeData> InvolvedNodes();
    }

    public class BetweenNodes : Constraint
    {
        public NodeData Node1;
        public NodeData Between;
        public NodeData Node2;

        public override string ToString() => $"2 * {Between} = {Node1} + {Node2}";

        public BetweenNodes(string Name, string Node1, string Node2)
        {
            this.Between = GetNodeData(Name);
            this.Node1 = GetNodeData(Node1);
            this.Node2 = GetNodeData(Node2);
            
            Between.Constraints.Add(this);
            this.Node1.Constraints.Add(this);
            this.Node2.Constraints.Add(this);
        }
        
        public override bool Calculate()
        {
            // Console.WriteLine($"Try Calculate {Name} Between {Node1} {Node2}");
            if (Node1.Known && Node2.Known)
            {
                var diff = Node2.Position - Node1.Position;
                Between.Position = Node1.Position + diff * 0.5;
                Between.Known = true;
                return Known = true;
            }

            if (Node1.Known && Between.Known)
            {
                var diff = Between.Position - Node1.Position;
                Node2.Position = Between.Position + diff;
                Node2.Known = true;
                return Known = true;
            }

            if (Node2.Known && Between.Known)
            {
                var diff = Between.Position - Node2.Position;
                Node1.Position = Between.Position + diff;
                Node1.Known = true;
                return Known = true;
            }
            return false;
        }

        public override IEnumerable<NodeData> InvolvedNodes()
        {
            yield return Node1;
            yield return Node2;
            yield return Between;
        }
    }

    public class OffsetNode : Constraint
    {
        public bool UsesNodes(NodeData n1, NodeData n2)
        {
            return (Start == n1 && Target == n2) || (Start == n2 && Target == n1);
        }

        public NodeData Target;
        public NodeData Start;
        public Point2D Dist;
        public override string ToString() => $"{Target} = {Dist} + {Start}";

        public OffsetNode(string Name, string NodeRef, Point2D Dist)
        {
            Target = GetNodeData(Name);
            Start = GetNodeData(NodeRef);
            this.Dist = Dist;
            Target.Constraints.Add(this);
            Start.Constraints.Add(this);
        }

        public override bool Calculate()
        {
            if (Target.Known)
            {
                Start.Position = Target.Position - Dist;
                Start.Known = true;
                return Known = true;
            }
            if (Start.Known)
            {
                Target.Position = Start.Position + Dist;
                Target.Known = true;
                return Known = true;
            }
            return false;
        }

        public override IEnumerable<NodeData> InvolvedNodes()
        {
            yield return Target;
            yield return Start;
        }
    }

    public override void Part1()
    {
        // SolveSimpleLoop();
        GetNodeData("SHOVEL").Report();
        Console.WriteLine(AllNodes["SHOVEL"].Position);
    }

    private static void SolveSimpleLoop()
    {
        int countUnknown = int.MaxValue;
        while (countUnknown > 0)
        {
            int newCount = 0;
            foreach (var name in AllNodes.Keys.ToHashSet())
            {
                var node = GetNodeData(name);
                foreach (var constraint in node.Constraints.ToList())
                {
                    if (!constraint.Known && !constraint.Calculate())
                    {
                        // Console.WriteLine($"Fail to calculate {constraint.ToString()}");
                        newCount++;
                    }
                    else
                    {
                        foreach (var n in constraint.InvolvedNodes())
                        {
                            n.Constraints.Remove(constraint);
                        }
                    }
                }
            }

            // Console.WriteLine($"Still Missing {newCount}");
            if (newCount == countUnknown)
            {
                break;
            }
            countUnknown = newCount;
        }
    }

    public static Dictionary<NodeData, int> nodeNumbers = new();
    public static Dictionary<int, NodeData> numberNodes = new();

    public override void Part2()
    {
        var hash = new HashSet<NodeData>();
        var queue = new Queue<NodeData>();
        queue.Enqueue(GetNodeData("X"));
        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            if (hash.Contains(node)) continue;
            hash.Add(node);
            // node.Report();
            foreach (var constraint in node.Constraints)
            {
                foreach (var n in constraint.InvolvedNodes())
                {
                    queue.Enqueue(n);
                }
            }
        }

        // really bad attempt at gaussian elimination

        // index all the nodes with "X" at the 0 position
        nodeNumbers.Add(GetNodeData("X"), 0);
        numberNodes.Add(0, GetNodeData("X"));
        hash.Remove(GetNodeData("X"));
        foreach (var node in hash)
        {
            numberNodes[nodeNumbers.Count] = node;
            nodeNumbers[node] = nodeNumbers.Count;
        }
        
        List<LinearConstraint> constraints = new();
        HashSet<Constraint> hashConstraint = new();
        
        // load up all the unsolved constraints, and their related nodes into the program
        hash.Clear();        
        queue.Enqueue(GetNodeData("X"));
        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            if (hash.Contains(node)) continue;
            hash.Add(node);
            if (node.Known)
            {
                var c = new LinearConstraint(nodeNumbers.Count + 2);
                c.Values[nodeNumbers[node]] = 1;
                c.Values[nodeNumbers.Count] = node.Position.x;
                c.Values[nodeNumbers.Count + 1] = node.Position.y;
                constraints.Add(c);
            }

            foreach (var constraint in node.Constraints)
            {
                if (hashConstraint.Contains(constraint)) continue;
                hashConstraint.Add(constraint);
                foreach (var n in constraint.InvolvedNodes())
                {
                    queue.Enqueue(n);
                }

                var c = new LinearConstraint(nodeNumbers.Count + 2);
                if (constraint is BetweenNodes tween)
                {
                    c.Values[nodeNumbers[tween.Between]] = -2;
                    c.Values[nodeNumbers[tween.Node1]] = 1;
                    c.Values[nodeNumbers[tween.Node2]] = 1;
                }
                else if (constraint is OffsetNode ofs)
                {
                    c.Values[nodeNumbers[ofs.Target]] = 1;
                    c.Values[nodeNumbers[ofs.Start]] = -1;
                    c.Values[nodeNumbers.Count] = ofs.Dist.x;
                    c.Values[nodeNumbers.Count + 1] = ofs.Dist.y;
                }
                constraints.Add(c);
                // Console.WriteLine(c);
            }
        }

        Console.WriteLine(hash.Count);
        
        HashSet<LinearConstraint> reduced = new();
        // move along the node values
        for (int workingColumn = 0; workingColumn < nodeNumbers.Count; workingColumn++)
        {
            // find an unused row, first, then any used row that use this node in the working column 
            constraints.Sort(new SortWorkingColumn(workingColumn));
            var workingRows = constraints
                .Where(c => !reduced.Contains(c) && c.Values[workingColumn] != 0)
                .Concat(reduced.Where(c => c.Values[workingColumn] != 0)).ToList();
            // Console.WriteLine($"Next reduction {px} {numberNodes[px].Name} has {next.Count} constraints {next.Intersect(reduced).Count()} already reduced");
            // Console.WriteLine(next[0]);

            if (workingRows.Count == 1)
            {
                reduced.Add(workingRows.First());
            }
            
            if (workingRows.Count > 1)
            {
                var first = workingRows.First();
                // if we already reduced this first row for a different value, we can't do anything
                // about it here...
                if (reduced.Contains(first)) continue;
                reduced.Add(first);
                foreach (var constraint in workingRows.Skip(1))
                {
                    // Console.WriteLine(constraint);
                    var firstValue = first.Values[workingColumn];
                    var workingValue = constraint.Values[workingColumn];
                    // scale up the working value 
                    if (Math.Abs(firstValue) > Math.Abs(workingValue))
                    {
                        // I tried divinding out the GCD here, but it broke something and I don't know why
                        var factor = Math.Abs(firstValue);
                        // Console.WriteLine($"Testing factors {firstValue} > {workingValue} == {factor}");
                        constraint.Multiply(factor);
                        workingValue *= factor;
                    }

                    // Console.WriteLine($"{first}   +\n{constraint}\n test {working} / {pivot}");
                    constraint.Add(first * (workingValue / -firstValue));

                    // Console.WriteLine($"now {constraint}");
                }
            }

        }
        
        constraints.Sort(new SortWorkingColumn(0));
        Console.WriteLine("Final");
        Console.WriteLine(constraints.First());
        var xCons = constraints.First();
        Console.WriteLine($"X = {xCons.Values[nodeNumbers.Count] / xCons.Values[0]},{xCons.Values[nodeNumbers.Count + 1] / xCons.Values[0]}");
        
        
        // foreach (var r in reduced) Console.WriteLine(r);
    }

    /// Sort lowest absolute values at top, with zeros at the end
    public record SortWorkingColumn(int c) : IComparer<LinearConstraint>
    {
        public int Compare(LinearConstraint? x, LinearConstraint? y)
        {
            var x1 = x.Values[c];
            var y1 = y.Values[c];
            if (x1 == y1) return 0;
            if (x1 == 0) return 1;
            if (y1 == 0) return -1;
            return Math.Abs(x.Values[c]).CompareTo(Math.Abs(y.Values[c]));
        }
    }

    public class LinearConstraint
    {
        public long[] Values;

        public LinearConstraint(int n)
        {
            Values = new long[n];
        }

        private static StringBuilder SB = new();
        public override string ToString()
        {
            SB.Clear();
            for (int x = 0; x < nodeNumbers.Count; x++)
            {
                if (Values[x] != 0)
                {
                    SB.Append(" ");
                    if (Values[x] > 0) SB.Append('+');
                    SB.Append(Values[x])
                        .Append('*')
                        .Append(numberNodes[x].Name);
                    
                }
            }
            SB.Append(" = ").Append(Values[nodeNumbers.Count]).Append(',').Append(Values[nodeNumbers.Count + 1]);
            return SB.ToString();
        }
        
        public void Multiply(long n)
        {
            for (int x = 0; x < Values.Length; x++)
            {
                Values[x] *= n;
            }
        }

        public static LinearConstraint operator *(LinearConstraint x, long n)
        {
            var l = new LinearConstraint(x.Values.Length);
            for (int j = 0; j < x.Values.Length; j++)
            {
                l.Values[j] = x.Values[j] * n;
            }

            return l;
        }
        public static LinearConstraint operator *(long n, LinearConstraint x)
        {
            var l = new LinearConstraint(x.Values.Length);
            for (int j = 0; j < x.Values.Length; j++)
            {
                l.Values[j] = x.Values[j] * n;
            }

            return l;
        }

        public void Add(LinearConstraint l)
        {
            for (int x = 0; x < Values.Length; x++)
            {
                Values[x] += l.Values[x];
            }
        }
        
    }
    
}