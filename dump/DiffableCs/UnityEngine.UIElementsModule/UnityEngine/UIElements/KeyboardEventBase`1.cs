namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Keyboard (6))]
public abstract class KeyboardEventBase`1 : IKeyboardEvent
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private char <character>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private KeyCode <keyCode>k__BackingField; //Field offset: 0x0

	public bool actionKey
	{
		 get { } //Length: 132
	}

	public bool altKey
	{
		 get { } //Length: 10
	}

	public char character
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 5
	}

	public bool commandKey
	{
		 get { } //Length: 10
	}

	public bool ctrlKey
	{
		 get { } //Length: 10
	}

	internal bool functionKey
	{
		 get { } //Length: 10
	}

	public KeyCode keyCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		protected set { } //Length: 4
	}

	public EventModifiers modifiers
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		protected set { } //Length: 4
	}

	public bool shiftKey
	{
		 get { } //Length: 10
	}

	protected KeyboardEventBase`1() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public bool get_actionKey() { }

	public bool get_altKey() { }

	[CompilerGenerated]
	public char get_character() { }

	public bool get_commandKey() { }

	public bool get_ctrlKey() { }

	internal bool get_functionKey() { }

	[CompilerGenerated]
	public KeyCode get_keyCode() { }

	[CompilerGenerated]
	public EventModifiers get_modifiers() { }

	public bool get_shiftKey() { }

	public static T GetPooled(char c, KeyCode keyCode, EventModifiers modifiers) { }

	public static T GetPooled(Event systemEvent) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	protected void set_character(char value) { }

	[CompilerGenerated]
	protected void set_keyCode(KeyCode value) { }

	[CompilerGenerated]
	protected void set_modifiers(EventModifiers value) { }

}
