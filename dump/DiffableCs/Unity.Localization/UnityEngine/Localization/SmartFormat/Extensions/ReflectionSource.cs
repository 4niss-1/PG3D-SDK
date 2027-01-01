namespace UnityEngine.Localization.SmartFormat.Extensions;

public class ReflectionSource : ISource
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public string selector; //Field offset: 0x10
		public ISelectorInfo selectorInfo; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal bool <TryEvaluateSelector>b__0(MemberInfo m) { }

	}

	private static readonly object[] k_Empty; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, null, "field", "method"})]
	private Dictionary<ValueTuple<Type, string>, ValueTuple<FieldInfo, MethodInfo>> m_TypeCache; //Field offset: 0x10

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, null, "field", "method"})]
	private Dictionary<ValueTuple<Type, string>, ValueTuple<FieldInfo, MethodInfo>> TypeCache
	{
		 get { } //Length: 122
	}

	private static ReflectionSource() { }

	public ReflectionSource(SmartFormatter formatter) { }

	private Dictionary<ValueTuple<Type, string>, ValueTuple<FieldInfo, MethodInfo>> get_TypeCache() { }

	public bool TryEvaluateSelector(ISelectorInfo selectorInfo) { }

}
