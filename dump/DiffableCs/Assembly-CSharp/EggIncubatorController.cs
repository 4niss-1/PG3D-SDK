//Type is in global namespace

public class EggIncubatorController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丝七丏丁丏丌丈且一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丝七丏丁丏丌丈且一(int <>1__state) { }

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

	internal enum 丝丌一东世下下丕丁 : int
	{
		empty = 0,
		needTimeStart = 1,
		needTimePause = 2,
		ready = 3,
		noConnectionToServer = 4,
	}

	protected const string 丞业上丈丞丂专丂丗; //Field offset: 0x0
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
	private 丝丌一东世下下丕丁 丞下东丅丈丅丈不丘; //Field offset: 0x90
	private 丝丌一东世下下丕丁 不业丁丏丞丕丏丆丆; //Field offset: 0x94
	[SerializeField]
	private UIBasicSprite icon; //Field offset: 0x98

	public UIBasicSprite 丂丒与丆丐丛丐丆丞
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

	public void UpdateState(丝丌一东世下下丕丁 且专丆丑与丂丟不与) { }

	public void UpdateState() { }

	[IteratorStateMachine(typeof(丝七丏丁丏丌丈且一))]
	private IEnumerator 专丐上丙下世丄丆丒() { }

}
