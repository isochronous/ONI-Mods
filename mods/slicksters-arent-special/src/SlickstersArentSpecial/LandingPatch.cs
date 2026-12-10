using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SlickstersArentSpecial
{
	/// <summary>
	/// A falling Slickster lands on a door cell only where a falling Hatch would.
	///
	/// While a critter falls, the game lands it on a fake-floor cell (doors mark their top row as fake
	/// floor, open or closed) when <c>GravityComponents.IsLandableFakeFloor</c> says so. That method
	/// has two branches: the cell is valid floor for the critter's navigation (how walkers and
	/// Duplicants land), or the cell above it is valid hover (how Slicksters land, the only critter
	/// that hovers). The hover check counts any fake floor below as support, so a Slickster lands on
	/// an open airlock or a pneumatic door where a Hatch drops through.
	///
	/// This postfix turns the answer back to false when only the hover branch said yes and the cell
	/// is a door's cell that is not solid: an open airlock, or a pneumatic door in any state. A closed
	/// airlock is solid, so the game never asks and everything still lands on it. Gantries, launch
	/// pads, pumping stations and other fake floors are not doors and are left alone, as is the
	/// navigation itself, so a Slickster still floats across and stands on doors as a Hatch does.
	/// Dead Slicksters go through the same method and drop through the same doors.
	/// </summary>
	[HarmonyPatch]
	public static class LandingPatch
	{
		internal static MethodBase Find()
		{
			return AccessTools.Method(typeof(GravityComponents), "IsLandableFakeFloor", new[] { typeof(Navigator), typeof(int) });
		}

		public static bool Prepare()
		{
			if (Find() != null)
				return true;
			Debug.LogWarning("[SlickstersArentSpecial] GravityComponents.IsLandableFakeFloor(Navigator, int) was not found; Slicksters keep landing on doors as in the unmodded game.");
			return false;
		}

		public static MethodBase TargetMethod()
		{
			return Find();
		}

		public static void Postfix(Navigator navigator, int cell, ref bool __result)
		{
			if (!__result || Grid.Solid[cell] || !Grid.HasDoor[cell])
				return;
			// The floor branch said yes: a walker or Duplicant landing, which the mod leaves alone.
			if (navigator.NavGrid.NavTable.IsValid(cell))
				return;
			// HasDoor is also set by a rocket habitat module's exterior door, which is no Door.
			GameObject building = Grid.Objects[cell, (int)ObjectLayer.Building];
			if (building == null || building.GetComponent<Door>() == null)
				return;
			__result = false;
		}
	}
}
