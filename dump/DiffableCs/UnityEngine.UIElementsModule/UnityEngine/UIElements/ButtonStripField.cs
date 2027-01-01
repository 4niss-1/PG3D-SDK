namespace UnityEngine.UIElements;

internal class ButtonStripField
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits
	{

		public UxmlTraits() { }

	}

	private readonly List<Button> m_Buttons; //Field offset: 0x358

	public ButtonStripField() { }

	private void RefreshButtonsState() { }

	public override void SetValueWithoutNotify(int newValue) { }

}
