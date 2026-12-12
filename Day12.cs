using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
namespace AoC2026;

class Day12 : Puzzle
{

    class Room
    {
        public Room(char Id)
        {
            this.Id = Id;
        }
        public char Id;
        public Dictionary<Point2D, char> RecursiveSchematic = new();
        public HashSet<Point2D> MundaneHallways = new();
        public List<Path> MundanePaths = new();
        public List<List<Path>> RecursivePaths = new();

        public List<Path> Depth(int depth)
        {
            if (depth < 0) return MundanePaths;
            return RecursivePaths[depth];
        }
        
        public override string ToString() => $"Room {Id}";
    }

    record Path(PathEndpoint Start, PathEndpoint End, long cost)
    {
        
    }
    
    record PathEndpoint(Facing2D Side, long[] offsets)
    {
        private sealed class SideOffsetsEqualityComparer : IEqualityComparer<PathEndpoint>
        {
            public bool Equals(PathEndpoint? x, PathEndpoint? y)
            {
                if (ReferenceEquals(x, y)) return true;
                if (x is null) return false;
                if (y is null) return false;
                if (x.GetType() != y.GetType()) return false;
                return x.Side == y.Side && x.offsets.SequenceEqual(y.offsets);
            }
            public static int GetArrayHashCode(long[] array)
            {
                if (array == null) return 0;

                var hash = new HashCode();
                hash.AddBytes(MemoryMarshal.AsBytes(array.AsSpan()));
                return hash.ToHashCode();
            }
            
            public int GetHashCode(PathEndpoint obj)
            {
                return HashCode.Combine((int)obj.Side, GetArrayHashCode(obj.offsets));
            }
        }

        public static IEqualityComparer<PathEndpoint> SideOffsetsComparer { get; } = new SideOffsetsEqualityComparer();

        
        public virtual bool Equals(PathEndpoint? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Side == other.Side && offsets.SequenceEqual(other.offsets);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine((int)Side, offsets.GetHashCode());
        }

        public PathEndpoint Flip() => new(Side.Flip(), offsets);
        
        public PathEndpoint Deepen(long offset)
        {
            long[] deeper = new long[offsets.Length + 1];
            offsets.CopyTo(deeper, 0);
            deeper[offsets.Length] = offset;
            return new(Side, deeper);
        }
        
        public override string ToString() => $"PathEndpoint({Side}, {string.Join(",", offsets)})";
        
    }

    private int Size = 0;
    Dictionary<char, Room> Rooms = new();
    
    public override void Parse(string filename)
    {
        base.Parse(filename);
        Room currentlyReading = null;
        int y = 0;
        int mode = 0;
        foreach (var line in lines)
        {
            if (line.Trim().Length == 0)
            {
                Size = Math.Max(Size, y);
                mode++;
                y = 0;
                continue;
            }
            if (line.StartsWith("Room "))
            {
                currentlyReading = new Room(line[6]);
                Rooms[currentlyReading.Id] = currentlyReading;
                mode = 0;
                continue;
            }
            if (mode == 1)
            {
                for (int x = 0; x < line.Length; x++)
                {
                    currentlyReading.RecursiveSchematic[new(x, y)] = line[x];
                }
            }
            else if (mode == 2)
            {
                for (int x = 0; x < line.Length; x++)
                {
                    if (line[x] == '.')
                    {
                        currentlyReading.MundaneHallways.Add(new(x, y));
                    }
                }
            }
            else throw new Exception($"Unhandled input {line} {y} {mode} {currentlyReading}");

            y++;
        }
        Console.WriteLine($"Read {Rooms.Count} rooms of size {Size}");
        Console.WriteLine($"Precalculating paths");

        Queue<(Point2D, int)> queue = new();
        HashSet<Point2D> visited = new();
        
        foreach (var (name, room) in Rooms)
        {
            foreach (var face in Enum.GetValues<Facing2D>())
            {
                int startOffset = Size / 2;
                switch (face)
                {
                    case Facing2D.Up:
                        queue.Enqueue((new(Size / 2, 0), 1));
                        break;
                    case Facing2D.Down:
                        queue.Enqueue((new(Size / 2, Size - 1), 1));
                        break;
                    case Facing2D.Left:
                        queue.Enqueue((new(0, Size / 2), 1));
                        break;
                    case Facing2D.Right:
                        queue.Enqueue((new(Size - 1, Size / 2), 1));
                        break;
                    default: throw new Exception($"No start found {face}");
                }

                // Console.WriteLine($"Room {name} Facing {face} offset {startOffset} {queue.Peek()}");
                visited.Clear();
                while (queue.Count > 0)
                {
                    var (point, depth) = queue.Dequeue();
                    visited.Add(point);

                    foreach (var dir in Point2D.FacingToPointVector.Values)
                    {
                        var peek = dir + point;
                        if (!room.MundaneHallways.Contains(peek)) continue;
                        if (visited.Contains(peek)) continue;
                        visited.Add(peek);
                        if (peek.x == 0)
                        {
                            room.MundanePaths.Add(new(new(face, new long[]{startOffset}), new (Facing2D.Left, new long[]{peek.y}), depth));
                        }
                        else if (peek.x == Size - 1)
                        {
                            room.MundanePaths.Add(new(new(face, new long[]{startOffset}), new (Facing2D.Right, new long[]{peek.y}), depth));
                        }
                        else if (peek.y == 0)
                        {
                            room.MundanePaths.Add(new(new(face, new long[]{startOffset}), new (Facing2D.Up, new long[]{peek.x}), depth));
                        }
                        else if (peek.y == Size - 1)
                        {
                            room.MundanePaths.Add(new(new(face, new long[]{startOffset}), new (Facing2D.Down, new long[]{peek.x}), depth));
                        }
                        else
                        {
                            queue.Enqueue((peek, depth + 1));
                        }
                    }
                    
                }
            }

            Console.WriteLine($"Mundane Room {name}\n  {string.Join("\n  ", room.MundanePaths)}");
            
        }
    }

    private const int MAX_RECURSE = 9;

    public override void Part1()
    {
        for (int recurseDepth = 0; recurseDepth < MAX_RECURSE; recurseDepth++)
        {
            RecursivePathCalcuate(recurseDepth);
        }
        
        Console.WriteLine("======");
        var paths = Rooms['T'].Depth(MAX_RECURSE - 1)
            .Where(p => p.Start.Side == Facing2D.Left && p.End.Side == Facing2D.Right)
            .ToList();
        paths.Sort((a, b) => a.cost.CompareTo(b.cost));
        Console.WriteLine(string.Join("\n", paths));
        Console.WriteLine($"FINAL ANSWER: {paths[0].cost}");

    }
    
    void RecursivePathCalcuate(int recurseDepth)
    {
        Queue<(Point2D point, PathEndpoint entryPath, PathEndpoint startEntry, long cost)> queue = new();
        Dictionary<(Point2D Point2D, PathEndpoint EntryPoint, PathEndpoint startEntry), long> visited = new();
        foreach (var (name, room) in Rooms)
        {
            // Console.WriteLine($"Recursion {recurseDepth} - Room {name}");
            
            room.RecursivePaths.Add(new());
            var recursePaths = room.RecursivePaths[recurseDepth];
            foreach (var startDir in Enum.GetValues<Facing2D>())
            {
                void QueuePathsFromRoom(Point2D point, int x)
                {
                    var paths = Rooms[room.RecursiveSchematic[point]]
                        .Depth(recurseDepth - 1)
                        .Select(p => p.Start)
                        .DistinctBy(a => a, PathEndpoint.SideOffsetsComparer)
                        .Where(p => p.Side == startDir);
                    foreach (var path in paths)
                    {
                        // Console.WriteLine(path);
                        var entry = path.Deepen(x);
                        queue.Enqueue((point, path, entry, 0));
                    }
                }

                switch (startDir)
                {
                    case Facing2D.Up:
                        for (int x = 0; x < Size; x++)
                        {
                            var point = new Point2D(x, 0);
                            QueuePathsFromRoom(point, x);
                        }

                        break;
                    case Facing2D.Down:
                        for (int x = 0; x < Size; x++)
                        {
                            var point = new Point2D(x, Size - 1);
                            QueuePathsFromRoom(point, x);
                        }

                        break;
                    case Facing2D.Left:
                        for (int y = 0; y < Size; y++)
                        {
                            var point = new Point2D(0, y);
                            QueuePathsFromRoom(point, y);
                        }

                        break;
                    case Facing2D.Right:
                        for (int y = 0; y < Size; y++)
                        {
                            var point = new Point2D(Size - 1, y);
                            QueuePathsFromRoom(point, y);
                        }
                        break;
                }

                visited.Clear();
                while (queue.Count > 0)
                {
                    var (point, entering, startEntry, cost) = queue.Dequeue();
                    var hashKey = (point, entering, startEntry);
                    if (visited.TryGetValue(hashKey, out var visitedEntry) && visitedEntry < cost)
                    {
                        // Console.WriteLine($"Visited: {hashKey} -> {visitedEntry} < {cost}");
                        continue;
                    }
                    visited[hashKey] = cost;
                    // Console.WriteLine($"Recursion {recurseDepth} - {hashKey}: {cost}");

                    var paths = Rooms[room.RecursiveSchematic[point]]
                        .Depth(recurseDepth - 1)
                        .Where(p => p.Start.Equals(entering))
                        .ToList();
                    
                    // Console.WriteLine("STARTS: " + string.Join("\n        ", paths));

                    foreach (var path in paths)
                    {
                        var nextPoint = Point2D.FacingToPointVector[path.End.Side] + point;
                        if (room.RecursiveSchematic.TryGetValue(nextPoint, out var nextRoomChar))
                        {
                            var nextEntries = Rooms[nextRoomChar].Depth(recurseDepth - 1)
                                .Any(p => p.Start.Equals(path.End.Flip()));
                            if (nextEntries)
                            {
                                queue.Enqueue((nextPoint, path.End.Flip(), startEntry, cost + path.cost + 1));
                            }
                        }
                        if (point.x == 0 && path.End.Side == Facing2D.Left && !startEntry.Equals(path.End.Deepen(point.y)))
                        {
                            recursePaths.Add(new(startEntry, path.End.Deepen(point.y), cost + path.cost));
                        }
                        else if (point.x == Size - 1 && path.End.Side == Facing2D.Right && !startEntry.Equals(path.End.Deepen(point.x)))
                        {
                            recursePaths.Add(new(startEntry, path.End.Deepen(point.y), cost + path.cost));
                        }
                        if (point.y == 0 && path.End.Side == Facing2D.Up && !startEntry.Equals(path.End.Deepen(point.x)))
                        {
                            recursePaths.Add(new(startEntry, path.End.Deepen(point.x), cost + path.cost));
                        }
                        else if (point.y == Size - 1 && path.End.Side == Facing2D.Down && !startEntry.Equals(path.End.Deepen(point.x)))
                        {
                            recursePaths.Add(new(startEntry, path.End.Deepen(point.x), cost + path.cost));
                        }
                    }

                }
            }
            // Console.WriteLine("recursePaths:");
            // Console.WriteLine(string.Join("\n", recursePaths));
        }
        
    }

    // public override void Part2()
    // {
    // }
}