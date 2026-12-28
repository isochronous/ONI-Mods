namespace Bitshifter
{
	/// <summary>
	/// A toolkit building that uses the vanilla bit selector to pick several bits at once (the
	/// Fan-out Gate and the Any/All Detector). ToolkitPatches highlights every picked row and
	/// puts the rows in a scroll view for these, and only for these.
	/// </summary>
	internal interface IPickedBits
	{
		/// <summary>Whether a bit (0-based) is picked.</summary>
		bool IsPicked(int bit);
	}
}
