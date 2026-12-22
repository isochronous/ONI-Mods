using System.Runtime.CompilerServices;
using HarmonyLib;
using Isochronous;
using KMod;

[assembly: InternalsVisibleTo("InjuryReport.Tests")]

namespace InjuryReport
{
	public sealed class InjuryReportMod : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
			base.OnLoad(harmony);
			Translations.Register(harmony, typeof(ModStrings));
			Debug.Log("[InjuryReport] Loaded version " + typeof(InjuryReportMod).Assembly.GetName().Version);
		}
	}
}
