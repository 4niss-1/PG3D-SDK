namespace PGCompany;

internal sealed class MiniBannerPromotionView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丟丒东丞与丂下丝与 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MiniBannerPromotionView <>4__this; //Field offset: 0x20
		private float <blockShowTime>5__2; //Field offset: 0x28
		private float <hideShowTime>5__3; //Field offset: 0x2C
		private float <contentChangeTimeLeft>5__4; //Field offset: 0x30
		private int <changeCounter>5__5; //Field offset: 0x34
		private UIWidget <currentContainer>5__6; //Field offset: 0x38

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
		public 丟丒东丞与丂下丝与(int <>1__state) { }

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
	private StorePromotionConfig 丕上丑丏丟丅丐丑丁; //Field offset: 0x90
	private 丄且丆专丆丏与丂丆 丏丝一丗专一丕丗业; //Field offset: 0x98
	private OfferModule 丌一丕丅一万东丂三; //Field offset: 0xA0
	private Color 丐丟丅丘丞丑万下丆; //Field offset: 0xA4
	private string 丌丙丒七丏东丞不丅; //Field offset: 0xB8
	private Texture 丈丆丛丌专丅丆丟业; //Field offset: 0xC0
	private bool 丝且丏且丘丝上丂与; //Field offset: 0xC8
	private Coroutine 丞丕丘丑与丌丗不丒; //Field offset: 0xD0

	public MiniBannerPromotionView() { }

	private void OnDestroy() { }

	private void Start() { }

	internal bool 丆一专丝丒丗丄世一(BonusData 七上业丄丙七三丏下) { }

	[IteratorStateMachine(typeof(丟丒东丞与丂下丝与))]
	private IEnumerator 丌一七丞丕丄丟丟七() { }

}
