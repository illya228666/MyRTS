using System.Linq;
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

    public override async void _Ready()
    {
        _selectedUnit = GetNode<Unit>(UnitPath);
        _gridField = GetNode<IsoGridField>(GridFieldPath);

        if (!OS.GetCmdlineUserArgs().Contains("--smoke-test"))
        {
            return;
        }

        Vector2 smokeTarget = _gridField.ToGlobal(_gridField.GridToLocal(new Vector2(2.0f, 2.0f)));
        _selectedUnit.MoveTo(smokeTarget);

        await ToSignal(GetTree().CreateTimer(1.5), SceneTreeTimer.SignalName.Timeout);

        float distanceToTarget = _selectedUnit.GlobalPosition.DistanceTo(smokeTarget);
        int exitCode = distanceToTarget <= 5.0f ? 0 : 1;

        if (exitCode != 0)
        {
            GD.PushError($"Smoke test failed: unit stopped {distanceToTarget:0.00} units away from target.");
        }

        GetTree().Quit(exitCode);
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
