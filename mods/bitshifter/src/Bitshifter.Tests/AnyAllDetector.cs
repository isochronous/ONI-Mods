using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Isochronous.TestKit;
using UnityEngine;
using Detector = Bitshifter.AnyAllDetector;

namespace Bitshifter.Tests
{
	/// <summary>
	/// The Any/All Detector: its output in Any and All mode, with no bits picked and with the input
	/// unwired, the one-tick delay, saving, copying, the build menu, the anim per mode, output and
	/// orientation, and its side screens (the mode buttons above the vanilla bit selector). The
	/// input ribbon is fed by a source Ribbon Diagnostic Panel; the output is read from the
	/// detector's port and from an alarm behind it. Every step waits game time, as a player's would.
	/// </summary>
	public static class AnyAllDetector
	{
		/// <summary>Bits 3 and 17, 0-based.</summary>
		private const int Watched = (1 << 2) | (1 << 16);
		/// <summary>Bit 5, 0-based: not watched.</summary>
		private const int Other = 1 << 4;

		private static string AnimOf(GameObject detector)
		{
			return Anims.Current(detector.GetComponent<KBatchedAnimController>());
		}

		/// <summary>The rows the bit selector shows highlighted (MultiToggle state 0), by bit, 0-based.</summary>
		private static List<int> Highlighted(LogicBitSelectorSideScreen screen)
		{
			return screen.toggles_by_int.Where(row => row.Value.CurrentState == 0).Select(row => row.Key).OrderBy(bit => bit).ToList();
		}

		[OniTest("Bitshifter: Any/All Detector in Any mode is on while any watched bit is on", Timeout = 90), Layer(1)]
		public static IEnumerator AnyMode(TestContext t)
		{
			DetectorRig rig = null;
			yield return DetectorRig.Build(t, t.Rect(DetectorRig.Width, DetectorRig.Height), true, x => rig = x);
			rig.DetectorPart.SetBits(Watched);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(Detector.Mode.Any, rig.DetectorPart.CurrentMode, "a new detector is in Any mode");
			t.Assert.Eq(0, rig.DetectorPart.OutputValue, "nothing on the ribbon: off");

			rig.Feed(1 << 16);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "watched bit 17 on: on");
			t.Assert.True(rig.AlarmInput > 0, "the alarm sees it");

			rig.Feed(Other);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(0, rig.DetectorPart.OutputValue, "only unwatched bit 5 on: off");
			t.Assert.Eq(0, rig.AlarmInput, "the alarm goes quiet");
		}

		[OniTest("Bitshifter: Any/All Detector in All mode is on only while every watched bit is on", Timeout = 90), Layer(1)]
		public static IEnumerator AllMode(TestContext t)
		{
			DetectorRig rig = null;
			yield return DetectorRig.Build(t, t.Rect(DetectorRig.Width, DetectorRig.Height), true, x => rig = x);
			rig.DetectorPart.SetBits(Watched);
			rig.DetectorPart.SetMode(Detector.Mode.All);
			rig.Feed(1 << 2);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(0, rig.DetectorPart.OutputValue, "bit 3 on, bit 17 off: off");
			t.Assert.Eq(0, rig.AlarmInput, "the alarm is quiet");

			rig.Feed(Watched);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "bits 3 and 17 on: on");
			t.Assert.True(rig.AlarmInput > 0, "the alarm sees it");

			rig.Feed(Watched | Other);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "an unwatched bit on as well: still on");
		}

		[OniTest("Bitshifter: Any/All Detector honours bit 31, the top of the mask", Timeout = 90), Layer(1)]
		public static IEnumerator TopBit(TestContext t)
		{
			const int top = 1 << 30;
			DetectorRig rig = null;
			yield return DetectorRig.Build(t, t.Rect(DetectorRig.Width, DetectorRig.Height), true, x => rig = x);
			rig.DetectorPart.SetBits(top);
			rig.DetectorPart.SetMode(Detector.Mode.All);
			t.Assert.Eq(top, rig.DetectorPart.Bits, "bit 31 is picked, and kept");

			rig.Feed(top);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(Detector.Mode.All, rig.DetectorPart.CurrentMode, "All mode");
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "All, only bit 31 picked, bit 31 on: on");
			t.Assert.True(rig.AlarmInput > 0, "the alarm sees it");

			rig.Feed(top - 1);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(0, rig.DetectorPart.OutputValue, "every other bit on but bit 31 off: off");
			t.Assert.Eq(0, rig.AlarmInput, "the alarm goes quiet");

			rig.DetectorPart.SetMode(Detector.Mode.Any);
			rig.Feed(top);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "Any, bit 31 on: on");
		}

		[OniTest("Bitshifter: Any/All Detector with no bits picked is on in All mode and off in Any mode", Timeout = 90), Layer(1)]
		public static IEnumerator NoBitsPicked(TestContext t)
		{
			DetectorRig rig = null;
			yield return DetectorRig.Build(t, t.Rect(DetectorRig.Width, DetectorRig.Height), true, x => rig = x);
			rig.Feed(Watched | Other);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(0, rig.DetectorPart.Bits, "a new detector has no bits picked");
			t.Assert.Eq(0, rig.DetectorPart.OutputValue, "Any with no bits: off");

			rig.DetectorPart.SetMode(Detector.Mode.All);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "All with no bits: on");
			t.Assert.True(rig.AlarmInput > 0, "the alarm sees it");
		}

		[OniTest("Bitshifter: Any/All Detector with its input unwired or cut is off and shows off, even in All mode with no bits", Timeout = 120), Layer(1)]
		public static IEnumerator UnwiredInput(TestContext t)
		{
			DetectorRig rig = null;
			yield return DetectorRig.Build(t, t.Rect(DetectorRig.Width, DetectorRig.Height), false, x => rig = x);
			rig.DetectorPart.SetMode(Detector.Mode.All);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.False(rig.DetectorPart.InputWired, "the input is unwired");
			t.Assert.Eq(0, rig.DetectorPart.OutputValue, "unwired: off");
			t.Assert.Eq(0, rig.AlarmInput, "the alarm is quiet");
			t.Assert.Eq(Detector.AnimOff, AnimOf(rig.Detector), "unwired: the off look");

			yield return rig.WireInput(t);
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "wired: All with no bits is on");
			t.Assert.Eq("all_1_r0", AnimOf(rig.Detector), "wired: the All glyph, on");

			yield return rig.CutInput(t);
			t.Assert.False(rig.DetectorPart.InputWired, "the input is unwired again");
			t.Assert.Eq(0, rig.DetectorPart.OutputValue, "cut: off again");
			t.Assert.Eq(0, rig.AlarmInput, "the alarm goes quiet");
			t.Assert.Eq(Detector.AnimOff, AnimOf(rig.Detector), "cut: the off look again");
		}

		[OniTest("Bitshifter: Any/All Detector output follows its input one logic tick later, as a gate's does", Timeout = 90), Layer(1)]
		public static IEnumerator OneTickDelay(TestContext t)
		{
			DetectorRig rig = null;
			yield return DetectorRig.Build(t, t.Rect(DetectorRig.Width, DetectorRig.Height), true, x => rig = x);
			rig.DetectorPart.SetBits(Watched);
			yield return t.WaitGameSeconds(0.5);

			// After every logic tick: whether the detector's input carries bit 17, and whether the alarm's wire is on.
			int tick = 0, inputTick = -1, outputTick = -1;
			System.Action onTick = () =>
			{
				tick++;
				if (inputTick < 0 && (rig.DetectorPart.InputValue & (1 << 16)) != 0)
					inputTick = tick;
				if (outputTick < 0 && rig.AlarmInput > 0)
					outputTick = tick;
			};
			LogicCircuitManager circuits = Game.Instance.logicCircuitManager;
			circuits.onLogicTick += onTick;
			t.Cleanup(() => circuits.onLogicTick -= onTick);

			rig.Feed(1 << 16);
			yield return t.WaitUntil(() => outputTick > 0, 10, "the alarm to see the detector's output");
			t.Log("input on at tick " + inputTick + ", output on at tick " + outputTick);
			t.Assert.True(inputTick > 0, "the input changed");
			t.Assert.Eq(inputTick + 1, outputTick, "the output followed one tick after the input");
		}

		[OniTest("Bitshifter: Any/All Detector saved and loaded keeps its mode, its bits and its output", Timeout = 120), Layer(1)]
		public static IEnumerator SavedAndLoaded(TestContext t)
		{
			DetectorRig rig = null;
			yield return DetectorRig.Build(t, t.Rect(DetectorRig.Width, DetectorRig.Height), true, x => rig = x);
			rig.DetectorPart.SetBits(Watched);
			rig.DetectorPart.SetMode(Detector.Mode.All);
			rig.Feed(Watched);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.True(rig.AlarmInput > 0, "before the save the alarm sees it");

			Tag tag = rig.Detector.PrefabID();
			byte[] file = SaveFile.Capture(rig.Detector);
			t.World.Destroy(rig.Detector);
			yield return t.WaitGameSeconds(1);
			t.Assert.Eq(0, rig.AlarmInput, "with the detector gone the alarm is quiet");
			GameObject back = SaveFile.Restore(tag, file);
			yield return t.WaitGameSeconds(1);
			var part = back.GetComponent<Detector>();
			t.Assert.Eq(Detector.Mode.All, part.CurrentMode, "the mode is kept");
			t.Assert.Eq(Watched, part.Bits, "the bits are kept");
			t.Assert.True(part.InputWired, "the loaded detector is wired");
			t.Assert.Eq(1, part.OutputValue, "the output is sent again");
			t.Assert.True(rig.AlarmInput > 0, "the alarm sees the loaded detector");
			t.Assert.Eq("all_1_r0", AnimOf(back), "the loaded detector shows the All glyph, on");
		}

		[OniTest("Bitshifter: Any/All Detector copy settings gives another detector the mode and the bits", Timeout = 40), Layer(0)]
		public static IEnumerator CopySettings(TestContext t)
		{
			CellRect r = t.Rect(5, 1);
			GameObject a = t.World.Build(AnyAllDetectorConfig.ID, r.Cell(0, 0));
			GameObject b = t.World.Build(AnyAllDetectorConfig.ID, r.Cell(3, 0));
			yield return t.WaitGameSeconds(1);
			a.GetComponent<Detector>().SetBits(Watched);
			a.GetComponent<Detector>().SetMode(Detector.Mode.All);
			yield return t.WaitGameSeconds(0.5);
			b.Trigger((int)GameHashes.CopySettings, a);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(Detector.Mode.All, b.GetComponent<Detector>().CurrentMode, "the copy has the mode");
			t.Assert.Eq(Watched, b.GetComponent<Detector>().Bits, "the copy has the bits");
			t.Assert.Eq(Watched, a.GetComponent<Detector>().Bits, "the source keeps them");
		}

		[OniTest("Bitshifter: Any/All Detector is in Automation > wires after the Fan-out Gate and unlocked by Parallel Automation", Timeout = 20), Layer(0)]
		public static IEnumerator BuildMenuAndResearch(TestContext t)
		{
			var list = TUNING.BUILDINGS.PLANORDER.First(p => p.category == "Automation").buildingAndSubcategoryData;
			int detector = list.FindIndex(pair => pair.Key == AnyAllDetectorConfig.ID);
			int gate = list.FindIndex(pair => pair.Key == FanoutGateConfig.ID);
			t.Assert.True(detector >= 0, "the detector is in the Automation build menu");
			t.Assert.Eq(gate + 1, detector, "right after the Fan-out Gate");
			t.Assert.Eq("wires", list[detector].Value, "in the wires subcategory");
			Tech tech = Db.Get().Techs.Get("ParallelAutomation");
			t.Assert.True(tech.unlockedItemIDs.Contains(AnyAllDetectorConfig.ID), "unlocked by Parallel Automation");
			t.Assert.Eq(1, tech.unlockedItemIDs.Count(id => id == AnyAllDetectorConfig.ID), "listed once");
			yield break;
		}

		/// <summary>
		/// One detector per orientation, every input on one ribbon from a source panel. The ribbon
		/// runs along row 2 from the panel's output (0, 3); each detector's input is its origin cell,
		/// reached by one ribbon piece off that row, with the detector's other cell away from it:
		/// unturned at (2, 1) reaching right, R90 at (5, 1) reaching down, R180 at (8, 1) reaching
		/// left and R270 at (10, 3) reaching up.
		/// </summary>
		private static readonly (Orientation orientation, int x, int y)[] Turned =
		{
			(Orientation.Neutral, 2, 1), (Orientation.R90, 5, 1), (Orientation.R180, 8, 1), (Orientation.R270, 10, 3),
		};

		[OniTest("Bitshifter: Any/All Detector plays the anim for its mode, its output and its orientation, at all four orientations", Timeout = 180), Layer(1)]
		public static IEnumerator AnimPerOrientation(TestContext t)
		{
			CellRect r = t.Rect(12, 5);
			GameObject source = t.World.Build(RibbonDiagnosticPanelConfig.ID, r.Cell(0, 3));
			var detectors = new List<Detector>();
			foreach (var (orientation, x, y) in Turned)
				detectors.Add(t.World.Build(AnyAllDetectorConfig.ID, r.Cell(x, y), orientation).GetComponent<Detector>());
			yield return t.WaitGameSeconds(1);

			UtilityDragSession ribbon = t.Tools.UtilityTool("LogicRibbon", SimHashes.Copper);
			var spine = new List<int> { r.Cell(0, 3) };
			for (int x = 0; x <= 10; x++)
				spine.Add(r.Cell(x, 2));
			yield return ribbon.Path(spine.ToArray());
			ribbon.Dispose();
			foreach (var (_, x, y) in Turned)
			{
				ribbon = t.Tools.UtilityTool("LogicRibbon", SimHashes.Copper);
				yield return ribbon.Path(r.Cell(x, 2), r.Cell(x, y));
				ribbon.Dispose();
			}
			yield return t.WaitGameSeconds(1);
			source.GetComponent<RibbonDiagnosticPanel>().SetSwitches(1 << 0);
			yield return t.WaitGameSeconds(0.5);
			foreach (Detector detector in detectors)
				t.Assert.True(detector.InputWired, "the detector turned " + detector.GetComponent<Rotatable>().GetOrientation() + " is wired");

			yield return t.LookAt(r.Cell(6, 2), 8f);
			// Bit 1 is on: watching bit 1 is on in either mode, adding bit 2 turns All off, bit 2 alone turns Any off.
			var looks = new (Detector.Mode mode, int bits, string anim)[]
			{
				(Detector.Mode.Any, 1 << 0, "any_1"), (Detector.Mode.Any, 1 << 1, "any_0"),
				(Detector.Mode.All, (1 << 0) | (1 << 1), "all_0"), (Detector.Mode.All, 1 << 0, "all_1"),
			};
			foreach (var (mode, bits, anim) in looks)
			{
				foreach (Detector detector in detectors)
				{
					detector.SetMode(mode);
					detector.SetBits(bits);
				}
				yield return t.WaitGameSeconds(0.5);
				for (int k = 0; k < detectors.Count; k++)
					t.Assert.Eq(anim + "_r" + k, AnimOf(detectors[k].gameObject), "turned " + Turned[k].orientation + ", " + mode + ": the anim");
				yield return t.Screenshot(anim);
			}
		}

		[OniTest("Bitshifter: Any/All Detector mode buttons sit above the bit selector, and clicks pick the mode and several bits", Timeout = 120), Layer(2)]
		public static IEnumerator SideScreens(TestContext t)
		{
			DetectorRig rig = null;
			yield return DetectorRig.Build(t, t.Rect(DetectorRig.Width, DetectorRig.Height), true, x => rig = x);
			rig.Feed(Watched);
			yield return t.WaitGameSeconds(0.5);
			yield return t.LookAt(global::Grid.PosToCell(rig.Detector), 6f);
			yield return t.Screens.Select(rig.Detector);
			AnyAllDetectorSideScreen modes = t.Screens.SideScreen<AnyAllDetectorSideScreen>();
			LogicBitSelectorSideScreen bits = t.Screens.SideScreen<LogicBitSelectorSideScreen>();
			t.Assert.NotNull(modes, "the mode screen is showing");
			t.Assert.NotNull(bits, "the bit selector is showing");
			t.Assert.True(modes.transform.parent == bits.transform.parent, "both in the same tab");
			t.Assert.True(modes.transform.GetSiblingIndex() < bits.transform.GetSiblingIndex(), "the mode screen sits above the bit selector");
			float header = Traverse.Create(DetailsScreen.Instance).Field("sidescreenTabHeader").GetValue<GameObject>().GetComponent<RectTransform>().rect.width;
			float width = modes.GetComponent<RectTransform>().rect.width;
			t.Assert.True(width <= header + 0.01f, "the mode screen fits under the header (" + width + " against " + header + ")");

			GameObject any = t.Screens.Find(modes.gameObject, "Any");
			GameObject all = t.Screens.Find(modes.gameObject, "All");
			t.Assert.NotNull(any, "an Any button");
			t.Assert.NotNull(all, "an All button");
			ColorStyleSetting picked = any.GetComponent<KImage>().colorStyleSetting;
			t.Assert.True(picked != all.GetComponent<KImage>().colorStyleSetting, "Any, the mode, looks picked and All does not");

			foreach (int bit in new[] { 2, 16 })
			{
				t.Screens.Click(bits.toggles_by_int[bit].gameObject);
				yield return t.WaitGameSeconds(0.5);
			}
			t.Assert.Eq(Watched, rig.DetectorPart.Bits, "rows 3 and 17 pick bits 3 and 17");
			t.Assert.Eq("2, 16", string.Join(", ", Highlighted(bits).Select(b => b.ToString()).ToArray()), "both picked rows are highlighted");
			yield return t.Screenshot("any");

			t.Screens.Click(all);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(Detector.Mode.All, rig.DetectorPart.CurrentMode, "clicking All picks All mode");
			t.Assert.True(all.GetComponent<KImage>().colorStyleSetting == picked, "All looks picked now");
			t.Assert.True(any.GetComponent<KImage>().colorStyleSetting != picked, "and Any does not");
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "every watched bit is on: on in All mode");
			yield return t.Screenshot("all");

			t.Screens.Click(bits.toggles_by_int[4].gameObject);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(0, rig.DetectorPart.OutputValue, "watching bit 5 as well, which is off: off in All mode");
			t.Screens.Click(any);
			yield return t.WaitGameSeconds(0.5);
			t.Assert.Eq(Detector.Mode.Any, rig.DetectorPart.CurrentMode, "clicking Any picks Any mode again");
			t.Assert.Eq(1, rig.DetectorPart.OutputValue, "on in Any mode");
		}

		[OniTest("Bitshifter: Any/All Detector, with the mod yielded to another mod, still scrolls its bit selector", Timeout = 90), Layer(2)]
		public static IEnumerator YieldedStillWraps(TestContext t)
		{
			CellRect r = t.Rect(5, 1);
			GameObject detector = t.World.Build(AnyAllDetectorConfig.ID, r.Cell(0, 0));
			GameObject writer = t.World.Build("LogicRibbonWriter", r.Cell(3, 0));
			yield return t.WaitGameSeconds(1);

			Traverse.Create(typeof(BitshifterMod)).Property("Yielded").SetValue(true);
			t.Cleanup(() => Traverse.Create(typeof(BitshifterMod)).Property("Yielded").SetValue(false));
			yield return t.Screens.Select(writer);
			LogicBitSelectorSideScreen screen = t.Screens.SideScreen<LogicBitSelectorSideScreen>();
			t.Assert.Eq(0, screen.GetComponentsInChildren<KScrollRect>(true).Length, "a Writer while yielded: no scroll view");

			yield return t.Screens.Select(detector);
			screen = t.Screens.SideScreen<LogicBitSelectorSideScreen>();
			t.Assert.NotNull(screen, "the detector's bit selector is showing");
			t.Assert.Eq(1, screen.GetComponentsInChildren<KScrollRect>(true).Length, "the detector's rows scroll");
		}
	}
}
