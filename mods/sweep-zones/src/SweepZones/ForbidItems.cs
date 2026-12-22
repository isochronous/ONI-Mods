using System.Collections.Generic;
using KMod;

namespace SweepZones
{
	/// <summary>
	/// Peter Han's Forbid Items (Steam Workshop 2834936494) forbids an item with a saved
	/// "Forbidden" tag and cancels its sweep once, when the tag goes on. Sweep zones leave
	/// forbidden items alone and take the sweep off one a zone finds still marked; a reclaimed
	/// item loses the tag and is swept again. The tag name is generic, so it counts only while
	/// that mod is enabled.
	/// </summary>
	internal static class ForbidItems
	{
		public const string StaticID = "PeterHan.ForbidItems";

		public static readonly Tag Forbidden = new Tag("Forbidden");

		public static bool Enabled { get; private set; }

		public static void Detect(IReadOnlyList<Mod> mods)
		{
			Enabled = false;
			foreach (Mod mod in mods)
			{
				if (mod.staticID == StaticID && mod.IsEnabledForActiveDlc())
				{
					Enabled = true;
					break;
				}
			}
			if (Enabled)
				Debug.Log("[SweepZones] Forbid Items is enabled: sweep zones leave forbidden items alone");
		}

		public static bool IsForbidden(KPrefabID prefabID)
		{
			return Enabled && prefabID.HasTag(Forbidden);
		}
	}
}
