using System.Collections;
using Isochronous.TestKit;
using UnityEngine;

namespace SlickstersArentSpecial.Tests
{
	/// <summary>
	/// A critter dropped in mid-air down a one-cell shaft walled with tiles, with a door (1x2, upright)
	/// part-way down: the door's cells are rows 2 and 3, the open air under it rows 0 and 1, and the
	/// critter starts at row 6. A critter that lands on the door ends in row 4; one that drops through
	/// ends on the floor of the box, row 0.
	/// </summary>
	public static class Falls
	{
		private const int ShaftX = 5;
		private const int DoorY = 2;
		private const int StartY = 6;

		/// <summary>Tiles in the columns left of <paramref name="x"/> and right of the last of <paramref name="width"/> columns, up to the box's ceiling.</summary>
		private static void Shaft(TestContext t, CellRect inside, int x, int width)
		{
			for (int y = 0; y < inside.H; y++)
			{
				t.World.Build("Tile", inside.Cell(x - 1, y), element: SimHashes.SandStone);
				t.World.Build("Tile", inside.Cell(x + width, y), element: SimHashes.SandStone);
			}
		}

		private static GameObject Critter(TestContext t, string prefabId, int cell)
		{
			GameObject go = Util.KInstantiate(Assets.GetPrefab(prefabId), Grid.CellToPosCBC(cell, Grid.SceneLayer.Creatures));
			go.SetActive(true);
			t.Cleanup(() => { if (go != null) Util.KDestroyGameObject(go); });
			return go;
		}

		/// <summary>Waits until the critter has stopped falling: its fall check says no and its cell has not changed for a game second.</summary>
		private static IEnumerator Landed(TestContext t, GameObject critter)
		{
			var fall = critter.GetComponent<StateMachineController>().GetSMI<CreatureFallMonitor.Instance>();
			yield return Settled(t, critter, fall.ShouldFall, "the critter to land");
		}

		/// <summary>
		/// Waits until the Duplicant has stopped falling: its fall monitor is out of the falling state and
		/// its cell has not changed for a game second. A freshly spawned Duplicant's monitor starts a few
		/// frames after it, so it is looked up on each poll.
		/// </summary>
		private static IEnumerator DupeLanded(TestContext t, GameObject dupe)
		{
			yield return Settled(t, dupe, () =>
			{
				var fall = dupe.GetSMI<FallMonitor.Instance>();
				return fall == null || fall.sm.isFalling.Get(fall) || fall.IsInsideState(fall.sm.falling);
			}, "the Duplicant to land");
		}

		private static IEnumerator Settled(TestContext t, GameObject go, System.Func<bool> falling, string what)
		{
			int lastCell = Grid.PosToCell(go);
			float since = GameClock.Instance.GetTime();
			yield return t.WaitUntil(() =>
			{
				int cell = Grid.PosToCell(go);
				float now = GameClock.Instance.GetTime();
				if (cell != lastCell || falling())
				{
					lastCell = cell;
					since = now;
					return false;
				}
				return now - since >= 1f;
			}, 30, what);
		}

		/// <summary>A shaft with a door of <paramref name="doorId"/> in it, set to <paramref name="state"/> unless null.</summary>
		private static IEnumerator ShaftWithDoor(TestContext t, CellRect inside, string doorId, Door.ControlState? state, GameObject[] door)
		{
			Shaft(t, inside, ShaftX, 1);
			door[0] = t.World.Build(doorId, inside.Cell(ShaftX, DoorY));
			yield return t.WaitGameSeconds(1);
			if (state != null)
				door[0].GetComponent<Door>().QueueStateChange(state.Value);
			yield return t.WaitGameSeconds(2);
		}

		private static string Row(CellRect inside, GameObject critter)
		{
			Grid.CellToXY(Grid.PosToCell(critter), out _, out int y);
			Grid.CellToXY(inside.Cell(0, 0), out _, out int y0);
			return "row " + (y - y0);
		}

		[OniTest("SAS: a Slickster falling onto an open mechanical airlock drops through it", Timeout = 90), Layer(0)]
		public static IEnumerator OpenAirlock(TestContext t)
		{
			t.Speed(3);
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			var door = new GameObject[1];
			yield return ShaftWithDoor(t, inside, "PressureDoor", Door.ControlState.Opened, door);
			int top = inside.Cell(ShaftX, DoorY + 1);
			yield return t.WaitUntil(() => !Grid.Solid[top], 15, "the airlock to open");
			t.Assert.True(Grid.FakeFloor[top], "the open airlock's top cell is still fake floor");

			GameObject slickster = Critter(t, "Oilfloater", inside.Cell(ShaftX, StartY));
			yield return Landed(t, slickster);
			t.Assert.Eq(inside.Cell(ShaftX, 0), Grid.PosToCell(slickster), "the Slickster dropped through to the floor (it is in " + Row(inside, slickster) + ")");
		}

		[OniTest("SAS: control: a Hatch falling onto an open mechanical airlock drops through it, as in the unmodded game", Timeout = 90), Layer(0)]
		public static IEnumerator HatchOpenAirlock(TestContext t)
		{
			t.Speed(3);
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			var door = new GameObject[1];
			yield return ShaftWithDoor(t, inside, "PressureDoor", Door.ControlState.Opened, door);
			int top = inside.Cell(ShaftX, DoorY + 1);
			yield return t.WaitUntil(() => !Grid.Solid[top], 15, "the airlock to open");

			GameObject hatch = Critter(t, "Hatch", inside.Cell(ShaftX, StartY));
			yield return Landed(t, hatch);
			t.Assert.Eq(inside.Cell(ShaftX, 0), Grid.PosToCell(hatch), "the Hatch dropped through to the floor (it is in " + Row(inside, hatch) + ")");
		}

		[OniTest("SAS: a Slickster falling onto a closed pneumatic door drops through it", Timeout = 90), Layer(0)]
		public static IEnumerator PneumaticDoor(TestContext t)
		{
			t.Speed(3);
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			var door = new GameObject[1];
			yield return ShaftWithDoor(t, inside, "Door", null, door);
			int top = inside.Cell(ShaftX, DoorY + 1);
			t.Assert.Eq(Door.ControlState.Auto, door[0].GetComponent<Door>().CurrentState, "the pneumatic door is on Auto (closed, nothing passing)");
			t.Assert.True(Grid.FakeFloor[top] && !Grid.Solid[top], "the pneumatic door's top cell is fake floor and not solid");

			GameObject slickster = Critter(t, "Oilfloater", inside.Cell(ShaftX, StartY));
			yield return Landed(t, slickster);
			t.Assert.Eq(inside.Cell(ShaftX, 0), Grid.PosToCell(slickster), "the Slickster dropped through to the floor (it is in " + Row(inside, slickster) + ")");
		}

		/// <summary>
		/// A guard on "closed airlocks still catch it", not a test of the patch: a closed airlock's top
		/// cell is solid, so the game lands everything on it without asking the patched method.
		/// </summary>
		[OniTest("SAS: guard: a Slickster falling onto a closed mechanical airlock lands on top of it (solid; the patch is not asked)", Timeout = 90), Layer(0)]
		public static IEnumerator ClosedAirlock(TestContext t)
		{
			t.Speed(3);
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			var door = new GameObject[1];
			yield return ShaftWithDoor(t, inside, "PressureDoor", Door.ControlState.Locked, door);
			int top = inside.Cell(ShaftX, DoorY + 1);
			yield return t.WaitUntil(() => Grid.Solid[top], 15, "the airlock to be closed");

			GameObject slickster = Critter(t, "Oilfloater", inside.Cell(ShaftX, StartY));
			yield return Landed(t, slickster);
			t.Assert.Eq(inside.Cell(ShaftX, DoorY + 2), Grid.PosToCell(slickster), "the Slickster landed on the closed airlock (it is in " + Row(inside, slickster) + ")");
		}

		/// <summary>
		/// A Duplicant reaches the same landing check through the hover layer of its navigation, and the
		/// game lands it on top of an open airlock (row 4). The mod leaves Duplicants alone.
		/// </summary>
		[OniTest("SAS: a Duplicant falling onto an open mechanical airlock lands on top of it, as in the unmodded game", Timeout = 90), Layer(0)]
		public static IEnumerator DupeOpenAirlock(TestContext t)
		{
			t.Speed(3);
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			var door = new GameObject[1];
			yield return ShaftWithDoor(t, inside, "PressureDoor", Door.ControlState.Opened, door);
			int top = inside.Cell(ShaftX, DoorY + 1);
			yield return t.WaitUntil(() => !Grid.Solid[top], 15, "the airlock to open");

			GameObject dupe = t.Dupes.Spawn(1, inside.Cell(ShaftX, StartY))[0].gameObject;
			yield return DupeLanded(t, dupe);
			t.Assert.Eq(inside.Cell(ShaftX, DoorY + 2), Grid.PosToCell(dupe), "the Duplicant landed on the open airlock (it is in " + Row(inside, dupe) + ")");
		}

		/// <summary>
		/// An open airlock rotated to lie flat on the floor of a two-cell shaft (row 0, both cells fake
		/// floor and open to critters, tiles under them). A Hatch lands on top of it, in row 1, and so
		/// does a Slickster: it does not sink into the door's cell, where it would hold the airlock open.
		/// </summary>
		[OniTest("SAS: a Slickster falling onto an open horizontal airlock lying on tiles lands on top of it, as a Hatch does", Timeout = 90), Layer(0)]
		public static IEnumerator HorizontalAirlockOnGround(TestContext t)
		{
			t.Speed(3);
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			Shaft(t, inside, ShaftX, 2);
			// Rotated a quarter turn, the 1x2 airlock reaches one cell right of its origin.
			GameObject door = t.World.Build("PressureDoor", inside.Cell(ShaftX, 0), Orientation.R90);
			yield return t.WaitGameSeconds(1);
			door.GetComponent<Door>().QueueStateChange(Door.ControlState.Opened);
			yield return t.WaitGameSeconds(2);
			int cell = inside.Cell(ShaftX, 0);
			yield return t.WaitUntil(() => !Grid.Solid[cell], 15, "the airlock to open");
			t.Assert.True(Grid.FakeFloor[cell] && Grid.HasDoor[cell] && !Grid.CritterImpassable[cell], "the open horizontal airlock's cell is fake floor, a door, and open to critters");

			GameObject slickster = Critter(t, "Oilfloater", inside.Cell(ShaftX, StartY));
			yield return Landed(t, slickster);
			Grid.CellToXY(Grid.PosToCell(slickster), out _, out int y);
			Grid.CellToXY(inside.Cell(0, 0), out _, out int y0);
			t.Assert.Eq(1, y - y0, "the Slickster landed on top of the airlock, row 1 (it is in " + Row(inside, slickster) + ")");
		}

		/// <summary>
		/// A Liquid Pumping Station (2x4) is fake floor along its bottom row, row 2 here, and is no door:
		/// a Slickster falling into it lands on that row and ends in row 3, as in the unmodded game.
		/// </summary>
		[OniTest("SAS: a Slickster falling into a Liquid Pumping Station still lands on its floor", Timeout = 90), Layer(0)]
		public static IEnumerator PumpingStation(TestContext t)
		{
			t.Speed(3);
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			Shaft(t, inside, ShaftX, 2);
			t.World.Build("LiquidPumpingStation", inside.Cell(ShaftX, DoorY));
			yield return t.WaitGameSeconds(2);
			int floor = inside.Cell(ShaftX, DoorY);
			t.Assert.True(Grid.FakeFloor[floor] && !Grid.Solid[floor] && !Grid.HasDoor[floor], "the station's bottom row is fake floor, not solid and no door");

			GameObject slickster = Critter(t, "Oilfloater", inside.Cell(ShaftX, StartY + 1));
			yield return Landed(t, slickster);
			t.Assert.Eq(inside.Cell(ShaftX, DoorY + 1), Grid.PosToCell(slickster), "the Slickster landed on the station's floor (it is in " + Row(inside, slickster) + ")");
		}
	}
}
