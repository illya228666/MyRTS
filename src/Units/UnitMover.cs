using Godot;

namespace MyRTS.Units;

public sealed class UnitMover
{
    private Vector2? _targetPosition;

    public UnitMover(float movementSpeed, float arrivalDistance)
    {
        MovementSpeed = Mathf.Max(0.0f, movementSpeed);
        ArrivalDistance = Mathf.Max(0.0f, arrivalDistance);
    }

    public float MovementSpeed { get; }
    public float ArrivalDistance { get; }
    public bool HasTarget => _targetPosition.HasValue;
    public Vector2 TargetPosition => _targetPosition ?? Vector2.Zero;

    public void SetTarget(Vector2 worldPosition)
    {
        _targetPosition = worldPosition;
    }

    public void Stop()
    {
        _targetPosition = null;
    }

    public Vector2 GetNextPosition(Vector2 currentPosition, double delta)
    {
        if (!_targetPosition.HasValue || MovementSpeed <= 0.0f)
        {
            return currentPosition;
        }

        Vector2 targetPosition = _targetPosition.Value;
        Vector2 toTarget = targetPosition - currentPosition;
        float distance = toTarget.Length();

        if (distance <= ArrivalDistance)
        {
            Stop();
            return targetPosition;
        }

        float maxStep = MovementSpeed * (float)delta;

        if (maxStep >= distance)
        {
            Stop();
            return targetPosition;
        }

        return currentPosition + toTarget.Normalized() * maxStep;
    }
}
