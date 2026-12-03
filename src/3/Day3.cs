namespace AdventOfCode2026._3;

public static class Day3
{
    public static int Solve(string path)
    {
        MistyForest forest = new(File.ReadAllLines(path));

        // 0,0 = top left. don't be fooled!
        int squares = 0;
        foreach (TileDescription tree in forest.GetTrees())
        {
            squares += NumberOfTopLeftEdgesThisIsIn(tree, forest);
            Console.WriteLine(tree);
        }
        
        Console.WriteLine(forest.ToString());
        return squares;
    }

    private static int NumberOfTopLeftEdgesThisIsIn(TileDescription tree, MistyForest forest)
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
}