using HarmonyLib;
using KMod;
using UnityEngine;

namespace SlickstersArentSpecial
{
	public sealed class SlickstersArentSpecialMod : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
			base.OnLoad(harmony);
			Debug.Log("[SlickstersArentSpecial] Loaded version " + typeof(SlickstersArentSpecialMod).Assembly.GetName().Version);
		}
	}
}
