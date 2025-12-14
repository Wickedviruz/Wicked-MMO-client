using Godot;
using System.Collections.Generic;
using WickedClient.Network;

namespace WickedClient.UI;

public partial class CharacterSelection : Control
{
	// UI Elements
	private GridContainer _characterTable = null!;
	private Button _createButton = null!;
	private Button _okButton = null!;
	private Button _logoutButton = null!;
	private Label _statusLabel = null!;
	
	// Network
	private NetworkClient _networkClient = null!;
	
	// State
	private List<Godot.Collections.Dictionary> _characters = new();
	private int _selectedCharacterId = -1;
	
	public override void _Ready()
	{
		// Get UI references
		var vbox = GetNode<VBoxContainer>("CenterContainer/MainPanel/MarginContainer/VBoxContainer");
		_characterTable = vbox.GetNode<GridContainer>("CharacterTable");
		
		var buttonsHBox = vbox.GetNode<HBoxContainer>("ButtonsHBox");
		_createButton = buttonsHBox.GetNode<Button>("CreateButton");
		_okButton = buttonsHBox.GetNode<Button>("OkButton");
		_logoutButton = buttonsHBox.GetNode<Button>("LogoutButton");
		
		_statusLabel = vbox.GetNode<Label>("StatusLabel");
		
		// Get NetworkClient
		_networkClient = NetworkClient.Instance;
		
		// Connect button signals
		_createButton.Pressed += OnCreateButtonPressed;
		_okButton.Pressed += OnOkButtonPressed;
		_logoutButton.Pressed += OnLogoutButtonPressed;
		
		// Connect network signals
		_networkClient.CharacterListReceived += OnCharacterListReceived;
		_networkClient.CharacterSelected += OnCharacterSelected;
		_networkClient.CharacterCreated += OnCharacterCreated;
		_networkClient.CharacterDeleted += OnCharacterDeleted;
		
		GD.Print("[CharacterSelection] Ready");
		_statusLabel.Text = "Loading characters...";
		_networkClient.SendRequestCharList();
		
	}
	
	public override void _ExitTree()
	{
		GD.Print("[CharacterSelection] Exiting - cleaning up signals");
		
		if (_networkClient != null)
		{
			_networkClient.CharacterListReceived -= OnCharacterListReceived;
			_networkClient.CharacterSelected -= OnCharacterSelected;
			_networkClient.CharacterCreated -= OnCharacterCreated;
			_networkClient.CharacterDeleted -= OnCharacterDeleted;
		}
	}

	/// Ladda characters från NetworkClient eller begär från server
	private void LoadCharacters()
	{
		// För nu: Visa tomt
		// I nästa steg kommer vi cacha character list
		_statusLabel.Text = "No characters. Create one to begin!";
	}
	
	/// Ta emot character list från server
	private void OnCharacterListReceived(Godot.Collections.Array<Godot.Collections.Dictionary> characters)
	{
		GD.Print($"[CharacterSelection] Received {characters.Count} characters");
		
		_characters.Clear();
		foreach (var character in characters)
		{
			_characters.Add(character);
			GD.Print($"[CharacterSelection] Received {character}");
		}
		
		RebuildCharacterList();
	}
	
	/// Bygg om character listan i UI
	private void RebuildCharacterList()
	{
		// Ta bort alla existerande character rows (behåll headers)
		var children = _characterTable.GetChildren();
		for (int i = 3; i < children.Count; i++) // Skip första 3 (headers)
		{
			children[i].QueueFree();
		}
		
		if (_characters.Count == 0)
		{
			_statusLabel.Text = "No characters. Create one to begin!";
			return;
		}
		
		_statusLabel.Text = $"{_characters.Count} character(s) found. Select one to continue.";
		
		// Lägg till character rows
		foreach (var character in _characters)
		{
			int charId = (int)character["Id"];
			string charName = (string)character["Name"];
			int charLevel = (int)character["Level"];
			string charClass = (string)character["Class"];
			
			// Column 1: Name (Button för selection)
			var nameButton = new Button();
			nameButton.Text = charName;
			nameButton.CustomMinimumSize = new Vector2(350, 40);
			nameButton.Pressed += () => OnCharacterClicked(charId);
			_characterTable.AddChild(nameButton);
			
			// Column 2: Level (Label)
			var levelLabel = new Label();
			levelLabel.Text = charLevel.ToString();
			levelLabel.CustomMinimumSize = new Vector2(100, 40);
			levelLabel.VerticalAlignment = VerticalAlignment.Center;
			_characterTable.AddChild(levelLabel);
			
			// Column 3: Class (Label)
			var classLabel = new Label();
			classLabel.Text = charClass;
			classLabel.CustomMinimumSize = new Vector2(200, 40);
			classLabel.VerticalAlignment = VerticalAlignment.Center;
			_characterTable.AddChild(classLabel);
		}
	}
	
	/// Character clicked in list
	private void OnCharacterClicked(int characterId)
	{
		_selectedCharacterId = characterId;
		_okButton.Disabled = false;
		
		var character = _characters.Find(c => (int)c["Id"] == characterId);
		if (character != null)
		{
			_statusLabel.Text = $"Selected: {character["Name"]} (Level {character["Level"]})";
		}
	}
	
	/// Create button pressed
	private void OnCreateButtonPressed()
	{
		GD.Print("[CharacterSelection] Create button pressed");
		// TODO: Visa create character popup
		_statusLabel.Text = "Create character popup - Coming soon!";
	}
	
	/// Ok button pressed - Select character and enter game
	private void OnOkButtonPressed()
	{
		if (_selectedCharacterId == -1)
		{
			_statusLabel.Text = "Please select a character!";
			return;
		}
		
		GD.Print($"[CharacterSelection] Selecting character ID: {_selectedCharacterId}");
		_statusLabel.Text = "Entering game...";
		
		// Skicka till server
		_networkClient.SendSelectCharacter(_selectedCharacterId);
		GetTree().ChangeSceneToFile("res://scenes/game/GameWorld.tscn");
	}

	/// Logout button pressed - Logout
	private void OnLogoutButtonPressed()
	{
		GD.Print("[CharacterSelection] logout pressed - logging out");
		_networkClient.Disconnect();
		GetTree().ChangeSceneToFile("res://scenes/login/login_screen.tscn");
	}
	
	/// <summary>
	/// Character selected - enter game
	/// </summary>
	private void OnCharacterSelected(Godot.Collections.Dictionary character)
	{
		GD.Print($"[CharacterSelection] Character selected: {character["Name"]}");
		
		// TODO: Spara character data i GameState
		
		// Gå till game world
		GetTree().ChangeSceneToFile("res://scenes/game/game_world.tscn");
	}
	
	/// <summary>
	/// Character created - refresh list
	/// </summary>
	private void OnCharacterCreated(Godot.Collections.Dictionary character)
	{
		GD.Print($"[CharacterSelection] Character created: {character["Name"]}");
		_statusLabel.Text = $"Character '{character["Name"]}' created!";
		
		// Lägg till i listan
		_characters.Add(character);
		RebuildCharacterList();
	}
	
	/// <summary>
	/// Character deleted - refresh list
	/// </summary>
	private void OnCharacterDeleted(int characterId, bool success, string message)
	{
		if (success)
		{
			GD.Print($"[CharacterSelection] Character {characterId} deleted");
			_statusLabel.Text = message;
			
			// Ta bort från listan
			_characters.RemoveAll(c => (int)c["Id"] == characterId);
			RebuildCharacterList();
			
			_selectedCharacterId = -1;
			_okButton.Disabled = true;
		}
		else
		{
			_statusLabel.Text = $"Delete failed: {message}";
		}
	}
}
