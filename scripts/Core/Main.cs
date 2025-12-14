using Godot;

namespace WickedClient.Core;

public partial class Main : Node
{
	public override void _Ready()
	{
		GD.Print("[Main] Starting game...");
		
		// Ladda login screen
		CallDeferred(MethodName.LoadLoginScreen);
	}
	private void LoadLoginScreen()
	{
		GetTree().ChangeSceneToFile("res://scenes/login/login_screen.tscn");
	}
}
