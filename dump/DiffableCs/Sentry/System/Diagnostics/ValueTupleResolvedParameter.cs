namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
internal class ValueTupleResolvedParameter : ResolvedParameter
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly IList<string> <TupleNames>k__BackingField; //Field offset: 0x30

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public IList<string> TupleNames
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ValueTupleResolvedParameter(Type resolvedType, IList<string> tupleNames) { }

	protected override void AppendTypeName(StringBuilder sb) { }

	private void AppendValueTupleParameterName(StringBuilder sb, Type parameterType) { }

	[CompilerGenerated]
	public IList<string> get_TupleNames() { }

}
