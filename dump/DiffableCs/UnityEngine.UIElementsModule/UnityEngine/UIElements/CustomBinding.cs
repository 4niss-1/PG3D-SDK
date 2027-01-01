namespace UnityEngine.UIElements;

[UxmlObject]
public abstract class CustomBinding : Binding
{
	[ExcludeFromDocs]
	public abstract class UxmlSerializedData : UxmlSerializedData
	{

		protected UxmlSerializedData() { }

	}


	protected CustomBinding() { }

	protected internal virtual BindingResult Update(in BindingContext context) { }

}
