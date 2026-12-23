using Godot;

namespace Bonnies.scripts;

public static class InputActions
{
    public static readonly StringName MoveLeft = "move_left";
    public static readonly StringName MoveRight = "move_right";
    public static readonly StringName MoveUp = "move_up";
    public static readonly StringName MoveDown = "move_down";
    
    public static readonly StringName Shoot = "shoot";
}

public static class Groups
{
    public static readonly StringName SpawnLayer = "spawn_layer";
}