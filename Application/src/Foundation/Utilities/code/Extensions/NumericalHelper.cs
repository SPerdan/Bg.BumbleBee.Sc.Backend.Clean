namespace BG.Foundation.Utilities.Extensions
{
	public static class NumericalHelper
	{
		public static string GetOrdinalIndicator(int numericalValue)
		{
			var number = numericalValue % 10;
			string ordinalIndicator;
			switch (number)
			{
				case 1:
					ordinalIndicator = "st";
					break;
				case 2:
					ordinalIndicator = "nd";
					break;
				case 3:
					ordinalIndicator = "rd";
					break;
				default:
					ordinalIndicator = "th";
					break;
			}

			if (numericalValue == 11 || numericalValue == 12 || numericalValue == 13)
			{
				ordinalIndicator = "th";
			}

			return ordinalIndicator;
		}
	}
}