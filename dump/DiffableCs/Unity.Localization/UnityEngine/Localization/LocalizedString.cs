namespace UnityEngine.Localization;

[DefaultMember("Item")]
[UxmlObject]
public class LocalizedString : LocalizedReference, IVariableGroup, IDictionary<string, IVariable>, ICollection<KeyValuePair<string, IVariable>>, IEnumerable<KeyValuePair<string, IVariable>>, IEnumerable, IVariableValueChanged, IVariable, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<VariableNameValuePair, IVariable> <>9__43_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IVariable <get_Values>b__43_0(VariableNameValuePair s) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__58 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LocalizedString <>4__this; //Field offset: 0x20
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
		public <GetEnumerator>d__58(int <>1__state) { }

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
	private sealed class <System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__57 : IEnumerator<KeyValuePair<string, IVariable>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, IVariable> <>2__current; //Field offset: 0x18
		public LocalizedString <>4__this; //Field offset: 0x28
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
		public <System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__57(int <>1__state) { }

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

	private struct ChainedLocalVariablesGroup : IVariableGroup
	{
		[CompilerGenerated]
		private IVariableGroup <ParentGroup>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private IVariableGroup <Group>k__BackingField; //Field offset: 0x8

		private IVariableGroup Group
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		private IVariableGroup ParentGroup
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public ChainedLocalVariablesGroup(IVariableGroup group, IVariableGroup parent) { }

		[CompilerGenerated]
		[IsReadOnly]
		private IVariableGroup get_Group() { }

		[CompilerGenerated]
		[IsReadOnly]
		private IVariableGroup get_ParentGroup() { }

		[CompilerGenerated]
		private void set_Group(IVariableGroup value) { }

		[CompilerGenerated]
		private void set_ParentGroup(IVariableGroup value) { }

		public bool TryGetValue(string key, out IVariable value) { }

	}

	public delegate ChangeHandler
	{

		public ChangeHandler(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string value, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string value) { }

	}

	private struct StringTableEntryVariable : IVariableGroup
	{
		private readonly string m_Localized; //Field offset: 0x0
		private readonly StringTableEntry m_StringTableEntry; //Field offset: 0x8

		public StringTableEntryVariable(string localized, StringTableEntry entry) { }

		public override string ToString() { }

		public bool TryGetValue(string key, out IVariable value) { }

	}

	[CompilerGenerated]
	public class UxmlSerializedData : UxmlSerializedData
	{
		[SerializeReference]
		[UxmlObjectReference("variables")]
		private List<UxmlSerializedData> LocalVariablesUXML; //Field offset: 0x68
		[HideInInspector]
		[SerializeField]
		[UxmlIgnore]
		private UxmlAttributeFlags LocalVariablesUXML_UxmlAttributeFlags; //Field offset: 0x70

		public UxmlSerializedData() { }

		public override object CreateInstance() { }

		public override void Deserialize(object obj) { }

		[Conditional("UNITY_EDITOR")]
		[RegisterUxmlCache]
		public static void Register() { }

	}

	[SerializeField]
	private List<VariableNameValuePair> m_LocalVariables; //Field offset: 0x70
	private CallbackArray<ChangeHandler> m_ChangeHandler; //Field offset: 0x78
	private string m_CurrentStringChangedValue; //Field offset: 0xA0
	private readonly Dictionary<string, VariableNameValuePair> m_VariableLookup; //Field offset: 0xA8
	private readonly List<IVariableValueChanged> m_UsedVariables; //Field offset: 0xB0
	private readonly Action<IVariable> m_OnVariableChanged; //Field offset: 0xB8
	private readonly Action<Locale> m_SelectedLocaleChanged; //Field offset: 0xC0
	private readonly Action<AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>>> m_AutomaticLoadingCompleted; //Field offset: 0xC8
	private readonly Action<AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>>> m_CompletedSourceValue; //Field offset: 0xD0
	private bool m_WaitingForVariablesEndUpdate; //Field offset: 0xD8
	[CompilerGenerated]
	private Action<IVariable> ValueChanged; //Field offset: 0xE0
	[CompilerGenerated]
	private IList<object> <Arguments>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> <CurrentLoadingOperationHandle>k__BackingField; //Field offset: 0xF0
	private List<LocalVariable> m_UxmlLocalVariables; //Field offset: 0x108

	public event ChangeHandler StringChanged
	{
		 add { } //Length: 463
		 remove { } //Length: 202
	}

	public event Action<IVariable> ValueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public IList<object> Arguments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public int Count
	{
		 get { } //Length: 71
	}

	public AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> CurrentLoadingOperationHandle
	{
		[CompilerGenerated]
		 get { } //Length: 27
		[CompilerGenerated]
		internal set { } //Length: 37
	}

	internal override bool ForceSynchronous
	{
		 get { } //Length: 129
	}

	public bool HasChangeHandler
	{
		 get { } //Length: 53
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public IVariable Item
	{
		 get { } //Length: 96
		 set { } //Length: 8
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 71
	}

	[UxmlObjectReference("variables")]
	internal List<LocalVariable> LocalVariablesUXML
	{
		 get { } //Length: 8
		 set { } //Length: 401
	}

	public ICollection<IVariable> Values
	{
		 get { } //Length: 351
	}

	public LocalizedString(TableReference tableReference, TableEntryReference entryReference) { }

	public LocalizedString() { }

	public void Add(string name, IVariable variable) { }

	public void Add(KeyValuePair<string, IVariable> item) { }

	public void add_StringChanged(ChangeHandler value) { }

	[CompilerGenerated]
	public void add_ValueChanged(Action<IVariable> value) { }

	private void AutomaticLoadingCompleted(AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> loadOperation) { }

	protected override void Cleanup() { }

	public void Clear() { }

	private void ClearLoadingOperation() { }

	private void ClearVariableListeners() { }

	private void CompletedSourceValue(AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> _) { }

	public bool Contains(KeyValuePair<string, IVariable> item) { }

	public bool ContainsKey(string name) { }

	public void CopyTo(KeyValuePair<string, IVariable>[] array, int arrayIndex) { }

	protected override void Finalize() { }

	protected internal override void ForceUpdate() { }

	[CompilerGenerated]
	public IList<object> get_Arguments() { }

	public int get_Count() { }

	[CompilerGenerated]
	public AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> get_CurrentLoadingOperationHandle() { }

	internal override bool get_ForceSynchronous() { }

	public bool get_HasChangeHandler() { }

	public bool get_IsReadOnly() { }

	public IVariable get_Item(string name) { }

	public ICollection<string> get_Keys() { }

	internal List<LocalVariable> get_LocalVariablesUXML() { }

	public ICollection<IVariable> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__58))]
	public IEnumerator GetEnumerator() { }

	public string GetLocalizedString(IList<object> arguments) { }

	public string GetLocalizedString(object[] arguments) { }

	public string GetLocalizedString() { }

	public AsyncOperationHandle<string> GetLocalizedStringAsync(IList<object> arguments) { }

	public AsyncOperationHandle<string> GetLocalizedStringAsync(object[] arguments) { }

	public AsyncOperationHandle<string> GetLocalizedStringAsync() { }

	public object GetSourceValue(ISelectorInfo selector) { }

	private void HandleLocaleChange(Locale locale) { }

	protected override void Initialize() { }

	private void InvokeChangeHandler(string value) { }

	public override void OnAfterDeserialize() { }

	private void OnVariableChanged(IVariable globalVariable) { }

	private void OnVariablesSourceUpdateCompleted() { }

	public bool RefreshString() { }

	public bool Remove(string name) { }

	public bool Remove(KeyValuePair<string, IVariable> item) { }

	public void remove_StringChanged(ChangeHandler value) { }

	[CompilerGenerated]
	public void remove_ValueChanged(Action<IVariable> value) { }

	protected override void Reset() { }

	[CompilerGenerated]
	public void set_Arguments(IList<object> value) { }

	[CompilerGenerated]
	internal void set_CurrentLoadingOperationHandle(AsyncOperationHandle<TableEntryResult<StringTable, StringTableEntry>> value) { }

	public void set_Item(string name, IVariable value) { }

	internal void set_LocalVariablesUXML(List<LocalVariable> value) { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<System-Collections-Generic-KeyValuePair<System-String,UnityEngine-Localization-SmartFormat-PersistentVariables-IVariable>>-GetEnumerator>d__57))]
	private IEnumerator<KeyValuePair<string, IVariable>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,UnityEngine.Localization.SmartFormat.PersistentVariables.IVariable>>.GetEnumerator() { }

	private void System.IDisposable.Dispose() { }

	public bool TryGetValue(string name, out IVariable value) { }

	protected override BindingResult Update(in BindingContext context) { }

	private void UpdateBindingValue(string _) { }

	private void UpdateVariableListeners(List<IVariableValueChanged> variables) { }

}
