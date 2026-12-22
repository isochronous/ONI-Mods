using System.Collections;
using System.Linq;
using HarmonyLib;
using Isochronous.TestKit;
using Isochronous.TestRunner;
using UnityEngine;

namespace InjuryReport.Tests
{
	public static class Reports
	{
		private static GameObject SpawnCritter(string prefab, int cell)
		{
			var go = GameUtil.KInstantiate(Assets.GetPrefab(prefab), Grid.CellToPosCBC(cell, Grid.SceneLayer.Creatures), Grid.SceneLayer.Creatures);
			go.SetActive(true);
			return go;
		}

		/// <summary>The tooltip lines the details screen's status entry for <paramref name="item"/> shows.</summary>
		private static string[] StatusTooltip(StatusItem item)
		{
			var screen = Object.FindAnyObjectByType<SimpleInfoScreen>();
			if (screen == null)
				return null;
			var entries = Traverse.Create(screen).Field("statusItems").GetValue<System.Collections.Generic.List<SimpleInfoScreen.StatusItemEntry>>();
			var entry = entries?.FirstOrDefault(e => e.item.item == item);
			if (entry == null)
				return null;
			var tip = Traverse.Create(entry).Field("toolTip").GetValue<ToolTip>();
			Traverse.Create(entry).Method("OnToolTip").GetValue();
			return Enumerable.Range(0, tip.multiStringCount).Select(tip.GetMultiString).ToArray();
		}

		[OniTest("Injury Report: a Pokeshell's hit is logged as its attack, and the Fleeing tooltip names the Pokeshell and where it is", Timeout = 90, Boxed = true), Layer(1)]
		public static IEnumerator AttackAndFlee(TestContext t)
		{
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			var dupe = t.Dupes.Spawn(1, inside.Cell(4, 0))[0].gameObject;
			var crab = SpawnCritter("Crab", inside.Cell(9, 0));
			yield return t.WaitGameSeconds(2);
			yield return t.LookAt(inside.Cell(6, 0));
			yield return t.Screens.Select(dupe);

			crab.GetComponent<Weapon>().AttackTarget(dupe);
			var injuries = DamageLog.For(dupe.GetComponent<Health>());
			t.Assert.Eq(1, injuries.Count, "injuries logged after one hit");
			t.Log("logged: " + injuries[0].Source);
			t.Assert.True(injuries[0].Source.StartsWith("Attacked by Pokeshell ("), "the injury names the Pokeshell: " + injuries[0].Source);

			yield return t.WaitUntil(() => StatusTooltips.Threat(dupe, out bool fleeing) != null && fleeing, 20, "the Duplicant to flee from the Pokeshell");
			string text = StatusTooltips.FleeingText(dupe);
			t.Log("fleeing: " + text);
			t.Assert.True(text.StartsWith("Running from: Pokeshell, ") && text.Contains(" right"), "the Fleeing text names the Pokeshell and its side: " + text);

			yield return t.WaitGameSeconds(1);
			var lines = StatusTooltip(Db.Get().DuplicantStatusItems.Fleeing);
			t.Assert.NotNull(lines, "the details screen lists Fleeing");
			t.Log("Fleeing tooltip: " + string.Join(" | ", lines));
			t.Assert.True(lines.Any(l => l.StartsWith("Running from: Pokeshell")), "the Fleeing tooltip has the threat line");
			yield return t.Screenshot("fleeing");

			StatusTooltips.SelectThreat(null);
			yield return t.WaitGameSeconds(1);
			t.Assert.True(SelectTool.Instance.selected != null && SelectTool.Instance.selected.gameObject == crab, "clicking Fleeing selects the Pokeshell");
		}

		[OniTest("Injury Report: a Duplicant in scalding heat has the burn logged with what it stands in and its temperature", Timeout = 120, Boxed = true), Layer(1)]
		public static IEnumerator Scalding(TestContext t)
		{
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			for (int x = 0; x < inside.W; x++)
				for (int y = 0; y < inside.H; y++)
					SimMessages.ReplaceAndDisplaceElement(inside.Cell(x, y), SimHashes.Steam, CellEventLogger.Instance.DebugTool, 5f, 450f);
			yield return t.WaitGameSeconds(2);
			var dupe = t.Dupes.Spawn(1, inside.Cell(4, 0))[0].gameObject;
			var health = dupe.GetComponent<Health>();
			yield return t.LookAt(inside.Cell(4, 0));
			yield return t.WaitUntil(() => DamageLog.For(health).Count > 0, 60, "the Duplicant to be scalded");
			string source = DamageLog.For(health)[0].Source;
			t.Log("logged: " + source);
			t.Assert.True(source.StartsWith("Scalded by ") && source.Contains(" at "), "the injury names what the Duplicant stands in and its temperature: " + source);
		}

		[OniTest("Injury Report: damage from code the mod does not know is logged with the calling method", Timeout = 30, Boxed = true), Layer(1)]
		public static IEnumerator UnknownCaller(TestContext t)
		{
			CellRect inside = t.Dupes.Box();
			yield return t.WaitGameSeconds(1);
			var dupe = t.Dupes.Spawn(1, inside.Cell(4, 0))[0].gameObject;
			var health = dupe.GetComponent<Health>();
			yield return t.WaitGameSeconds(1);
			health.Damage(5f);
			health.Damage(3f);
			var injuries = DamageLog.For(health);
			t.Assert.Eq(1, injuries.Count, "two hits from one caller merge into one injury");
			t.Log("logged: " + injuries[0].Source);
			t.Assert.True(injuries[0].Source.StartsWith("Unrecognised source: InjuryReport.Tests.Reports"), "the injury names the caller: " + injuries[0].Source);
			t.Assert.Eq(8, Mathf.RoundToInt(injuries[0].Amount), "merged damage");
			string text = StatusTooltips.InjuryText(health);
			t.Log(text);
			t.Assert.True(text.Contains("-8 HP"), "the injury tooltip shows the damage");
		}
	}
}
