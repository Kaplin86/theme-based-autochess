# Theme-Based-Autochess

A Godot 4.7 CSharp auto chess game where, over a match, random theme packs are thrown in that add new units, synergies, and items.

![Main Menu Screen](gameplay.PNG)

## Controls
Cool Autochess Engine Demonstration:
- Press battles on the right side to progress up the tree
- Drag units to move

Action tree Editor:
- Drag out from right slots on nodes => Creates a new node or attaches it to another
- Drag nodes to move
- Delete key to remove all connections on nodes
- Delete key on connectionless nodes to fully delete
- Ctrl + Z for undo
- Ctrl + Y for redo

## Design wise for abilities, items, and synergys
Abilities, item effects, and synergys are / will be designed to use Godot Resources rather than being hardcoded, that way it lowers the bar-of-entry for user-made theme packs for future versions.

## The final goal
You will be able to go through floors, each floor using a different theme pack of choice. All of your enemies (bots) would accurately reflect which theme packs are chosen.

## How to use / Play
- Download the latest .EXE from [Github Releases](https://github.com/Kaplin86/theme-based-autochess/releases/)
- Run the exe file
- If windows defender pops up, press "Run Anyway"
### Non-windows versions
- For the time being, since I don't have a proper way to test and verify the other exports, there will not be exports for non-windows OS.

## Development
- Engine used is Godot 4.7 mono
- Clone the repo, and hit Import in Godot, and select the project.godot file inside the repo

## License

Distributed under MIT license. See `LICENSE` for more information.

## Extra Comments
Made for hack club's terra program, alongside out of my own curiosity for what a project like this would look like.
Im making this as an excuse to learn CSharp!
