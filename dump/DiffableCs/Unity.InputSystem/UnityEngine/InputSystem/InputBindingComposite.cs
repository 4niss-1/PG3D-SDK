namespace UnityEngine.InputSystem;

public abstract class InputBindingComposite
{
	[CompilerGenerated]
	private sealed class <GetPartNames>d__12 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string composite; //Field offset: 0x28
		public string <>3__composite; //Field offset: 0x30
		private FieldInfo[] <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40

		private string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public <GetPartNames>d__12(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal static TypeTable s_Composites; //Field offset: 0x0

	public abstract int valueSizeInBytes
	{
		 get { } //Length: 0
	}

	public abstract Type valueType
	{
		 get { } //Length: 0
	}

	protected InputBindingComposite() { }

	internal void CallFinishSetup(ref InputBindingCompositeContext context) { }

	public virtual float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	protected virtual void FinishSetup(ref InputBindingCompositeContext context) { }

	public abstract int get_valueSizeInBytes() { }

	public abstract Type get_valueType() { }

	internal static string GetDisplayFormatString(string composite) { }

	public static string GetExpectedControlLayoutName(string composite, string part) { }

	[IteratorStateMachine(typeof(<GetPartNames>d__12))]
	internal static IEnumerable<string> GetPartNames(string composite) { }

	internal static Type GetValueType(string composite) { }

	public abstract void ReadValue(ref InputBindingCompositeContext context, void* buffer, int bufferSize) { }

	public abstract object ReadValueAsObject(ref InputBindingCompositeContext context) { }

}
