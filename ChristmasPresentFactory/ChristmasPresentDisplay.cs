public class ChristmasPresentDisplay
{
	public void Draw(ChristmasPresent present)
	{
		const int width = 12;
		const int height = 5;
		const int ribbonLeft = width / 2 - 1;
		const int ribbonRight = ribbonLeft + 2;
		const int ribbonTop = height / 2;
		const int ribbonBottom = ribbonTop + 1;

		// TODO draw ribbon!

		for (int i = 0; i < height; i++) // For every row
		{
			for (int j = 0; j < width; j++) // For every column
			{
				// Draw the ribbon and not the wrapping paper when near the centre of a side
				bool drawRibbon = i is >= ribbonTop  and < ribbonBottom
				                || j is >= ribbonLeft and < ribbonRight;
				DecorationPattern decoration = drawRibbon
					? present.RibbonDecorationPattern
					: present.WrappingDecorationPattern;

				// Draw whatever needs to be drawn
				Console.ForegroundColor = decoration.Front;
				Console.BackgroundColor = decoration.Back;
				Console.Write(decoration.Pattern);
			}
			Console.WriteLine();
		}

		Console.ResetColor();
	}
}