using System.Windows;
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
    public double CellSize { get; set; } = 32;
    public double StoneRadius { get; set; } = 14;
    public double Padding { get; set; } = 30;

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
        var centerX = totalWidth / 2;
        var centerY = totalHeight / 2;
        var maxRadius = Math.Max(centerX, centerY);

        var boardBrush = new RadialGradientBrush
        {
            Center = new Point(0.5, 0.5),
            RadiusX = 0.8,
            RadiusY = 0.8
        };
        boardBrush.GradientStops.Add(new GradientStop(Color.FromRgb(232, 195, 126), 0.0));
        boardBrush.GradientStops.Add(new GradientStop(Color.FromRgb(221, 184, 112), 0.5));
        boardBrush.GradientStops.Add(new GradientStop(Color.FromRgb(201, 164, 92), 1.0));

        dc.DrawRoundedRectangle(boardBrush, null, new Rect(0, 0, totalWidth, totalHeight), 4, 4);
    }

    private void DrawGridLines(DrawingContext dc)
    {
        var lineColor = Color.FromRgb(74, 53, 32);
        var pen = new Pen(new SolidColorBrush(lineColor), 1);
        pen.Freeze();

        var outerPen = new Pen(new SolidColorBrush(lineColor), 1.5);
        outerPen.Freeze();

        for (int i = 0; i < BoardSize; i++)
        {
            var x = Padding + i * CellSize;
            var currentPen = (i == 0 || i == BoardSize - 1) ? outerPen : pen;

            dc.DrawLine(currentPen,
                new Point(x, Padding),
                new Point(x, Padding + (BoardSize - 1) * CellSize));
        }

        for (int i = 0; i < BoardSize; i++)
        {
            var y = Padding + i * CellSize;
            var currentPen = (i == 0 || i == BoardSize - 1) ? outerPen : pen;

            dc.DrawLine(currentPen,
                new Point(Padding, y),
                new Point(Padding + (BoardSize - 1) * CellSize, y));
        }
    }

    private void DrawStarPoints(DrawingContext dc)
    {
        var starColor = Color.FromRgb(61, 43, 23);
        var brush = new SolidColorBrush(starColor);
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

        if (color == StoneColor.Black)
        {
            DrawBlackStone(dc, point);
        }
        else
        {
            DrawWhiteStone(dc, point);
        }
    }

    private void DrawBlackStone(DrawingContext dc, Point center)
    {
        var r = StoneRadius;

        var shadowBrush = new SolidColorBrush(Color.FromArgb(60, 0, 0, 0));
        dc.DrawEllipse(shadowBrush, null,
            new Point(center.X + 1.5, center.Y + 1.5), r, r);

        var mainBrush = new RadialGradientBrush
        {
            Center = new Point(0.3, 0.3),
            RadiusX = 0.9,
            RadiusY = 0.9
        };
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(80, 80, 80), 0.0));
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(50, 50, 50), 0.15));
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(30, 30, 30), 0.4));
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(15, 15, 15), 0.8));
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(5, 5, 5), 1.0));

        dc.DrawEllipse(mainBrush, null, center, r, r);

        var highlightBrush = new RadialGradientBrush
        {
            Center = new Point(0.2, 0.2),
            RadiusX = 0.6,
            RadiusY = 0.6
        };
        highlightBrush.GradientStops.Add(new GradientStop(Color.FromArgb(180, 120, 120, 120), 0.0));
        highlightBrush.GradientStops.Add(new GradientStop(Color.FromArgb(100, 80, 80, 80), 0.3));
        highlightBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));

        dc.DrawEllipse(highlightBrush, null,
            new Point(center.X - r * 0.3, center.Y - r * 0.3), r * 0.5, r * 0.5);
    }

    private void DrawWhiteStone(DrawingContext dc, Point center)
    {
        var r = StoneRadius;

        var shadowBrush = new SolidColorBrush(Color.FromArgb(40, 0, 0, 0));
        dc.DrawEllipse(shadowBrush, null,
            new Point(center.X + 1.0, center.Y + 1.0), r, r);

        var mainBrush = new RadialGradientBrush
        {
            Center = new Point(0.25, 0.25),
            RadiusX = 0.9,
            RadiusY = 0.9
        };
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(255, 255, 255), 0.0));
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(250, 250, 245), 0.2));
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(240, 240, 230), 0.5));
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(225, 225, 215), 0.8));
        mainBrush.GradientStops.Add(new GradientStop(Color.FromRgb(210, 210, 200), 1.0));

        dc.DrawEllipse(mainBrush, null, center, r, r);

        var outlinePen = new Pen(new SolidColorBrush(Color.FromRgb(160, 160, 150)), 0.8);
        dc.DrawEllipse(null, outlinePen, center, r, r);

        var highlightBrush = new RadialGradientBrush
        {
            Center = new Point(0.3, 0.3),
            RadiusX = 0.5,
            RadiusY = 0.5
        };
        highlightBrush.GradientStops.Add(new GradientStop(Color.FromArgb(120, 255, 255, 255), 0.0));
        highlightBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 1.0));

        dc.DrawEllipse(highlightBrush, null,
            new Point(center.X - r * 0.35, center.Y - r * 0.35), r * 0.45, r * 0.45);
    }

    private void DrawLastMoveMarker(DrawingContext dc)
    {
        if (LastMovePosition == null || Board == null) return;

        var color = Board[LastMovePosition.Value];
        if (color == StoneColor.None) return;

        var point = PositionToPoint(LastMovePosition.Value);
        var markerSize = 5;

        if (color == StoneColor.Black)
        {
            var markerBrush = new SolidColorBrush(Color.FromRgb(255, 255, 255));
            var markerPen = new Pen(new SolidColorBrush(Color.FromRgb(180, 180, 180)), 0.5);
            dc.DrawRectangle(markerBrush, markerPen,
                new Rect(point.X - markerSize, point.Y - markerSize, markerSize * 2, markerSize * 2));
        }
        else
        {
            var markerBrush = new SolidColorBrush(Color.FromRgb(200, 50, 50));
            dc.DrawRectangle(markerBrush, null,
                new Rect(point.X - markerSize, point.Y - markerSize, markerSize * 2, markerSize * 2));
        }
    }

    private void DrawHoverStone(DrawingContext dc)
    {
        if (HoverPosition == null) return;

        var pos = HoverPosition.Value;
        if (!pos.IsValid(BoardSize)) return;

        if (Board != null && Board[pos] != StoneColor.None)
            return;

        var point = PositionToPoint(pos);

        var hoverBrush = new RadialGradientBrush
        {
            Center = new Point(0.3, 0.3),
            RadiusX = 0.8,
            RadiusY = 0.8,
            Opacity = 0.4
        };
        hoverBrush.GradientStops.Add(new GradientStop(Color.FromRgb(100, 100, 100), 0.0));
        hoverBrush.GradientStops.Add(new GradientStop(Color.FromRgb(60, 60, 60), 1.0));

        dc.DrawEllipse(hoverBrush, null, point, StoneRadius, StoneRadius);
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
