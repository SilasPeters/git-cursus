ChristmasPresentDisplay display = new();

// Decoration patterns
DecorationPattern plainRed = new(Front: ConsoleColor.Red, Back: ConsoleColor.Green, '/');
DecorationPattern simplyYellow = new(Front: ConsoleColor.Yellow, Back: ConsoleColor.Red, '/');

// Presents
ChristmasPresent present = new(plainRed, simplyYellow);

// Show them to Santa!
display.Draw(present);