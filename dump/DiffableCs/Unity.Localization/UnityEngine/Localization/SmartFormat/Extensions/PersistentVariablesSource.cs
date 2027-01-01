namespace UnityEngine.Localization.SmartFormat.Extensions;

[DefaultMember("Item")]
public class PersistentVariablesSource : ISource, IDictionary<string, VariablesGroupAsset>, ICollection<KeyValuePair<string, VariablesGroupAsset>>, IEnumerable<KeyValuePair<string, VariablesGroupAsset>>, IEnumerable, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<NameValuePair, VariablesGroupAsset> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal VariablesGroupAsset <get_Values>b__14_0(NameValuePair k) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PersistentVariablesSource <>4__this; //Field offset: 0x20
		private Enumerator<string, NameValuePair> <>7__wrap1; //Field offset: 0x28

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
		public <GetEnumerator>d__35(int <>1__state) { }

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
	private sealed class <System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-VariablesGroupAsset>>-GetEnumerator>d__34 : IEnumerator<KeyValuePair<string, VariablesGroupAsset>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, VariablesGroupAsset> <>2__current; //Field offset: 0x18
		public PersistentVariablesSource <>4__this; //Field offset: 0x28
		private Enumerator<string, NameValuePair> <>7__wrap1; //Field offset: 0x30

		private KeyValuePair<string, VariablesGroupAsset> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.VariablesGroupAsset>>.Current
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
		public <System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-VariablesGroupAsset>>-GetEnumerator>d__34(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<string, VariablesGroupAsset> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.VariablesGroupAsset>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private class NameValuePair
	{
		public string name; //Field offset: 0x10
		[SerializeReference]
		public VariablesGroupAsset group; //Field offset: 0x18

		public NameValuePair() { }

	}

	public struct ScopedUpdate : IDisposable
	{

		public void Dispose() { }

	}

	internal static int s_IsUpdating; //Field offset: 0x0
	[CompilerGenerated]
	private static Action EndUpdate; //Field offset: 0x8
	[SerializeField]
	private List<NameValuePair> m_Groups; //Field offset: 0x10
	private Dictionary<string, NameValuePair> m_GroupLookup; //Field offset: 0x18

	public static event Action EndUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public int Count
	{
		 get { } //Length: 60
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public static bool IsUpdating
	{
		 get { } //Length: 57
	}

	public VariablesGroupAsset Item
	{
		 get { } //Length: 93
		 set { } //Length: 8
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 68
	}

	public ICollection<VariablesGroupAsset> Values
	{
		 get { } //Length: 348
	}

	public PersistentVariablesSource(SmartFormatter formatter) { }

	public void Add(KeyValuePair<string, VariablesGroupAsset> item) { }

	public void Add(string name, VariablesGroupAsset group) { }

	[CompilerGenerated]
	public static void add_EndUpdate(Action value) { }

	public static void BeginUpdating() { }

	public void Clear() { }

	public bool Contains(KeyValuePair<string, VariablesGroupAsset> item) { }

	public bool ContainsKey(string name) { }

	public void CopyTo(KeyValuePair<string, VariablesGroupAsset>[] array, int arrayIndex) { }

	public static void EndUpdating() { }

	private static bool EvaluateLocalGroup(ISelectorInfo selectorInfo, IVariableGroup variablleGroup) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public static bool get_IsUpdating() { }

	public VariablesGroupAsset get_Item(string name) { }

	public ICollection<string> get_Keys() { }

	public ICollection<VariablesGroupAsset> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__35))]
	public IEnumerator GetEnumerator() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public bool Remove(string name) { }

	public bool Remove(KeyValuePair<string, VariablesGroupAsset> item) { }

	[CompilerGenerated]
	public static void remove_EndUpdate(Action value) { }

	public void set_Item(string name, VariablesGroupAsset value) { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-VariablesGroupAsset>>-GetEnumerator>d__34))]
	private IEnumerator<KeyValuePair<string, VariablesGroupAsset>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.VariablesGroupAsset>>.GetEnumerator() { }

	public bool TryEvaluateSelector(ISelectorInfo selectorInfo) { }

	public bool TryGetValue(string name, out VariablesGroupAsset value) { }

	public static IDisposable UpdateScope() { }

}
