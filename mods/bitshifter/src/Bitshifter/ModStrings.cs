namespace Bitshifter
{
	/// <summary>
	/// The mod's text, registered under the game's STRINGS tree by Isochronous.Translations
	/// (ModStrings.BUILDINGS.X is the key STRINGS.BUILDINGS.X, which is how the game finds a
	/// building's name) and replaced from translations/&lt;locale&gt;.po. Code reads the fields
	/// when it needs the text, so a translation loaded later is what the player sees.
	/// </summary>
	public static class ModStrings
	{
		private static readonly string Green = STRINGS.UI.FormatAsAutomationState("Green Signal", STRINGS.UI.AutomationState.Active);
		private static readonly string Red = STRINGS.UI.FormatAsAutomationState("Red Signal", STRINGS.UI.AutomationState.Standby);
		private static readonly string Ribbon = STRINGS.UI.FormatAsLink("Automation Ribbon", "LOGICRIBBON");

		public static class BUILDINGS
		{
			public static class PREFABS
			{
				public static class RIBBONDIAGNOSTICPANEL
				{
					public static LocString NAME = STRINGS.UI.FormatAsLink("Ribbon Diagnostic Panel", "RIBBONDIAGNOSTICPANEL");
					public static LocString DESC = "Seeing every bit of a ribbon at once makes a circuit quick to trace.";
					public static LocString EFFECT =
						"Shows all 31 bits of an " + Ribbon + " on a grid of lamps: a lamp lights green for each bit carrying a " + Green + " and red for each bit carrying a " + Red + ".\n" +
						"\n" +
						"With its output wired, it is also a 31-channel switch. Bits switched on light purple, and the output carries every bit that is on at the input or switched on.";

					public static LocString LOGIC_PORT = "Ribbon Input";
					public static LocString LOGIC_PORT_ACTIVE = "Lights a green lamp for each bit carrying a " + Green;
					public static LocString LOGIC_PORT_INACTIVE = "Lights a red lamp for each bit carrying a " + Red;
					public static LocString LOGIC_PORT_OUTPUT = "Ribbon Output";
					public static LocString OUTPUT_PORT_ACTIVE = "Sends a " + Green + " on each bit that is on at the input or switched on";
					public static LocString OUTPUT_PORT_INACTIVE = "Otherwise, sends a " + Red + " on that bit";
				}

				public static class FANOUTGATE
				{
					public static LocString NAME = STRINGS.UI.FormatAsLink("Fan-out Gate", "FANOUTGATE");
					public static LocString DESC = "One signal can switch many bits of a ribbon at once.";
					public static LocString EFFECT =
						"Sends the bits chosen in its side screen on an " + Ribbon + " while its input receives a " + Green + ".\n" +
						"\n" +
						"While the input receives a " + Red + ", every bit of the ribbon carries a " + Red + ".";

					public static LocString LOGIC_PORT = "Input";
					public static LocString LOGIC_PORT_ACTIVE = Green + ": send the chosen bits";
					public static LocString LOGIC_PORT_INACTIVE = Red + ": send a " + Red + " on every bit";
					public static LocString LOGIC_PORT_OUTPUT = "Ribbon Output";
					public static LocString OUTPUT_PORT_ACTIVE = "Sends a " + Green + " on each chosen bit while the input receives a " + Green;
					public static LocString OUTPUT_PORT_INACTIVE = "Otherwise, sends a " + Red + " on that bit";
				}

				public static class ANYALLDETECTOR
				{
					public static LocString NAME = STRINGS.UI.FormatAsLink("Any/All Detector", "ANYALLDETECTOR");
					public static LocString DESC = "One wire can tell whether a group of bits on a ribbon is on.";
					public static LocString EFFECT =
						"Watches the bits chosen in its side screen on an " + Ribbon + ".\n" +
						"\n" +
						"In Any mode it sends a " + Green + " while at least one chosen bit carries a " + Green + ". In All mode it sends a " + Green + " while every chosen bit does. Otherwise it sends a " + Red + ".";

					public static LocString LOGIC_PORT = "Ribbon Input";
					public static LocString LOGIC_PORT_ACTIVE = "Reads the chosen bits of an " + Ribbon;
					public static LocString LOGIC_PORT_INACTIVE = "While this port is unwired, the output sends a " + Red;
					public static LocString LOGIC_PORT_OUTPUT = "Output";
					public static LocString OUTPUT_PORT_ACTIVE = "Sends a " + Green + " while any chosen bit (Any) or every chosen bit (All) carries a " + Green;
					public static LocString OUTPUT_PORT_INACTIVE = "Otherwise, sends a " + Red;
				}
			}
		}

		public static class BITSHIFTER
		{
			public static class DIAGNOSTICPANEL
			{
				// Status items. {0} is a list of bits, {1} the ribbon's value as a number.
				public static LocString STATUS_INPUT = "Input: {0}";
				public static LocString STATUS_INPUT_TOOLTIP = "Bits on the input ribbon carrying a " + Green + "\nRibbon value: {1}";
				public static LocString STATUS_SWITCHES = "Switches: {0}";
				public static LocString STATUS_SWITCHES_TOOLTIP = "Bits switched on in the side screen. The output carries these and every input bit.";

				// A list of bits: "1, 3, 9-12", or "none".
				public static LocString BITS_NONE = "none";
				public static LocString BITS_SEPARATOR = ", ";
				public static LocString BITS_RANGE = "{0}-{1}";

				// The side screen. {0} is a bit number, 1-31.
				public static LocString SIDE_SCREEN_TITLE = "Switches";
				public static LocString SIDE_SCREEN_WIRED = "Switched bits join the input on the output.";
				public static LocString SIDE_SCREEN_UNWIRED = "Wire the output port to use the switches.";
				public static LocString CELL_ON = "Bit {0}: switched on. Click to switch it off.";
				public static LocString CELL_OFF = "Bit {0}: switched off. Click to switch it on.";
				public static LocString CELL_INPUT = "The input has bit {0} on.";
				public static LocString CELL_UNWIRED = "Bit {0}. Wire the output port to use the switches.";
				public static LocString ALL_OFF = "All off";
				public static LocString ALL_OFF_TOOLTIP = "Switch every bit off";
			}

			public static class FANOUTGATE
			{
				public static LocString SIDE_SCREEN_TITLE = "Bits to send";
			}

			public static class ANYALLDETECTOR
			{
				// The vanilla bit selector's title, and the mode buttons above it.
				public static LocString SIDE_SCREEN_TITLE = "Bits to watch";
				public static LocString MODE_TITLE = "Detect";
				public static LocString ANY = "Any";
				public static LocString ANY_TOOLTIP = "Send a " + Green + " while at least one chosen bit carries a " + Green;
				public static LocString ALL = "All";
				public static LocString ALL_TOOLTIP = "Send a " + Green + " while every chosen bit carries a " + Green + ", and always when no bits are chosen";
			}
		}
	}
}
