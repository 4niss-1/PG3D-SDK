namespace System.Text.Json.Serialization;

internal abstract class JsonObjectConverter`1
{

	internal override bool CanPopulate
	{
		 get { } //Length: 3
	}

	internal sealed override Type ElementType
	{
		 get { } //Length: 3
	}

	protected JsonObjectConverter`1() { }

	internal override bool get_CanPopulate() { }

	internal sealed override Type get_ElementType() { }

	private protected sealed override ConverterStrategy GetDefaultConverterStrategy() { }

}
