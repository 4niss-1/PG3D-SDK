namespace UnityEngine.Localization.SmartFormat.PersistentVariables;

[CreateAssetMenu(menuName = "Localization/Variables Group")]
[DefaultMember("Item")]
public class VariablesGroupAsset : ScriptableObject, IVariableGroup, IVariable, IDictionary<string, IVariable>, ICollection<KeyValuePair<string, IVariable>>, IEnumerable<KeyValuePair<string, IVariable>>, IEnumerable, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<VariableNameValuePair, IVariable> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IVariable <get_Values>b__7_0(VariableNameValuePair s) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VariablesGroupAsset <>4__this; //Field offset: 0x20
		private Enumerator<string, VariableNameValuePair> <>7__wrap1; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetEnumerator>d__23(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__22 : IEnumerator<KeyValuePair<string, IVariable>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, IVariable> <>2__current; //Field offset: 0x18
		public VariablesGroupAsset <>4__this; //Field offset: 0x28
		private Enumerator<string, VariableNameValuePair> <>7__wrap1; //Field offset: 0x30

		private KeyValuePair<string, IVariable> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.IVariable>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 69
		}

		[DebuggerHidden]
		public <System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__22(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<string, IVariable> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.IVariable>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	internal List<VariableNameValuePair> m_Variables; //Field offset: 0x18
	private Dictionary<string, VariableNameValuePair> m_VariableLookup; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 68
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public IVariable Item
	{
		 get { } //Length: 93
		 set { } //Length: 8
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 68
	}

	public ICollection<IVariable> Values
	{
		 get { } //Length: 348
	}

	public VariablesGroupAsset() { }

	public void Add(KeyValuePair<string, IVariable> item) { }

	public void Add(string name, IVariable variable) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<string, IVariable> item) { }

	public bool ContainsKey(string name) { }

	[Obsolete("Please use ContainsKey instead.", False)]
	public bool ContainsName(string name) { }

	public void CopyTo(KeyValuePair<string, IVariable>[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public IVariable get_Item(string name) { }

	public ICollection<string> get_Keys() { }

	public ICollection<IVariable> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__23))]
	public IEnumerator GetEnumerator() { }

	public object GetSourceValue(ISelectorInfo _) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public bool Remove(KeyValuePair<string, IVariable> item) { }

	public bool Remove(string name) { }

	public void set_Item(string name, IVariable value) { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__22))]
	private IEnumerator<KeyValuePair<string, IVariable>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.IVariable>>.GetEnumerator() { }

	public bool TryGetValue(string name, out IVariable value) { }

}
