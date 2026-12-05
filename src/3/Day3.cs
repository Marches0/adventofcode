using AdventOfCode2026.Shared.Linq;

namespace AdventOfCode2026._3;

public static class Day3
{
    private static readonly List<TreeSquare> FoundTrees = [];
    private static readonly GoodDoubleEqualityComparer DoubleComparer = new(0.0001);
    
    public static int Solve(string path)
    {
        MistyForest forest = new(File.ReadAllLines(path));
        int squares = 0; 
        
        // 0,0 = top left. don't be fooled!
        /*foreach (TileDescription tree in forest.GetTrees())
        {
            squares += Part1(tree, forest);
        }*/
        
        // This is O(bad) but I hate elves
        // this took about 5s to run
        foreach (TileDescription tree in forest.GetTrees())
        {
            squares += Part2(tree, forest);
            //Console.WriteLine(tree);
        }
        
        return squares;
    }

    private static int Part1(TileDescription tree, MistyForest forest)
    {
        int squares = 0;
        // We only need to check everything to the right of the tree.
        // If we hit another tree, imagine those two trees as the top edges of the square and
        // look for the bottom two edges
        for (int x = tree.X + 1; x <= forest.Width; x++)
        {
            ForestTile content = forest[x, tree.Y];
            if (content == ForestTile.Tree 
                && IsTopOfTreeSquare(tree, new TileDescription(ForestTile.Tree, x, tree.Y), forest))
            {
                ++squares;
            }
            
        }
        
        return squares;
    }

    private static bool IsTopOfTreeSquare(TileDescription left, TileDescription right, MistyForest forest)
    {
        // It's a square. So the bottom edges should be
        // the same distance away that the top edges are from each other.
        int widthHeight = right.X - left.X;
        int y = left.Y + widthHeight;
        return forest[left.X,  y] == ForestTile.Tree
            && forest[right.X, y] == ForestTile.Tree;
    }

    private static int Part2(TileDescription tree, MistyForest forest)
    {
        int squares = 0;
        // For it to be a square, it needs two points an equal distance from it,
        // and a third point further
        // 1 -> sqrt(2)  = 1 * sqrt(2)
        // 2 -> sqrt(8)  = 2 * sqrt(2)
        // 4 -> sqrt(32) = 4 * sqrt(2)
        var distanceGroups = forest.GetTrees()
            .GroupBy(t => t.Distance(tree))
            .Where(g => g.Key > 0)
            .Select(g => (Distance: g.Key, ThirdPointDistance: g.Key * Math.Sqrt(2), Points: g.ToList()))
            .ToList();

        var potentials = distanceGroups
            .Join(distanceGroups,
                g1 => g1.Distance,
                g2 => g2.ThirdPointDistance,
                (g2, g1) => (TwoPoints: g1, MaybeThirdPoints: g2),
                DoubleComparer
            )
            .Where(x => x.TwoPoints.Points.Count >= 2) // Needs to actually have the candidate points
            .ToList();
        
        // Each distance which could start a square
        foreach (var maybe in potentials)
        {
            // Each actual pair, because there could be more than 2 points with the same
            // distance from the origin
            foreach ((TileDescription first, TileDescription second) pair in maybe.TwoPoints.Points.GetPermutations())
            {
                // Each potential third point, because there could be many
                // which are the same distance from the origin.
                foreach (TileDescription third in maybe.MaybeThirdPoints.Points)
                {
                    // Make sure it is the appropriate distance from both points to form the square
                    bool isSquare = DoubleComparer.Equals(pair.first.Distance(third), maybe.TwoPoints.Distance)
                        && DoubleComparer.Equals(pair.second.Distance(third), maybe.TwoPoints.Distance);

                    if (isSquare)
                    {
                        // Since we're yoloing our way through all the points we need to make sure
                        // we haven't already seen this square before
                        TreeSquare squareResult = new([tree, pair.first, pair.second, third]);
                        if (!FoundTrees.Contains(squareResult))
                        {
                            ++squares;
                            FoundTrees.Add(squareResult);
                        }
                    }
                }
            }
        }

        return squares;
    }
}

public record TreeSquare(List<TileDescription> Trees)
{
    public readonly List<TileDescription> Trees = Trees.OrderBy(t => t.X).ThenBy(t => t.Y).ToList();

    public virtual bool Equals(TreeSquare? other)
    {
        return other != null && Trees.SequenceEqual(other.Trees);
    }
}

public class GoodDoubleEqualityComparer : IEqualityComparer<double>
{
    private readonly double _delta;

    public GoodDoubleEqualityComparer(double delta)
    {
        _delta = delta;
    }
    
    public bool Equals(double x, double y)
    {
        return Math.Abs(x - y) <= _delta;
    }

    public int GetHashCode(double obj)
    {
        // force it to use Equals()
        return 0;
    }
}