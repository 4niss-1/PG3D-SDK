namespace Rilisoft;

public class 丁不一丒丂丗丆东丂 : 与丞丄丌下丅丅丗丝, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<丑且丌一不丘万丘丆, 业万丏丙下丛丁丐丏> <>9__252_0; //Field offset: 0x8
		public static Func<不三万三一丑丁丏丆, bool> <>9__328_0; //Field offset: 0x10
		public static Func<丑七丙不丈丑丈丂丑, bool> <>9__340_0; //Field offset: 0x18
		public static Func<GameEventChestData, IEnumerable<GameEventItemContainerData>> <>9__399_0; //Field offset: 0x20
		public static Func<GameEventItemContainerData, IEnumerable<GameEventItemData>> <>9__399_1; //Field offset: 0x28
		public static Func<GameEventItemData, bool> <>9__399_2; //Field offset: 0x30
		public static Func<GameEventItemData, 上丐三与下丕丛丈丘> <>9__399_3; //Field offset: 0x38
		public static Predicate<丑七丙不丈丑丈丂丑> <>9__406_0; //Field offset: 0x40
		public static Func<丑七丙不丈丑丈丂丑, int> <>9__409_0; //Field offset: 0x48
		public static Func<丑七丙不丈丑丈丂丑, bool> <>9__409_1; //Field offset: 0x50
		public static Func<丑七丙不丈丑丈丂丑, int> <>9__410_0; //Field offset: 0x58
		public static Func<丑七丙不丈丑丈丂丑, bool> <>9__410_3; //Field offset: 0x60
		public static Func<丑七丙不丈丑丈丂丑, bool> <>9__410_1; //Field offset: 0x68
		public static Func<丑七丙不丈丑丈丂丑, int> <>9__410_2; //Field offset: 0x70
		public static Func<GameEventItemContainer, bool> <>9__414_0; //Field offset: 0x78
		public static Func<GameEventItemContainer, bool> <>9__414_1; //Field offset: 0x80
		public static Predicate<GameEventItemContainer> <>9__415_1; //Field offset: 0x88
		public static Predicate<GameEventItemContainer> <>9__415_2; //Field offset: 0x90
		public static Func<GameEventItemContainer, bool> <>9__415_3; //Field offset: 0x98
		public static Func<GameEventItemContainer, bool> <>9__415_4; //Field offset: 0xA0
		public static Func<GameEventItemContainer, float> <>9__415_0; //Field offset: 0xA8
		public static Func<GameCurrencyData, int> <>9__431_0; //Field offset: 0xB0

		private static <>c() { }

		public <>c() { }

		internal 上丐三与下丕丛丈丘 七丄三丞丞丌丂丏丐(GameEventItemData i) { }

		internal bool 七丞万丑丒丕专不专(丑七丙不丈丑丈丂丑 chest) { }

		internal bool 丄丆万丆业丅三万丏(GameEventItemContainer c) { }

		internal bool 丅丈上丞丟丐丆丂丈(丑七丙不丈丑丈丂丑 c) { }

		internal int 丅世丄丐丁万丗丝专(丑七丙不丈丑丈丂丑 c) { }

		internal void 万东三一丁一丌不丌(丑且丌一不丘万丘丆 <p0>, 业万丏丙下丛丁丐丏 <p1>) { }

		internal int 上丌丏丙丁东东丂业(丑七丙不丈丑丈丂丑 c) { }

		internal bool 上不七东丂下丞丏丗(GameEventItemContainer container) { }

		internal bool 下专丙七丒与丂丛丂(GameEventItemContainer c) { }

		internal bool 下丙与丕丆七上下东(GameEventItemData i) { }

		internal bool 丌丗专丐专丐与且不(GameEventItemContainer container) { }

		internal int 丌丛丐丒丘东万业七(GameCurrencyData c) { }

		internal int 不万七业且丘一丑丁(丑七丙不丈丑丈丂丑 c) { }

		internal bool 与三丟且丝丄丟业上(丑七丙不丈丑丈丂丑 c) { }

		internal IEnumerable<GameEventItemContainerData> 与与丑丙且且丌丂东(GameEventChestData c) { }

		internal bool 丐丞丏丆丄业丝与万(丑七丙不丈丑丈丂丑 c) { }

		internal float 专丂万丌业丝丁下丂(GameEventItemContainer container) { }

		internal bool 丗一万丕不丄不丈不(不三万三一丑丁丏丆 t) { }

		internal bool 世丘且东丈下丆丒一(GameEventItemContainer c) { }

		internal bool 丝丛丛与丅丆世丂丁(GameEventItemContainer c) { }

		internal bool 丟丘丄丈丄万丁丐丞(丑七丙不丈丑丈丂丑 c) { }

		internal IEnumerable<GameEventItemData> 丟丟东三丏上丑世丙(GameEventItemContainerData ic) { }

	}

	public class FreeSpin : ISerializationCallbackReceiver
	{
		public enum 丈丒丐丆丐丑丏丐丘
		{
			Simple = 0,
			Award = 10,
		}

		[SerializeField]
		private int _spinsCount; //Field offset: 0x10
		[SerializeField]
		public int ChestId; //Field offset: 0x14
		private 丝且世丝丐业丏丂丟 SpinsCountSalted; //Field offset: 0x18
		[SerializeField]
		public 丈丒丐丆丐丑丏丐丘 Type; //Field offset: 0x20

		public int SpinsCount
		{
			 get { } //Length: 11
			 set { } //Length: 69
		}

		public FreeSpin() { }

		public int get_SpinsCount() { }

		public void OnAfterDeserialize() { }

		public void OnBeforeSerialize() { }

		public void set_SpinsCount(int 丁丗世下七丒丑丏丒) { }

		public Dictionary<string, object> 丂丕丙东丙一丅且三() { }

		public static FreeSpin 丄三丅丗且万丌业丘(Dictionary<string, object> 丏七丝丂万业丙丐专) { }

		public static List<FreeSpin> 下丐丑专丑上丝丁丌(List<object> 丗万丑丈下丘下丌丗) { }

		public static List<object> 丌且丙丝东丗丟下与(List<FreeSpin> 丆世丞不下丄丟丁丂) { }

	}

	[CompilerGenerated]
	private sealed class 一丛丄且丐与丄业丈
	{
		public EventCurrency actualBonus; //Field offset: 0x10

		public 一丛丄且丐与丄业丈() { }

		internal bool 且且丏丘丞七一丝七(GameCurrencyData p) { }

	}

	[CompilerGenerated]
	private sealed class 丄七丁与丏丁业丞东
	{
		public 丑七丙不丈丑丈丂丑 chest; //Field offset: 0x10

		public 丄七丁与丏丁业丞东() { }

		internal bool 不丙丑丏丟丗上不丕(GameEventChestData c) { }

	}

	[CompilerGenerated]
	private sealed class 丅与丝丐一与世丞世
	{
		public GameEventItemData c; //Field offset: 0x10

		public 丅与丝丐一与世丞世() { }

		internal void 三丞与丙万三丐不下(丅万丟丂丆丙且一丂 v) { }

	}

	[CompilerGenerated]
	private sealed class 与丂三丏三丏丘丛下
	{
		public int chestId; //Field offset: 0x10
		public Func<丑七丙不丈丑丈丂丑, bool> <>9__0; //Field offset: 0x18

		public 与丂三丏三丏丘丛下() { }

		internal bool 丆与丛业丄且且下业(丑七丙不丈丑丈丂丑 ch) { }

		internal bool 不丄七丅丆丒丑丝丒(丑七丙不丈丑丈丂丑 c) { }

	}

	[CompilerGenerated]
	private sealed class 丏一丗不丂丒丈丟上
	{
		public GameEventItemData lr; //Field offset: 0x10

		public 丏一丗不丂丒丈丟上() { }

		internal void 业丒丈丛丙丆丘丗专(丅万丟丂丆丙且一丂 v) { }

	}

	[CompilerGenerated]
	private sealed class 丐上丗丏丄下丑丏世
	{
		public GameEventChestData chestData; //Field offset: 0x10

		public 丐上丗丏丄下丑丏世() { }

		internal bool 七丁丅丙丏业丒东丙(丑七丙不丈丑丈丂丑 c) { }

		internal bool 丏三专专七丁专三三(丑七丙不丈丑丈丂丑 c) { }

	}

	[CompilerGenerated]
	private sealed class 丒丄丈丕丟丕丂下下
	{
		public 三丌业丏专七丘三丕 gameMode; //Field offset: 0x10

		public 丒丄丈丕丟丕丂下下() { }

		internal bool 丌一丈三丏丁丁与丘(GameEventRewardData r) { }

	}

	[CompilerGenerated]
	private sealed class 丒专丘七丐丒丘丝丞
	{
		public 且世万业丆丛丌丁上 tmpDroppedItem; //Field offset: 0x10
		public Predicate<GameEventItem> <>9__6; //Field offset: 0x18

		public 丒专丘七丐丒丘丝丞() { }

		internal bool 丆与东丏丒丞且丌不(GameEventItem it) { }

		internal bool 下丛丄丑且丆三丌与(GameEventItemContainer container) { }

	}

	[CompilerGenerated]
	private sealed class 且丆丐且丌业与上丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丁不一丒丂丗丆东丂 <>4__this; //Field offset: 0x20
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
		public 且丆丐且丌业与上丄(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 东丑专丘一东丕业与
	{
		public GameEventItem item; //Field offset: 0x10

		public 东丑专丘一东丕业与() { }

		internal bool 与业丈东业丑丙丙丒(丑七丙不丈丑丈丂丑 c) { }

		internal bool 东上下丕丛七丌丅丛(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private static Action<int> 丄不三丕丌丐丅丈丟; //Field offset: 0x0
	internal const string 七丕东世丛丗丟丄且; //Field offset: 0x0
	internal const string 专丕丝万世万丑丙丑; //Field offset: 0x0
	internal const string 丁丆丏下不且丑七世; //Field offset: 0x0
	internal const string 丝与丆与一丞丒丐三; //Field offset: 0x0
	internal const string 丟七业丝上丌丆与业; //Field offset: 0x0
	internal const string 丗丏丘丒丈万丑专上; //Field offset: 0x0
	internal const string 与丝丅丈丛丁七丝丘; //Field offset: 0x0
	internal const string 世且东一七丄丐业丗; //Field offset: 0x0
	internal const string 与与丟丂丟三丄丝丑; //Field offset: 0x0
	internal const string 丙丒丝与丏丌三丙丝; //Field offset: 0x0
	internal const string 丒一且下丘不业丞丘; //Field offset: 0x0
	internal const string 丛七丈丁丙丁下丞丌; //Field offset: 0x0
	internal const string 专万丌丄丗且丄丒业; //Field offset: 0x0
	internal const string 丏丘与丕丁业丞丄丂; //Field offset: 0x0
	internal const string 不丛专丘丞丑与丝丘; //Field offset: 0x0
	internal const string 东东丛丈三丞丆东业; //Field offset: 0x0
	internal const string 专丞一丁丁与丑丆丄; //Field offset: 0x0
	internal const string 丄东一丟丘丛下丗与; //Field offset: 0x0
	internal const string 丞丞世且业三丂世业; //Field offset: 0x0
	internal const string 丒东丟丏丞下世三丆; //Field offset: 0x0
	internal const string 丈上丕丈万七专丂一; //Field offset: 0x0
	internal const string 丌下一上七一一丞丁; //Field offset: 0x0
	internal const string 东一丒上丟业一丐一; //Field offset: 0x0
	internal const string 世丅丈专不丑丞与丏; //Field offset: 0x0
	internal const string 丕丌丙丝丕一丗丗丞; //Field offset: 0x0
	internal const string 丒丕丕丏丏与丁且丒; //Field offset: 0x0
	internal const string 丘丙世丙丗丈东三下; //Field offset: 0x0
	internal const string 丟丒七三丗与丕上丆; //Field offset: 0x0
	internal const string 丐丙丏世世丌东万丄; //Field offset: 0x0
	internal const string 丆丒东丗丟丝丁下丁; //Field offset: 0x0
	internal const string 丗丝专丌丐上一下不; //Field offset: 0x0
	internal const string 丞丙东丏三世丘且丆; //Field offset: 0x0
	internal const string 三丙与丕丂且丕丟万; //Field offset: 0x0
	internal const string 三丄丈丆东与丗下丟; //Field offset: 0x0
	internal const string 下万丏丈一丟三丝丄; //Field offset: 0x0
	internal const string 丄下三七丏丝丑丐丈; //Field offset: 0x0
	internal const string 专万且丏丒丌丌丕丟; //Field offset: 0x0
	internal const string 丅上世丆丁七东丒丘; //Field offset: 0x0
	internal const string 万丅丂丑丑丘丐与丄; //Field offset: 0x0
	internal const string 丞业世丝业丅丞万丈; //Field offset: 0x0
	internal const string 三与丄专丈丘与丆丆; //Field offset: 0x0
	internal const string 丄丏与七专丙丗丞丈; //Field offset: 0x0
	internal const string 丅与丒业丂业丌丟且; //Field offset: 0x0
	internal const string 东七丘丕且丆不丐丑; //Field offset: 0x0
	internal const string 丝丐丅东丗丕丙业专; //Field offset: 0x0
	internal const string 丟丘丛业与下丈丝丑; //Field offset: 0x0
	internal const string 丞万不丁东丅上下上; //Field offset: 0x0
	internal const string 专丗且丐下丐万丙世; //Field offset: 0x0
	internal const string 丙万上且丒一丗丏与; //Field offset: 0x0
	internal const string 丞丘丄丝丞下丂丗东; //Field offset: 0x0
	internal const string 丅丞世不且丐丐丈上; //Field offset: 0x0
	internal const string 万丂上万丆且丆丗七; //Field offset: 0x0
	internal const string 丟丌丞丘丕丒丆专丆; //Field offset: 0x0
	internal const string 下东丑丂丕丕丘东丛; //Field offset: 0x0
	internal const string 丗丛丘业上丗一丗与; //Field offset: 0x0
	internal const string 七不丟东丄丙业丁东; //Field offset: 0x0
	internal const string 丗世丛一丈丒丅且与; //Field offset: 0x0
	internal const string 丐下丅丈三丕丌万不; //Field offset: 0x0
	internal const string 丅丙丏东丙与丞上专; //Field offset: 0x0
	internal const string 三丒丕丝丂上三一丒; //Field offset: 0x0
	internal const string 丗下丈丙丛丂业万丆; //Field offset: 0x0
	internal const string 丅且丙丐一丅业上专; //Field offset: 0x0
	internal const string 丏与七万且丆丂世三; //Field offset: 0x0
	internal const string 丛丂丈丙丒丌丞丟一; //Field offset: 0x0
	internal const string 专丙丅丄丏一丌丘与; //Field offset: 0x0
	internal const string 专丄丈世世丌不丞丌; //Field offset: 0x0
	internal const string 丄世万丅丄一业丐丈; //Field offset: 0x0
	internal const string 丟一且丆一丟丟三丘; //Field offset: 0x0
	internal const string 专业不业丟丈丏丛丂; //Field offset: 0x0
	internal const string 丕丒丕东世东丄丑业; //Field offset: 0x0
	internal const string 下丞与丝丟丆东丈一; //Field offset: 0x0
	internal const string 丝丆丆世丙丅下万丛; //Field offset: 0x0
	internal const string 不丅七与不东丝丁东; //Field offset: 0x0
	internal const string 丅三下业丅世丈丒专; //Field offset: 0x0
	internal const string 丌不丌三丆丆丐丞丌; //Field offset: 0x0
	internal const string 东三丏丑丁丕不上丏; //Field offset: 0x0
	internal const string 丐丗三丑丝丞丌业丘; //Field offset: 0x0
	internal const string 七丞不丑丈下丐丞丛; //Field offset: 0x0
	public const string 丅丂与丁丝世丑丁丙; //Field offset: 0x0
	internal const int 与万丂丑丗丗丟丐上; //Field offset: 0x0
	internal const string 丝丞丌丐不业丏上丝; //Field offset: 0x0
	internal const string 业丄万且丘业丗丄丅; //Field offset: 0x0
	internal const string 丄丟丁丛丅业且丈丘; //Field offset: 0x0
	internal const string 丙三下世东丁丛业丙; //Field offset: 0x0
	internal const string 业三世下东不下丑一; //Field offset: 0x0
	internal const string 丑上且丌丈丅丗丆丙; //Field offset: 0x0
	internal const string 下丗丏下且丘丙不三; //Field offset: 0x0
	internal const string 丌丘下万世丛与丂丏; //Field offset: 0x0
	internal const string 丅不丕丝丕世丒丟万; //Field offset: 0x0
	internal const string 七丈与丗业丞世一丙; //Field offset: 0x0
	internal const string 丈丘下丒东丗东丈丂; //Field offset: 0x0
	internal const string 丟丝丟业业万丈专三; //Field offset: 0x0
	internal const string 丛丟丝丆丈下业上万; //Field offset: 0x0
	internal const string 丅丑丈丐丘不丗丕且; //Field offset: 0x0
	internal const string 七业丌丒下丅上丒七; //Field offset: 0x0
	internal const string 与三世世丌丙三七丒; //Field offset: 0x0
	internal const string 与丆七丅丏一上丛一; //Field offset: 0x0
	internal const string 不世丙丄七丌丝业丐; //Field offset: 0x0
	internal const string 丌丘丞丅丑一三丂下; //Field offset: 0x0
	internal const string 丅且世丄丝三世与上; //Field offset: 0x0
	internal const string 丟业丈丟七丐不三东; //Field offset: 0x0
	internal const string 业且丞丐且丅专世上; //Field offset: 0x0
	internal const string 上丆不丐万丒丂丈东; //Field offset: 0x0
	internal const string 不与丅丗丗一丅上丂; //Field offset: 0x0
	internal const string 丝一七东丟丛三且七; //Field offset: 0x0
	internal const string 一丗七丏丒丕东三丗; //Field offset: 0x0
	internal const string 丟七丂丕丌业下世丂; //Field offset: 0x0
	internal const string 丅丐丛丛不下丝丘丌; //Field offset: 0x0
	internal const string 丐丁丙丟业上丛丏不; //Field offset: 0x0
	internal const string 丛丅专下丗丕专丏丘; //Field offset: 0x0
	internal const string 丆与丏丏下丑丛丝丈; //Field offset: 0x0
	internal const string 丁丙丑下丈丞三世下; //Field offset: 0x0
	internal const string 丝丗下丆一且丅丁专; //Field offset: 0x0
	internal const string 东丛万丁丂丙不东丁; //Field offset: 0x0
	internal const string 世丝丂丟丛丛专且东; //Field offset: 0x0
	internal const string 丛丝丟丂丆丏丁世上; //Field offset: 0x0
	internal const string 与世丛丄且丄丅一丛; //Field offset: 0x0
	internal const string 丁丝丌不丘且丈丁丈; //Field offset: 0x0
	internal const string 丞丂世业丈七丌且不; //Field offset: 0x0
	internal const string 世丛丁丛丏不丝丟三; //Field offset: 0x0
	internal const string 丄丝丐丗上丗丆东与; //Field offset: 0x0
	internal const string 业业丙丞丑丘丑丗与; //Field offset: 0x0
	internal const string 丘万丆专丂丂三万世; //Field offset: 0x0
	internal const string 业丙业不丑丝丈上三; //Field offset: 0x0
	internal const string 一一丝丟丙丅丂丅东; //Field offset: 0x0
	internal const string 丁丅一东丁丙与下东; //Field offset: 0x0
	internal const string 一丟万且专业丐丛丟; //Field offset: 0x0
	internal const string 七不七丌东万下世丝; //Field offset: 0x0
	internal const string 东丄丛七下不专上丒; //Field offset: 0x0
	internal const string 且丝丄三一丟丆丆丈; //Field offset: 0x0
	internal const string 一丝丞丌丏与丗丘丈; //Field offset: 0x0
	internal const string 丙与与丄丗丛丐丘丞; //Field offset: 0x0
	internal const string 上丆且丞且丄丟三七; //Field offset: 0x0
	internal const string 丛世丄丌丁丙丙丁丁; //Field offset: 0x0
	internal const string 丈与与不丐丘专丂丟; //Field offset: 0x0
	internal const string 七丙不且丁丁七一丞; //Field offset: 0x0
	internal const string 丅三丄丆下下丄万世; //Field offset: 0x0
	internal const string 丌丕东丐丈专丂与丄; //Field offset: 0x0
	internal const string 东下丒且下丝丐丟一; //Field offset: 0x0
	internal const string 丝丑三丕七丐丒与丆; //Field offset: 0x0
	internal const string 丈丐七且丅不下丄丝; //Field offset: 0x0
	internal const string 专世不万专上丁丒丏; //Field offset: 0x0
	internal const string 丕丈丟丕不一丛东丙; //Field offset: 0x0
	internal const string 丟下丘不丏丒丝一世; //Field offset: 0x0
	internal const string 丞世丄万丘丗且丏丁; //Field offset: 0x0
	internal const string 丈丙世丝丞丅丐万丑; //Field offset: 0x0
	internal const string 七丌业且三丒丒七丂; //Field offset: 0x0
	internal const string 丌丐世上丝东东丆上; //Field offset: 0x0
	internal const string 东万丌丐丆与丛丈三; //Field offset: 0x0
	internal const string 丌七万东万世业丆丌; //Field offset: 0x0
	internal const string 丗丙世丛七丕丄丐丘; //Field offset: 0x0
	internal const string 丈专下一丂丒丕丅丑; //Field offset: 0x0
	internal const string 与丘丒丞丗丆丂丐三; //Field offset: 0x0
	internal const string 下丝三上丏世下世七; //Field offset: 0x0
	internal const string 丘世丝丛丏丟丑丁丕; //Field offset: 0x0
	internal const string 丈不丗专丝丛丞丅东; //Field offset: 0x0
	internal const string 下业上丛专东丏丌上; //Field offset: 0x0
	internal const string 丒丆丈丙丙丈丐丒上; //Field offset: 0x0
	internal const string 一七丆丌丝下不与丄; //Field offset: 0x0
	internal const string 与丌丞丙丟丅丘丟丂; //Field offset: 0x0
	internal const string 丝丅丏不丂丈且一一; //Field offset: 0x0
	internal const string 丞下丏与丆万东世专; //Field offset: 0x0
	internal const string 丑业东丛丏丙丗丈丐; //Field offset: 0x0
	internal const string 三丟丏七丆丁与不下; //Field offset: 0x0
	internal const string 东丐丆丐七万丂丁丟; //Field offset: 0x0
	internal const string 业丈专丁丌上丈丌丈; //Field offset: 0x0
	internal const string 丕丄世丂丕万不三丁; //Field offset: 0x0
	internal const string 下上丝且丗专上丕丕; //Field offset: 0x0
	internal const string 世不丛一丙三丆丞丝; //Field offset: 0x0
	internal const string 丞丒丏东丑且下丂一; //Field offset: 0x0
	internal const string 一业丆丄丒丘下丒丐; //Field offset: 0x0
	internal const string 丘丞世上丑丘丑且专; //Field offset: 0x0
	internal const string 丒丕丅万不不三东丛; //Field offset: 0x0
	internal const string 丁丕丄丆丑丅丐万不; //Field offset: 0x0
	internal const string 上东一万且丗与东上; //Field offset: 0x0
	internal const string 丒一丆丗丕丑丝丝丂; //Field offset: 0x0
	internal const string 丅丘业下丌丛丅丑丁; //Field offset: 0x0
	internal const string 世丈专丈丂三丑丁七; //Field offset: 0x0
	internal const string 下东与丁一丌七且丒; //Field offset: 0x0
	internal const string 丏业专丟与丕丅世一; //Field offset: 0x0
	internal const string 丘丐丒丁丄丅丂丕丕; //Field offset: 0x0
	internal const string 丁一且与丐丟丙丁丆; //Field offset: 0x0
	internal const string 丐上不丟东丞丙丞丑; //Field offset: 0x0
	internal const string 业丆丟丘一丈丒与丅; //Field offset: 0x0
	internal const string 丑丏上丏丄业万丁丘; //Field offset: 0x0
	internal const string 丘丞三丆业丗三丈丄; //Field offset: 0x0
	internal const string 丝丁七丛丑丌业丑东; //Field offset: 0x0
	internal const string 丙专丟丒且丛丗业丝; //Field offset: 0x0
	internal const string 丝丞丝一万与丈丛不; //Field offset: 0x0
	internal const string 丘丛丌丆丌三丌与万; //Field offset: 0x0
	internal const string 丕丂丘丌丆上丏丙丞; //Field offset: 0x0
	internal const string 丕丁与丂丄丄业一下; //Field offset: 0x0
	internal const string 丁丁丌丛丒丂丝三一; //Field offset: 0x0
	internal const string 丈丅丛业丏丝丙丘丞; //Field offset: 0x0
	internal const string 一丞业丛且丐业世且; //Field offset: 0x0
	internal const string 专丙东上丁不与丞丄; //Field offset: 0x0
	internal const string 丐下丙下丘专万世丒; //Field offset: 0x0
	internal const string 丈丗丑丐七丘丌丆专; //Field offset: 0x0
	internal const string 业丛不与专丕丟丛丏; //Field offset: 0x0
	internal const string 丈丞丈万丏世丄且下; //Field offset: 0x0
	internal const string 三不丘一丁七丕丙不; //Field offset: 0x0
	internal const string 丙丌丁丆与丒不丒丄; //Field offset: 0x0
	internal const string 七丄丅三专东丄丙丕; //Field offset: 0x0
	internal const string 丏且丈丁三三且丏万; //Field offset: 0x0
	internal const string 丕专丄东丏丛万世丅; //Field offset: 0x0
	internal const string 不专东专丞不万丆上; //Field offset: 0x0
	internal const string 一丄丅三丑一专世业; //Field offset: 0x0
	internal const string 丗三七丐丅丒上丗丅; //Field offset: 0x0
	internal const string 专万丑专世丏七且丗; //Field offset: 0x0
	internal const string 七一业丐丄业业世丐; //Field offset: 0x0
	internal const string 丘丄丒丙业丐东丒丟; //Field offset: 0x0
	internal const string 万一丕丌业丏丑与上; //Field offset: 0x0
	internal const string 业丑且一丕丕丆丒业; //Field offset: 0x0
	internal const string 丅丒丌丘专丁世丁丁; //Field offset: 0x0
	internal const string 不丕丅世丐世丈不下; //Field offset: 0x0
	internal const string 业且三万专丑丞东丆; //Field offset: 0x0
	internal const string 不丟丗万丌万上东一; //Field offset: 0x0
	internal const string 丆一丁丑七专丂丁丒; //Field offset: 0x0
	internal const string 丆丅七三丞丁不丈丕; //Field offset: 0x0
	internal const string 丆且丘丗丞世丐专丞; //Field offset: 0x0
	internal const string 丙丆丗丏丝三丂丕丕; //Field offset: 0x0
	internal const string 丈丏丟丅丁丐丕丛丗; //Field offset: 0x0
	internal const string 下丈东上丒丒丟丛业; //Field offset: 0x0
	internal const string 丈与丏丞丕丝丞万丑; //Field offset: 0x0
	public static Action<GameEventType, 丑七丙不丈丑丈丂丑, int> 世丏七丌丞丛七丘三; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丂丄丐丟上丏丌七三; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<GameEventType, 丅万丟丂丆丙且一丂> 不不丕丁丞专万丌与; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 丄上丙丐丙丈丘丕丕; //Field offset: 0x20
	private 丝且世丝丐业丏丂丟 万丁东三与丒丏丘丆; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<string, object> <丑下丒丙丄丗丁丂丑>k__BackingField; //Field offset: 0x18
	private List<不三万三一丑丁丏丆> 丆三丘丐一丏丆丂下; //Field offset: 0x20
	private List<丑七丙不丈丑丈丂丑> 一丛业丕与上丆丑丗; //Field offset: 0x28
	private List<丑七丙不丈丑丈丂丑> 下丙丕丞丞丝与丘丟; //Field offset: 0x30
	public string 丆丗丕世丟专丕丙丕; //Field offset: 0x38
	private string 万不东业丒七丏丙丄; //Field offset: 0x40
	private string 下丆世下丞丟且三世; //Field offset: 0x48
	private string 业丗丕丟丄丗丘丑世; //Field offset: 0x50
	private 丌业丘业丌丐丏丙东 世一丁丙丅下丟丝丄; //Field offset: 0x58
	private 丌业丘业丌丐丏丙东 丐上不与丂丐丈七丏; //Field offset: 0x60
	private 丌业丘业丌丐丏丙东 丁上丆东且丅丆万丆; //Field offset: 0x68
	private 丌业丘业丌丐丏丙东 丞东丞且业业丌丁丙; //Field offset: 0x70
	private float 丌丞丘丂丞丗一丄三; //Field offset: 0x78
	private string 下丗业丌丒丛丄万且; //Field offset: 0x80
	private Nullable<DateTime> 丑丅丆不专业丝丙丏; //Field offset: 0x88
	private int 丏下世丌丕丙丄一且; //Field offset: 0x98
	private Coroutine 三丂丞与丅丏丞丌上; //Field offset: 0xA0
	public bool 丝三与丕且专专丙三; //Field offset: 0xA8
	private readonly 丑且丌一不丘万丘丆 万七丅东丙丆丝一一; //Field offset: 0xAC
	private DateTime 丑丙丞丄与丞丌七丘; //Field offset: 0xB8
	private DateTime 下丆不丌丄丄丁一丌; //Field offset: 0xC0
	private List<上丐三与下丕丛丈丘> 不万丏不丞丕丅业丞; //Field offset: 0xC8
	[CompilerGenerated]
	private Action<丑且丌一不丘万丘丆, 业万丏丙下丛丁丐丏> 世丁丆一万丌丗下丝; //Field offset: 0xD0
	private 丏丌丙丙丁三且业丏 且丐业上不丏丛丕一; //Field offset: 0xD8
	[CompilerGenerated]
	private string <丐丝世七东丌东不丞>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private GameEventData <丛专专与丆丒七与丘>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private 七丑丆专丐丆东丌三 <丛丏世丝业东丑丄万>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private List<丑七丙不丈丑丈丂丑> <丂丘丆世丐东丛业丈>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private List<丑七丙不丈丑丈丂丑> <丄丁一丛丅丐丅一丘>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private Action 丌下且下丂丕丟丁丗; //Field offset: 0x118
	[CompilerGenerated]
	private Action 丟丑丛丏丘三丝与丝; //Field offset: 0x120
	[CompilerGenerated]
	private Action 丐一丐丆丆一丛丑与; //Field offset: 0x128

	public static event Action 丂丄丐丟上丏丌七三
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	internal static event Action 丄上丙丐丙丈丘丕丕
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	internal static event Action<int> 丄不三丕丌丐丅丈丟
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	public event Action 丌下且下丂丕丟丁丗
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action<GameEventType, 丅万丟丂丆丙且一丂> 不不丕丁丞专万丌与
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	public event Action 丐一丐丆丆一丛丑与
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event Action<丑且丌一不丘万丘丆, 业万丏丙下丛丁丐丏> 世丁丆一万丌丗下丝
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	private event Action<丑且丌一不丘万丘丆, 业万丏丙下丛丁丐丏> 丝不丏东丌丑专丕万
	{
		 add { } //Length: 186
		 remove { } //Length: 186
	}

	public event Action 丟丑丛丏丘三丝与丝
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	private 丑且丌一不丘万丘丆 一七丅下三丌丕丆丘
	{
		 get { } //Length: 8
	}

	internal long 一七丐业丙丐丗丆专
	{
		 get { } //Length: 171
	}

	public bool 丁丒丑丄业七丅丅丝
	{
		 get { } //Length: 364
	}

	internal bool 丁丘专丐上丞丑专万
	{
		 get { } //Length: 154
		 set { } //Length: 36
	}

	public 丑七丙不丈丑丈丂丑 丂丐丌专七丈三七下
	{
		 get { } //Length: 299
	}

	public List<丑七丙不丈丑丈丂丑> 七且丈世丝丅丌丙丄
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private List<上丐三与下丕丛丈丘> 七丝丗不丘七七下丂
	{
		 get { } //Length: 7
	}

	public string 丄丘七丈丘丝丙丅不
	{
		 get { } //Length: 2370
	}

	public GameEventData 丄丛丕丂东丟丅且万
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal Dictionary<string, object> 丅上丗丞业专三丐丌
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal DateTime 丅不下东东丗丑东丏
	{
		 get { } //Length: 8
	}

	public List<丑七丙不丈丑丈丂丑> 丅东上丏丄丘丂丆丘
	{
		 get { } //Length: 5
	}

	public DateTime 丆专上东一与丁丙丘
	{
		 get { } //Length: 109
	}

	public GameEventType 万丗丑东丐与丟下业
	{
		 get { } //Length: 29
	}

	public List<GameCurrencyData> 丈万业不丗三丑七丑
	{
		 get { } //Length: 30
	}

	public string 丈东丞三丛且丌且丆
	{
		 get { } //Length: 46
	}

	public string 三丌丙一丛不丌丅丌
	{
		 get { } //Length: 78
	}

	private int 上丂丛丒丁丄丐丛上
	{
		 get { } //Length: 282
	}

	public int 上丏下七与丙丅七不
	{
		 get { } //Length: 73
	}

	public bool 丌丑丄丙业丆丛丟丂
	{
		 get { } //Length: 3
	}

	public List<GameEventRewardData> 丌丑上丂丑一不丁丁
	{
		 get { } //Length: 30
	}

	public string 丌丙丂上丘丞丏丁与
	{
		 get { } //Length: 402
	}

	public Nullable<TimeSpan> 不丏与不丄下丅七丝
	{
		 get { } //Length: 325
	}

	public 七丑丆专丐丆东丌三 不丟三下下东丒丂与
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public string 与东丘丘丅一丁丁丘
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public bool 与丟丗东一丞与万与
	{
		 get { } //Length: 22
	}

	public string 丑丁丌丆丆丆丆丄丒
	{
		 get { } //Length: 3272
	}

	public string 丑丐万丑丙丞万专与
	{
		 get { } //Length: 123
	}

	internal int 丒一丟丛下丂丄丕丐
	{
		 get { } //Length: 155
	}

	private 业万丏丙下丛丁丐丏 丒丒世丒丑丆丘世业
	{
		 get { } //Length: 23
	}

	public int 丒丝丄丗东丕丈业万
	{
		 get { } //Length: 7
	}

	private int 丗丁丕丕丄下丅且专
	{
		 get { } //Length: 282
	}

	private string 丗丈七丐且下丅丑丕
	{
		 get { } //Length: 78
	}

	public int 且丂丐丘丁丞丌不丝
	{
		 get { } //Length: 236
	}

	public bool 且丕下东专丆丌丄一
	{
		 get { } //Length: 170
	}

	internal bool 丕丄万丑丕丐丗丕丞
	{
		 get { } //Length: 31
	}

	public Nullable<TimeSpan> 丕丆丂丕且且丐上下
	{
		 get { } //Length: 325
	}

	public string 丕丏专丐东业丝不丒
	{
		 get { } //Length: 643
	}

	private Nullable<DateTime> 世上丅丁与丞专丄丟
	{
		 get { } //Length: 51
	}

	private bool 世不七下丏丈丁丐丌
	{
		 get { } //Length: 7
	}

	private List<不三万三一丑丁丏丆> 丘丈上丗上不丄丘丄
	{
		 get { } //Length: 116
	}

	public DateTime 丘三不丄业不丞丌丙
	{
		 get { } //Length: 109
	}

	internal long 业丛与丁丂世丕万万
	{
		 get { } //Length: 171
	}

	public string 丛一丏三丘不东七丈
	{
		 get { } //Length: 499
	}

	public bool 丝丆万丅丙丐丅丐东
	{
		 get { } //Length: 212
	}

	public List<丑七丙不丈丑丈丂丑> 丝丈一丄丁丆丛丝丏
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public int 丝丌东丑丗丑丞丞上
	{
		 get { } //Length: 11
		private set { } //Length: 136
	}

	public 丑七丙不丈丑丈丂丑 丝丐丁丛且业一世丁
	{
		 get { } //Length: 164
		 set { } //Length: 153
	}

	public string 丝丒丂丌一丒丄下东
	{
		 get { } //Length: 30
	}

	internal 丁不一丒丂丗丆东丂(丑且丌一不丘万丘丆 不丟丏丑丆丄丝丛丑, GameEventData 七上业丄丙七三丏下, DateTime 丙丛世东七专专上丐, DateTime 上丑下丁下东丏不丞) { }

	public void Dispose() { }

	public void Remove() { }

	private bool 一丁丒与丈七丁丙丝() { }

	internal bool 一丄下丛丗丟丞丙上(Nullable<long> 下丛丟三不上丘丑丒 = null) { }

	[CompilerGenerated]
	internal void 一丅业丄丐丑丟丕丝(string 丁丗世下七丒丑丏丒) { }

	public int 一上世丏与丕七丝丏() { }

	[CompilerGenerated]
	internal static void 一丐丅丏丈丗丑丄下(Action 丁丗世下七丒丑丏丒) { }

	internal bool 丁七不业丝专七丈丁() { }

	[CompilerGenerated]
	public 七丑丆专丐丆东丌三 丁丆万世丈丁丟丟丒() { }

	public string 丁丆上丗丐东丘七丅() { }

	[CompilerGenerated]
	internal static void 丁与丟世丘丛丟三七(Action 丁丗世下七丒丑丏丒) { }

	public GameEventType 丁丏东七东丘丂丌丌() { }

	private static bool 丂万且丂丈世丄丌丄(GameEventChestData 七上业丄丙七三丏下) { }

	public 丑七丙不丈丑丈丂丑 丂上丐丛丝丑下丝丝() { }

	public void 丂丌丏丕丝三丗七下() { }

	internal static int 丂与且丈丗丆三丒七(GameEventItemContainer 七东丅丘下丟丝丏东, GameEventItemContainer 上东丅丐七丈丒丙丝) { }

	private static void 丂丒丗丆丐丁丞丑丄(int 丏不万丌万丄丁世万, bool 丘丆丟万东业七万万) { }

	internal GameEventRewardData 丂丗上丂丌万与丏专(三丌业丏专七丘三丕 丄东专丂下丁三丕三) { }

	internal bool 七丅丑七下专丄丁丄() { }

	internal bool 七丐下世丗丐丘万丙() { }

	public 丑七丙不丈丑丈丂丑 七丝丕不一专与东丅() { }

	public Nullable<TimeSpan> 七丞丏丈专七业东专() { }

	internal bool 丄一与丄丂丙丏丒万(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	[CompilerGenerated]
	internal static void 丄丈且丗丑世不丆丛(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void 丄丒丆丕丆丄丞世丕(Action 丁丗世下七丒丑丏丒) { }

	private Nullable<DateTime> 丄丒上不丙丂业丒丑() { }

	internal static string 丄且丄丄世万丝三一(int 丙丞万且丙三丁丈东 = 1) { }

	public void 丄丛丝且世丒三丆东(List<GameEventItem> 丗丄与丛丙丏丂不丆, int 丕且丑丂丟丆丒丞七, bool 专丞与丕丕丑丞丆万) { }

	private void 丅丁世三业丝丏世东() { }

	[CompilerGenerated]
	public void 丅丆七丗不丏上丅丆(Action 丁丗世下七丒丑丏丒) { }

	public int 丅丆丒丑丒丝丅丐丈() { }

	public string 丅丑不丁丒丟不丏丁() { }

	internal static int 丆一三丙丛且丟丈丙(GameEventItemContainer 七东丅丘下丟丝丏东, GameEventItemContainer 上东丅丐七丈丒丙丝) { }

	internal void 丆丅丌丛丄万世丕丈(丗世世丂丁丅世丁丈 专不丁万世丛丛丌丏) { }

	public DateTime 丆丅丏上丝丗世专专() { }

	public void 丆三专与丁不丗丒丏(丑七丙不丈丑丈丂丑 丁丗世下七丒丑丏丒) { }

	private static int 丆丗丄且不丗丒世一(string 丟七且丞丛东丗三丘) { }

	internal static bool 丆丗丛专丏丂丑丛丝(string 丟七且丞丛东丗三丘) { }

	[CompilerGenerated]
	public static void 丆丝不丁三丒丆三丅(Action 丁丗世下七丒丑丏丒) { }

	internal bool 万丘丏丅世业且一丂(DateTime 丗丅丂丘世丈东丈三) { }

	[CompilerGenerated]
	public List<丑七丙不丈丑丈丂丑> 万丘丝丕丑丄丄丑丐() { }

	private void 丈丗丄丘东万丙下专(与专丙七东且丞丐东 丛且丈丕丅上下世不) { }

	private List<上丐三与下丕丛丈丘> 丈丕丞丞下七业七下() { }

	public List<GameCurrencyData> 三丁丐上丟丐且丕丂() { }

	public bool 三东专丈丞丒一业丂(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, bool 万丞丞下丙专七丒丒, bool 业丁丆丝世万与上专, List<且世万业丆丛丌丁上> 万丄不丐不万万下业, out GameEventItem 丂一丈七丈丂且丂丑, out GameEventItemContainer 丁丑专丄与与与丒不) { }

	private void 上丄丞丈丛万与东丕(Action<丑且丌一不丘万丘丆, 业万丏丙下丛丁丐丏> 丁丗世下七丒丑丏丒) { }

	public string 上不丟丙丆丅且万丗(int 专不丛七下上丂且丒) { }

	private void 上专世业丆上上丑丘(int 丒丐丑万丝丗七丕丑) { }

	internal static string 上丟三丘下丒上且丙(string 丝七丂七丕丆世丛专) { }

	private List<GameEventItemContainer> 下丐下丌业丌丆丆七(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, int 万丗与丟一丝丈丌丗) { }

	[CompilerGenerated]
	public void 下丑万世丈丁丈丂业(Action 丁丗世下七丒丑丏丒) { }

	public DateTime 下丞丏丄丑丅三丕丁() { }

	private void 丌丆丝丝丂丐丈丕三(InappRememberedBonus 丏丑丗且三与丝上不) { }

	private static void 丌丈丏东丂下丁东不(GameEventItemData 丂一丈七丈丂且丂丑, IReadOnlyDictionary<int, 丅万丟丂丆丙且一丂> 丏三丅丙丁下丙七世, HashSet<GameEventItemData> 丕丞且丛专专丄丑上) { }

	private void 丌丈丝业万丏丈东业(专世世丛丁丘丞丂丐 丛且丈丕丅上下世不) { }

	[CompilerGenerated]
	internal static void 丌且业东东丙丏丁三(Action<GameEventType, 丅万丟丂丆丙且一丂> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丌丛丆业丙业丐丛丙(List<丑七丙不丈丑丈丂丑> 丁丗世下七丒丑丏丒) { }

	public bool 丌丟丗丕且丕万世一() { }

	private static void 不一一丏一下与丝丙(GameEventItemData 丂一丈七丈丂且丂丑, 丅万丟丂丆丙且一丂 世丏下丗业丆丅丘丙) { }

	private Nullable<DateTime> 不一丐七丝丑与丑丐(Nullable<long> 下丛丟三不上丘丑丒 = null) { }

	public Nullable<TimeSpan> 不丌丂丂丁丗专东丕() { }

	private List<不三万三一丑丁丏丆> 不丐丏丟丏丘丗与丒() { }

	internal static string 不丘丅丂丏丌万丅丟(string 丏不万丌万丄丁世万) { }

	[IteratorStateMachine(typeof(且丆丐且丌业与上丄))]
	private IEnumerator 不丞丁丁不丁与与一() { }

	[CompilerGenerated]
	private void 与丅丞专丙东丘丅丆(GameEventData 丁丗世下七丒丑丏丒) { }

	private 丑且丌一不丘万丘丆 与与与七且丘丞丁丆() { }

	internal bool 丏丂丏丁七且丘丄丟(DateTime 丞丁与业丆丂丅丟丒) { }

	public string 丏丂且业丆丁不不丕(int 丙丞万且丙三丁丈东 = 1) { }

	[CompilerGenerated]
	internal Dictionary<string, object> 丏丄丐三丞下丒一且() { }

	public string 丏丕业丂丒丝丘与丆() { }

	[CompilerGenerated]
	private bool 丏丘且丄七丑丞三丁(EventCurrency 一万丏东丆丁七丂丑) { }

	public bool 丏东丘丘丟不七东不(GameEventItem 丂一丈七丈丂且丂丑, bool 专丞与丕丕丑丞丆万, bool 丂业丟丘专世丐上世 = true) { }

	[CompilerGenerated]
	public void 丐万丗上丟丑专且丞(Action 丁丗世下七丒丑丏丒) { }

	public string 丐丈丆下丅下七丈业() { }

	private int 丐不世丄丗丌丐丈丄() { }

	internal void 丐与七且万不下丟丙(bool 丁丗世下七丒丑丏丒) { }

	private void 丐丞丅三世丂三万一(丗世世丂丁丅世丁丈 专不丁万世丛丛丌丏) { }

	private void 丑一丄丏且丁不丕七(int 丁丗世下七丒丑丏丒) { }

	private void 丑万丗丁丟丆上与丆() { }

	[CompilerGenerated]
	private void 丑丏丞丑丝三上东丛(七丑丆专丐丆东丌三 丁丗世下七丒丑丏丒) { }

	internal static int 丑丟丈三丝丅东世丄(GameEventItem 七东丅丘下丟丝丏东, GameEventItem 上东丅丐七丈丒丙丝) { }

	[CompilerGenerated]
	public void 丒丕丏东与丛丛丛三(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 专丄专与丌与丟丁东(List<丑七丙不丈丑丈丂丑> 丁丗世下七丒丑丏丒) { }

	private 丏丌丙丙丁三且业丏 专下丙丅丗丁丞丂与(七丂丕下三丈业丑丌 一丅丛七丒丅丙丕丘) { }

	internal static int 专丏丂丐万丗丛丙丌(DroppedItemData 七东丅丘下丟丝丏东, DroppedItemData 上东丅丐七丈丒丙丝) { }

	internal DateTime 专丝下七一丞世丛丗() { }

	internal long 丗丅一丞丅专丂七丂() { }

	public int 丗丆丝且丝丁丛七丈() { }

	public void 丗丒三丙丂下丞丒专() { }

	internal static void 丗丒且丄且丏丛万一(string 丏不万丌万丄丁世万) { }

	internal static string 丗丗丆丗丑东不丏万(string 丏不万丌万丄丁世万) { }

	public string 丗丘丞三丕丟丂丏丘() { }

	[CompilerGenerated]
	private bool 且丈专丛丑三与世丛(丑七丙不丈丑丈丂丑 丌丛丘业丁丅丑丂丈) { }

	public string 且三丂丞专专上丅丕() { }

	public string 且丙且丆上丆不丙丅() { }

	internal bool 且业一且不世丝七丙(Nullable<long> 下丛丟三不上丘丑丒 = null) { }

	[CompilerGenerated]
	public List<丑七丙不丈丑丈丂丑> 丕丈丈丒丁丘丞丌世() { }

	internal long 丕丈世三一丐下一业() { }

	[CompilerGenerated]
	private void 丕丌不与丄丙丐万丂(Dictionary<string, object> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丕丗专上丛丐丟万丑(Action<丑且丌一不丘万丘丆, 业万丏丙下丛丁丐丏> 丁丗世下七丒丑丏丒) { }

	private static void 丕且丛丆上丞东专东(GameEventItemData 丂一丈七丈丂且丂丑, string 东丞业不丘世丐丗丁, ref List<东丞世丂丑丄丏丈丛> 丁丐丘东丂丈一丌丄, ref List<GameEventItemData> 丟丐丌丝丝丐丐丒丗, HashSet<GameEventItemData> 一且七丂一东丕且且) { }

	public bool 世七丏丗丕丕业丁下() { }

	private void 世下七丞不丐丛丞且() { }

	internal void 世且丌丟东丄七丅丁(int 丘丙丝与专丆东丞丘) { }

	[CompilerGenerated]
	public GameEventData 世丘七万丛丅七丒下() { }

	public void 世丙七下东丙上丏丄() { }

	public List<GameEventRewardData> 丘丂丟丌专专丄丐丞() { }

	public int 丘下东丞丒丐丒下丂(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁) { }

	[CompilerGenerated]
	internal static void 丘丑丏丗丕丏丄丝丐(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丙丂与三丑丕东不东(Action<GameEventType, 丅万丟丂丆丙且一丂> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void 丙七专丛丈丏丆下丏(Action 丁丗世下七丒丑丏丒) { }

	internal void 丙丄丑丄丑丄东丘丛(Nullable<int> 丒丝专业丘丕世东下, Dictionary<string, object> 三专丝丗丘丒上丗丟) { }

	private string 丙与上丗专不业丞丄() { }

	private bool 业丂且下丛丟丞丂不() { }

	public string 业丄丙丕丞业丈与业() { }

	public int 丛丂万三不丞世世一() { }

	internal void 丛丆下丆丄与丙丗与() { }

	[CompilerGenerated]
	public string 丛不丛不丑七业且丈() { }

	public bool 丛与业下丁不世丂丆() { }

	[CompilerGenerated]
	public static void 丛世业上丞业不丗业(Action 丁丗世下七丒丑丏丒) { }

	private 业万丏丙下丛丁丐丏 丛丙世丏丕丌丝东丆() { }

	[CompilerGenerated]
	internal void 东丄万东丁业丙与世(Action<丑且丌一不丘万丘丆, 业万丏丙下丛丁丐丏> 丁丗世下七丒丑丏丒) { }

	private static bool 东丆丛丑丝与一且丗(int 丏不万丌万丄丁世万) { }

	public void 东与丁一东专东丂三(Nullable<bool> 专丑丈丒丛丆丄七丑 = null) { }

	private int 东东丂三下丞丑东一() { }

	public List<丑七丙不丈丑丈丂丑> 东丞丌丈三丄丟丏业() { }

	internal int 丝三丂专丑丄丒不下() { }

	private void 丝不丄下七上专与丂(Action<丑且丌一不丘万丘丆, 业万丏丙下丛丁丐丏> 丁丗世下七丒丑丏丒) { }

	private List<上丐三与下丕丛丈丘> 丞下三业丈丛丑丗丗() { }

	public void 丞丏丈不七丞七丗丝(GameEventData 七上业丄丙七三丏下, DateTime 丙丛世东七专专上丐, DateTime 上丑下丁下东丏不丞) { }

	internal 丒业与东丞世丐丙丁 丞业专丝丑丌丄不上(bool 专丞与丕丕丑丞丆万, int 丕且丑丂丟丆丒丞七) { }

	public bool 丟丂丕专丌丅丞丏丈() { }

	internal static int 丟七丐丁业七丐七七(GameEventItemData 七东丅丘下丟丝丏东, GameEventItemData 上东丅丐七丈丒丙丝) { }

	public string 丟丅丒丑丞丏专丛丁() { }

	public bool 丟丛丘丌丗与丝丒三() { }

}
