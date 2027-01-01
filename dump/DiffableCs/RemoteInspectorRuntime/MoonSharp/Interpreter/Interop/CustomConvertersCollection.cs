namespace MoonSharp.Interpreter.Interop;

internal class CustomConvertersCollection
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0`1
	{
		public Func<Script, T, DynValue> converter; //Field offset: 0x0

		public <>c__DisplayClass6_0`1() { }

		internal DynValue <SetClrToScriptCustomConversion>b__0(Script s, object o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Func<object, DynValue> converter; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal DynValue <SetClrToScriptCustomConversion>b__0(Script s, object o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0`1
	{
		public Func<T, DynValue> converter; //Field offset: 0x0

		public <>c__DisplayClass9_0`1() { }

		internal DynValue <SetClrToScriptCustomConversion>b__0(object o) { }

	}

	private Dictionary<Type, Func<DynValue, object>>[] m_Script2Clr; //Field offset: 0x10
	private Dictionary<Type, Func<Script, object, DynValue>> m_Clr2Script; //Field offset: 0x18

	internal CustomConvertersCollection() { }

	public void Clear() { }

	public Func<Script, object, DynValue> GetClrToScriptCustomConversion(Type clrDataType) { }

	public Func<DynValue, object> GetScriptToClrCustomConversion(DataType scriptDataType, Type clrDataType) { }

	public void SetClrToScriptCustomConversion(Type clrDataType, Func<Script, object, DynValue> converter = null) { }

	public void SetClrToScriptCustomConversion(Func<Script, T, DynValue> converter = null) { }

	[Obsolete("This method is deprecated. Use the overloads accepting functions with a Script argument.")]
	public void SetClrToScriptCustomConversion(Type clrDataType, Func<object, DynValue> converter = null) { }

	[Obsolete("This method is deprecated. Use the overloads accepting functions with a Script argument.")]
	public void SetClrToScriptCustomConversion(Func<T, DynValue> converter = null) { }

	public void SetScriptToClrCustomConversion(DataType scriptDataType, Type clrDataType, Func<DynValue, object> converter = null) { }

}
