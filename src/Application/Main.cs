using Godot;
using MyRTS.Units;
using MyRTS.World;

namespace MyRTS.Application;

public partial class Main : Node2D
{
    private const string UnitPath = "World/Unit";
    private const string GridFieldPath = "World/IsoGridField";

    private Unit _selectedUnit = null!;
    private IsoGridField _gridField = null!;

    public override void _Ready()
    {
        _selectedUnit = GetNode<Unit>(UnitPath);
        _gridField = GetNode<IsoGridField>(GridFieldPath);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton mouseButton || !mouseButton.Pressed)
        {
            return;
        }

        if (mouseButton.ButtonIndex is not MouseButton.Left and not MouseButton.Right)
        {
            return;
        }

        Vector2 targetPosition = GetGlobalMousePosition();

        if (!_gridField.ContainsWorldPosition(targetPosition))
        {
            return;
        }

        _selectedUnit.MoveTo(targetPosition);
        GetViewport().SetInputAsHandled();
    }
}
