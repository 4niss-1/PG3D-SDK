namespace UnityEngine.UIElements;

[AttributeUsage(384)]
public class UxmlAttributeAttribute : Attribute
{
	public string name; //Field offset: 0x10
	public string[] obsoleteNames; //Field offset: 0x18

	public UxmlAttributeAttribute() { }

	public UxmlAttributeAttribute(string name) { }

	public UxmlAttributeAttribute(string name, string[] obsoleteNames) { }

}
