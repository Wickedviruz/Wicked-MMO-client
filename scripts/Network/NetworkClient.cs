using Godot;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using WickedClient.Core;
using WickedClient.Network.Packets;

namespace WickedClient.Network;

public partial class NetworkClient : Node
{
	public static NetworkClient Instance { get; private set; } = null!;
	
	private string _serverIp = "127.0.0.1";
	private int _serverPort = 7777;
	
	private TcpClient? _client;
	private NetworkStream? _stream;
	private bool _isConnected = false;
	private Godot.Collections.Dictionary? _currentCharacter = null;
	public Godot.Collections.Dictionary? CurrentCharacter => _currentCharacter;
	public string? CurrentCharacterName => _currentCharacter?["Name"].AsString();
	public int? CurrentCharacterId => _currentCharacter?["Id"].AsInt32();
	
	// ===== SIGNALS =====
	
	[Signal]
	public delegate void ConnectionSuccessEventHandler();
	
	[Signal]
	public delegate void ConnectionFailedEventHandler();
	
	[Signal]
	public delegate void LoginSuccessEventHandler(string welcomeMessage);
	
	[Signal]
	public delegate void LoginFailedEventHandler(string reason);
	
	[Signal]
	public delegate void ChatReceivedEventHandler(string fromPlayer, string message);
	
	[Signal]
	public delegate void CharacterListReceivedEventHandler(Godot.Collections.Array<Godot.Collections.Dictionary> characters);
	
	[Signal]
	public delegate void CharacterSelectedEventHandler(Godot.Collections.Dictionary character);
	
	[Signal]
	public delegate void CharacterCreatedEventHandler(Godot.Collections.Dictionary character);
	
	[Signal]
	public delegate void CharacterDeletedEventHandler(int characterId, bool success, string message);
	
	[Signal]
	public delegate void PlayerSpawnedEventHandler(int playerId, string name, int x, int y);

	[Signal]
	public delegate void PlayerMovedEventHandler(int playerId, int x, int y);

	[Signal]
	public delegate void PlayerDespawnedEventHandler(int playerId);
	
	public override void _Ready()
	{
		Instance = this;
		GD.Print("[NetworkClient] Ready (autoload)");
	}
	
	public override void _Process(double delta)
	{
		if (_isConnected && _stream != null && _stream.DataAvailable)
		{
			ReceivePacket();
		}
	}
	
	// ===== CONNECTION =====
	
	public async void ConnectToServer()
	{
		GD.Print($"[{Timestamp()}][NetworkClient] Connecting to {_serverIp}:{_serverPort}");
		
		try
		{
			if (_client != null)
			{
				_stream?.Close();
				_client?.Close();
				_client = null;
				_stream = null;
			}
			_client = new TcpClient();
			await _client.ConnectAsync(_serverIp, _serverPort);
			_stream = _client.GetStream();
			_isConnected = true;
			
			GD.Print($"[{Timestamp()}][NetworkClient] Connected!");
			EmitSignal(SignalName.ConnectionSuccess);
		}
		catch (Exception ex)
		{
			GD.PrintErr($"[{Timestamp()}] [NetworkClient] Connection failed: {ex.Message}");
			EmitSignal(SignalName.ConnectionFailed);
		}
	}
	
	public void Disconnect()
	{
		if (_client != null)
		{
			_stream?.Close();
			_client.Close();
			_client = null;
			_stream = null;
			_isConnected = false;
			GD.Print($"[{Timestamp()}][NetworkClient] Disconnected");
		}
	}
	
	private static string Timestamp()
	{
		return System.DateTime.Now.ToString("HH:mm:ss.fff");
	}
	
	// ===== SEND =====
	
	private void SendBytes(byte[] data)
	{
		if (!_isConnected || _stream == null)
		{
			GD.PrintErr("[NetworkClient] Cannot send - not connected");
			return;
		}
		
		try
		{
			_stream.Write(data, 0, data.Length);
		}
		catch (Exception ex)
		{
			GD.PrintErr($"[NetworkClient] Send error: {ex.Message}");
		}
	}
	
	public void SendLogin(string username, string password)
	{
		GD.Print($"[NetworkClient] Sending login: {username}");
		var msg = PacketHandler.WriteLogin(username, password);
		SendBytes(msg.GetBytes());
	}
	
	public void SendChat(string message)
	{
		var msg = PacketHandler.WriteChat(message);
		SendBytes(msg.GetBytes());
	}
	public void SendRequestCharList()
	{
		GD.Print($"[{Timestamp()}] [NetworkClient] Requesting character list");
		var msg = PacketHandler.WriteRequestCharList();
		SendBytes(msg.GetBytes());
	}
	
	// ===== NY: CHARACTER SELECTION SENDS =====
	
	public void SendSelectCharacter(int characterId)
	{
		GD.Print($"[NetworkClient] Selecting character ID: {characterId}");
		var msg = PacketHandler.WriteSelectCharacter(characterId);
		SendBytes(msg.GetBytes());
	}
	
	public void SendCreateCharacter(string name, string characterClass)
	{
		GD.Print($"[NetworkClient] Creating character: {name} ({characterClass})");
		var msg = PacketHandler.WriteCreateCharacter(name, characterClass);
		SendBytes(msg.GetBytes());
	}
	
	public void SendDeleteCharacter(int characterId, string password)
	{
		GD.Print($"[NetworkClient] Deleting character ID: {characterId}");
		var msg = PacketHandler.WriteDeleteCharacter(characterId, password);
		SendBytes(msg.GetBytes());
	}
	
	// ===== RECEIVE =====
	
	private void ReceivePacket()
	{
		if (_stream == null || !_stream.DataAvailable)
			return;
		
		try
		{
			byte[] buffer = new byte[Consts.NETWORKMESSAGE_MAXSIZE];
			int bytesRead = _stream.Read(buffer, 0, buffer.Length);
			
			if (bytesRead == 0)
			{
				GD.Print("[NetworkClient] Server closed connection");
				Disconnect();
				return;
			}
			
			byte[] data = new byte[bytesRead];
			Array.Copy(buffer, data, bytesRead);
			
			var msg = new NetworkMessage(data);
			var packetType = PacketHandler.PeekType(msg);
			
			GD.Print($"[NetworkClient] Received packet: {packetType}");
			
			HandlePacket(msg, packetType);
		}
		catch (Exception ex)
		{
			GD.PrintErr($"[NetworkClient] Receive error: {ex.Message}");
		}
	}
	
	// ===== HANDLE PACKETS =====
	
	private void HandlePacket(NetworkMessage msg, PacketType type)
	{
		switch (type)
		{
			case PacketType.LoginResponse:
				var loginResponse = PacketHandler.ReadLoginResponse(msg);
				GD.Print($"[NetworkClient] Login success: {loginResponse.WelcomeMessage}");
				EmitSignal(SignalName.LoginSuccess, loginResponse.WelcomeMessage);
				break;
				
			case PacketType.LoginFailed:
				var loginFailed = PacketHandler.ReadLoginFailed(msg);
				GD.Print($"[NetworkClient] Login failed: {loginFailed.Reason}");
				EmitSignal(SignalName.LoginFailed, loginFailed.Reason);
				break;
			
			case PacketType.CharacterList:
				var charListPacket = PacketHandler.ReadCharacterList(msg);
				GD.Print($"[NetworkClient] Received {charListPacket.Characters.Count} characters");
				
				// Konvertera till Godot Dictionary array för signals
				var godotChars = new Godot.Collections.Array<Godot.Collections.Dictionary>();
				foreach (var character in charListPacket.Characters)
				{
					var dict = new Godot.Collections.Dictionary
					{
						{ "Id", character.Id },
						{ "Name", character.Name },
						{ "Level", character.Level },
						{ "Class", character.Class }
					};
					godotChars.Add(dict);
				}
				
				EmitSignal(SignalName.CharacterListReceived, godotChars);
				break;
			
			case PacketType.CharacterSelected:
				var charSelected = PacketHandler.ReadCharacterSelected(msg);
				GD.Print($"[NetworkClient] Character selected: {charSelected.Character.Name}");
				
				var selectedDict = new Godot.Collections.Dictionary
				{
					{ "Id", charSelected.Character.Id },
					{ "Name", charSelected.Character.Name },
					{ "Level", charSelected.Character.Level },
					{ "Class", charSelected.Character.Class }
				};
				
				_currentCharacter = selectedDict;
				
				EmitSignal(SignalName.CharacterSelected, selectedDict);
				break;
			
			case PacketType.CharacterCreated:
				var charCreated = PacketHandler.ReadCharacterCreated(msg);
				GD.Print($"[NetworkClient] Character created: {charCreated.Character.Name}");
				
				var createdDict = new Godot.Collections.Dictionary
				{
					{ "Id", charCreated.Character.Id },
					{ "Name", charCreated.Character.Name },
					{ "Level", charCreated.Character.Level },
					{ "Class", charCreated.Character.Class }
				};
				
				EmitSignal(SignalName.CharacterCreated, createdDict);
				break;
			
			case PacketType.CharacterDeleted:
				var charDeleted = PacketHandler.ReadCharacterDeleted(msg);
				GD.Print($"[NetworkClient] Character deleted: {charDeleted.CharacterId} (Success: {charDeleted.Success})");
				EmitSignal(SignalName.CharacterDeleted, charDeleted.CharacterId, charDeleted.Success, charDeleted.Message);
				break;
				
			case PacketType.ChatBroadcast:
				var chatBroadcast = PacketHandler.ReadChatBroadcast(msg);
				GD.Print($"[NetworkClient] Chat from {chatBroadcast.FromPlayer}: {chatBroadcast.Message}");
				EmitSignal(SignalName.ChatReceived, chatBroadcast.FromPlayer, chatBroadcast.Message);
				break;
			
			case PacketType.PlayerSpawn:
				var playerSpawn = PacketHandler.ReadPlayerSpawn(msg);
				GD.Print($"[NetworkClient] Player spawned: {playerSpawn.Name} at ({playerSpawn.X}, {playerSpawn.Y})");
				EmitSignal(SignalName.PlayerSpawned, playerSpawn.PlayerId, playerSpawn.Name, playerSpawn.X, playerSpawn.Y);
				break;

			case PacketType.PlayerMove:
				var playerMove = PacketHandler.ReadPlayerMove(msg);
				GD.Print($"[NetworkClient] Player {playerMove.PlayerId} moved to ({playerMove.X}, {playerMove.Y})");
				EmitSignal(SignalName.PlayerMoved, playerMove.PlayerId, playerMove.X, playerMove.Y);
				break;

			case PacketType.PlayerDespawn:
				var playerDespawn = PacketHandler.ReadPlayerDespawn(msg);
				GD.Print($"[NetworkClient] Player {playerDespawn.PlayerId} despawned");
				EmitSignal(SignalName.PlayerDespawned, playerDespawn.PlayerId);
				break;
				
			default:
				GD.Print($"[NetworkClient] Unhandled packet type: {type}");
				break;
		}
	}
}
