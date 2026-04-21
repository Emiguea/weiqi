namespace Weiqi.Core;

public enum StoneColor
{
    None = 0,
    Black = 1,
    White = 2
}

public static class StoneColorExtensions
{
    public static StoneColor Opponent(this StoneColor color)
    {
        return color switch
        {
            StoneColor.Black => StoneColor.White,
            StoneColor.White => StoneColor.Black,
            _ => StoneColor.None
        };
    }
}
