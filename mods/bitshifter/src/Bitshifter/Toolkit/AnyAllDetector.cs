using KSerialization;
using UnityEngine;
using DETECTOR = Bitshifter.ModStrings.BITSHIFTER.ANYALLDETECTOR;

namespace Bitshifter
{
	/// <summary>
	/// The Any/All Detector. It watches the bits the player picked on its ribbon input and sends a
	/// Green Signal on its 1-bit output: in Any mode while at least one picked bit is on, in All
	/// mode while every picked bit is on (with no bits picked, All is on and Any is off). An
	/// unwired input sends a Red Signal in either mode. A new detector is in Any mode with no bits
	/// picked. Like a vanilla gate, the output follows the input one logic tick later: the output
	/// is set when the input changes and the network reads it on the next tick.
	///
	/// The bits are picked in the vanilla bit selector (LogicBitSelectorSideScreen) through
	/// ILogicRibbonBitSelector, as on the Fan-out Gate; the mode in AnyAllDetectorSideScreen above it.
	///
	/// The art has no tints: each look is an anim of its own, baked by tools/make_art.py. "off"
	/// while the input is unwired, otherwise "{any|all}_{0|1}_r{k}" for the mode, the output and
	/// the building's orientation k, whose glyph is turned so it reads upright once the building
	/// is turned. The game raises no event when a wire is added to or removed from a port, so
	/// Render200ms polls the wiring, as the Fan-out Gate does.
	/// </summary>
	[SerializationConfig(MemberSerialization.OptIn)]
	public sealed class AnyAllDetector : KMonoBehaviour, ILogicRibbonBitSelector, IRender200ms, IPickedBits
	{
		public enum Mode
		{
			/// <summary>On while any picked bit is on.</summary>
			Any = 0,
			/// <summary>On while every picked bit is on.</summary>
			All = 1,
		}

		public static readonly HashedString InputPort = new HashedString("AnyAllDetectorInput");
		public static readonly HashedString OutputPort = new HashedString("AnyAllDetectorOutput");

		/// <summary>The bits the detector can watch: 1-31 (0-based 0-30).</summary>
		public const int Mask = FanoutGate.Mask;

		public const string AnimOff = "off";

		private static readonly System.Action<object, object> OnLogicValueChangedDelegate =
			(context, data) => ((AnyAllDetector)context).OnLogicValueChanged(data);
		private static readonly System.Action<object, object> OnCopySettingsDelegate =
			(context, data) => ((AnyAllDetector)context).OnCopySettings(data);

#pragma warning disable CS0169, CS0649 // set by the game; CopyBuildingSettings is there for the copy settings tool
		[MyCmpAdd]
		private CopyBuildingSettings copyBuildingSettings;
		[MyCmpGet]
		private LogicPorts ports;
		[MyCmpGet]
		private KBatchedAnimController kbac;
		[MyCmpGet]
		private Rotatable rotatable;
#pragma warning restore CS0169, CS0649

		[Serialize]
		private int mask;

		[Serialize]
		private Mode mode;

		private string drawnAnim;

		/// <summary>The picked bits, bit 0 for bit 1.</summary>
		public int Bits => mask;

		public Mode CurrentMode => mode;

		public bool InputWired => ports != null && ports.IsPortConnected(InputPort);

		/// <summary>The input ribbon's bits 1-31; 0 while the input is unwired.</summary>
		public int InputValue => InputWired ? ports.GetInputValue(InputPort) & Mask : 0;

		public int OutputValue => ports != null ? ports.GetOutputValue(OutputPort) : 0;

		public bool IsPicked(int bit) => bit >= 0 && bit < BitshifterMod.Bits && (mask & (1 << bit)) != 0;

		public void SetBits(int bits)
		{
			mask = bits & Mask;
			SendOutput();
			Redraw();
		}

		public void TogglePicked(int bit)
		{
			if (bit < 0 || bit >= BitshifterMod.Bits)
				return;
			SetBits(mask ^ (1 << bit));
		}

		public void SetMode(Mode value)
		{
			mode = value;
			SendOutput();
			Redraw();
		}

		/// <summary>Whether the output should carry a Green Signal now.</summary>
		public bool Detects()
		{
			if (!InputWired)
				return false;
			int watched = InputValue & mask;
			return mode == Mode.Any ? watched != 0 : watched == mask;
		}

		/// <summary>The anim for a mode, an output state and an orientation, as tools/make_art.py names them.</summary>
		public static string AnimName(Mode mode, bool on, Orientation orientation)
		{
			// R360 only ever turns the building: Neutral, R90, R180 and R270 are 0-3 in the enum.
			int turns = orientation >= Orientation.Neutral && orientation < Orientation.NumRotations ? (int)orientation : 0;
			return (mode == Mode.Any ? "any" : "all") + "_" + (on ? "1" : "0") + "_r" + turns;
		}

		/// <summary>The anim the detector should be playing now.</summary>
		public string Anim()
		{
			if (!InputWired)
				return AnimOff;
			return AnimName(mode, Detects(), rotatable != null ? rotatable.GetOrientation() : Orientation.Neutral);
		}

		protected override void OnPrefabInit()
		{
			base.OnPrefabInit();
			Subscribe((int)GameHashes.CopySettings, OnCopySettingsDelegate, this);
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			Subscribe((int)GameHashes.LogicEvent, OnLogicValueChangedDelegate, this);
			SendOutput();
			Redraw();
		}

		public void Render200ms(float dt)
		{
			// Catches a wire cut from the input, which changes the input without an event.
			if (OutputValue != Output())
				SendOutput();
			Redraw();
		}

		private void OnLogicValueChanged(object data)
		{
			// The output port raises the same event when its own value changes.
			if (((LogicValueChanged)data).portID != InputPort)
				return;
			SendOutput();
			Redraw();
		}

		private void OnCopySettings(object data)
		{
			AnyAllDetector source = data is GameObject go ? go.GetComponent<AnyAllDetector>() : null;
			if (source == null)
				return;
			mode = source.CurrentMode;
			SetBits(source.Bits);
		}

		private int Output() => Detects() ? 1 : 0;

		private void SendOutput()
		{
			if (ports != null)
				ports.SendSignal(OutputPort, Output());
		}

		private void Redraw()
		{
			if (kbac == null)
				return;
			string anim = Anim();
			if (anim == drawnAnim)
				return;
			drawnAnim = anim;
			kbac.Play(anim);
		}

		// ILogicRibbonBitSelector, for the vanilla bit selector side screen.

		public string SideScreenTitle => "STRINGS.BITSHIFTER.ANYALLDETECTOR.SIDE_SCREEN_TITLE";

		public string SideScreenDescription => DETECTOR.SIDE_SCREEN_TITLE;

		/// <summary>A click on a row: toggles that bit. Bit 32 (a row left from a 32-bit Reader of Digital CPU) is ignored.</summary>
		public void SetBitSelection(int bit)
		{
			TogglePicked(bit);
		}

		/// <summary>The lowest picked bit, or -1; the screen's single highlight is replaced by the patch.</summary>
		public int GetBitSelection()
		{
			for (int bit = 0; bit < BitshifterMod.Bits; bit++)
			{
				if (IsPicked(bit))
					return bit;
			}
			return -1;
		}

		public int GetBitDepth() => BitshifterMod.Bits;

		public bool SideScreenDisplayWriterDescription() => false;

		public bool SideScreenDisplayReaderDescription() => false;

		/// <summary>Whether the input ribbon carries the bit, as the Ribbon Reader answers, so each row shows the bit it watches.</summary>
		public bool IsBitActive(int bit) => bit >= 0 && bit < BitshifterMod.Bits && (InputValue & (1 << bit)) != 0;

		public int GetOutputValue() => OutputValue;

		public int GetInputValue() => InputValue;

		public void UpdateVisuals()
		{
			Redraw();
		}
	}
}
