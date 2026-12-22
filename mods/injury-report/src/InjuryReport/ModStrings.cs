namespace InjuryReport
{
	/// <summary>
	/// The mod's text, registered under the game's STRINGS tree by Isochronous.Translations
	/// (ModStrings.UI.X is the key STRINGS.UI.X) and replaced from translations/&lt;locale&gt;.po.
	/// </summary>
	public static class ModStrings
	{
		public static class UI
		{
			public static class INJURY_REPORT
			{
				public static LocString FLEEING_FROM = "Running from: {0}, {1}";
				public static LocString FLEEING_GONE = "Running from: something that is no longer there";
				public static LocString FLEEING_CLICK = "Click to select it";

				public static LocString SAME_TILE = "on the same tile";
				public static LocString INSIDE_SOLID = "{0}, inside a solid tile";
				public static LocString ONE_TILE = "1 tile";
				public static LocString TILES = "{0} tiles";
				public static LocString LEFT = "{0} left";
				public static LocString RIGHT = "{0} right";
				public static LocString UP = "{0} up";
				public static LocString DOWN = "{0} down";

				public static LocString RECENT = "Recent injuries:";
				public static LocString NONE = "No injuries since the colony was loaded";
				public static LocString LINE = "• {0}: -{1} HP, {2} ago";

				public static class SOURCES
				{
					public static LocString ATTACKED = "Attacked by {0} ({1})";
					public static LocString SCALDED = "Scalded by {0} at {1}";
					public static LocString FROZEN = "Frozen by {0} at {1}";
					public static LocString COMET = "Hit by a {0}";
					public static LocString RADBOLT = "Hit by a radbolt";
					public static LocString ZAPPED = "Zapped by {0}'s stress response";
					public static LocString POWER_BANK = "A self-charging power bank they carried exploded";
					public static LocString EXPLOSION = "Caught in an explosion";
					public static LocString UNKNOWN = "Unrecognised source: {0}";
				}
			}
		}
	}
}
