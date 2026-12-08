// To John: this could have easily used a primary constructor.
// shut up john! it wokrs
public readonly struct ChristmasPresent
{
	public readonly DecorationPattern WrappingDecorationPattern;
	public readonly DecorationPattern RibbonDecorationPattern;

	public ChristmasPresent(DecorationPattern wrappingDecorationPattern, DecorationPattern ribbonDecorationPattern)
	{
		WrappingDecorationPattern = wrappingDecorationPattern;
		RibbonDecorationPattern = ribbonDecorationPattern;
	}
}

// Like this
public readonly record struct DecorationPattern(ConsoleColor Front, ConsoleColor Back, char Pattern);