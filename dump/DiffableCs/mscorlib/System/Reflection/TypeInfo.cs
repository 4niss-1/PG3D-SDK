namespace System.Reflection;

public abstract class TypeInfo : Type, IReflectableType
{
	[CompilerGenerated]
	private sealed class <GetDeclaredMethods>d__10 : IEnumerable<MethodInfo>, IEnumerable, IEnumerator<MethodInfo>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private MethodInfo <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public TypeInfo <>4__this; //Field offset: 0x28
		private string name; //Field offset: 0x30
		public string <>3__name; //Field offset: 0x38
		private MethodInfo[] <>7__wrap1; //Field offset: 0x40
		private int <>7__wrap2; //Field offset: 0x48

		private MethodInfo System.Collections.Generic.IEnumerator<System.Reflection.MethodInfo>.Current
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
		public <GetDeclaredMethods>d__10(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<MethodInfo> System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo>.GetEnumerator() { }

		[DebuggerHidden]
		private MethodInfo System.Collections.Generic.IEnumerator<System.Reflection.MethodInfo>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}


	public virtual IEnumerable<Type> ImplementedInterfaces
	{
		 get { } //Length: 20
	}

	protected TypeInfo() { }

	public virtual IEnumerable<Type> get_ImplementedInterfaces() { }

	[IteratorStateMachine(typeof(<GetDeclaredMethods>d__10))]
	public virtual IEnumerable<MethodInfo> GetDeclaredMethods(string name) { }

	private TypeInfo System.Reflection.IReflectableType.GetTypeInfo() { }

}
