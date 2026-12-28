using PeterHan.PLib.UI;
using UnityEngine;
using DETECTOR = Bitshifter.ModStrings.BITSHIFTER.ANYALLDETECTOR;

namespace Bitshifter
{
	/// <summary>
	/// The Any/All Detector's mode: an Any and an All button side by side, the chosen one pink and
	/// the other blue, as the game's picked buttons are. Built with PLib and sorted above the
	/// vanilla bit selector (sort order 0), which picks the bits the mode applies to.
	/// </summary>
	public sealed class AnyAllDetectorSideScreen : SideScreenContent, IRender200ms
	{
		/// <summary>Horizontal inset; the root itself carries no margin so it never exceeds the vanilla 280px width.</summary>
		private const int Inset = 8;

		private AnyAllDetector target;
		private bool built;
		private GameObject anyButton;
		private GameObject allButton;
		private bool shown;
		private AnyAllDetector.Mode shownMode;

		public override bool IsValidForTarget(GameObject go)
		{
			return go != null && go.GetComponent<AnyAllDetector>() != null;
		}

		public override string GetTitle()
		{
			return DETECTOR.MODE_TITLE;
		}

		/// <summary>Higher sorts first; the vanilla bit selector is 0.</summary>
		public override int GetSideScreenSortOrder()
		{
			return 1;
		}

		public override void SetTarget(GameObject go)
		{
			base.SetTarget(go);
			target = go != null ? go.GetComponent<AnyAllDetector>() : null;
			if (target == null)
				return;
			EnsureBuilt();
			Refresh(true);
		}

		public override void ClearTarget()
		{
			base.ClearTarget();
			target = null;
		}

		public void Render200ms(float dt)
		{
			// The mode also changes through copy settings while the screen is open.
			if (target != null && built && gameObject.activeInHierarchy)
				Refresh(false);
		}

		private void Pick(AnyAllDetector.Mode mode)
		{
			if (target == null)
				return;
			target.SetMode(mode);
			Refresh(false);
		}

		private void Refresh(bool force)
		{
			if (target == null || !built)
				return;
			AnyAllDetector.Mode mode = target.CurrentMode;
			if (!force && shown && mode == shownMode)
				return;
			shown = true;
			shownMode = mode;
			Paint(anyButton, mode == AnyAllDetector.Mode.Any);
			Paint(allButton, mode == AnyAllDetector.Mode.All);
		}

		private static void Paint(GameObject button, bool picked)
		{
			KImage image = button != null ? button.GetComponent<KImage>() : null;
			if (image == null)
				return;
			image.colorStyleSetting = picked ? PUITuning.Colors.ButtonPinkStyle : PUITuning.Colors.ButtonBlueStyle;
			image.ApplyColorStyleSetting();
		}

		private void EnsureBuilt()
		{
			if (built)
				return;
			built = true;
			var row = new PPanel("AnyAllDetectorModes")
			{
				Direction = PanelDirection.Horizontal,
				Alignment = TextAnchor.MiddleCenter,
				Spacing = 8,
				Margin = new RectOffset(Inset, Inset, 8, 8),
				FlexSize = Vector2.right,
				DynamicSize = true,
			};
			row.AddChild(ModeButton(AnyAllDetector.Mode.Any, DETECTOR.ANY, DETECTOR.ANY_TOOLTIP, go => anyButton = go));
			row.AddChild(ModeButton(AnyAllDetector.Mode.All, DETECTOR.ALL, DETECTOR.ALL_TOOLTIP, go => allButton = go));
			row.AddTo(gameObject);
		}

		private PButton ModeButton(AnyAllDetector.Mode mode, string text, string tooltip, PUIDelegates.OnRealize realized)
		{
			return new PButton(mode.ToString())
			{
				Text = text,
				ToolTip = tooltip,
				Margin = new RectOffset(8, 8, 6, 6),
				Color = PUITuning.Colors.ButtonBlueStyle,
				FlexSize = Vector2.right,
				OnClick = _ => Pick(mode),
			}.AddOnRealize(realized);
		}
	}
}
