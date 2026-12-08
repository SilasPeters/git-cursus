public class ChristmasPresentDisplay
{
	public void Draw(ChristmasPresent present)
	{
		const int width = 12;
		const int height = 5;

		// TODO draw ribbon!

		for (int i = 0; i < height; i++) // For every row
		{
			for (int j = 0; j < width; j++) // For every column
			{
				Console.ForegroundColor = present.WrappingDecorationPattern.Front;
				Console.BackgroundColor = present.WrappingDecorationPattern.Back;
				Console.Write(present.WrappingDecorationPattern.Pattern);
			}
			Console.WriteLine();
		}

		Console.ResetColor();
	}
}