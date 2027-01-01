namespace MoonSharp.Interpreter;

internal class Coroutine : RefIdObject, IScriptPrivateResource
{
	[CompilerGenerated]
	private sealed class <AsEnumerable>d__11 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Coroutine <>4__this; //Field offset: 0x28
		private IEnumerator<DynValue> <>7__wrap1; //Field offset: 0x30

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
		public <AsEnumerable>d__11(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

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
	private sealed class <AsEnumerable>d__12`1 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public Coroutine <>4__this; //Field offset: 0x0
		private IEnumerator<DynValue> <>7__wrap1; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 172
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 173
		}

		[DebuggerHidden]
		public <AsEnumerable>d__12`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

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
	private sealed class <AsTypedEnumerable>d__10 : IEnumerable<DynValue>, IEnumerable, IEnumerator<DynValue>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private DynValue <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Coroutine <>4__this; //Field offset: 0x28

		private DynValue System.Collections.Generic.IEnumerator<MoonSharp.Interpreter.DynValue>.Current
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
		public <AsTypedEnumerable>d__10(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<DynValue> System.Collections.Generic.IEnumerable<MoonSharp.Interpreter.DynValue>.GetEnumerator() { }

		[DebuggerHidden]
		private DynValue System.Collections.Generic.IEnumerator<MoonSharp.Interpreter.DynValue>.get_Current() { }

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
	private sealed class <AsUnityCoroutine>d__13 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Coroutine <>4__this; //Field offset: 0x20
		private IEnumerator<DynValue> <>7__wrap1; //Field offset: 0x28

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
		public <AsUnityCoroutine>d__13(int <>1__state) { }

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

	public enum CoroutineType
	{
		Coroutine = 0,
		ClrCallback = 1,
		ClrCallbackDead = 2,
	}

	[CompilerGenerated]
	private CoroutineType <Type>k__BackingField; //Field offset: 0x18
	private CallbackFunction m_ClrCallback; //Field offset: 0x20
	private Processor m_Processor; //Field offset: 0x28
	[CompilerGenerated]
	private Script <OwnerScript>k__BackingField; //Field offset: 0x30

	public long AutoYieldCounter
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public Script OwnerScript
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CoroutineState State
	{
		 get { } //Length: 58
	}

	public CoroutineType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Coroutine(CallbackFunction function) { }

	internal Coroutine(Processor proc) { }

	public IEnumerable<object> AsEnumerable() { }

	public IEnumerable<T> AsEnumerable() { }

	public IEnumerable<DynValue> AsTypedEnumerable() { }

	public IEnumerator AsUnityCoroutine() { }

	public long get_AutoYieldCounter() { }

	[CompilerGenerated]
	public Script get_OwnerScript() { }

	public CoroutineState get_State() { }

	[CompilerGenerated]
	public CoroutineType get_Type() { }

	public WatchItem[] GetStackTrace(int skip, SourceRef entrySourceRef = null) { }

	internal void MarkClrCallbackAsDead() { }

	public DynValue Resume(ScriptExecutionContext context, object[] args) { }

	public DynValue Resume(ScriptExecutionContext context, DynValue[] args) { }

	public DynValue Resume(ScriptExecutionContext context) { }

	public DynValue Resume() { }

	public DynValue Resume(DynValue[] args) { }

	public DynValue Resume(object[] args) { }

	public void set_AutoYieldCounter(long value) { }

	[CompilerGenerated]
	private void set_OwnerScript(Script value) { }

	[CompilerGenerated]
	private void set_Type(CoroutineType value) { }

}
