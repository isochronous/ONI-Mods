using System.Collections;
using System.Linq;
using Isochronous.TestKit;
using UnityEngine;

namespace SweepZones.Tests
{
	/// <summary>
	/// Pump zones, which exist only next to ONI:RetroEdition (run with -Steam 3655492674,3172734005):
	/// liquid in them gets that mod's Pumping Tool errand (its SlurpPlacer) at the zone's priority.
	/// The test for a game without it runs in the ordinary loadout.
	/// </summary>
	public static class Pumping
	{
		private static readonly Tag PumpPlacer = new Tag("SlurpPlacer");

		private static bool RetroEdition => Assets.TryGetPrefab(PumpPlacer) != null;

		private static bool IsPump(GameObject go)
		{
			return go != null && go.GetComponent<KPrefabID>().PrefabTag == PumpPlacer;
		}

		private static bool IsMop(GameObject go)
		{
			return go != null && go.GetComponent<KPrefabID>().PrefabTag == new Tag("MopPlacer");
		}

		/// <summary>
		/// A pool two cells deep between walls, x 1 to 3 of the rectangle, 900 kg of water in each of
		/// its six cells; cell (5, 1) on the floor next to it holds a 50 kg puddle behind a wall.
		/// </summary>
		private static IEnumerator Pool(TestContext t, CellRect r)
		{
			Zones.Floor(t, r, 0, 7);
			foreach (int y in new[] { 1, 2, 3 })
			{
				Zones.Pillar(t, r.Cell(0, y));
				Zones.Pillar(t, r.Cell(4, y));
			}
			Zones.Pillar(t, r.Cell(6, 1));
			yield return t.WaitGameSeconds(1);
			var wet = new[] { r.Cell(1, 1), r.Cell(2, 1), r.Cell(3, 1), r.Cell(1, 2), r.Cell(2, 2), r.Cell(3, 2), r.Cell(5, 1) };
			t.Cleanup(() =>
			{
				foreach (int c in wet)
					SimMessages.ReplaceElement(c, SimHashes.Vacuum, CellEventLogger.Instance.SandBoxTool, 0f, 0f);
			});
			foreach (int c in wet.Take(6))
				SimMessages.ReplaceElement(c, SimHashes.Water, CellEventLogger.Instance.SandBoxTool, 900f, 300f);
			SimMessages.ReplaceElement(r.Cell(5, 1), SimHashes.Water, CellEventLogger.Instance.SandBoxTool, 50f, 300f);
			yield return t.WaitGameSeconds(1);
			t.Assert.True(wet.All(c => Grid.Element[c].IsLiquid), "the pool and the puddle hold water");
		}

		[OniTest("Sweep Zones: with ONI:RetroEdition, liquid in a pump zone gets its pump errand at the zone's priority, deep or off the floor, and a mop zone over a puddle keeps the mop errand", Timeout = 90), Layer(0)]
		public static IEnumerator LiquidPumped(TestContext t)
		{
			if (!RetroEdition)
				t.Skip("ONI:RetroEdition is not enabled (-Steam 3655492674,3172734005)");
			ZoneStore store = Zones.Fresh(t);
			CellRect r = t.Rect(8, 5);
			yield return Pool(t, r);
			int deep = r.Cell(2, 1), top = r.Cell(2, 2), dry = r.Cell(2, 3), puddle = r.Cell(5, 1), unzoned = r.Cell(3, 2);
			store.SetPump(deep, Zones.Basic(6));
			store.SetPump(top, Zones.Basic(6));
			store.SetPump(dry, Zones.Basic(6));
			store.SetPump(puddle, Zones.Basic(6));
			store.SetMop(puddle, Zones.Basic(2));

			yield return t.WaitUntil(() => IsPump(t.World.At(deep, ObjectLayer.MopPlacer)) && IsPump(t.World.At(top, ObjectLayer.MopPlacer)),
				6, "pump errands on the pool cells");
			Zones.Same(t, Zones.Basic(6), t.World.At(deep, ObjectLayer.MopPlacer).GetComponent<Prioritizable>().GetMasterPriority(), "900 kg on the floor, at the zone's priority");
			Zones.Same(t, Zones.Basic(6), t.World.At(top, ObjectLayer.MopPlacer).GetComponent<Prioritizable>().GetMasterPriority(), "and the cell above it, off the floor");
			yield return t.WaitGameSeconds(2);
			t.Assert.Null(t.World.At(dry, ObjectLayer.MopPlacer), "none on the dry cell above the pool");
			t.Assert.Null(t.World.At(unzoned, ObjectLayer.MopPlacer), "none outside the zone");
			GameObject both = t.World.At(puddle, ObjectLayer.MopPlacer);
			t.Assert.True(IsMop(both), "the puddle in both zones gets the mop errand");
			Zones.Same(t, Zones.Basic(2), both.GetComponent<Prioritizable>().GetMasterPriority(), "at the mop zone's priority");

			GameObject placer = t.World.At(deep, ObjectLayer.MopPlacer);
			placer.GetComponent<Prioritizable>().SetMasterPriority(Zones.Basic(8));
			yield return t.WaitGameSeconds(3);
			t.Assert.True(ReferenceEquals(placer, t.World.At(deep, ObjectLayer.MopPlacer)), "more passes keep the same errand");
			Zones.Same(t, Zones.Basic(8), placer.GetComponent<Prioritizable>().GetMasterPriority(), "with the priority changed by hand");
			int placers = Object.FindObjectsByType<KPrefabID>(FindObjectsSortMode.None).Count(id => id.PrefabTag == PumpPlacer);
			t.Assert.Eq(2, placers, "two pump errands in the world");
			yield return t.LookAt(r.Cell(3, 2), 6f);
			yield return t.Screenshot("errands");
		}

		[OniTest("Sweep Zones: with ONI:RetroEdition, the tool paints pump zones on every open cell of a box, tinted violet, and erases them", Timeout = 60), Layer(1)]
		public static IEnumerator PaintPump(TestContext t)
		{
			if (!RetroEdition)
				t.Skip("ONI:RetroEdition is not enabled (-Steam 3655492674,3172734005)");
			ZoneStore store = Zones.Fresh(t);
			CellRect r = t.Rect(8, 5);
			yield return Pool(t, r);
			yield return Zones.Open(t);
			yield return Zones.Mode(t, ModStrings.FilterPump);
			yield return Zones.Priority(t, Zones.Basic(9));
			yield return Zones.Drag(t, r.Cell(0, 1), r.Cell(4, 3));

			t.Assert.Eq(9, store.PumpCells.Count, "the nine open cells between the walls, three rows of three");
			t.Assert.True(store.PumpCells.ContainsKey(r.Cell(2, 3)), "including a cell with no floor under it");
			t.Assert.False(store.PumpCells.ContainsKey(r.Cell(0, 2)), "not the wall");
			Zones.Same(t, Zones.Basic(9), store.PumpCells[r.Cell(2, 2)], "at the chosen priority");
			t.Assert.Eq(0, store.MopCells.Count + store.SweepCells.Count, "nothing in the sweep or mop zones");

			store.SetPump(r.Cell(2, 2), Zones.Basic(1));
			yield return t.Frames(2);
			Zones.Tool.GetOverlayColorData(out var colors);
			t.Assert.Eq(9, colors.Count, "pump mode tints the pump cells");
			Color low = colors.First(c => c.cell == r.Cell(2, 2)).color, high = colors.First(c => c.cell == r.Cell(1, 2)).color;
			t.Assert.True(colors.All(c => c.color.b > c.color.g && c.color.r > c.color.g), "violet: blue and red over green");
			t.Assert.True(high.g < low.g, "deeper purple at a higher priority");
			yield return t.LookAt(r.Cell(3, 2), 6f);
			yield return t.Screenshot("tint");

			yield return Zones.Mode(t, ModStrings.FilterClearPump);
			yield return Zones.Drag(t, r.Cell(1, 3), r.Cell(3, 3));
			t.Assert.Eq(6, store.PumpCells.Count, "erasing the top row leaves six");
		}

		[OniTest("Sweep Zones: without ONI:RetroEdition the tool has no pump modes and pump zones in the save are kept", Timeout = 40), Layer(1)]
		public static IEnumerator NoRetroEdition(TestContext t)
		{
			if (RetroEdition)
				t.Skip("ONI:RetroEdition is enabled");
			ZoneStore store = Zones.Fresh(t);
			CellRect r = t.Rect(8, 5);
			yield return Pool(t, r);
			store.SetPump(r.Cell(2, 1), Zones.Basic(5));
			yield return Zones.Open(t);
			var widgets = (IDictionary)Zones.Field(ToolMenu.Instance.toolParameterMenu, "widgets");
			t.Assert.True(widgets.Contains(ModStrings.FilterMop), "the mode menu is up");
			t.Assert.False(widgets.Contains(ModStrings.FilterPump) || widgets.Contains(ModStrings.FilterClearPump), "with no pump modes");
			yield return t.WaitGameSeconds(2);
			t.Assert.Null(t.World.At(r.Cell(2, 1), ObjectLayer.MopPlacer), "no errand on the water in the pump zone");
			t.Assert.True(store.PumpCells.ContainsKey(r.Cell(2, 1)), "the pump cell stays in the store");
		}
	}
}
