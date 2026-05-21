using Godot;

namespace MyRTS.Units;

public partial class Unit : CharacterBody2D
{
    [Export] public float MovementSpeed { get; set; } = 180.0f;
    [Export] public float ArrivalDistance { get; set; } = 3.0f;
    [Export] public Color BodyColor { get; set; } = new(0.18f, 0.58f, 0.94f);
    [Export] public Color AccentColor { get; set; } = new(0.95f, 0.98f, 1.0f);

    private UnitMover _mover = null!;

    public override void _Ready()
    {
        _mover = new UnitMover(MovementSpeed, ArrivalDistance);
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 previousPosition = GlobalPosition;
        GlobalPosition = _mover.GetNextPosition(GlobalPosition, delta);
        Velocity = delta > 0.0 ? (GlobalPosition - previousPosition) / (float)delta : Vector2.Zero;

        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawCircle(new Vector2(0.0f, 7.0f), 15.0f, new Color(0.0f, 0.0f, 0.0f, 0.24f));
        DrawCircle(new Vector2(0.0f, -8.0f), 14.0f, BodyColor);
        DrawCircle(new Vector2(0.0f, -8.0f), 8.0f, AccentColor);
        DrawLine(new Vector2(-9.0f, 4.0f), new Vector2(9.0f, 4.0f), new Color(0.05f, 0.15f, 0.22f), 3.0f);

        if (!_mover.HasTarget)
        {
            return;
        }

        Vector2 localTarget = ToLocal(_mover.TargetPosition);
        DrawLine(Vector2.Zero, localTarget, new Color(0.20f, 0.78f, 0.42f, 0.65f), 2.0f);
        DrawCircle(localTarget, 5.0f, new Color(0.20f, 0.78f, 0.42f, 0.95f));
    }

    public void MoveTo(Vector2 worldPosition)
    {
        _mover.SetTarget(worldPosition);
        QueueRedraw();
    }
}
