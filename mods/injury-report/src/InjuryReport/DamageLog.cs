using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using S = InjuryReport.ModStrings.UI.INJURY_REPORT.SOURCES;

namespace InjuryReport
{
	/// <summary>One cause of damage to a Duplicant, with repeated hits from it within a few seconds merged.</summary>
	internal sealed class Injury
	{
		internal string Source;
		internal float Amount;
		internal float First;
		internal float Last;
	}

	/// <summary>
	/// The injuries each Duplicant took since the colony was loaded. Every damage reaches
	/// Health.Damage; the game code that called it names the cause in <see cref="Pending"/>
	/// first (see DamageSources), and damage from any other caller is put down to that caller.
	/// </summary>
	internal static class DamageLog
	{
		/// <summary>Injuries kept per Duplicant, newest last.</summary>
		internal const int Kept = 8;

		/// <summary>Hits from one cause this close together, in game seconds, count as one injury.</summary>
		internal const float MergeWindow = 10f;

		private static readonly ConditionalWeakTable<Health, List<Injury>> Logs = new ConditionalWeakTable<Health, List<Injury>>();

		/// <summary>The cause of the damage the running game code deals, null when it is not one the mod knows.</summary>
		internal static string Pending;

		internal static IList<Injury> For(Health health) =>
			health != null && Logs.TryGetValue(health, out var log) ? log : (IList<Injury>)new Injury[0];

		internal static void Record(Health health, float amount, string source)
		{
			float now = GameClock.Instance != null ? GameClock.Instance.GetTime() : Time.time;
			var log = Logs.GetOrCreateValue(health);
			var last = log.Count > 0 ? log[log.Count - 1] : null;
			if (last != null && last.Source == source && now - last.Last <= MergeWindow)
			{
				last.Amount += amount;
				last.Last = now;
				return;
			}
			log.Add(new Injury { Source = source, Amount = amount, First = now, Last = now });
			if (log.Count > Kept)
				log.RemoveAt(0);
			Debug.Log("[InjuryReport] " + health.GetProperName() + " at " + Grid.CellToXY(Grid.PosToCell(health)) + ": " + source);
		}

		/// <summary>Names the first method on the stack outside Health, Harmony and this mod.</summary>
		internal static string Caller()
		{
			var frames = new StackTrace(1, false).GetFrames();
			if (frames != null)
				foreach (var frame in frames)
				{
					MethodBase method = frame.GetMethod();
					var type = method?.DeclaringType;
					if (type == null || type == typeof(Health) || type.Assembly == typeof(DamageLog).Assembly ||
						type.Assembly == typeof(Harmony).Assembly)
						continue;
					return string.Format(S.UNKNOWN, type.FullName + "." + method.Name);
				}
			return string.Format(S.UNKNOWN, "?");
		}
	}

	[HarmonyPatch(typeof(Health), nameof(Health.Damage))]
	internal static class Health_Damage
	{
		private static void Prefix(Health __instance, float amount)
		{
			if (amount <= 0f || __instance.State == Health.HealthState.Invincible || __instance.State == Health.HealthState.Dead ||
				!__instance.TryGetComponent<MinionIdentity>(out _))
				return;
			DamageLog.Record(__instance, amount, DamageLog.Pending ?? DamageLog.Caller());
		}
	}
}
