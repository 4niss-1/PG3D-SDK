namespace PGCompany;

internal sealed class MiniBannerPromotionView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丗丛下世专丕丁丆丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MiniBannerPromotionView <>4__this; //Field offset: 0x20
		private float <blockShowTime>5__2; //Field offset: 0x28
		private float <hideShowTime>5__3; //Field offset: 0x2C
		private float <contentChangeTimeLeft>5__4; //Field offset: 0x30
		private int <changeCounter>5__5; //Field offset: 0x34
		private UIWidget <currentContainer>5__6; //Field offset: 0x38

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
		public 丗丛下世专丕丁丆丗(int <>1__state) { }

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

	[SerializeField]
	private UILabel _header; //Field offset: 0x50
	[SerializeField]
	private TimerUI _timer; //Field offset: 0x58
	[SerializeField]
	private GameObject _timerContainer; //Field offset: 0x60
	[SerializeField]
	private GameObject _presentationContainer; //Field offset: 0x68
	[SerializeField]
	private UIWidget _oneItemContainer; //Field offset: 0x70
	[SerializeField]
	private UIWidget _twoItemsContainer; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite _bgSprite; //Field offset: 0x80
	[SerializeField]
	private UIBasicSprite _bgPattern; //Field offset: 0x88
	private StorePromotionConfig 东丅丗丄三丞一丂丌; //Field offset: 0x90
	private 丕上丂丑丗丈且丝丘 丕且不世万丝丛丘丗; //Field offset: 0x98
	private OfferModule 丈丌丛东丄丌丂丙丁; //Field offset: 0xA0
	private Color 丏丑丙不万与且丅丐; //Field offset: 0xA4
	private string 丞丛丁丆丞丁七丝下; //Field offset: 0xB8
	private Texture 丝东丄丘世且一丟万; //Field offset: 0xC0
	private bool 业丐世丕世世丆七世; //Field offset: 0xC8
	private Coroutine 且专丘丌上丂丆丕丏; //Field offset: 0xD0

	public MiniBannerPromotionView() { }

	private void OnDestroy() { }

	private void Start() { }

	[IteratorStateMachine(typeof(丗丛下世专丕丁丆丗))]
	private IEnumerator 万丌丐丕丟丟丏丞世() { }

	internal bool 丒丝专下专丐丛丛专(BonusData 业丑丞世丝丟丞丂丕) { }

}
