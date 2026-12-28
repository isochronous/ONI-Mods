using System.Collections;
using Isochronous.TestKit;
using UnityEngine;

namespace Bitshifter.Tests
{
	/// <summary>
	/// Where the Fan-out Gate, the Any/All Detector and the Ribbon Diagnostic Panel draw in the
	/// automation overlay: behind the logic wires, as a vanilla AND gate does. The overlay sets the
	/// depth from the prefab's overlay tag, so the prefab is checked for the tag and the building
	/// for its depth with the overlay open and closed. Every step waits game time, as a player's would.
	/// </summary>
	public static class OverlayLayer
	{
		private static void AssertTagsLikeAndGate(TestContext t, string id)
		{
			KPrefabID prefab = Assets.GetPrefab(id).GetComponent<KPrefabID>();
			KPrefabID and = Assets.GetPrefab(LogicGateAndConfig.ID).GetComponent<KPrefabID>();
			t.Assert.True(prefab.HasTag(GameTags.OverlayBehindConduits), id + " is tagged to draw behind the wires");
			t.Assert.False(prefab.HasTag(GameTags.OverlayInFrontOfConduits), id + " is not tagged to draw in front of the wires");
			t.Assert.Eq(and.HasTag(GameTags.OverlayBehindConduits), prefab.HasTag(GameTags.OverlayBehindConduits), id + " has the AND gate's behind tag");
			t.Assert.Eq(and.HasTag(GameTags.OverlayInFrontOfConduits), prefab.HasTag(GameTags.OverlayInFrontOfConduits), id + " has the AND gate's front tag");
		}

		/// <summary>
		/// A building and a vanilla AND gate side by side, each with a logic wire across its bottom
		/// row: the depth with the overlay closed, open and closed again.
		/// </summary>
		private static IEnumerator AssertDepth(TestContext t, string id, int width)
		{
			CellRect r = t.Rect(width + 4, 2);
			GameObject building = t.World.Build(id, r.Cell(0, 0));
			GameObject and = t.World.Build(LogicGateAndConfig.ID, r.Cell(width + 1, 0));
			yield return t.WaitGameSeconds(1);

			UtilityDragSession wire = t.Tools.UtilityTool("LogicWire", SimHashes.Copper);
			yield return wire.Path(r.Cell(0, 0), r.Cell(width - 1, 0));
			wire.Dispose();
			wire = t.Tools.UtilityTool("LogicWire", SimHashes.Copper);
			yield return wire.Path(r.Cell(width + 1, 0), r.Cell(width + 2, 0));
			wire.Dispose();
			yield return t.WaitGameSeconds(1);

			float wireZ = Grid.GetLayerZ(Grid.SceneLayer.LogicWires);
			float gateZ = Grid.GetLayerZ(Grid.SceneLayer.LogicGates);
			t.Assert.Near(gateZ, building.transform.GetPosition().z, 0.01f, id + " starts at the logic gate depth");

			// The overlay only moves what is on screen.
			yield return t.LookAt(r.Cell(width / 2, 0), 8f);
			OverlayScreen.Instance.ToggleOverlay(OverlayModes.Logic.ID);
			t.Cleanup(() => OverlayScreen.Instance.ToggleOverlay(OverlayModes.None.ID));
			yield return t.WaitGameSeconds(1);
			float z = building.transform.GetPosition().z;
			t.Assert.True(z > wireZ, id + " is behind the logic wires in the overlay (z " + z + ", wires " + wireZ + ")");
			t.Assert.Near(and.transform.GetPosition().z, z, 0.01f, id + " is at the AND gate's depth in the overlay");

			OverlayScreen.Instance.ToggleOverlay(OverlayModes.None.ID);
			yield return t.WaitGameSeconds(1);
			t.Assert.Near(gateZ, building.transform.GetPosition().z, 0.01f, id + " is back at the logic gate depth after the overlay");
		}

		[OniTest("Bitshifter: the Fan-out Gate is tagged to draw behind the wires, like an AND gate", Timeout = 20), Layer(0)]
		public static IEnumerator FanoutGateTags(TestContext t)
		{
			AssertTagsLikeAndGate(t, FanoutGateConfig.ID);
			yield break;
		}

		[OniTest("Bitshifter: the Any/All Detector is tagged to draw behind the wires, like an AND gate", Timeout = 20), Layer(0)]
		public static IEnumerator AnyAllDetectorTags(TestContext t)
		{
			AssertTagsLikeAndGate(t, AnyAllDetectorConfig.ID);
			yield break;
		}

		[OniTest("Bitshifter: the Ribbon Diagnostic Panel is tagged to draw behind the wires, like an AND gate", Timeout = 20), Layer(0)]
		public static IEnumerator DiagnosticPanelTags(TestContext t)
		{
			AssertTagsLikeAndGate(t, RibbonDiagnosticPanelConfig.ID);
			yield break;
		}

		[OniTest("Bitshifter: the Fan-out Gate draws behind the logic wires in the automation overlay", Timeout = 90), Layer(1)]
		public static IEnumerator FanoutGateDepth(TestContext t)
		{
			yield return AssertDepth(t, FanoutGateConfig.ID, 2);
		}

		[OniTest("Bitshifter: the Any/All Detector draws behind the logic wires in the automation overlay", Timeout = 90), Layer(1)]
		public static IEnumerator AnyAllDetectorDepth(TestContext t)
		{
			yield return AssertDepth(t, AnyAllDetectorConfig.ID, 2);
		}

		[OniTest("Bitshifter: the Ribbon Diagnostic Panel draws behind the logic wires in the automation overlay", Timeout = 90), Layer(1)]
		public static IEnumerator DiagnosticPanelDepth(TestContext t)
		{
			yield return AssertDepth(t, RibbonDiagnosticPanelConfig.ID, 2);
		}
	}
}
