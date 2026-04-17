using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Weiqi.Core;

namespace Weiqi.WPF.Controls;

public class BoardControl : FrameworkElement
{
    private readonly VisualCollection _visuals;
    private Board? _board;
    private Position? _hoverPosition;
    private Position? _lastMovePosition;

    public int BoardSize { get; set; } = 19;
    public double CellSize { get; set; } = 30;
    public double StoneRadius { get; set; } = 13;
    public double Padding { get; set; } = 25;

    public static readonly DependencyProperty BoardProperty =
        DependencyProperty.Register(nameof(Board), typeof(Board), typeof(BoardControl),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty HoverPositionProperty =
        DependencyProperty.Register(nameof(HoverPosition), typeof(Position?), typeof(BoardControl),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty LastMovePositionProperty =
        DependencyProperty.Register(nameof(LastMovePosition), typeof(Position?), typeof(BoardControl),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public new Board? Board
    {
        get => (Board?)GetValue(BoardProperty);
        set => SetValue(BoardProperty, value);
    }

    public Position? HoverPosition
    {
        get => (Position?)GetValue(HoverPositionProperty);
        set => SetValue(HoverPositionProperty, value);
    }

    public Position? LastMovePosition
    {
        get => (Position?)GetValue(LastMovePositionProperty);
        set => SetValue(LastMovePositionProperty, value);
    }

    public event EventHandler<Position>? PositionClicked;

    public BoardControl()
    {
        _visuals = new VisualCollection(this);
        Focusable = true;
        Background = Brushes.Transparent;
    }

    protected override int VisualChildrenCount => _visuals.Count;

    protected override Visual GetVisualChild(int index) => _visuals[index];

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        _visuals.Clear();

        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            DrawBoardBackground(dc);
            DrawGridLines(dc);
            DrawStarPoints(dc);
            DrawStones(dc);
            DrawLastMoveMarker(dc);
            DrawHoverStone(dc);
        }
        _visuals.Add(visual);
    }

    private void DrawBoardBackground(DrawingContext dc)
    {
        var totalWidth = CellSize * (BoardSize - 1) + Padding * 2;
        var totalHeight = CellSize * (BoardSize - 1) + Padding * 2;

        dc.DrawRectangle(
            (SolidColorBrush)Application.Current.Resources["BoardBrush"],
            null,
            new Rect(0, 0, totalWidth, totalHeight));
    }

    private void DrawGridLines(DrawingContext dc)
    {
        var pen = new Pen((SolidColorBrush)Application.Current.Resources["LineBrush"], 1);
        pen.Freeze();

        for (int i = 0; i < BoardSize; i++)
        {
            var x = Padding + i * CellSize;
            dc.DrawLine(pen,
                new Point(x, Padding),
                new Point(x, Padding + (BoardSize - 1) * CellSize));
        }

        for (int i = 0; i < BoardSize; i++)
        {
            var y = Padding + i * CellSize;
            dc.DrawLine(pen,
                new Point(Padding, y),
                new Point(Padding + (BoardSize - 1) * CellSize, y));
        }
    }

    private void DrawStarPoints(DrawingContext dc)
    {
        var brush = (SolidColorBrush)Application.Current.Resources["LineBrush"];
        var starRadius = 3.5;

        var starPositions = GetStarPositions();
        foreach (var pos in starPositions)
        {
            var point = PositionToPoint(pos);
            dc.DrawEllipse(brush, null, point, starRadius, starRadius);
        }
    }

    private List<Position> GetStarPositions()
    {
        var positions = new List<Position>();

        if (BoardSize == 19)
        {
            int[] indices = { 3, 9, 15 };
            foreach (var i in indices)
                foreach (var j in indices)
                    positions.Add(new Position(i, j));
        }
        else if (BoardSize == 13)
        {
            int[] indices = { 3, 6, 9 };
            foreach (var i in indices)
                foreach (var j in indices)
                    positions.Add(new Position(i, j));
        }
        else if (BoardSize == 9)
        {
            positions.Add(new Position(2, 2));
            positions.Add(new Position(2, 6));
            positions.Add(new Position(4, 4));
            positions.Add(new Position(6, 2));
            positions.Add(new Position(6, 6));
        }

        return positions;
    }

    private void DrawStones(DrawingContext dc)
    {
        if (Board == null) return;

        for (int y = 0; y < BoardSize; y++)
        {
            for (int x = 0; x < BoardSize; x++)
            {
                var color = Board[x, y];
                if (color != StoneColor.None)
                {
                    var pos = new Position(x, y);
                    DrawStone(dc, pos, color);
                }
            }
        }
    }

    private void DrawStone(DrawingContext dc, Position pos, StoneColor color)
    {
        var point = PositionToPoint(pos);
        var brush = color == StoneColor.Black
            ? (SolidColorBrush)Application.Current.Resources["BlackStoneBrush"]
            : (SolidColorBrush)Application.Current.Resources["WhiteStoneBrush"];

        dc.DrawEllipse(brush, new Pen(Brushes.Black, 0.5), point, StoneRadius, StoneRadius);

        if (color == StoneColor.White)
        {
            var highlightPen = new Pen(Brushes.LightGray, 0.5);
            dc.DrawEllipse(null, highlightPen, point, StoneRadius - 1, StoneRadius - 1);
        }
        else
        {
            var highlightBrush = new RadialGradientBrush(
                Colors.LightGray,
                Colors.Transparent)
            {
                Center = new Point(0.3, 0.3),
                RadiusX = 0.5,
                RadiusY = 0.5
            };
            dc.DrawEllipse(highlightBrush, null,
                new Point(point.X - 3, point.Y - 3), StoneRadius * 0.4, StoneRadius * 0.4);
        }
    }

    private void DrawLastMoveMarker(DrawingContext dc)
    {
        if (LastMovePosition == null || Board == null) return;

        var color = Board[LastMovePosition.Value];
        if (color == StoneColor.None) return;

        var point = PositionToPoint(LastMovePosition.Value);
        var markerColor = color == StoneColor.Black ? Colors.White : Colors.Red;
        var markerBrush = new SolidColorBrush(markerColor);

        dc.DrawRectangle(markerBrush, null,
            new Rect(point.X - 3, point.Y - 3, 6, 6));
    }

    private void DrawHoverStone(DrawingContext dc)
    {
        if (HoverPosition == null) return;

        var pos = HoverPosition.Value;
        if (!pos.IsValid(BoardSize)) return;

        if (Board != null && Board[pos] != StoneColor.None)
            return;

        var point = PositionToPoint(pos);
        var brush = new SolidColorBrush(Colors.Gray) { Opacity = 0.4 };

        dc.DrawEllipse(brush, null, point, StoneRadius, StoneRadius);
    }

    public Point PositionToPoint(Position pos)
    {
        return new Point(
            Padding + pos.X * CellSize,
            Padding + pos.Y * CellSize);
    }

    public Position? PointToPosition(Point point)
    {
        var x = (int)Math.Round((point.X - Padding) / CellSize);
        var y = (int)Math.Round((point.Y - Padding) / CellSize);

        var pos = new Position(x, y);
        if (!pos.IsValid(BoardSize)) return null;

        var actualPoint = PositionToPoint(pos);
        var distance = Math.Sqrt(
            Math.Pow(point.X - actualPoint.X, 2) +
            Math.Pow(point.Y - actualPoint.Y, 2));

        if (distance > CellSize * 0.6) return null;

        return pos;
    }

    protected override void OnMouseDown(System.Windows.Input.MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();

        var pos = PointToPosition(e.GetPosition(this));
        if (pos.HasValue)
        {
            PositionClicked?.Invoke(this, pos.Value);
        }
    }

    protected override void OnMouseMove(System.Windows.Input.MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var pos = PointToPosition(e.GetPosition(this));
        HoverPosition = pos;
    }

    protected override void OnMouseLeave(System.Windows.Input.MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        HoverPosition = null;
    }
}
