ChristmasPresentDisplay display = new();

// Decoration patterns
DecorationPattern plainRed = new(Front: ConsoleColor.Red, Back: ConsoleColor.Red, 'i');
DecorationPattern simplyYellow = new(Front: ConsoleColor.Yellow, Back: ConsoleColor.Red, 'i');

// Presents
ChristmasPresent present = new(plainRed, simplyYellow);

// Show them to Santa!
display.Draw(present);