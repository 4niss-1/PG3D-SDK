//Type is in global namespace

public class InGameGUIPartItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丈丝丈丟丏下丏丁丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameGUIPartItem <>4__this; //Field offset: 0x20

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
		public 丈丝丈丟丏下丏丁丒(int <>1__state) { }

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

	public enum 丟丁丅丈且丐万丗丅 : int
	{
		Root = 0,
		Interface = 1,
		Scope = 2,
		Notification = 3,
		InGameNotification = 4,
		ScoreContainer = 5,
		TopLeftAnchor = 6,
	}

	[SerializeField]
	internal 丟丁丅丈且丐万丗丅 itemType; //Field offset: 0x20
	private UIPanel 丂丟上下丏不丝丒一; //Field offset: 0x28
	private Coroutine 丂七丘一世丏丏业丈; //Field offset: 0x30

	public InGameGUIPartItem() { }

	private void Awake() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丈丝丈丟丏下丏丁丒))]
	private IEnumerator 丟丑七三丘丞东丁丘() { }

}
