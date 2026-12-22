using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using UnityEngine;
using R = InjuryReport.ModStrings.UI.INJURY_REPORT;

namespace InjuryReport
{
	/// <summary>
	/// Adds lines to the tooltips of the Fleeing and injury statuses in the selected Duplicant's
	/// status list. The game passes these statuses no data naming the threat or the cause, so the
	/// lines are built from the Duplicant the details screen shows.
	/// </summary>
	internal static class StatusTooltips
	{
		private static readonly HashSet<string> WoundEffects = new HashSet<string> { "LightWounds", "ModerateWounds", "SevereWounds" };

		/// <summary>What the Duplicant's flee errand runs from, null when it is not fleeing.</summary>
		internal static GameObject Threat(GameObject dupe, out bool fleeing)
		{
			fleeing = false;
			if (dupe == null || !dupe.TryGetComponent<ChoreDriver>(out var driver))
				return null;
			if (!(driver.GetCurrentChore() is FleeChore flee) || flee.smi == null)
				return null;
			fleeing = true;
			return flee.smi.sm.fleeFromTarget.Get(flee.smi);
		}

		internal static string FleeingText(GameObject dupe)
		{
			var threat = Threat(dupe, out bool fleeing);
			if (!fleeing)
				return null;
			if (threat == null)
				return R.FLEEING_GONE;
			return string.Format(R.FLEEING_FROM, DamageSources.Name(threat),
				DamageSources.Where(Grid.PosToCell(dupe), Grid.PosToCell(threat))) + "\n" + R.FLEEING_CLICK;
		}

		internal static string InjuryText(Health health)
		{
			var log = DamageLog.For(health);
			if (log.Count == 0)
				return R.NONE;
			float now = GameClock.Instance != null ? GameClock.Instance.GetTime() : Time.time;
			var text = new StringBuilder(R.RECENT);
			for (int i = log.Count - 1; i >= 0; i--)
			{
				var injury = log[i];
				text.Append('\n').AppendFormat(R.LINE, injury.Source, Mathf.CeilToInt(injury.Amount),
					GameUtil.GetFormattedTime(Mathf.Max(0f, now - injury.Last)));
			}
			return text.ToString();
		}

		internal static bool IsInjuryStatus(StatusItem item) =>
			item != null && (item == Db.Get().CreatureStatusItems.HealthStatus || WoundEffects.Contains(item.Id));

		internal static string ExtraFor(StatusItem item, GameObject dupe)
		{
			if (item == null || dupe == null || !dupe.TryGetComponent<MinionIdentity>(out _))
				return null;
			if (item == Db.Get().DuplicantStatusItems.Fleeing)
				return FleeingText(dupe);
			if (IsInjuryStatus(item) && dupe.TryGetComponent<Health>(out var health))
				return InjuryText(health);
			return null;
		}

		/// <summary>Selects what the details screen's Duplicant is fleeing from and moves the camera to it.</summary>
		internal static void SelectThreat(object data)
		{
			var threat = Threat(DetailsScreen.Instance != null ? DetailsScreen.Instance.target : null, out _);
			if (threat != null && threat.TryGetComponent<KSelectable>(out var selectable) && SelectTool.Instance != null)
				SelectTool.Instance.SelectAndFocus(threat.transform.GetPosition(), selectable);
		}
	}

	[HarmonyPatch(typeof(SimpleInfoScreen.StatusItemEntry), "OnToolTip")]
	internal static class StatusItemEntry_OnToolTip
	{
		private static void Postfix(SimpleInfoScreen.StatusItemEntry __instance, ToolTip ___toolTip, TextStyleSetting ___tooltipStyle)
		{
			var dupe = DetailsScreen.Instance != null ? DetailsScreen.Instance.target : null;
			string extra = StatusTooltips.ExtraFor(__instance.item.item, dupe);
			if (extra != null && ___toolTip != null)
				___toolTip.AddMultiStringTooltip(extra, ___tooltipStyle);
		}
	}

	[HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
	internal static class Db_Initialize
	{
		private static void Postfix()
		{
			var fleeing = Db.Get().DuplicantStatusItems.Fleeing;
			if (fleeing.statusItemClickCallback == null)
				fleeing.statusItemClickCallback = StatusTooltips.SelectThreat;
		}
	}
}
