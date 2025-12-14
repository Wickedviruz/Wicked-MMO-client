using System;
using System.Collections.Generic;
using WickedClient.Core;

namespace WickedClient.Network.Packets;

public static class PacketHandler
{
	// ============================================
	// WRITE (Client → Server)
	// ============================================
	
	public static NetworkMessage WriteLogin(string username, string password)
	{
		var msg = new NetworkMessage();
		msg.AddByte((byte)PacketType.Login);
		msg.AddString(username);
		msg.AddString(password);
		msg.AddString(Consts.CLIENT_VERSION);
		return msg;
	}
	
	public static NetworkMessage WriteChat(string message)
	{
		var msg = new NetworkMessage();
		msg.AddByte((byte)PacketType.Chat);
		msg.AddString(message);
		return msg;
	}
	
	public static NetworkMessage WriteMove(int targetX, int targetY)
	{
		var msg = new NetworkMessage();
		msg.AddByte((byte)PacketType.Move);
		msg.AddInt32(targetX);
		msg.AddInt32(targetY);
		return msg;
	}
	
	public static NetworkMessage WriteRequestCharList()
	{
		var msg = new NetworkMessage();
		msg.AddByte((byte)PacketType.RequestCharList);
		return msg;
	}
	
	public static NetworkMessage WriteSelectCharacter(int characterId)
	{
		var msg = new NetworkMessage();
		msg.AddByte((byte)PacketType.SelectCharacter);
		msg.AddInt32(characterId);
		return msg;
	}
	
	public static NetworkMessage WriteCreateCharacter(string name, string characterClass)
	{
		var msg = new NetworkMessage();
		msg.AddByte((byte)PacketType.CreateCharacter);
		msg.AddString(name);
		msg.AddString(characterClass);
		return msg;
	}
	
	public static NetworkMessage WriteDeleteCharacter(int characterId, string password)
	{
		var msg = new NetworkMessage();
		msg.AddByte((byte)PacketType.DeleteCharacter);
		msg.AddInt32(characterId);
		msg.AddString(password);
		return msg;
	}
	
	// ============================================
	// READ (Server → Client)
	// ============================================
	
	public static LoginResponsePacket ReadLoginResponse(NetworkMessage msg)
	{
		msg.GetByte();
		return new LoginResponsePacket
		{
			WelcomeMessage = msg.GetString()
		};
	}
	
	public static LoginFailedPacket ReadLoginFailed(NetworkMessage msg)
	{
		msg.GetByte();
		return new LoginFailedPacket
		{
			Reason = msg.GetString()
		};
	}
	
	public static CharacterListPacket ReadCharacterList(NetworkMessage msg)
	{
		msg.GetByte();
		
		var packet = new CharacterListPacket();
		int count = msg.GetByte();
		
		for (int i = 0; i < count; i++)
		{
			var character = new CharacterData
			{
				Id = msg.GetInt32(),
				Name = msg.GetString(),
				Level = msg.GetInt32(),
				Class = msg.GetString()
			};
			
			packet.Characters.Add(character);
		}
		
		return packet;
	}
	
	public static CharacterSelectedPacket ReadCharacterSelected(NetworkMessage msg)
	{
		msg.GetByte();
		
		return new CharacterSelectedPacket
		{
			Character = new CharacterData
			{
				Id = msg.GetInt32(),
				Name = msg.GetString(),
				Level = msg.GetInt32(),
				Class = msg.GetString()
			}
		};
	}
	
	public static CharacterCreatedPacket ReadCharacterCreated(NetworkMessage msg)
	{
		msg.GetByte();
		
		return new CharacterCreatedPacket
		{
			Character = new CharacterData
			{
				Id = msg.GetInt32(),
				Name = msg.GetString(),
				Level = msg.GetInt32(),
				Class = msg.GetString()
			}
		};
	}
	
	public static CharacterDeletedPacket ReadCharacterDeleted(NetworkMessage msg)
	{
		msg.GetByte();
		
		return new CharacterDeletedPacket
		{
			CharacterId = msg.GetInt32(),
			Success = msg.GetBool(),
			Message = msg.GetString()
		};
	}
	
	public static ChatBroadcastPacket ReadChatBroadcast(NetworkMessage msg)
	{
		msg.GetByte();
		return new ChatBroadcastPacket
		{
			FromPlayer = msg.GetString(),
			Message = msg.GetString()
		};
	}
	
	public static SystemMessagePacket ReadSystemMessage(NetworkMessage msg)
	{
		msg.GetByte();
		return new SystemMessagePacket
		{
			Message = msg.GetString()
		};
	}
	
	public static PlayerSpawnPacket ReadPlayerSpawn(NetworkMessage msg)
	{
		msg.GetByte();
		return new PlayerSpawnPacket
		{
			PlayerId = msg.GetInt32(),
			Name = msg.GetString(),
			X = msg.GetInt32(),
			Y = msg.GetInt32()
		};
	}

	public static PlayerMovePacket ReadPlayerMove(NetworkMessage msg)
	{
		msg.GetByte();
		return new PlayerMovePacket
		{
			PlayerId = msg.GetInt32(),
			X = msg.GetInt32(),
			Y = msg.GetInt32()
		};
	}

	public static PlayerDespawnPacket ReadPlayerDespawn(NetworkMessage msg)
	{
		msg.GetByte();
		return new PlayerDespawnPacket
		{
			PlayerId = msg.GetInt32()
		};
	}
	
	// ============================================
	// UTILITY
	// ============================================
	
	public static PacketType PeekType(NetworkMessage msg)
	{
		var currentPos = msg.Position;
		var type = (PacketType)msg.GetByte();
		msg.Reset();
		return type;
	}
}
