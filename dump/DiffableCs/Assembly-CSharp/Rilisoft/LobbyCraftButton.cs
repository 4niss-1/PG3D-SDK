namespace Rilisoft;

[RequireComponent(typeof(UIButton))]
internal class LobbyCraftButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丈丌丗丟万丄丐丛丗, Boolean> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丅丐丛不万万东丈三(丈丌丗丟万丄丐丛丗 i) { }

	}

	[CompilerGenerated]
	private sealed class 丁三与东下丁丛丏不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyCraftButton <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丁三与东下丁丛丏不(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丆且丏丐丄下丟丝丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyCraftButton <>4__this; //Field offset: 0x20
		private UIButton <button>5__2; //Field offset: 0x28
		private WaitForSeconds <waitForSeconds>5__3; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丆且丏丐丄下丟丝丝(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal static LobbyCraftButton 下专专丆丞下东丂万; //Field offset: 0x0
	[SerializeField]
	private GameObject holder; //Field offset: 0x20
	[SerializeField]
	private bool notForOurPlayer; //Field offset: 0x28
	[SerializeField]
	private GameObject _craftedItemExists; //Field offset: 0x30
	[SerializeField]
	private UILabel _newItemsCountLabel; //Field offset: 0x38
	[SerializeField]
	private UILabel _craftTimeLeftLabel; //Field offset: 0x40

	public LobbyCraftButton() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丁三与东下丁丛丏不))]
	private IEnumerator 下丈丆业丏丂丒上丂() { }

	[IteratorStateMachine(typeof(丆且丏丐丄下丟丝丝))]
	private IEnumerator 丕丝上丂丁丛丏下丞() { }

	private void 丝万一丂上万万三三() { }

}
