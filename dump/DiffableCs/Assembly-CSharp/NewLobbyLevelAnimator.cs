//Type is in global namespace

public class NewLobbyLevelAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 不丌七丂丈上丄丏丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NewLobbyLevelAnimator <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28
		private UISprite <sprite>5__3; //Field offset: 0x30
		private float <startTm>5__4; //Field offset: 0x38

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
		public 不丌七丂丈上丄丏丒(int <>1__state) { }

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

	public enum 丒七一丌丅下万丏上
	{
		None = 0,
		PromoOffers = 1,
		Premium = 2,
	}

	private const int 丟丞上丕上丁丛丞丅; //Field offset: 0x0
	public float buttonAlphaTime; //Field offset: 0x20
	public float timeBetweenShineAndTip; //Field offset: 0x24
	public float timeTipShown; //Field offset: 0x28
	public List<GameObject> buttons; //Field offset: 0x30
	public List<GameObject> tips; //Field offset: 0x38
	public List<GameObject> shines; //Field offset: 0x40
	public List<丒七一丌丅下万丏上> conditions; //Field offset: 0x48
	private bool 丝丞专丗丟丅丅丒业; //Field offset: 0x50

	public NewLobbyLevelAnimator() { }

	private void Awake() { }

	public void OnMouseDown() { }

	[IteratorStateMachine(typeof(不丌七丂丈上丄丏丒))]
	private IEnumerator Start() { }

}
