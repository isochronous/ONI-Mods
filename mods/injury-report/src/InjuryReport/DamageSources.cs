using System;
using HarmonyLib;
using UnityEngine;
using R = InjuryReport.ModStrings.UI.INJURY_REPORT;
using S = InjuryReport.ModStrings.UI.INJURY_REPORT.SOURCES;

namespace InjuryReport
{
	/// <summary>
	/// The game code that damages Duplicants. Each patch names the cause in DamageLog.Pending
	/// while the method runs and clears it when the method returns or throws.
	/// </summary>
	internal static class DamageSources
	{
		internal static Exception Clear(Exception __exception)
		{
			DamageLog.Pending = null;
			return __exception;
		}

		/// <summary>Where <paramref name="cell"/> is seen from <paramref name="from"/>: "3 tiles left, 1 tile up".</summary>
		internal static string Where(int from, int cell)
		{
			if (!Grid.IsValidCell(from) || !Grid.IsValidCell(cell))
				return "?";
			Vector2I a = Grid.CellToXY(from), b = Grid.CellToXY(cell);
			int dx = b.x - a.x, dy = b.y - a.y;
			string text;
			if (dx == 0 && dy == 0)
				text = R.SAME_TILE;
			else
			{
				string h = dx == 0 ? null : string.Format(dx < 0 ? R.LEFT : R.RIGHT, Tiles(Math.Abs(dx)));
				string v = dy == 0 ? null : string.Format(dy < 0 ? R.DOWN : R.UP, Tiles(Math.Abs(dy)));
				text = h != null && v != null ? h + ", " + v : h ?? v;
			}
			return Grid.Solid[cell] ? string.Format(R.INSIDE_SOLID, text) : text;
		}

		private static string Tiles(int n) => n == 1 ? (string)R.ONE_TILE : string.Format(R.TILES, n);

		internal static string Name(GameObject go) => go == null ? "?" : StripLinks(go.GetProperName());

		internal static string StripLinks(string text) => global::STRINGS.UI.StripLinkFormatting(text);
	}

	[HarmonyPatch(typeof(Hit), MethodType.Constructor, new[] { typeof(AttackProperties), typeof(GameObject) })]
	internal static class Hit_Ctor
	{
		private static void Prefix(AttackProperties properties, GameObject target)
		{
			var attacker = properties?.attacker != null ? properties.attacker.gameObject : null;
			DamageLog.Pending = attacker == null ? null : string.Format(S.ATTACKED, DamageSources.Name(attacker),
				DamageSources.Where(Grid.PosToCell(target), Grid.PosToCell(attacker)));
		}

		private static Exception Finalizer(Exception __exception) => DamageSources.Clear(__exception);
	}

	[HarmonyPatch(typeof(Comet), "DamageThings")]
	internal static class Comet_DamageThings
	{
		private static void Prefix(Comet __instance) =>
			DamageLog.Pending = string.Format(S.COMET, DamageSources.Name(__instance.gameObject));

		private static Exception Finalizer(Exception __exception) => DamageSources.Clear(__exception);
	}

	[HarmonyPatch(typeof(HighEnergyParticle), nameof(HighEnergyParticle.CheckCollision))]
	internal static class HighEnergyParticle_CheckCollision
	{
		private static void Prefix() => DamageLog.Pending = S.RADBOLT;

		private static Exception Finalizer(Exception __exception) => DamageSources.Clear(__exception);
	}

	[HarmonyPatch(typeof(StressShockChore.StatesInstance), nameof(StressShockChore.StatesInstance.ShockUpdate200))]
	internal static class StressShockChore_ShockUpdate200
	{
		private static void Prefix(StressShockChore.StatesInstance smi) =>
			DamageLog.Pending = string.Format(S.ZAPPED, DamageSources.Name(smi.master.gameObject));

		private static Exception Finalizer(Exception __exception) => DamageSources.Clear(__exception);
	}

	[HarmonyPatch(typeof(SelfChargingElectrobank), nameof(SelfChargingElectrobank.Explode))]
	internal static class SelfChargingElectrobank_Explode
	{
		private static void Prefix() => DamageLog.Pending = S.POWER_BANK;

		private static Exception Finalizer(Exception __exception) => DamageSources.Clear(__exception);
	}

	[HarmonyPatch(typeof(GameUtil), nameof(GameUtil.CreateExplosion))]
	internal static class GameUtil_CreateExplosion
	{
		private static void Prefix() => DamageLog.Pending = S.EXPLOSION;

		private static Exception Finalizer(Exception __exception) => DamageSources.Clear(__exception);
	}

	/// <summary>Scalding and frostbite: what the Duplicant stands in, and how hot or cold it has been on average.</summary>
	internal static class Temperature
	{
		internal static string Describe(ScaldingMonitor.Instance smi, LocString format)
		{
			int cell = Grid.PosToCell(smi.gameObject);
			string element = Grid.IsValidCell(cell) ? DamageSources.StripLinks(Grid.Element[cell].name) : "?";
			return string.Format(format, element, GameUtil.GetFormattedTemperature(smi.AverageExternalTemperature));
		}
	}

	[HarmonyPatch(typeof(ScaldingMonitor), nameof(ScaldingMonitor.TakeScaldDamage))]
	internal static class ScaldingMonitor_TakeScaldDamage
	{
		private static void Prefix(ScaldingMonitor.Instance smi) => DamageLog.Pending = Temperature.Describe(smi, S.SCALDED);

		private static Exception Finalizer(Exception __exception) => DamageSources.Clear(__exception);
	}

	[HarmonyPatch(typeof(ScaldingMonitor), nameof(ScaldingMonitor.TakeColdDamage))]
	internal static class ScaldingMonitor_TakeColdDamage
	{
		private static void Prefix(ScaldingMonitor.Instance smi) => DamageLog.Pending = Temperature.Describe(smi, S.FROZEN);

		private static Exception Finalizer(Exception __exception) => DamageSources.Clear(__exception);
	}
}
