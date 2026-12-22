using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace SweepZones
{
	/// <summary>
	/// Holds the painted zones (attached to the SaveGame object so they serialize into
	/// the save file) and periodically applies them: debris in sweep zones is marked
	/// for clearing, moppable puddles in mop zones receive mop errand placers, and liquid
	/// in pump zones receives ONI:RetroEdition's pump errand placers when that mod is enabled.
	/// </summary>
	[SerializationConfig(MemberSerialization.OptIn)]
	public sealed class ZoneStore : KMonoBehaviour, ISim1000ms
	{
		private static readonly Tag MopPlacerTag = new Tag("MopPlacer");

		/// <summary>ONI:RetroEdition's Pumping Tool placer (SlurpPlacerConfig.ID).</summary>
		private static readonly Tag PumpPlacerTag = new Tag("SlurpPlacer");

		/// <summary>
		/// ONI:RetroEdition's pump errand placer, or null when that mod is not enabled. Pump
		/// zones are offered only when it is there.
		/// </summary>
		public static GameObject PumpPlacerPrefab => Assets.TryGetPrefab(PumpPlacerTag);

		/// <summary>
		/// Set on debris in a sweep zone whose sweep the player cancelled (Cancel tool or the
		/// item's own button) while it was marked, saved with the item. The zones leave it
		/// alone until a Duplicant picks it up, it is marked for sweeping again, other debris
		/// merges into it, or a sweep zone is painted over it. See the Clearable patches.
		/// </summary>
		public static readonly Tag PlayerCancelled = new Tag("Isochronous_SweepZones_PlayerCancelled");

		public static ZoneStore Instance { get; private set; }

		[Serialize]
		private Dictionary<int, PrioritySetting> sweepCells = new Dictionary<int, PrioritySetting>();

		[Serialize]
		private Dictionary<int, PrioritySetting> mopCells = new Dictionary<int, PrioritySetting>();

		/// <summary>Kept, but not applied, while ONI:RetroEdition is not enabled.</summary>
		[Serialize]
		private Dictionary<int, PrioritySetting> pumpCells = new Dictionary<int, PrioritySetting>();

		/// <summary>Bumped on every mutation so renderers can cache.</summary>
		public int Version { get; private set; }

		public IReadOnlyDictionary<int, PrioritySetting> SweepCells => sweepCells;

		public IReadOnlyDictionary<int, PrioritySetting> MopCells => mopCells;

		public IReadOnlyDictionary<int, PrioritySetting> PumpCells => pumpCells;

		protected override void OnPrefabInit()
		{
			base.OnPrefabInit();
			Instance = this;
		}

		protected override void OnCleanUp()
		{
			if (Instance == this)
				Instance = null;
			base.OnCleanUp();
		}

		/// <summary>Painting a sweep zone over debris lifts the player's earlier cancel, so all of it is swept.</summary>
		public void SetSweep(int cell, PrioritySetting priority)
		{
			sweepCells[cell] = priority;
			Version++;
			if (!Grid.IsValidCell(cell))
				return;
			GameObject first = Grid.Objects[cell, (int)ObjectLayer.Pickupables];
			Pickupable firstPickupable = first != null ? first.GetComponent<Pickupable>() : null;
			if (firstPickupable == null)
				return;
			for (ObjectLayerListItem item = firstPickupable.objectLayerListItem; item != null; item = item.nextItem)
				if (item.pickupable != null)
					item.pickupable.KPrefabID.RemoveTag(PlayerCancelled);
		}

		/// <summary>Debris marked for sweeping that sits in a sweep zone.</summary>
		public static bool IsMarkedInSweepZone(Pickupable pickupable)
		{
			return Instance != null && pickupable.KPrefabID.HasTag(GameTags.Garbage)
				&& Instance.sweepCells.ContainsKey(Grid.PosToCell(pickupable));
		}

		public void RemoveSweep(int cell)
		{
			if (sweepCells.Remove(cell))
				Version++;
		}

		public void SetMop(int cell, PrioritySetting priority)
		{
			mopCells[cell] = priority;
			Version++;
		}

		public void RemoveMop(int cell)
		{
			if (mopCells.Remove(cell))
				Version++;
		}

		public void SetPump(int cell, PrioritySetting priority)
		{
			pumpCells[cell] = priority;
			Version++;
		}

		public void RemovePump(int cell)
		{
			if (pumpCells.Remove(cell))
				Version++;
		}

		/// <summary>
		/// Pump zones go on any open cell: the pump errand takes liquid from a cell with no
		/// floor and of any mass, so a zone can fill a whole pool.
		/// </summary>
		public static bool IsValidPumpZoneCell(int cell)
		{
			return Grid.IsValidCell(cell) && !Grid.Solid[cell];
		}

		/// <summary>
		/// Zones live on open cells directly above solid ground: air, liquid, or
		/// plant-occupied cells over a floor. Grid.Solid is the sim's material
		/// solidity, so surfaces that only Duplicants can stand on (for example
		/// open pneumatic doors) do not count as ground.
		/// </summary>
		public static bool IsValidZoneCell(int cell)
		{
			if (!Grid.IsValidCell(cell) || Grid.Solid[cell])
				return false;
			int below = Grid.CellBelow(cell);
			return Grid.IsValidCell(below) && Grid.Solid[below];
		}

		/// <summary>
		/// Drops zone cells that no longer pass <see cref="IsValidZoneCell"/> (floor dug
		/// out, cell built over, ...). Called when the tool brings up the zone display,
		/// so the terrain can change freely in between without zones flickering away.
		/// </summary>
		public void PruneInvalidCells()
		{
			if (Prune(sweepCells, IsValidZoneCell) | Prune(mopCells, IsValidZoneCell) | Prune(pumpCells, IsValidPumpZoneCell))
				Version++;
		}

		private static bool Prune(Dictionary<int, PrioritySetting> cells, System.Func<int, bool> isValid)
		{
			List<int> invalid = null;
			foreach (int cell in cells.Keys)
			{
				if (isValid(cell))
					continue;
				if (invalid == null)
					invalid = new List<int>();
				invalid.Add(cell);
			}
			if (invalid == null)
				return false;
			foreach (int cell in invalid)
				cells.Remove(cell);
			return true;
		}

		public void Sim1000ms(float dt)
		{
			MarkSweepZones();
			// Mop first: a cell in both zones is mopped when it can be, pumped otherwise.
			PlaceMopErrands();
			PlacePumpErrands();
		}

		private void MarkSweepZones()
		{
			foreach (KeyValuePair<int, PrioritySetting> kvp in sweepCells)
			{
				int cell = kvp.Key;
				if (!Grid.IsValidCell(cell))
					continue;
				GameObject first = Grid.Objects[cell, (int)ObjectLayer.Pickupables];
				if (first == null)
					continue;
				Pickupable firstPickupable = first.GetComponent<Pickupable>();
				if (firstPickupable == null)
					continue;
				for (ObjectLayerListItem item = firstPickupable.objectLayerListItem; item != null; item = item.nextItem)
				{
					GameObject go = item.gameObject;
					Pickupable pickupable = item.pickupable;
					if (go == null || pickupable == null)
						continue;
					KPrefabID prefabID = pickupable.KPrefabID;
					// Forbid Items cancels the sweep only when an item is forbidden, so one marked
					// after that (by an earlier pass, or a save from before this check) is unmarked here.
					if (ForbidItems.IsForbidden(prefabID))
					{
						if (prefabID.HasTag(GameTags.Garbage) && pickupable.Clearable != null)
							pickupable.Clearable.CancelClearing();
						continue;
					}
					// Skip Duplicants, anything already marked (Garbage tag is added by
					// MarkForClear and removed by CancelClearing) so we don't stomp
					// priorities the player changed by hand, and debris whose sweep the
					// player cancelled.
					if (prefabID.HasTag(GameTags.BaseMinion) || prefabID.HasTag(GameTags.Garbage)
						|| prefabID.HasTag(PlayerCancelled))
						continue;
					// Cached-field checks first: things that sit in a zone indefinitely
					// without ever being clearable (critters, for example) are rejected
					// here every pass, so the GetComponents below only run for an item
					// on the one pass that actually marks it.
					Clearable clearable = pickupable.Clearable;
					if (clearable == null || !clearable.isClearable)
						continue;
					if (go.GetComponent<MinionIdentity>() != null)
						continue;
					clearable.MarkForClear();
					Prioritizable prioritizable = go.GetComponent<Prioritizable>();
					if (prioritizable != null)
						prioritizable.SetMasterPriority(kvp.Value);
				}
			}
		}

		private void PlaceMopErrands()
		{
			if (mopCells.Count == 0)
				return;
			GameObject placerPrefab = Assets.GetPrefab(MopPlacerTag);
			if (placerPrefab == null)
				return;
			foreach (KeyValuePair<int, PrioritySetting> kvp in mopCells)
			{
				int cell = kvp.Key;
				// Same conditions the vanilla mop tool enforces.
				if (!IsValidZoneCell(cell) || !Grid.Element[cell].IsLiquid)
					continue;
				if (Grid.Objects[cell, (int)ObjectLayer.MopPlacer] != null)
					continue;
				if (Grid.Mass[cell] > MopTool.maxMopAmt)
					continue;
				PlacePlacer(placerPrefab, cell, kvp.Value);
			}
		}

		/// <summary>The conditions of ONI:RetroEdition's own pump tool: open cell, liquid, no mop or pump errand yet.</summary>
		private void PlacePumpErrands()
		{
			if (pumpCells.Count == 0)
				return;
			GameObject placerPrefab = PumpPlacerPrefab;
			if (placerPrefab == null)
				return;
			foreach (KeyValuePair<int, PrioritySetting> kvp in pumpCells)
			{
				int cell = kvp.Key;
				if (!IsValidPumpZoneCell(cell) || !Grid.Element[cell].IsLiquid)
					continue;
				if (Grid.Objects[cell, (int)ObjectLayer.MopPlacer] != null)
					continue;
				PlacePlacer(placerPrefab, cell, kvp.Value);
			}
		}

		/// <summary>A mop or pump errand on the cell, placed the way the game's mop tool places one.</summary>
		private static void PlacePlacer(GameObject placerPrefab, int cell, PrioritySetting priority)
		{
			GameObject placer = Util.KInstantiate(placerPrefab);
			Grid.Objects[cell, (int)ObjectLayer.MopPlacer] = placer;
			Grid.SceneLayer layer = MopTool.Instance != null ? MopTool.Instance.visualizerLayer : Grid.SceneLayer.Move;
			Vector3 position = Grid.CellToPosCBC(cell, layer);
			position.z -= 0.15f;
			placer.transform.SetPosition(position);
			placer.SetActive(value: true);
			Prioritizable prioritizable = placer.GetComponent<Prioritizable>();
			if (prioritizable != null)
				prioritizable.SetMasterPriority(priority);
		}
	}
}
