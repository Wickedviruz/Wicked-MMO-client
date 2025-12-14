using Godot;
using WickedClient.Network;

namespace WickedClient.UI;

public partial class GameUI : Control
{
	// UI Elements
	private RichTextLabel _chatLog = null!;
	private LineEdit _chatInput = null!;
	private Button _sendButton = null!;
	
	// Network
	private NetworkClient _networkClient = null!;
	
	public override void _Ready()
	{
		// Get UI references
		_chatLog = GetNode<RichTextLabel>("MarginContainer/VBoxContainer/ChatLog");
		_chatInput = GetNode<LineEdit>("MarginContainer/VBoxContainer/HBoxContainer/ChatInput");
		_sendButton = GetNode<Button>("MarginContainer/VBoxContainer/HBoxContainer/SendButton");
		
		// Get NetworkClient singleton
		_networkClient = NetworkClient.Instance;
		
		// Connect signals
		_sendButton.Pressed += OnSendButtonPressed;
		_chatInput.TextSubmitted += OnChatInputSubmitted;
		
		// Network signals
		_networkClient.ChatReceived += OnChatReceived;
		
		GD.Print("[GameUI] Ready");
		
		var characterName = _networkClient.CurrentCharacterName ?? "Unknown";
		var characterLevel = _networkClient.CurrentCharacter?["Level"].AsInt32() ?? 1;
		var characterClass = _networkClient.CurrentCharacter?["Class"].AsString() ?? "Warrior";
		
		//AddChatMessage("System", $"Welcome, {characterName} (Level {characterLevel} {characterClass})!");
	}
	
	private void OnSendButtonPressed()
	{
		GD.Print("[GameUI] Send button pressed!");
		SendChatMessage();
	}
	
	private void OnChatInputSubmitted(string text)
	{
		SendChatMessage();
	}
	
	private void SendChatMessage()
	{
		string message = _chatInput.Text.Trim();
		
		 GD.Print($"[GameUI] Trying to send: '{message}'");
		
		if (string.IsNullOrWhiteSpace(message))
		{
			GD.Print("[GameUI] Message is empty, not sending");
			return;
		}
		// Send to server
		_networkClient.SendChat(message);
		
		// Clear input
		_chatInput.Text = "";
		_chatInput.GrabFocus();
	}
	
	private void OnChatReceived(string fromPlayer, string message)
	{
		// Add to chat log med färg
		string timestamp = System.DateTime.Now.ToString("HH:mm:ss");
		_chatLog.AppendText($"[color=gray][{timestamp}][/color] ");
		_chatLog.AppendText($"[color=cyan]{fromPlayer}[/color]: ");
		_chatLog.AppendText($"{message}\n");
	}
}
