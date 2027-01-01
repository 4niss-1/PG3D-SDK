namespace UnityEngine.InputSystem;

[DefaultMember("Item")]
public class InputActionAsset : ScriptableObject, IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <get_bindings>d__9 : IEnumerable<InputBinding>, IEnumerable, IEnumerator<InputBinding>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private InputBinding <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x70
		public InputActionAsset <>4__this; //Field offset: 0x78
		private int <numActionMaps>5__2; //Field offset: 0x80
		private int <i>5__3; //Field offset: 0x84
		private InputBinding[] <bindings>5__4; //Field offset: 0x88
		private int <numBindings>5__5; //Field offset: 0x90
		private int <n>5__6; //Field offset: 0x94

		private InputBinding System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputBinding>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 53
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 122
		}

		[DebuggerHidden]
		public <get_bindings>d__9(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<InputBinding> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.InputBinding>.GetEnumerator() { }

		[DebuggerHidden]
		private InputBinding System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputBinding>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__33 : IEnumerator<InputAction>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private InputAction <>2__current; //Field offset: 0x18
		public InputActionAsset <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28
		private ReadOnlyArray<InputAction> <actions>5__3; //Field offset: 0x30
		private int <actionCount>5__4; //Field offset: 0x40
		private int <n>5__5; //Field offset: 0x44

		private InputAction System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputAction>.Current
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
		public <GetEnumerator>d__33(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private InputAction System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputAction>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static class JsonVersion
	{
		public const int Version0; //Field offset: 0x0
		public const int Version1; //Field offset: 0x0
		public const int Current; //Field offset: 0x0

	}

	internal struct ReadFileJson
	{
		public int version; //Field offset: 0x0
		public string name; //Field offset: 0x8
		public ReadMapJson[] maps; //Field offset: 0x10
		public SchemeJson[] controlSchemes; //Field offset: 0x18

		public void ToAsset(InputActionAsset asset) { }

	}

	internal struct WriteFileJson
	{
		public int version; //Field offset: 0x0
		public string name; //Field offset: 0x8
		public WriteMapJson[] maps; //Field offset: 0x10
		public SchemeJson[] controlSchemes; //Field offset: 0x18

	}

	internal struct WriteFileJsonNoName
	{
		public WriteMapJson[] maps; //Field offset: 0x0
		public SchemeJson[] controlSchemes; //Field offset: 0x8

	}

	public const string Extension; //Field offset: 0x0
	internal const string kDefaultAssetLayoutJson; //Field offset: 0x0
	[SerializeField]
	internal InputActionMap[] m_ActionMaps; //Field offset: 0x18
	[SerializeField]
	internal InputControlScheme[] m_ControlSchemes; //Field offset: 0x20
	[SerializeField]
	internal bool m_IsProjectWide; //Field offset: 0x28
	internal InputActionState m_SharedStateForAllMaps; //Field offset: 0x30
	internal Nullable<InputBinding> m_BindingMask; //Field offset: 0x38
	internal int m_ParameterOverridesCount; //Field offset: 0x98
	internal ParameterOverride[] m_ParameterOverrides; //Field offset: 0xA0
	internal DeviceArray m_Devices; //Field offset: 0xA8

	public ReadOnlyArray<InputActionMap> actionMaps
	{
		 get { } //Length: 83
	}

	public Nullable<InputBinding> bindingMask
	{
		 get { } //Length: 54
		 set { } //Length: 461
	}

	public IEnumerable<InputBinding> bindings
	{
		[IteratorStateMachine(typeof(<get_bindings>d__9))]
		 get { } //Length: 113
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes
	{
		 get { } //Length: 83
	}

	public Nullable<ReadOnlyArray<InputDevice>> devices
	{
		 get { } //Length: 54
		 set { } //Length: 115
	}

	public bool enabled
	{
		 get { } //Length: 367
	}

	public InputAction Item
	{
		 get { } //Length: 135
	}

	public InputActionAsset() { }

	public bool Contains(InputAction action) { }

	public void Disable() { }

	public void Enable() { }

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false) { }

	public InputAction FindAction(Guid guid) { }

	public InputActionMap FindActionMap(string nameOrId, bool throwIfNotFound = false) { }

	public InputActionMap FindActionMap(Guid id) { }

	public int FindBinding(InputBinding mask, out InputAction action) { }

	public Nullable<InputControlScheme> FindControlScheme(string name) { }

	public int FindControlSchemeIndex(string name) { }

	public static InputActionAsset FromJson(string json) { }

	public ReadOnlyArray<InputActionMap> get_actionMaps() { }

	public Nullable<InputBinding> get_bindingMask() { }

	[IteratorStateMachine(typeof(<get_bindings>d__9))]
	public IEnumerable<InputBinding> get_bindings() { }

	public ReadOnlyArray<InputControlScheme> get_controlSchemes() { }

	public Nullable<ReadOnlyArray<InputDevice>> get_devices() { }

	public bool get_enabled() { }

	public InputAction get_Item(string actionNameOrId) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__33))]
	public IEnumerator<InputAction> GetEnumerator() { }

	internal bool IsEmpty() { }

	public bool IsUsableWithDevice(InputDevice device) { }

	public void LoadFromJson(string json) { }

	internal void MarkAsDirty() { }

	internal void MigrateJson(ref ReadFileJson parsedJson) { }

	private void OnDestroy() { }

	internal void OnSetupChanged() { }

	internal void OnWantToChangeSetup() { }

	private void ReResolveIfNecessary(bool fullResolve) { }

	internal void ResolveBindingsIfNecessary() { }

	public void set_bindingMask(Nullable<InputBinding> value) { }

	public void set_devices(Nullable<ReadOnlyArray<InputDevice>> value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public string ToJson() { }

}
