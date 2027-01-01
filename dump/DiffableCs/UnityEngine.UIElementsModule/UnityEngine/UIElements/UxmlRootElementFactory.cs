namespace UnityEngine.UIElements;

[Obsolete("UxmlRootElementFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
public class UxmlRootElementFactory
{

	public override string uxmlName
	{
		 get { } //Length: 44
	}

	public override string uxmlQualifiedName
	{
		 get { } //Length: 120
	}

	public UxmlRootElementFactory() { }

	public override VisualElement Create(IUxmlAttributes bag, CreationContext cc) { }

	public override string get_uxmlName() { }

	public override string get_uxmlQualifiedName() { }

}
