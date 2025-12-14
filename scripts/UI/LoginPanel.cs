using Godot;
using WickedClient.Network;

namespace WickedClient.UI;

public partial class LoginPanel : Panel
{
	// UI Elements
	private LineEdit _usernameInput = null!;
	private LineEdit _passwordInput = null!;
	private Button _loginButton = null!;
	private Label _statusLabel = null!;
	
	// Network
	private NetworkClient _networkClient = null!;
	
	private bool _isChangingScene = false;
	
	public override void _Ready()
	{
		// Get UI references
		_usernameInput = GetNode<LineEdit>("MarginContainer/VBoxContainer/UsernameInput");
		_passwordInput = GetNode<LineEdit>("MarginContainer/VBoxContainer/PasswordInput");
		_loginButton = GetNode<Button>("MarginContainer/VBoxContainer/LoginButton");
		_statusLabel = GetNode<Label>("MarginContainer/VBoxContainer/StatusLabel");
		
		// Get NetworkClient
		_networkClient = NetworkClient.Instance;
		
		// Connect signals
		_loginButton.Pressed += OnLoginButtonPressed;
		_usernameInput.TextSubmitted += (text) => OnLoginButtonPressed();
		_passwordInput.TextSubmitted += (text) => OnLoginButtonPressed();
		
		// Network signals
		_networkClient.ConnectionSuccess += OnConnectionSuccess;
		_networkClient.ConnectionFailed += OnConnectionFailed;
		_networkClient.LoginSuccess += OnLoginSuccess;
		_networkClient.LoginFailed += OnLoginFailed;
		
		GD.Print("[LoginPanel] Ready");
	}
	
	public override void _ExitTree()
	{
		if (_networkClient != null)
		{
			_networkClient.ConnectionSuccess -= OnConnectionSuccess;
			_networkClient.ConnectionFailed -= OnConnectionFailed;
			_networkClient.LoginSuccess -= OnLoginSuccess;
			_networkClient.LoginFailed -= OnLoginFailed;
		}
	}
	
	private void OnLoginButtonPressed()
	{
		string username = _usernameInput.Text.Trim();
		string password = _passwordInput.Text.Trim();
		
		if (string.IsNullOrWhiteSpace(username))
		{
			_statusLabel.Text = "Username cannot be empty!";
			return;
		}
		
		if (string.IsNullOrWhiteSpace(password))
		{
			_statusLabel.Text = "Password cannot be empty!";
			return;
		}
		
		_statusLabel.Text = "Connecting...";
		_loginButton.Disabled = true;
		
		_networkClient.ConnectToServer();
	}
	
	private void OnConnectionSuccess()
	{
		_statusLabel.Text = "Connected! Logging in...";
		_networkClient.SendLogin(_usernameInput.Text, _passwordInput.Text);
	}
	
	private void OnConnectionFailed()
	{
		_statusLabel.Text = "Connection failed! Check server.";
		_loginButton.Disabled = false;
	}
	
	private void OnLoginSuccess(string welcomeMessage)
{
	if (_isChangingScene)
		return;
	
	_isChangingScene = true;
	
	GD.Print($"[LoginPanel] Login success: {welcomeMessage}");
	_statusLabel.Text = "Login successful!";
	
	// Disconnect signals
	_networkClient.ConnectionSuccess -= OnConnectionSuccess;
	_networkClient.ConnectionFailed -= OnConnectionFailed;
	_networkClient.LoginSuccess -= OnLoginSuccess;
	_networkClient.LoginFailed -= OnLoginFailed;
	
	// Byt till character selection
	GetTree().ChangeSceneToFile("res://scenes/login/character_selection.tscn");
}
	
	private void OnLoginFailed(string reason)
	{
		GD.Print($"[LoginPanel] Login failed: {reason}");
		_statusLabel.Text = $"Login failed: {reason}";
		_loginButton.Disabled = false;
	}
}
