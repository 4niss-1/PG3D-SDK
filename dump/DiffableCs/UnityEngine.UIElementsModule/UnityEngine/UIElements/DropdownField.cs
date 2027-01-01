namespace UnityEngine.UIElements;

public class DropdownField
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits
	{
		private UxmlIntAttributeDescription m_Index; //Field offset: 0x98
		private UxmlStringAttributeDescription m_Choices; //Field offset: 0xA0

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}


	public DropdownField() { }

	public DropdownField(string label) { }

}
