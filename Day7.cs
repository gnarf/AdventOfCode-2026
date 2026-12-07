using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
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
                throw new Exception("Unhandled input case: {line}");
            }
        }

        var addedAny = true;
        while (addedAny)
        {
            addedAny = false;
            foreach (var node in AllNodes.Values)
            {
                addedAny = addedAny || node.AdditionalConstraints();
            }
        }
        
        // Console.WriteLine(JsonConvert.SerializeObject(ExtraData, Formatting.Indented));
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

        public bool AdditionalConstraints()
        {
            return false;
            bool addedAny = false;
            var tweens = Constraints.OfType<BetweenNodes>().ToList();
            foreach (var offs in tweens)
            {
                foreach (var offs2 in tweens)
                {
                    if (offs2 == offs) continue;
                    if (offs.Between.Known && offs2.Between.Known)
                    {
                        if (offs.Node1 == offs2.Node1 && offs.Node2 != offs2.Node2 &&
                            !offs.Node2.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Node2,  offs2.Node2)))
                        {
                            var r = new OffsetNode(offs2.Node2.Name, offs.Node2.Name, ((offs2.Between.Position * 2) - (offs.Between.Position * 2)));
                            addedAny = true;
                            Console.WriteLine($"{offs}\n{offs2}\n known1 -> {r}\n");
                        }
                        if (offs.Node1 == offs2.Node2 && offs.Node2 != offs2.Node1 &&
                            !offs.Node1.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Node2,  offs2.Node1)))
                        {
                            var r = new OffsetNode(offs2.Node1.Name, offs.Node2.Name, ((offs2.Between.Position * 2) - (offs.Between.Position * 2)));
                            addedAny = true;
                            Console.WriteLine($"{offs}\n{offs2}\n known2 -> {r}\n");
                        }
                        if (offs.Node2 == offs2.Node1 && offs.Node1 != offs2.Node2 &&
                            !offs.Node2.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Node1,  offs2.Node2)))
                        {
                            var r = new OffsetNode(offs2.Node2.Name, offs.Node1.Name, ((offs2.Between.Position * 2) - (offs.Between.Position * 2)));
                            addedAny = true;
                            Console.WriteLine($"{offs}\n{offs2}\n known3 -> {r}\n");
                        }
                        if (offs.Node2 == offs2.Node2 && offs.Node1 != offs2.Node1 &&
                            !offs.Node1.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Node1,  offs2.Node1)))
                        {
                            var r = new OffsetNode(offs2.Node1.Name, offs.Node1.Name, ((offs2.Between.Position * 2) - (offs.Between.Position * 2)));
                            addedAny = true;
                            Console.WriteLine($"{offs}\n{offs2}\n known4 -> {r}\n");
                        }
                        
                    }
                    if (offs.Between == offs2.Between)
                    {
                        if (offs.Node1 == offs2.Node1 && offs.Node2 != offs2.Node2 && !(offs.Node2.Known && offs2.Node2.Known) &&
                            !offs.Node2.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Node2,  offs2.Node2)))
                        {
                            var r = new OffsetNode(offs.Node2.Name, offs2.Node2.Name, Point2D.Zero);
                            addedAny = true;
                            // Console.WriteLine($"{offs}\n{offs2}\n bt1 -> {r}\n");
                        }
                        if (offs.Node2 == offs2.Node2 && offs.Node1 != offs2.Node1 && !(offs.Node1.Known && offs2.Node1.Known) &&
                            !offs.Node1.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Node1,  offs2.Node1)))
                        {
                            var r = new OffsetNode(offs.Node1.Name, offs2.Node1.Name, Point2D.Zero);
                            addedAny = true;
                            // Console.WriteLine($"{offs}\n{offs2}\n bt2 -> {r}\n");
                        }
                        if (offs.Node1 == offs2.Node2 && offs.Node2 != offs2.Node1 && !(offs.Node2.Known && offs2.Node1.Known) &&
                            !offs.Node2.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Node2,  offs2.Node1)))
                        {
                            var r = new OffsetNode(offs.Node2.Name, offs2.Node1.Name, Point2D.Zero);
                            addedAny = true;
                            // Console.WriteLine($"{offs}\n{offs2}\n bt3 -> {r}\n");
                        }
                        if (offs.Node2 == offs2.Node1 && offs.Node1 != offs2.Node2 && !(offs.Node1.Known && offs2.Node2.Known) &&
                            !offs.Node1.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Node1,  offs2.Node2)))
                        {
                            var r = new OffsetNode(offs.Node1.Name, offs2.Node2.Name, Point2D.Zero);
                            addedAny = true;
                            // Console.WriteLine($"{offs}\n{offs2}\n bt4 -> {r}\n");
                        }
                    }

                    if (((offs.Node1 == offs2.Node1 && offs.Node2 == offs2.Node2) || (offs.Node1 == offs2.Node2 && offs.Node2 == offs.Node1)) && !(offs.Between.Known && offs2.Between.Known) &&
                        offs.Between.Name != offs2.Between.Name && !offs.Between.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(offs.Between, offs2.Between)))
                    {
                        var r = new OffsetNode(offs.Between.Name, offs2.Between.Name, Point2D.Zero);
                        addedAny = true;
                        // Console.WriteLine($"{offs}\n{offs2}\n wacky -> {r}\n");
                    }
                }
            }

            var offsets = Constraints.OfType<OffsetNode>().ToList();
            foreach (var offs in offsets)
            {
                foreach (var tween in tweens)
                {
                    if (tween.Between == offs.Start)
                    {
                        if (tween.Node1 == offs.Target && !tween.Node2.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(tween.Node2, offs.Start)))
                        {
                            var r = new OffsetNode(tween.Node2.Name, offs.Start.Name, offs.Dist * -1);
                            // Console.WriteLine($"{offs}\n{tween}\n tw1 -> {r}");
                        }
                        if (tween.Node2 == offs.Target && !tween.Node1.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(tween.Node1, offs.Start)))
                        {
                            var r = new OffsetNode(tween.Node1.Name, offs.Start.Name, offs.Dist * -1);
                            // Console.WriteLine($"{offs}\n{tween}\n tw2 -> {r}");
                        }
                    }

                    if (tween.Between == offs.Target)
                    {
                        if (tween.Node1 == offs.Start && !tween.Node2.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(tween.Node2, offs.Target)))
                        {
                            var r = new OffsetNode(tween.Node2.Name, offs.Target.Name, offs.Dist * -1);
                            // Console.WriteLine($"{offs}\n{tween}\n tw3 -> {r}");
                        }
                        if (tween.Node2 == offs.Start && !tween.Node1.Constraints.OfType<OffsetNode>().Any(s => s.UsesNodes(tween.Node1, offs.Target)))
                        {
                            var r = new OffsetNode(tween.Node1.Name, offs.Start.Name, offs.Dist * -1);
                            // Console.WriteLine($"{offs}\n{tween}\n tw4 -> {r}");
                        }
                    }

                    var tweenNodes = new NodeData[] { tween.Node1, tween.Between, tween.Node2 };
                    if (tweenNodes.Contains(offs.Target) && tweenNodes.Contains(offs.Start))
                    {
                        Console.WriteLine($"{offs}\n{tween}");
                    }
                }
                foreach (var offs2 in offsets)
                {
                    if (offs.Start == this && offs2.Start == this && offs.Target != offs2.Target && !offs2.Target
                            .Constraints.OfType<OffsetNode>()
                            .Any(o => o.UsesNodes(offs.Target, offs2.Target)))
                    {
                        var r = new OffsetNode(offs2.Target.Name, offs.Target.Name, offs2.Dist - offs.Dist);
                        addedAny = true;
                        // Console.WriteLine($"{offs}\n{offs2}\n oo1 -> {r}");
                    }

                    if (offs.Start == this && offs2.Target == this && offs.Target != offs2.Start && !offs2.Start
                            .Constraints.OfType<OffsetNode>()
                            .Any(o => o.UsesNodes(offs.Target, offs2.Start)))
                    {
                        var r = new OffsetNode(offs.Target.Name, offs2.Start.Name, offs2.Dist + offs.Dist);
                        addedAny = true;
                        // Console.WriteLine($"{offs}\n{offs2}\n oo2 -> {r}");
                    }

                    if (offs.Target == this && offs2.Start == this && offs.Start != offs2.Target && !offs2.Target
                            .Constraints.OfType<OffsetNode>()
                            .Any(o => o.UsesNodes(offs.Start, offs2.Target)))
                    {
                        var r = new OffsetNode(offs2.Target.Name, offs.Start.Name, offs2.Dist + offs.Dist);
                        addedAny = true;
                        // Console.WriteLine($"{offs}\n{offs2}\n oo3 -> {r}");
                    }

                    if (offs.Target == this && offs2.Target == this && offs.Start != offs2.Start && !offs2.Start
                            .Constraints.OfType<OffsetNode>()
                            .Any(o => o.UsesNodes(offs.Start, offs2.Start)))
                    {
                        var r = new OffsetNode(offs2.Start.Name, offs.Start.Name, offs2.Dist - offs.Dist);
                        addedAny = true;
                        // Console.WriteLine($"{offs}\n{offs2}\n oo4 -> {r}");
                    }

                }
            }

            return addedAny;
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
            // if (Dist == Point2D.Zero && Start != Target)
            // {
            //     var names = new []{Start.Name, Target.Name}.ToList();
            //     names.Sort((a, b) =>
            //     {
            //         var length = a.Length - b.Length;
            //         if (length != 0) return length;
            //         return a.CompareTo(b);
            //     });
            //     var better = GetNodeData(names[0]);
            //     var worse = GetNodeData(names[1]);
            //     if (worse.Known)
            //     {
            //         better.Known = true;
            //         better.Position = worse.Position;
            //     }
            //     better.Constraints.AddRange(worse.Constraints);
            //     foreach (var c in better.Constraints.OfType<OffsetNode>())
            //     {
            //         if (c.Start == worse) c.Start = better;
            //         if (c.Target == worse) c.Target = better;
            //     }
            //     foreach (var c in better.Constraints.OfType<BetweenNodes>())
            //     {
            //         if (c.Between == worse) c.Between = better;
            //         if (c.Node1 == worse) c.Node1 = better;
            //         if (c.Node2 == worse) c.Node2 = better;
            //     }
            //
            //     AllNodes[worse.Name] = better;
            //     worse.Name = "FUCKED!!!!";
            //     // Console.WriteLine($" Replace {names[1]} with {names[0]}");
            //     return true;
            // }
            // Console.WriteLine($"Try Calculate {Name} Offset From {NodeRef}");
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
        var addedAny = true;
        while (addedAny)
        {
            addedAny = false;
            SolveLoop();
            foreach (var node in AllNodes.Values)
            {
                addedAny = addedAny || node.AdditionalConstraints();
            }
        }
        GetNodeData("SHOVEL").Report();
        Console.WriteLine(AllNodes["SHOVEL"].Position);
    }

    private static void SolveLoop()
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
            }
        }
        
        HashSet<LinearConstraint> reduced = new();
        // move along the node values
        for (int px = 0; px < nodeNumbers.Count; px++)
        {
            // find the highest unused column, and any used column that use this node@px 
            constraints.Sort(new SortHighestColumn(px));
            var next = constraints.Where(c => !reduced.Contains(c) && c.Values[px] != 0)
                .Concat(reduced.Where(c => c.Values[px] != 0)).ToList();
            Console.WriteLine($"Next reduction {px} {numberNodes[px].Name} has {next.Count} constraints {next.Intersect(reduced).Count()} already reduced");
            Console.WriteLine(next[0]);

            if (next.Count == 1)
            {
                reduced.Add(next.First());
            }
            
            if (next.Count > 1)
            {
                var first = next.First();
                if (reduced.Contains(first)) continue;
                reduced.Add(first);
                foreach (var constraint in next.Skip(1))
                {
                    Console.WriteLine(constraint);
                    var pivot = first.Values[px];
                    var working = constraint.Values[px];
                    if (Math.Abs(pivot) > Math.Abs(working))
                    {
                        constraint.Multiply(pivot);
                        working *= pivot;
                    }

                    if (pivot == working)
                    {
                        constraint.Add(first * -1);
                    }
                    else
                    {
                        // Console.WriteLine($"{first}   +\n{constraint}\n test {working} / {pivot}");
                        constraint.Add(first * (working / -pivot));
                    }

                    Console.WriteLine($"now {constraint}");
                }
            }

        }
        
        constraints.Sort(new SortHighestColumn(0));
        Console.WriteLine("Final");
        Console.WriteLine(constraints.First());
        var xCons = constraints.First();
        Console.WriteLine($"X = {xCons.Values[nodeNumbers.Count] / xCons.Values[0]},{xCons.Values[nodeNumbers.Count + 1] / xCons.Values[0]}");
                
    }

    public record SortHighestColumn(int c) : IComparer<LinearConstraint>
    {
        public int Compare(LinearConstraint? x, LinearConstraint? y)
        {
            return Math.Abs(y.Values[c]).CompareTo(Math.Abs(x.Values[c]));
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