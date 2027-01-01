namespace PGCompany.EventHub;

public sealed class EventHubView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<EventButton> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丑丒下丐丞丄丒七下(EventButton bt) { }

	}

	[CompilerGenerated]
	private sealed class 上与丕丐丝丞三丁东
	{
		public 丛丗丆丞七上三三万 eventType; //Field offset: 0x10

		public 上与丕丐丝丞三丁东() { }

		internal bool 丗丁专丝丆专丑丞丏(EventButton x) { }

	}

	[CompilerGenerated]
	private sealed class 世与丑丅丌丟丞丙专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public EventHubView <>4__this; //Field offset: 0x20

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
		public 世与丑丅丌丟丞丙专(int <>1__state) { }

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

	private EventHubBanner 与丗一下且丕专上丙; //Field offset: 0x50
	private 丆丕东丁丒丑丙丛与 丑丄丆下上丏三三丙; //Field offset: 0x58
	private TimeSpan 丏不三丛丁丒丆七丆; //Field offset: 0x60
	private bool 丕丆丞丐丐丟丆丐专; //Field offset: 0x68
	private List<下丅上丐丆丁丄丒丗> 一与丁丐下下丕丌不; //Field offset: 0x70
	private readonly HashSet<丛丗丆丞七上三三万> 丘丌世丏万丘丏丕东; //Field offset: 0x78
	[SerializeField]
	private List<EventButton> _eventButtons; //Field offset: 0x80
	[SerializeField]
	private SelectableButtonController _eventButtonsSelectableButtonController; //Field offset: 0x88
	[SerializeField]
	private SelectableButtonController _scrollItemsSelectableButtonController; //Field offset: 0x90
	[SerializeField]
	private DynamicWrapGrid _itemsDynamicWrapGrid; //Field offset: 0x98
	[SerializeField]
	private UILabel _untilEventEndLabel; //Field offset: 0xA0
	[SerializeField]
	private UILabel _titleLabel; //Field offset: 0xA8
	[SerializeField]
	private UILabel _subtitleLabel; //Field offset: 0xB0
	[SerializeField]
	private CharacterHelper _characterHelper; //Field offset: 0xB8
	[SerializeField]
	private MeshRenderer _backgroundMeshRenderer; //Field offset: 0xC0
	[SerializeField]
	private UIButton _goToEventButton; //Field offset: 0xC8
	[SerializeField]
	private GameObject _goToPresentationButtonContainer; //Field offset: 0xD0
	[SerializeField]
	private BonusPromotionsView bonusPromotionsView; //Field offset: 0xD8
	[SerializeField]
	private GameObject CharacterContainer; //Field offset: 0xE0
	private 下丙丝丁东丆世丑丆 丁丁丌三丑丐丑丏丟; //Field offset: 0xE8
	[CompilerGenerated]
	private 丛丗丆丞七上三三万 <丒一丘丌丈专丞丘丞>k__BackingField; //Field offset: 0xF0

	internal EventHubBanner 丄丞丙丈丐一丝丈与
	{
		 get { } //Length: 5
	}

	internal 丛丗丆丞七上三三万 丏丈专世丆东上东丛
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal 丆丘七七丟丐丐丘丈 业一丌丕丗一万东东
	{
		 get { } //Length: 225
	}

	public EventHubView() { }

	private void Awake() { }

	private void OnDestroy() { }

	public void SetBackground(Material 万一丌丛丟丒丄丁丑) { }

	public void SetSubtitle(string 丄七丏丝万万丈三且) { }

	public void SetTimerUntilEventEnd(int 丏丕世且丐丟丘三丛) { }

	public void SetTitle(string 丄七丏丝万万丈三且) { }

	public void U_GoToEventClicked() { }

	public void U_ShowPresentation() { }

	private void Update() { }

	[CompilerGenerated]
	internal 丛丗丆丞七上三三万 丁丁丅丕丛专丛丗与() { }

	private void 丁丁丟且丗丒丛丗丟() { }

	private void 丁丞丞丝丂丏世丑万() { }

	private void 丂丂与丅丆丟丈丅丆() { }

	private void 丂上万业丙丑丘丂丘() { }

	private void 七三丅业专专丟七下() { }

	internal void 七世丆丂丏与三丛万(List<下丅上丐丆丁丄丒丗> 丘丝丝专世丐丈丅东) { }

	internal void 丅丛丕丛专丞丘丑七(丛丗丆丞七上三三万 丝下专丂下与丛东丏) { }

	internal void 丅丞与业世七丂万丂(EventHubBanner 丁丑丏丞丘丏丒丑不, 丆丕东丁丒丑丙丛与 丈业丁丄业业上一万) { }

	internal void 丆丙丟万丏丒丒丐丝(bool 业专丅专丂丙丘丁丐) { }

	private string 上上丆丄上丞丒东与(TimeSpan 丗下丅丆丛下丅丕丛) { }

	[IteratorStateMachine(typeof(世与丑丅丌丟丞丙专))]
	private IEnumerator 上不丏下与丗丏丕丈() { }

	private void 下丌一丁丞业世丙丁() { }

	internal void 下丕丂丟丌丗丙万丛(bool 业专丅专丂丙丘丁丐) { }

	internal void 丌丆丑丈下丐东丒丆(丛三丌丆业丝上丟丒 丁三丞丂丞与丝丞丝) { }

	internal void 丌丆丑丈下丐东丒丆(业与丄且七专世丆业 三一丐且丑丕丕丏世) { }

	internal void 丌丆丑丈下丐东丒丆(List<丅万丟丂丆丙且一丂> 丗丄与丛丙丏丂不丆) { }

	internal void 丌丆丑丈下丐东丒丆(丑丘东丒世丑丑下丗 丌丙丛专丒专不东丛) { }

	internal void 不七丑丕丗丁丙丘三(丛丗丆丞七上三三万 丛专丗丐丁丅丕丑丌) { }

	private void 与丌丄东不丑业一世() { }

	private void 与丒丗丌丗丒丈不不() { }

	internal void 丏丝丛丕七不上一丞() { }

	internal 丆丘七七丟丐丐丘丈 丑丝丂丘丆三不业世() { }

	private 丛丗丆丞七上三三万 丕丄下与丏丙丙丆丂() { }

	private void 丕丏丞丒不丌专下世(bool 一丛丁东世且万丘丞 = false) { }

	internal EventHubBanner 丘专丆丝丅丘丁丛丏() { }

	private void 丞丈世丗不丕丟丗丒() { }

	[CompilerGenerated]
	private void 丟丄丄专业与下丌丆(丛丗丆丞七上三三万 丁丗世下七丒丑丏丒) { }

	private void 丟丏世丒上业丏丗与() { }

}
