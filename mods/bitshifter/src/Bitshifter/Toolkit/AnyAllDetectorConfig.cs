using System.Collections.Generic;
using STRINGS;
using TUNING;
using UnityEngine;
using PREFAB = Bitshifter.ModStrings.BUILDINGS.PREFABS.ANYALLDETECTOR;

namespace Bitshifter
{
	/// <summary>
	/// Building definition: a 2x1 gate with its own kanim (anim/assets/anyall_detector, drawn by
	/// 3GuB), a ribbon input on the left cell, under the screen, and a 1-bit output on the right
	/// one, under the disc, as the vanilla Ribbon Reader has them. The other values are the Fan-out
	/// Gate's, rotation included: the glyph on the screen is kept upright by the anims, one per
	/// orientation. In the automation overlay it draws behind the logic wires, as the vanilla logic
	/// gates do (LogicGateBaseConfig).
	/// </summary>
	public sealed class AnyAllDetectorConfig : IBuildingConfig
	{
		public const string ID = "AnyAllDetector";

		public override BuildingDef CreateBuildingDef()
		{
			BuildingDef def = BuildingTemplates.CreateBuildingDef(ID, 2, 1, "anyall_detector_kanim", 30, 30f,
				TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER0, MATERIALS.REFINED_METALS, 1600f, BuildLocationRule.Anywhere,
				noise: NOISE_POLLUTION.NONE, decor: TUNING.BUILDINGS.DECOR.PENALTY.TIER0);
			def.Overheatable = false;
			def.Floodable = false;
			def.Entombable = false;
			def.PermittedRotations = PermittedRotations.R360;
			def.ViewMode = OverlayModes.Logic.ID;
			def.AudioCategory = "Metal";
			def.ObjectLayer = ObjectLayer.LogicGate;
			def.SceneLayer = Grid.SceneLayer.LogicGates;
			def.AlwaysOperational = true;
			// The detector needs both ports, so both show the missing-wire icon, as the Ribbon Reader's do.
			def.LogicInputPorts = new List<LogicPorts.Port>
			{
				LogicPorts.Port.RibbonInputPort(AnyAllDetector.InputPort, new CellOffset(0, 0),
					PREFAB.LOGIC_PORT, PREFAB.LOGIC_PORT_ACTIVE, PREFAB.LOGIC_PORT_INACTIVE, show_wire_missing_icon: true),
			};
			def.LogicOutputPorts = new List<LogicPorts.Port>
			{
				LogicPorts.Port.OutputPort(AnyAllDetector.OutputPort, new CellOffset(1, 0),
					PREFAB.LOGIC_PORT_OUTPUT, PREFAB.OUTPUT_PORT_ACTIVE, PREFAB.OUTPUT_PORT_INACTIVE, show_wire_missing_icon: true),
			};
			def.AddSearchTerms(SEARCH_TERMS.AUTOMATION);
			GeneratedBuildings.RegisterWithOverlay(OverlayModes.Logic.HighlightItemIDs, ID);
			return def;
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			go.AddOrGet<AnyAllDetector>();
			go.GetComponent<KPrefabID>().AddTag(GameTags.OverlayBehindConduits);
		}
	}
}
