namespace Rilisoft;

public abstract class FortItemEffectPerInterval : FortItemEffectHandler
{
	[CompilerGenerated]
	private sealed class 丏丘丏丛不丌三三丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortItemEffectPerInterval <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForRealSeconds>5__2; //Field offset: 0x28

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
		public 丏丘丏丛不丌三三丆(int <>1__state) { }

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

	protected 丌业丘业丌丐丏丙东 丈丁丒万丑丟丄丟丞; //Field offset: 0x30
	[SerializeField]
	[三且丅丄专丈且丂丂]
	protected float TimeLeft; //Field offset: 0x38

	protected abstract long 世东七丑丟丕万上与
	{
		 get { } //Length: 0
	}

	protected FortItemEffectPerInterval() { }

	protected override void OnEnable() { }

	public override void Remove() { }

	protected override void 丅丞与业世七丂万丂() { }

	protected abstract bool 丘丐丙与丆丁世丞丟(int 万丅且不丐世业下一) { }

	protected abstract long 东上丕丛万丆下业世() { }

	[IteratorStateMachine(typeof(丏丘丏丛不丌三三丆))]
	private IEnumerator 丝三丑丕与业专世丗() { }

}
