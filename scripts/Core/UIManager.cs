using Godot;

namespace WickedClient.Core;

/// <summary>
/// Hanterar UI state och scene transitions
/// AutoLoad singleton
/// </summary>
public partial class UIManager : CanvasLayer
{
	public static UIManager Instance { get; private set; } = null!;
	
	// Current state
	public enum UIState
	{
		None,
		Login,
		CharacterSelection,
		InGame
	}
	
	public UIState CurrentState { get; private set; } = UIState.None;
	
	// Signals
	[Signal]
	public delegate void StateChangedEventHandler(UIState newState);
	
	public override void _Ready()
	{
		Instance = this;
		GD.Print("[UIManager] Initialized as AutoLoad");
	}
	
	/// <summary>
	/// Byt UI state
	/// </summary>
	public void ChangeState(UIState newState)
	{
		GD.Print($"[UIManager] State change: {CurrentState} → {newState}");
		
		CurrentState = newState;
		EmitSignal(SignalName.StateChanged, (int)newState);
	}
	
	/// <summary>
	/// Show loading screen
	/// </summary>
	public void ShowLoading(string message = "Loading...")
	{
		GD.Print($"[UIManager] Loading: {message}");
		// TODO: Visa loading screen
	}
	
	/// <summary>
	/// Hide loading screen
	/// </summary>
	public void HideLoading()
	{
		GD.Print("[UIManager] Loading complete");
		// TODO: Göm loading screen
	}
}
