using System.Text;

namespace AdventOfCode2026._3;

public class MistyForest
{
    private readonly ForestTile[,] _tiles;
    private readonly Lazy<string> _string;
    
    public int Width { get; }
    public int Height { get; }
    
    public MistyForest(IEnumerable<string> lines)
    {
        var contents = lines
            .Select(c => c.Select(ToTile).ToList())
            .ToList();
        
        Width = contents[0].Count;
        Height = contents.Count;
        
        _tiles = new ForestTile[Width, Height];
        
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _tiles[x, y] = contents[x][y];
            }
        }
        
        _string = new Lazy<string>(FullString);
    }
    
    public ForestTile this[int x, int y] => x < Width && y < Height
        ?_tiles[y, x]
        : ForestTile.Empty; // pretend out of bounds is empty

    /// <summary>
    ///  Returns tress left-to-right top-to-bottom
    /// </summary>
    /// <returns></returns>
    public IEnumerable<TileDescription> GetTrees()
    {
        for (int yy = 0; yy < Height; yy++)
        {
            for (int xx = 0; xx < Width; xx++)
            {
                ForestTile content = this[yy, xx];
                if (content == ForestTile.Tree)
                {
                    yield return new TileDescription(content, yy, xx);
                }
            }
        }
    }
    
    private static ForestTile ToTile(char content)
    {
        return content switch
        {
            '#' => ForestTile.Tree,
            '.' => ForestTile.Empty
        };
    }

    public override string ToString()
    {
        return _string.Value;
    }

    private string FullString()
    {
        StringBuilder sb = new();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                sb.Append(this[x, y] switch
                {
                    ForestTile.Empty => '.',
                    ForestTile.Tree => '#'
                });
            }

            sb.AppendLine();
        }
        
        return sb.ToString();
    }
}

public enum ForestTile
{
    Empty = 1,
    Tree
}

public record struct TileDescription(ForestTile Content, int X, int Y)
{
    public readonly double Distance(TileDescription other)
    {
        return Math.Sqrt(
            Math.Pow(X - other.X, 2) + 
            Math.Pow(Y - other.Y, 2)
        );
    }
};