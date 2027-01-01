namespace Rilisoft;

public sealed class LobbyGameModeButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丗七世丛丅丈上丂丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyGameModeButton <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 丗七世丛丅丈上丂丁(int <>1__state) { }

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

	[SerializeField]
	private List<GameObject> _buttonLockedObjects; //Field offset: 0x20
	[SerializeField]
	private List<UIButton> _buttons; //Field offset: 0x28
	[SerializeField]
	private List<UILabel> _levelRequiredLabel; //Field offset: 0x30
	public 三丌业丏专七丘三丕 Mode; //Field offset: 0x38
	private Coroutine 丁丄丌丈上丝丅不丗; //Field offset: 0x40

	public LobbyGameModeButton() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丗七世丛丅丈上丂丁))]
	private IEnumerator 丛丒丘丈丌丅丒丒且() { }

}
