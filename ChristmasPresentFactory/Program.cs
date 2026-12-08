ChristmasPresentDisplay display = new();

// Decoration patterns
DecorationPattern plainRed = new(Front: ConsoleColor.Red, Back: ConsoleColor.Red);
DecorationPattern simplyYellow = new(Front: ConsoleColor.Yellow, Back: ConsoleColor.Red);

// Presents
ChristmasPresent[] presents =
[
	new(plainRed, simplyYellow),
	new(simplyYellow, simplyYellow),
	new(plainRed, plainRed),
];

// Show them to Santa!
foreach (var present in presents)
{
	display.Draw(present);
	Console.WriteLine();
}