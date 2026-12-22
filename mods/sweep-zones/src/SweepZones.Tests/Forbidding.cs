using System.Collections;
using System.Linq;
using HarmonyLib;
using Isochronous.TestKit;
using UnityEngine;

namespace SweepZones.Tests
{
	/// <summary>
	/// Sweep zones next to Peter Han's Forbid Items (run with -Steam 2834936494): a forbidden item
	/// in a zone is left alone, one found still marked is unmarked, and a reclaimed one is swept
	/// again. The test for a game without it runs in the ordinary loadout.
	/// </summary>
	public static class Forbidding
	{
		private static readonly Tag Forbidden = new Tag("Forbidden");

		private static readonly System.Type Forbiddable = AccessTools.TypeByName("PeterHan.ForbidItems.Forbiddable");

		private static bool ForbidItemsLoaded => Forbiddable != null;

		private static bool Marked(GameObject go)
		{
			return go.GetComponent<KPrefabID>().HasTag(GameTags.Garbage);
		}

		/// <summary>Presses the item's own Forbid or Reclaim button, through Forbid Items' component.</summary>
		private static void Press(TestContext t, GameObject go, string method)
		{
			Component forbiddable = go.GetComponent(Forbiddable);
			t.Assert.True(forbiddable != null, "the debris has Forbid Items' component");
			System.Reflection.MethodInfo press = AccessTools.Method(Forbiddable, method);
			t.Assert.True(press != null, "Forbid Items' component has " + method);
			press.Invoke(forbiddable, null);
		}

		[OniTest("Sweep Zones: with Forbid Items, forbidden debris in a sweep zone stays unmarked, a forbidden item found marked is unmarked, and reclaimed debris is swept again", Timeout = 90), Layer(0)]
		public static IEnumerator ForbiddenLeftAlone(TestContext t)
		{
			if (!ForbidItemsLoaded)
				t.Skip("Forbid Items is not enabled (-Steam 2834936494)");
			ZoneStore store = Zones.Fresh(t);
			CellRect r = t.Rect(8, 3);
			Zones.Floor(t, r, 0, 7);
			yield return t.WaitGameSeconds(1);
			int cell = r.Cell(3, 1);
			store.SetSweep(cell, Zones.Basic(4));
			GameObject debris = t.Dupes.Drop(SimHashes.SandStone, 40f, cell);
			yield return t.WaitUntil(() => Marked(debris), 6, "the debris in the zone to be marked");

			Press(t, debris, "Forbid");
			t.Assert.True(debris.GetComponent<KPrefabID>().HasTag(Forbidden), "the debris is forbidden");
			yield return t.WaitUntil(() => !Marked(debris), 2, "Forbid Items to take the sweep off");
			yield return t.WaitGameSeconds(3);
			t.Assert.False(Marked(debris), "the zone does not mark forbidden debris again");

			// The state the zones left behind before this check: forbidden and marked.
			debris.GetComponent<Clearable>().MarkForClear();
			t.Assert.True(Marked(debris), "marked again by code while forbidden");
			yield return t.WaitUntil(() => !Marked(debris), 6, "the zone to take the sweep off the forbidden debris");
			t.Assert.False(debris.GetComponent<KPrefabID>().HasTag(ZoneStore.PlayerCancelled), "which is not a player cancel");

			Press(t, debris, "Reclaim");
			t.Assert.False(debris.GetComponent<KPrefabID>().HasTag(Forbidden), "the debris is reclaimed");
			yield return t.WaitUntil(() => Marked(debris), 6, "the reclaimed debris to be marked");
			Zones.Same(t, Zones.Basic(4), debris.GetComponent<Prioritizable>().GetMasterPriority(), "at the zone's priority");
		}

		[OniTest("Sweep Zones: without Forbid Items, a \"Forbidden\" tag from anything else does not stop a sweep zone", Timeout = 40), Layer(0)]
		public static IEnumerator NoForbidItems(TestContext t)
		{
			if (ForbidItemsLoaded)
				t.Skip("Forbid Items is enabled");
			ZoneStore store = Zones.Fresh(t);
			CellRect r = t.Rect(8, 3);
			Zones.Floor(t, r, 0, 7);
			yield return t.WaitGameSeconds(1);
			int cell = r.Cell(3, 1);
			GameObject debris = t.Dupes.Drop(SimHashes.SandStone, 40f, cell);
			yield return t.WaitGameSeconds(1);
			debris.GetComponent<KPrefabID>().AddTag(Forbidden);
			store.SetSweep(cell, Zones.Basic(4));
			yield return t.WaitUntil(() => Marked(debris), 6, "the tagged debris to be marked");
		}
	}
}
