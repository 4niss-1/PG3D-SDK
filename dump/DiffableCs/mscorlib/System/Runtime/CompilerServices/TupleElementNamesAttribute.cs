namespace System.Runtime.CompilerServices;

[AttributeUsage(11148)]
[CLSCompliant(False)]
public sealed class TupleElementNamesAttribute : Attribute
{
	private readonly string[] _transformNames; //Field offset: 0x10

	public IList<string> TransformNames
	{
		 get { } //Length: 5
	}

	public TupleElementNamesAttribute(string[] transformNames) { }

	public IList<string> get_TransformNames() { }

}
