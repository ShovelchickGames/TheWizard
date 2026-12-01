# %GameName%: Roadmap (development)

- The cards are placeholders
- Cards have only a cost, attack and defense. There are no abilities, card types or effects.
- A match has exactly two sides, one character against one. There is no campaign, map, progression or saving.
- The board needs a mouse. There is no sound, settings screen or way back to the title, and Escape quits at once.
- The window size is fixed.
- Rule numbers are not checked for sense, for example an opening hand larger than the deck.
- Publishing warns NETSDK1244, because .NET calls unpacking the game's files a legacy mode.

The series conventions say to move code into a common library only when a second game needs it. When The Wizard does, these are the candidates:

Ready: the scene interface, the AppData loader and colour converter, the text drawing and font script, the studio intro, and the input bindings.
After a second use shows the right shape: buttons and card drawing from the board, the title screen, and the battle rules.
Stays with each game: its AppData, art, lore and screens.
Some of these use TheKnight namespaces and internal types, so moving them means renaming and deciding what is public.


- Remove the circles around the portraits, and have them drawn in game.

- Engine name, gametitle.pak

- A good way to test new sets
- Colors (cards, actors)
- Colored circles
