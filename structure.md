project/
├── assets/
│   ├── sprites/
│   │   ├── characters/
│   │   ├── items/
│   │   ├── tiles/
│   │   └── ui/
│   ├── fonts/
│   ├── sounds/
│   └── shaders/
│
├── scenes/
│   ├── main.tscn                    # Root scene, hanterar state transitions
│   ├── login/
│   │   ├── login_screen.tscn
│   │   └── character_selection.tscn
│   ├── game/
│   │   ├── game_world.tscn          # Huvudscenen för spelet
│   │   ├── map/
│   │   │   ├── map_renderer.tscn
│   │   │   └── tile_layer.tscn
│   │   └── entities/
│   │       ├── player.tscn
│   │       ├── npc.tscn
│   │       └── monster.tscn
│   ├── ui/
│   │   ├── hud/
│   │   │   ├── main_hud.tscn        # Container för alla UI element
│   │   │   ├── health_bar.tscn
│   │   │   ├── mana_bar.tscn
│   │   │   ├── hotbar.tscn
│   │   │   └── chat_box.tscn
│   │   ├── windows/
│   │   │   ├── inventory_window.tscn
│   │   │   ├── container_window.tscn # För bags, loot containers
│   │   │   ├── character_window.tscn
│   │   │   ├── skills_window.tscn
│   │   │   └── map_window.tscn       # Minimap
│   │   └── components/
│   │       ├── draggable_window.tscn # Bas för alla fönster
│   │       ├── item_slot.tscn
│   │       ├── item_icon.tscn
│   │       └── context_menu.tscn
│   └── prefabs/
│       ├── damage_text.tscn
│       ├── loot_drop.tscn
│       └── visual_effect.tscn
│
├── scripts/
│   ├── autoload/                     # Singletons
│   │   ├── game_manager.gd          # Övergripande state machine
│   │   ├── network_manager.gd       # Alla network calls
│   │   ├── resource_manager.gd      # Asset loading/caching
│   │   ├── ui_manager.gd            # UI state, window management
│   │   ├── input_manager.gd         # Input handling, hotkeys
│   │   ├── audio_manager.gd
│   │   └── data_cache.gd            # Cache för item defs, spell data etc
│   │
│   ├── systems/
│   │   ├── entity_system.gd         # Entity management
│   │   ├── inventory_system.gd      # Inventory logic
│   │   ├── combat_system.gd
│   │   ├── movement_system.gd
│   │   └── chat_system.gd
│   │
│   ├── network/
│   │   ├── packet_handler.gd        # Packet parsing
│   │   ├── protocol.gd              # Packet definitions
│   │   └── connection.gd            # Low-level connection
│   │
│   ├── ui/
│   │   ├── windows/
│   │   │   ├── base_window.gd       # Bas-klass för alla windows
│   │   │   ├── inventory_ui.gd
│   │   │   ├── container_ui.gd
│   │   │   └── minimap_ui.gd
│   │   ├── components/
│   │   │   ├── item_slot.gd
│   │   │   ├── drag_handler.gd      # Drag & drop system
│   │   │   └── tooltip.gd
│   │   └── hud_controller.gd
│   │
│   ├── entities/
│   │   ├── base_entity.gd           # Bas för alla entities
│   │   ├── player_controller.gd
│   │   ├── creature.gd
│   │   └── item_entity.gd
│   │
│   └── data/
│       ├── item_data.gd             # Item definitions
│       ├── skill_data.gd
│       └── map_data.gd
│
└── data/                             # Static game data
	├── items.json
	├── spells.json
	├── creatures.json
	└── maps/
