//Type is in global namespace

public class EggIncubatorController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 不丌不一丑丑丏丟丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 不丌不一丑丑丏丟丄(int <>1__state) { }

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

	public enum 丞丅丅丐丄一七丅丗
	{
		empty = 0,
		needTimeStart = 1,
		needTimePause = 2,
		ready = 3,
		noConnectionToServer = 4,
	}

	protected const string 丗丗且丗三七丁东丙; //Field offset: 0x0
	[SerializeField]
	private GameObject eggTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject readyParticles; //Field offset: 0x28
	[SerializeField]
	private GameObject startParticles; //Field offset: 0x30
	[SerializeField]
	private GameObject emptyTexture; //Field offset: 0x38
	[SerializeField]
	private GameObject startTexture; //Field offset: 0x40
	[SerializeField]
	private GameObject startTexture2; //Field offset: 0x48
	[SerializeField]
	private GameObject pauseTexture; //Field offset: 0x50
	[SerializeField]
	private GameObject pauseTexture2; //Field offset: 0x58
	[SerializeField]
	private UILabel labelTimer; //Field offset: 0x60
	[SerializeField]
	private UISprite panelColor; //Field offset: 0x68
	[SerializeField]
	private UIToggle selectedToggle; //Field offset: 0x70
	[SerializeField]
	private GameObject createEffect; //Field offset: 0x78
	[SerializeField]
	private GameObject connectingWaiting; //Field offset: 0x80
	[SerializeField]
	private AudioClip eggSound; //Field offset: 0x88
	private 丞丅丅丐丄一七丅丗 丁丟丝世丁丈丟丛丗; //Field offset: 0x90
	private 丞丅丅丐丄一七丅丗 丛丐丛丁三丂丙丌丄; //Field offset: 0x94
	[SerializeField]
	private UIBasicSprite icon; //Field offset: 0x98

	public UIBasicSprite 东下与三业万丆丂下
	{
		 get { } //Length: 119
	}

	public EggIncubatorController() { }

	public void ActiveStartParticles() { }

	public UIBasicSprite get_Icon() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnDoubleClick() { }

	public void OnIncubatorClick() { }

	public void ShowCreate() { }

	public void UpdateState(丞丅丅丐丄一七丅丗 下上丞丐专三丁三丕) { }

	public void UpdateState() { }

	[IteratorStateMachine(typeof(不丌不一丑丑丏丟丄))]
	private IEnumerator 丕丏丞丒不丌专下世() { }

}
