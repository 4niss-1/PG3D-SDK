namespace Rilisoft;

public class 业丕丆三丁丏丒且丒 : 一丈丝丒七三丑丑丅, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<万与三不丐丑丗上丄, 下与丆丆丞东世丌三> <>9__251_0; //Field offset: 0x8
		public static Func<不下东丂三丅专丑下, Boolean> <>9__324_0; //Field offset: 0x10
		public static Func<丑一丞丏丁万丁一丟, Boolean> <>9__336_0; //Field offset: 0x18
		public static Func<GameEventChestData, IEnumerable`1<GameEventItemContainerData>> <>9__393_0; //Field offset: 0x20
		public static Func<GameEventItemContainerData, IEnumerable`1<GameEventItemData>> <>9__393_1; //Field offset: 0x28
		public static Func<GameEventItemData, Boolean> <>9__393_2; //Field offset: 0x30
		public static Func<GameEventItemData, 丈丛业一业与丅丘三> <>9__393_3; //Field offset: 0x38
		public static Predicate<丑一丞丏丁万丁一丟> <>9__400_0; //Field offset: 0x40
		public static Func<丑一丞丏丁万丁一丟, Int32> <>9__403_0; //Field offset: 0x48
		public static Func<丑一丞丏丁万丁一丟, Boolean> <>9__403_1; //Field offset: 0x50
		public static Func<丑一丞丏丁万丁一丟, Int32> <>9__404_0; //Field offset: 0x58
		public static Func<丑一丞丏丁万丁一丟, Boolean> <>9__404_3; //Field offset: 0x60
		public static Func<丑一丞丏丁万丁一丟, Boolean> <>9__404_1; //Field offset: 0x68
		public static Func<丑一丞丏丁万丁一丟, Int32> <>9__404_2; //Field offset: 0x70
		public static Func<GameEventItemContainer, Boolean> <>9__408_0; //Field offset: 0x78
		public static Func<GameEventItemContainer, Boolean> <>9__408_1; //Field offset: 0x80
		public static Predicate<GameEventItemContainer> <>9__409_1; //Field offset: 0x88
		public static Predicate<GameEventItemContainer> <>9__409_2; //Field offset: 0x90
		public static Func<GameEventItemContainer, Boolean> <>9__409_3; //Field offset: 0x98
		public static Func<GameEventItemContainer, Boolean> <>9__409_4; //Field offset: 0xA0
		public static Func<GameEventItemContainer, Single> <>9__409_0; //Field offset: 0xA8
		public static Func<GameCurrencyData, Int32> <>9__425_0; //Field offset: 0xB0

		private static <>c() { }

		public <>c() { }

		internal bool 一丄不丂丞丌七业与(丑一丞丏丁万丁一丟 c) { }

		internal bool 丂丝丅下丟专丌丞丌(GameEventItemContainer c) { }

		internal bool 丂丞丙七且丙丗丗三(GameEventItemData i) { }

		internal bool 丄世丞一丂丅七一七(GameEventItemContainer container) { }

		internal float 丅七丟业一丗丒丏丄(GameEventItemContainer container) { }

		internal IEnumerable<GameEventItemContainerData> 丆丅丆丅世丏不专丛(GameEventChestData c) { }

		internal bool 万丌丌丂不三丈丁世(GameEventItemContainer c) { }

		internal 丈丛业一业与丅丘三 丈丟东丒丗且丙东丗(GameEventItemData i) { }

		internal bool 三丄丝万丙丐丄丗丐(GameEventItemContainer c) { }

		internal bool 三丅上下丏丈且丂丐(丑一丞丏丁万丁一丟 c) { }

		internal int 上丗丂丘丄丈下下业(GameCurrencyData c) { }

		internal IEnumerable<GameEventItemData> 下丄世丈下上丂丞丒(GameEventItemContainerData ic) { }

		internal void 不丞不丞一丈东丞丞(万与三不丐丑丗上丄 <p0>, 下与丆丆丞东世丌三 <p1>) { }

		internal bool 专七上业丆丏丘丟丞(丑一丞丏丁万丁一丟 c) { }

		internal bool 且一与丛丌丁丆丄东(不下东丂三丅专丑下 t) { }

		internal int 丕丆七丛丅丑丈丑万(丑一丞丏丁万丁一丟 c) { }

		internal int 丕丏业丝丘上丒一东(丑一丞丏丁万丁一丟 c) { }

		internal bool 丕丑且一丄下七丌东(GameEventItemContainer c) { }

		internal bool 世丁丈专丞丂专上世(丑一丞丏丁万丁一丟 chest) { }

		internal bool 丛不丑丏丒三丌丛世(GameEventItemContainer container) { }

		internal int 丝丅丌东丈丙专丌世(丑一丞丏丁万丁一丟 c) { }

		internal bool 丟与丐丈丟三丏丘丝(丑一丞丏丁万丁一丟 c) { }

	}

	internal class FreeSpin : ISerializationCallbackReceiver
	{
		internal enum 丗七丘丈丞业丕世丏 : int
		{
			Simple = 0,
			Award = 10,
		}

		[SerializeField]
		private int _spinsCount; //Field offset: 0x10
		[SerializeField]
		public int ChestId; //Field offset: 0x14
		private 丅丂丈丄丆丟专丟万 SpinsCountSalted; //Field offset: 0x18
		[SerializeField]
		public 丗七丘丈丞业丕世丏 Type; //Field offset: 0x20

		public int SpinsCount
		{
			 get { } //Length: 11
			 set { } //Length: 69
		}

		public FreeSpin() { }

		public int get_SpinsCount() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		public void set_SpinsCount(int 丒丂丐丘丂三丅丐丕) { }

		public static List<Object> 丅丕丌一丘丟且七且(List<FreeSpin> 丘丆业万丁东与丞丂) { }

		public static FreeSpin 丈万一丏专丞丞丞丛(Dictionary<String, Object> 世丗丘业三丙丅丌丝) { }

		public Dictionary<String, Object> 世业丑下七不一东丝() { }

		public static List<FreeSpin> 丞万丑丞丏一丑且丝(List<Object> 丝不一丟上丞一丄丁) { }

	}

	[CompilerGenerated]
	private sealed class 丅丂丈丏不丑丗万丆
	{
		public 丑一丞丏丁万丁一丟 chest; //Field offset: 0x10

		public 丅丂丈丏不丑丗万丆() { }

		internal bool 丆丙丆业丝万下丏丛(GameEventChestData c) { }

	}

	[CompilerGenerated]
	private sealed class 三丌丈丛丛丌丆丈东
	{
		public int chestId; //Field offset: 0x10
		public Func<丑一丞丏丁万丁一丟, Boolean> <>9__0; //Field offset: 0x18

		public 三丌丈丛丛丌丆丈东() { }

		internal bool 丅三丙下丟下丒一丝(丑一丞丏丁万丁一丟 c) { }

		internal bool 丛丟与丕丒七丗三丌(丑一丞丏丁万丁一丟 ch) { }

	}

	[CompilerGenerated]
	private sealed class 三丝与丂业世不丝丐
	{
		public 东业一专丅丗且丐丅 tmpDroppedItem; //Field offset: 0x10
		public Predicate<GameEventItem> <>9__6; //Field offset: 0x18

		public 三丝与丂业世不丝丐() { }

		internal bool 世丘丈一下丞三丘下(GameEventItemContainer container) { }

		internal bool 丘世与丗丏丆丑丘丄(GameEventItem it) { }

	}

	[CompilerGenerated]
	private sealed class 且丁不丂丙丄不七丝
	{
		public GameEventItemData c; //Field offset: 0x10

		public 且丁不丂丙丄不七丝() { }

		internal void 七上七丈专专丏万丐(七丗丛丁丗与三不万 v) { }

	}

	[CompilerGenerated]
	private sealed class 且丙丑且丝且丘东丞
	{
		public GameEventItemData lr; //Field offset: 0x10

		public 且丙丑且丝且丘东丞() { }

		internal void 七下丟且专世业业丞(七丗丛丁丗与三不万 v) { }

	}

	[CompilerGenerated]
	private sealed class 丕丕丟丂三丒不上不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 业丕丆三丁丏丒且丒 <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForRealSeconds>5__2; //Field offset: 0x28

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
		public 丕丕丟丂三丒不上不(int <>1__state) { }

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
	private sealed class 世丌专丑丙丑世专丁
	{
		public 丅丐不丈丐下丒丝丈 gameMode; //Field offset: 0x10

		public 世丌专丑丙丑世专丁() { }

		internal bool 上丑丕东丘专丈丕丄(GameEventRewardData r) { }

	}

	[CompilerGenerated]
	private sealed class 丝三丒且丑万丟丈丘
	{
		public EventCurrency actualBonus; //Field offset: 0x10

		public 丝三丒且丑万丟丈丘() { }

		internal bool 丝丄丘世业丘三万丌(GameCurrencyData p) { }

	}

	[CompilerGenerated]
	private sealed class 丝世七丝丌丄业丟丕
	{
		public GameEventItem item; //Field offset: 0x10

		public 丝世七丝丌丄业丟丕() { }

		internal bool 与三上丌业万与丗三(丑一丞丏丁万丁一丟 c) { }

		internal bool 丛下一业丂与丙丗丑(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丟丄丅且丈丟东丆下
	{
		public GameEventChestData chestData; //Field offset: 0x10

		public 丟丄丅且丈丟东丆下() { }

		internal bool 丄丂丆七丄丄丆丄丞(丑一丞丏丁万丁一丟 c) { }

		internal bool 丕且与丏丈丁丌丟上(丑一丞丏丁万丁一丟 c) { }

	}

	[CompilerGenerated]
	private static Action<Int32> 丝丐专东万七与下丁; //Field offset: 0x0
	internal const string 丞丂丘上丕七丂丒丗; //Field offset: 0x0
	internal const string 且与丑丘丟丂业丏且; //Field offset: 0x0
	internal const string 丑不丌丝丌丗丅下与; //Field offset: 0x0
	internal const string 世丛丐与一不丄丘丗; //Field offset: 0x0
	internal const string 丁与一丐东丕不丞丛; //Field offset: 0x0
	internal const string 专下丐丂丁世与上一; //Field offset: 0x0
	internal const string 万丛丈丞丒不下丈东; //Field offset: 0x0
	internal const string 丒丈专丕丞专且丟七; //Field offset: 0x0
	internal const string 且专万丟丏丏丁上业; //Field offset: 0x0
	internal const string 专丕丛东万丂丟丄一; //Field offset: 0x0
	internal const string 万东丙丄丐下丏且丌; //Field offset: 0x0
	internal const string 丘丝丏丄丘丟丄丙丛; //Field offset: 0x0
	internal const string 丆丑丘丗世下业丈专; //Field offset: 0x0
	internal const string 丅丗丏世与丘丒丗丂; //Field offset: 0x0
	internal const string 丕丂丛丒丞丞专丗丑; //Field offset: 0x0
	internal const string 丑丒丈丄丐丘丗丙且; //Field offset: 0x0
	internal const string 丆丌且丅丈丆丌丞丒; //Field offset: 0x0
	internal const string 丈万丅不丛不丒丂丙; //Field offset: 0x0
	internal const string 丈一丑与三丞丞丘一; //Field offset: 0x0
	internal const string 丏下七上丄丕与三丂; //Field offset: 0x0
	internal const string 不世万专丂丛丕业丐; //Field offset: 0x0
	internal const string 丗丙东丌专下下不丟; //Field offset: 0x0
	internal const string 丕丞丐丟丁与与丝万; //Field offset: 0x0
	internal const string 七丈与丆丐丞丆丘丗; //Field offset: 0x0
	internal const string 丟下下世下丅业三上; //Field offset: 0x0
	internal const string 万丌丒东丘丒丄三丙; //Field offset: 0x0
	internal const string 丁七丗专丄不丕丘丆; //Field offset: 0x0
	internal const string 丗下上丘丗丙丌丈丄; //Field offset: 0x0
	internal const string 丌万丟专一业丘丑下; //Field offset: 0x0
	internal const string 且丐丅丘丝丌丙丞三; //Field offset: 0x0
	internal const string 丒丟东世不丌且丝万; //Field offset: 0x0
	internal const string 七下丛丛下丟丂丁丐; //Field offset: 0x0
	internal const string 下一丑与丂丙丁与丂; //Field offset: 0x0
	internal const string 与丟世丘三丆且丛丞; //Field offset: 0x0
	internal const string 下不丘丒不且丕丐丁; //Field offset: 0x0
	internal const string 丞丂丅丗东丙丒丈丁; //Field offset: 0x0
	internal const string 世丙丌业丈业与丁万; //Field offset: 0x0
	internal const string 丗世丂丑七与丏不业; //Field offset: 0x0
	internal const string 丒专丂丌丙丅丁丒丙; //Field offset: 0x0
	internal const string 不丁七丂万世丝丏丙; //Field offset: 0x0
	internal const string 丗丏丝丒丂万丛上丒; //Field offset: 0x0
	internal const string 丗丟丛三丑丙丐丆丘; //Field offset: 0x0
	internal const string 与丏万丄丅上丆一东; //Field offset: 0x0
	internal const string 与丌上下丝丟丅丑丟; //Field offset: 0x0
	internal const string 且丅一丒丘丟丝丒万; //Field offset: 0x0
	internal const string 不万三丟且一丐下丒; //Field offset: 0x0
	internal const string 世丏丒丂丕丘丈下丘; //Field offset: 0x0
	internal const string 丅上上七丙三丌丘业; //Field offset: 0x0
	internal const string 丏丌丙丕丏业丁丕丕; //Field offset: 0x0
	internal const string 丒业丘三丕丆丙丑丞; //Field offset: 0x0
	internal const string 丌丏丛专丑且三东丕; //Field offset: 0x0
	internal const string 且三丑丈上丑专丌丞; //Field offset: 0x0
	internal const string 丏下上丐丟东丛丒丑; //Field offset: 0x0
	internal const string 世丄丈丕丙丂丛专丐; //Field offset: 0x0
	internal const string 丄丗丒七丑丞丅上丆; //Field offset: 0x0
	internal const string 丟丒丟丏丄丌丘不丄; //Field offset: 0x0
	internal const string 且丐丛丆丌一丝世丅; //Field offset: 0x0
	internal const string 不丑上丗且一与世丟; //Field offset: 0x0
	internal const string 业丄万三丄丄丈七丗; //Field offset: 0x0
	internal const string 丁丈业丝丗七丐万丞; //Field offset: 0x0
	internal const string 与丞与东丅丝三一丑; //Field offset: 0x0
	internal const string 丕三东业丟丈下不丞; //Field offset: 0x0
	internal const string 与丅丌丟万丂丏不东; //Field offset: 0x0
	internal const string 丂上丈丛世东世下丞; //Field offset: 0x0
	internal const string 七丑不丒丛丂七丒世; //Field offset: 0x0
	internal const string 专丁丅专丆不东上世; //Field offset: 0x0
	internal const string 丕丒一不丈东丑不业; //Field offset: 0x0
	internal const string 丄丒丞与丅东丗丝丕; //Field offset: 0x0
	internal const string 且丈丆丅丄丏丂丁丛; //Field offset: 0x0
	internal const string 丂下丈下丌丂丐万不; //Field offset: 0x0
	internal const string 上万丅七丕东世业下; //Field offset: 0x0
	internal const string 丛一一丛且丑丞丆丂; //Field offset: 0x0
	internal const string 下不与专丅万丌丕不; //Field offset: 0x0
	internal const string 丗下七丏一丟一丏丑; //Field offset: 0x0
	internal const string 丂丆下丆丒丛丐丘上; //Field offset: 0x0
	internal const string 丐丄世丆业丒丕丐不; //Field offset: 0x0
	internal const string 丗东东丏丈丛丒丏丑; //Field offset: 0x0
	internal const string 丘丆丛丆丆且丙丁丄; //Field offset: 0x0
	public const string 丕丆下丄丒丛丁丏一; //Field offset: 0x0
	internal const int 下丆三丕丛下丕丘三; //Field offset: 0x0
	internal const string 丟丌丑丛不丑三丞专; //Field offset: 0x0
	internal const string 丞丛丂丏且且与丈丌; //Field offset: 0x0
	internal const string 丟三丞丕万丗东东丏; //Field offset: 0x0
	internal const string 三东丄丌丅丂世丌丙; //Field offset: 0x0
	internal const string 下丟专丄丐业丘丛丅; //Field offset: 0x0
	internal const string 世不丏丌丅三丏专丌; //Field offset: 0x0
	internal const string 丆丞三丆丌不不丞东; //Field offset: 0x0
	internal const string 业丛下三丒丆丘丐丙; //Field offset: 0x0
	internal const string 丛一丕丗与业东丒丄; //Field offset: 0x0
	internal const string 且丂一丟不丂丘一丁; //Field offset: 0x0
	internal const string 丕七上丒下丏一丌丈; //Field offset: 0x0
	internal const string 与丂一丛上一一丅丝; //Field offset: 0x0
	internal const string 七丝世下不下丕丗丕; //Field offset: 0x0
	internal const string 丆专专丝不丞业丞丘; //Field offset: 0x0
	internal const string 丙丛丘丕专丆丘丐东; //Field offset: 0x0
	internal const string 一下丕万不三丛丁丂; //Field offset: 0x0
	internal const string 七丕丑世不七万丏丞; //Field offset: 0x0
	internal const string 丙丄丈上丄丌丂丂下; //Field offset: 0x0
	internal const string 丟丁丁且丅且七丂丆; //Field offset: 0x0
	internal const string 上丏丕丌丒丈业七丐; //Field offset: 0x0
	internal const string 丄丄丛丈丆三丌丏丞; //Field offset: 0x0
	internal const string 丝专业丐丁专丗丟七; //Field offset: 0x0
	internal const string 丙丒丌丕丕丁下一丈; //Field offset: 0x0
	internal const string 万丝丅丌三下丒丁丆; //Field offset: 0x0
	internal const string 丑丂东一丈丑东下丐; //Field offset: 0x0
	internal const string 业丏丅丒丂丛丗丟丒; //Field offset: 0x0
	internal const string 丑丄不丑丅丅丕丕丆; //Field offset: 0x0
	internal const string 专丁丒丂不世业七专; //Field offset: 0x0
	internal const string 丗丁丂丟丈丏世丒丏; //Field offset: 0x0
	internal const string 丛丞丁不七丒丛上丝; //Field offset: 0x0
	internal const string 不专东丂丁丙不丒三; //Field offset: 0x0
	internal const string 不丂丏丈丞上丕丈丒; //Field offset: 0x0
	internal const string 丁丐三不丂上丂业丟; //Field offset: 0x0
	internal const string 丐丑丈丝三下专丅东; //Field offset: 0x0
	internal const string 丌丟丙丂丐丐丄丑上; //Field offset: 0x0
	internal const string 丝丌丛丈丐三丝丄丈; //Field offset: 0x0
	internal const string 世丁丁丏七丒不且丂; //Field offset: 0x0
	internal const string 丟丐丞七丁丈业丒丗; //Field offset: 0x0
	internal const string 一丂三丂下丏丙丗东; //Field offset: 0x0
	internal const string 下与丁万东一丒世丛; //Field offset: 0x0
	internal const string 东上不丟丝丏不丐丘; //Field offset: 0x0
	internal const string 业丆一丟一上世东丗; //Field offset: 0x0
	internal const string 丅丑三一不丌丁业丏; //Field offset: 0x0
	internal const string 一丅丝不一东不专丒; //Field offset: 0x0
	internal const string 世丏丂丒万世丏丘七; //Field offset: 0x0
	internal const string 上丌且业丞丟东丗上; //Field offset: 0x0
	internal const string 丐丛一与丟丏丒丑与; //Field offset: 0x0
	internal const string 世且业万丝丐东七且; //Field offset: 0x0
	internal const string 丟专业丑且丛丑丕三; //Field offset: 0x0
	internal const string 丙丕丆丁丈丛下一万; //Field offset: 0x0
	internal const string 丏丈丞丌丅丅丕万丙; //Field offset: 0x0
	internal const string 三丌世丅丅下丛不且; //Field offset: 0x0
	internal const string 下丞东丙一丄七丙一; //Field offset: 0x0
	internal const string 不丑上万万且丞一丅; //Field offset: 0x0
	internal const string 东万东丈丁三丁丏丗; //Field offset: 0x0
	internal const string 七丂丂丝且且丙丄丈; //Field offset: 0x0
	internal const string 丁专与丟丟且丆丅世; //Field offset: 0x0
	internal const string 三丝丗丂不且丑七丅; //Field offset: 0x0
	internal const string 丝东业专丝丘专丗三; //Field offset: 0x0
	internal const string 丅丝丞世丆与一世丗; //Field offset: 0x0
	internal const string 一万丒丅丞世专万万; //Field offset: 0x0
	internal const string 七下东丏丞东丗与丆; //Field offset: 0x0
	internal const string 上丁丂三三丙且下万; //Field offset: 0x0
	internal const string 丈丏丘丈丞丏丝丂丂; //Field offset: 0x0
	internal const string 丂丐丕万上丁丒七丄; //Field offset: 0x0
	internal const string 东丗三万丒丛丁丐丌; //Field offset: 0x0
	internal const string 一万丅丒丂丅丏丕丟; //Field offset: 0x0
	internal const string 丌丁东一丄七且七专; //Field offset: 0x0
	internal const string 丟业丕业丘丏丂丗七; //Field offset: 0x0
	internal const string 业丗丙丗丘丏且丆专; //Field offset: 0x0
	internal const string 丛丕丈丅丂丟丙上丞; //Field offset: 0x0
	internal const string 丑东东丅专丅东丗丒; //Field offset: 0x0
	internal const string 丈万丐丗丛三一丛与; //Field offset: 0x0
	internal const string 业丌且万丈且专丘三; //Field offset: 0x0
	internal const string 丁丑世丏万丄下丒丈; //Field offset: 0x0
	internal const string 丂世丌世专不丗丒一; //Field offset: 0x0
	internal const string 丙东且丛丞丟丛三丕; //Field offset: 0x0
	internal const string 与丏丐与七丐业东丐; //Field offset: 0x0
	internal const string 丐丁且丌丏丘七业丒; //Field offset: 0x0
	internal const string 上丈丏丒不三丗丈丙; //Field offset: 0x0
	internal const string 一丞丁丁丌丅上且丒; //Field offset: 0x0
	internal const string 三丆丏三一丄万丝三; //Field offset: 0x0
	internal const string 丛丈七不且一丙丏丆; //Field offset: 0x0
	internal const string 丒丞与丙世丟业下一; //Field offset: 0x0
	internal const string 一与上下且丁与丂下; //Field offset: 0x0
	internal const string 丁丌业丅丈与七不丌; //Field offset: 0x0
	internal const string 三丁与丘三丌丆丞丁; //Field offset: 0x0
	internal const string 丝丟丆下且丄且丒丒; //Field offset: 0x0
	internal const string 下丄丘三三丒东丕丄; //Field offset: 0x0
	internal const string 业丆业丘业丝丅丝丝; //Field offset: 0x0
	internal const string 不丗丅丘三业业丛丝; //Field offset: 0x0
	internal const string 丂世专丈丅与一万上; //Field offset: 0x0
	internal const string 丝丘丑东丛丟不丄专; //Field offset: 0x0
	internal const string 丞丟东三专与丙下丛; //Field offset: 0x0
	internal const string 上丈丆专丝世丈丘丟; //Field offset: 0x0
	internal const string 丏丂世丄丛丑丏丙上; //Field offset: 0x0
	internal const string 丂丁丛丗三上业丂丆; //Field offset: 0x0
	internal const string 与三丞不丘三丗丈丝; //Field offset: 0x0
	internal const string 丞丈丟且业下上丛丂; //Field offset: 0x0
	internal const string 丗世丘丗下丗万业不; //Field offset: 0x0
	internal const string 丏上丄下丗且丕丄丐; //Field offset: 0x0
	internal const string 三丏丕丏丗一丑丟丅; //Field offset: 0x0
	internal const string 丝丛丞丆丑丐丏丅丞; //Field offset: 0x0
	internal const string 丏丁东丐上丙三丙世; //Field offset: 0x0
	internal const string 丕丆丏业东丞丕丕下; //Field offset: 0x0
	internal const string 丞丒丆丐丅世丁世丏; //Field offset: 0x0
	internal const string 丗丈与且一丆丟丆丂; //Field offset: 0x0
	internal const string 丝丁三东丙与不下丕; //Field offset: 0x0
	internal const string 且丂且上七丒丗丂丂; //Field offset: 0x0
	internal const string 丐东不丏丈丆丁丑专; //Field offset: 0x0
	internal const string 与不世丐业七丐丞万; //Field offset: 0x0
	internal const string 丌丕丗三丐七一丁丗; //Field offset: 0x0
	internal const string 三丑丒万丝丄下丒丐; //Field offset: 0x0
	internal const string 丟丄丙丗丛上丁与东; //Field offset: 0x0
	internal const string 且下且丈丞东丁下丆; //Field offset: 0x0
	internal const string 丕丁三与丛丟丑东丑; //Field offset: 0x0
	internal const string 世且万丑一丁不上万; //Field offset: 0x0
	internal const string 丁七丙丄三且东与万; //Field offset: 0x0
	internal const string 丅丝不丆世丟东世丂; //Field offset: 0x0
	internal const string 丟三业丟丅丂丏丅下; //Field offset: 0x0
	internal const string 万世丟专丈丌专东丗; //Field offset: 0x0
	internal const string 丝丟丈丁丄与丘万丕; //Field offset: 0x0
	internal const string 丟丞丛丙世业丗世丞; //Field offset: 0x0
	internal const string 丟七世不丑丈专丈丅; //Field offset: 0x0
	internal const string 丟业丂一东七万专东; //Field offset: 0x0
	internal const string 丒三东丆丕万专下且; //Field offset: 0x0
	internal const string 业东丌东丏丌业丝东; //Field offset: 0x0
	internal const string 下东丁丁丗万丘丐丝; //Field offset: 0x0
	internal const string 丕下不丑且丟世丙丘; //Field offset: 0x0
	internal const string 丟丗丟万下业业丂七; //Field offset: 0x0
	internal const string 且丞且七丏七东丘丟; //Field offset: 0x0
	internal const string 丙丑丆丄丂一专专丒; //Field offset: 0x0
	internal const string 丕丑丙七万丕丘业丞; //Field offset: 0x0
	internal const string 下东上丌丂丈世丟丘; //Field offset: 0x0
	internal const string 丒与丛与丌东丏丑丗; //Field offset: 0x0
	internal const string 与丙下世丁七业丏丆; //Field offset: 0x0
	internal const string 丞不丝丌三上三丏丏; //Field offset: 0x0
	internal const string 丗专丗丏丟不丅丐丞; //Field offset: 0x0
	internal const string 丗丐丞丌三世丟丘丝; //Field offset: 0x0
	internal const string 丛丘丈丝专丄丆丌业; //Field offset: 0x0
	internal const string 丕丒上丑一三丐丙丄; //Field offset: 0x0
	internal const string 专三下丂丗丂一丈丛; //Field offset: 0x0
	internal const string 丑且丆丏下丐丗丙世; //Field offset: 0x0
	public static Action<GameEventType, 丑一丞丏丁万丁一丟, Int32> 丁丌与业丑丒三一丏; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丗且丄丒业万丁丗丕; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<GameEventType, 七丗丛丁丗与三不万> 丒丌东三业丕丒丐丄; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 世万丅七丈七丑下丝; //Field offset: 0x20
	private 丅丂丈丄丆丟专丟万 七丕丛与且三丁丈丝; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<String, Object> <丒丏与一东丑丗丁丌>k__BackingField; //Field offset: 0x18
	private List<不下东丂三丅专丑下> 丌且丁丂丂专丂丒丞; //Field offset: 0x20
	private List<丑一丞丏丁万丁一丟> 丐且业丏丁丂世东丘; //Field offset: 0x28
	private List<丑一丞丏丁万丁一丟> 世三一丐不丝丂专东; //Field offset: 0x30
	public string 下丅丙世世上且下丒; //Field offset: 0x38
	private string 丑三丈万上丁丘丗丐; //Field offset: 0x40
	private string 丞三丆丑丂且丐世七; //Field offset: 0x48
	private string 与丕丏丁丝丈与七一; //Field offset: 0x50
	private 丛丝上丂世丁丒万丝 业丘丄丏三七且丟丏; //Field offset: 0x58
	private 丛丝上丂世丁丒万丝 丑丛三丑丁丟丙丘下; //Field offset: 0x60
	private 丛丝上丂世丁丒万丝 业丝专丂一七与三七; //Field offset: 0x68
	private 丛丝上丂世丁丒万丝 丕业丆丙丄上专下丒; //Field offset: 0x70
	private float 丄丗与三丅且万万丕; //Field offset: 0x78
	private string 丒与一丐不丗下丆东; //Field offset: 0x80
	private Nullable<DateTime> 丛下丑丞万丛不丝上; //Field offset: 0x88
	private int 丆丟丁丗东丟丛一丕; //Field offset: 0x98
	private Coroutine 丏丛东丈丗丄东丕丞; //Field offset: 0xA0
	public bool 三三与上丈不丑丅不; //Field offset: 0xA8
	private readonly 万与三不丐丑丗上丄 与丏丛一不丆七丅丞; //Field offset: 0xAC
	private DateTime 三丟丅丒专万丗一丛; //Field offset: 0xB8
	private DateTime 丌丒丆丈丏丑丝上丙; //Field offset: 0xC0
	private List<丈丛业一业与丅丘三> 丞世丂丟不世丛丑丛; //Field offset: 0xC8
	[CompilerGenerated]
	private Action<万与三不丐丑丗上丄, 下与丆丆丞东世丌三> 专丞七丈丞上丄不万; //Field offset: 0xD0
	private 丏丞丟上丁丟丛丈丘 丝东丑丆丟丏专丆业; //Field offset: 0xD8
	[CompilerGenerated]
	private string <一七下上万与丌专一>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private GameEventData <与丟丆丟下丑且丂丛>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private 丟丐丄丕不丐丏一丞 <丛丌且丛丞丏丑世丘>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private List<丑一丞丏丁万丁一丟> <丟丗专且丒丝与丗七>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private List<丑一丞丏丁万丁一丟> <且丟丁丏东与不丘丘>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private Action 三七与丄业三上丙与; //Field offset: 0x118
	[CompilerGenerated]
	private Action 丁东下丆丈丆一丄丈; //Field offset: 0x120
	[CompilerGenerated]
	private Action 丗丄丅丈一丌丙万丂; //Field offset: 0x128

	public event Action 丁东下丆丈丆一丄丈
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action 三七与丄业三上丙与
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action<GameEventType, 七丗丛丁丗与三不万> 丒丌东三业丕丒丐丄
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action<万与三不丐丑丗上丄, 下与丆丆丞东世丌三> 专丞七丈丞上丄不万
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	public event Action 丗丄丅丈一丌丙万丂
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public static event Action 丗且丄丒业万丁丗丕
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	internal static event Action 世万丅七丈七丑下丝
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	private override event Action<万与三不丐丑丗上丄, 下与丆丆丞东世丌三> 丛业不且三七丑丝丑
	{
		private add { } //Length: 186
		private remove { } //Length: 186
	}

	internal static event Action<Int32> 丝丐专东万七与下丁
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	public string 一丄丒下丘专三丝丙
	{
		 get { } //Length: 78
	}

	public bool 丁丏七世丑丝一丕七
	{
		 get { } //Length: 363
	}

	public string 丁丑丘丐专下丁丘丙
	{
		 get { } //Length: 499
	}

	public bool 丁丞且丒丏丐东东一
	{
		 get { } //Length: 22
	}

	public string 丂丅上下丌丕丘丕不
	{
		 get { } //Length: 46
	}

	public List<丑一丞丏丁万丁一丟> 丂世世丂丆丛专丘丗
	{
		 get { } //Length: 5
	}

	internal long 丂东三丗与丟业丕万
	{
		internal get { } //Length: 171
	}

	internal bool 丄丑专丘丞丘丙丄与
	{
		internal get { } //Length: 154
		internal set { } //Length: 36
	}

	public private GameEventData 丅世丗丈东丌丏丑丛
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Nullable<TimeSpan> 丅丝丒丙丙丄丏丒丞
	{
		 get { } //Length: 325
	}

	public Nullable<TimeSpan> 万丕丗丆且且上下万
	{
		 get { } //Length: 325
	}

	public string 万丝丂丝丞丆上七东
	{
		 get { } //Length: 402
	}

	public string 丈丘丟丘专丄一丈丙
	{
		 get { } //Length: 2370
	}

	public List<GameEventRewardData> 丈丛万丆丙丝东丛丌
	{
		 get { } //Length: 30
	}

	public private List<丑一丞丏丁万丁一丟> 三丌丒一丄一不下与
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private Nullable<DateTime> 三丑丙万丘丐丌丈七
	{
		private get { } //Length: 51
	}

	public string 上丄丞丙丄七丒世丒
	{
		 get { } //Length: 123
	}

	public override bool 上丕不丂丒丁丏丌万
	{
		 get { } //Length: 3
	}

	public string 下丐丙丒丂丑丄丟丗
	{
		 get { } //Length: 30
	}

	private override List<丈丛业一业与丅丘三> 丌与东与万专不一业
	{
		private get { } //Length: 7
	}

	private override 万与三不丐丑丗上丄 丌且丛一世与丁丟丑
	{
		private get { } //Length: 8
	}

	internal long 不丏丗三丂丅丗丛七
	{
		internal get { } //Length: 171
	}

	public bool 不丗丆与下下一三业
	{
		 get { } //Length: 149
	}

	public 丑一丞丏丁万丁一丟 与丁丅丞上丐丏丙万
	{
		 get { } //Length: 164
		 set { } //Length: 153
	}

	public GameEventType 与丆三丗丑三七下丙
	{
		 get { } //Length: 29
	}

	public internal string 与世丅世丆丈与东七
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	private string 与东世丛万丑丘丐丒
	{
		private get { } //Length: 78
	}

	private override 下与丆丆丞东世丌三 丐丒丐丘丁万丆丕东
	{
		private get { } //Length: 23
	}

	private override int 丐丙丞专丙丑世七且
	{
		private get { } //Length: 282
	}

	internal Dictionary<String, Object> 丑与丗一丙专丐上丌
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override DateTime 丒丄丆且丒下一万下
	{
		 get { } //Length: 109
	}

	public int 专东丄丝东丈丝东下
	{
		 get { } //Length: 236
	}

	private List<不下东丂三丅专丑下> 丗业业业上丂丈丅丙
	{
		private get { } //Length: 116
	}

	public string 丗东丛丗不丁丆上万
	{
		 get { } //Length: 3272
	}

	public bool 丕且丑丅七上三丈东
	{
		 get { } //Length: 170
	}

	internal bool 丕且丟丗丘世丝一且
	{
		internal get { } //Length: 31
	}

	public 丑一丞丏丁万丁一丟 丕丙丒丕丂专丛丐不
	{
		 get { } //Length: 299
	}

	public private 丟丐丄丕不丐丏一丞 世七上丂七专丅丙下
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal int 世丟丂世专专丆万下
	{
		internal get { } //Length: 155
	}

	public List<GameCurrencyData> 丙丌丌不丞且不丁丒
	{
		 get { } //Length: 30
	}

	public private int 丙东业三丅七丈与东
	{
		 get { } //Length: 11
		private set { } //Length: 135
	}

	public int 业专丑丆丆丝上丐丄
	{
		 get { } //Length: 7
	}

	public override DateTime 丛专七丈一七业丅与
	{
		 get { } //Length: 109
	}

	private override bool 东一一上三丐丄丗与
	{
		private get { } //Length: 7
	}

	private override int 丝三丑与丘且下丕与
	{
		private get { } //Length: 282
	}

	public private List<丑一丞丏丁万丁一丟> 丝丌丌丐三上丒丙丑
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public string 丞七丙世专丑丛丙一
	{
		 get { } //Length: 643
	}

	internal 业丕丆三丁丏丒且丒(万与三不丐丑丗上丄 丅丐丝与一丌丛丑丒, GameEventData 业丑丞世丝丟丞丂丕, DateTime 丌丒丅丁七丅不不东, DateTime 业丒丕丗丅丏丛世丏) { }

	public override void Dispose() { }

	public void Remove() { }

	internal bool 一丂丌三上世万专七() { }

	public void 一丈万丑且丑与丝丏() { }

	[CompilerGenerated]
	private bool 一丌世专丞七丈丝丑(EventCurrency 丈不丝下丈与业丏丒) { }

	public bool 一不万且丗万丘七三() { }

	public string 一丐丅丗七三丐三专(int 七丕丐丛不万丄丐丄) { }

	public Nullable<TimeSpan> 一且丅丕丒丌下丛东() { }

	internal bool 丁丂丄丈丆丁世上三(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	[CompilerGenerated]
	private void 丁万一下业丘上一丑(丟丐丄丕不丐丏一丞 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private bool 丁与三丈上与丕丟与(丑一丞丏丁万丁一丟 丏丝业丗东下丁且七) { }

	public override DateTime 丁丐一世丒世丅丐丕() { }

	private void 丁且丞三丈专丕丕三(InappRememberedBonus 丆丕东丛万业丗业下) { }

	public bool 丁世丈三丁业丙万万() { }

	[CompilerGenerated]
	public void 丁丝与业丞丒丛上三(Action 丒丂丐丘丂三丅丐丕) { }

	public void 丁丞三万丅丟丐丆与(Nullable<Boolean> 不丝丝丒专丆丞业一 = null) { }

	[CompilerGenerated]
	private void 丂七丆丕丛丞且丘一(GameEventData 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丂丅丘一丐专丕丄三(List<丑一丞丏丁万丁一丟> 丒丂丐丘丂三丅丐丕) { }

	public void 丂不丝丆丂丙不三丘(List<GameEventItem> 世丟丞丝三丝丗丁丆, int 万上业丂丘下业丝专, bool 丏七七与专三丕丞业) { }

	private static int 丂丕东丅丈丗东丘丌(string 丘万丗丙丆丟丒丂万) { }

	public bool 丂丝不丕丐七世专丆(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, bool 丂丈丕丟丑丟丁丞东, bool 丅丁丅丞丁丒一丑丘, List<东业一专丅丗且丐丅> 丛丁下丗丅上丏七丑, out GameEventItem 丂丛且丒且丈上不东, out GameEventItemContainer 下专丒丛不丐丈丈丈) { }

	public void 七丆丈下丆上丛丌丈() { }

	private override bool 丄丐丙东丂丆丑下万() { }

	private override 丏丞丟上丁丟丛丈丘 丅丄丐丗丅上丕丙丒(丗丑丆东丑世不丆丛 三上丛东丙丟丐丐与) { }

	[CompilerGenerated]
	internal void 丅丕东丂且丕丗不不(string 丒丂丐丘丂三丅丐丕) { }

	public int 丆丁丅上万一丗不丐() { }

	private static void 丆三丂丁七丅专丌上(GameEventItemData 丂丛且丒且丈上不东, IReadOnlyDictionary<Int32, 七丗丛丁丗与三不万> 丁丄丁三丙三丄上东, HashSet<GameEventItemData> 与丐丅丌七丏东丒丟) { }

	private string 丆三万与一东世丟丆() { }

	private void 丆丌丝业东丈丂丟业(int 丒丂丐丘丂三丅丐丕) { }

	private override void 丆与丏丐丅东七上不(Action<万与三不丐丑丗上丄, 下与丆丆丞东世丌三> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丆丗丆丙丐与且丄丕(Action<GameEventType, 七丗丛丁丗与三不万> 丒丂丐丘丂三丅丐丕) { }

	public string 万不世丞世丌丘丈丕() { }

	public bool 万丗丘丞丆三丈丆七(GameEventItem 丂丛且丒且丈上不东, bool 丏七七与专三丕丞业, bool 业上丙上丙万与丑下 = true) { }

	private bool 万世丐丞万且丆一丘() { }

	internal bool 万世专丂丘万一丑丏(Nullable<Int64> 丝与东三丛丁上丄丁 = null) { }

	private override 万与三不丐丑丗上丄 万丝七东东丞丝与下() { }

	public Nullable<TimeSpan> 丈丁丂一丟丐丌且业() { }

	[CompilerGenerated]
	internal static void 丈丂三丘与丙且不不(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丈丈上专丗与丅上七(一丄与丒丐丌丆万丅 丅丆丏丄七丂丑世七) { }

	private List<GameEventItemContainer> 丈与丛东上丞世丆丆(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, int 丐丏丅丗七与丛丙丁) { }

	private override int 丈丑下丐丒丘一丑万() { }

	internal long 丈丞丙三丆丂丒丝丂() { }

	[CompilerGenerated]
	internal void 三万上世丁丟丕丞丏(Action<万与三不丐丑丗上丄, 下与丆丆丞东世丌三> 丒丂丐丘丂三丅丐丕) { }

	internal void 三丈下专丏七丆丁上(bool 丒丂丐丘丂三丅丐丕) { }

	internal static int 三丘丁丂下与万东丌(GameEventItemContainer 丒不丈业丐丅专丟下, GameEventItemContainer 丈与丞丟专丙丐丐丌) { }

	[CompilerGenerated]
	public string 三丙丆丂丑丐丈丕丑() { }

	[IteratorStateMachine(typeof(丕丕丟丂三丒不上不))]
	private IEnumerator 三丙不丄丁东世一且() { }

	[CompilerGenerated]
	internal static void 上与丏七丗丁丟丈丗(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public List<丑一丞丏丁万丁一丟> 上丒丑丝丁上丑世丗() { }

	internal static string 下万且丙一丐丘一下(int 一丒丅专三丅丝丄丙 = 1) { }

	private static void 下丌业专丕丏丂丑丑(GameEventItemData 丂丛且丒且丈上不东, 七丗丛丁丗与三不万 专丗丒三丟丏丐三七) { }

	private List<丈丛业一业与丅丘三> 下丐丑世丙丆丞丐丝() { }

	public void 丌丂丝三丁丆万丑且(GameEventData 业丑丞世丝丟丞丂丕, DateTime 丌丒丅丁七丅不不东, DateTime 业丒丕丗丅丏丛世丏) { }

	[CompilerGenerated]
	public List<丑一丞丏丁万丁一丟> 丌丏丈丝且专与丞专() { }

	internal void 丌丒丙丙丙丌下丐不(丐三一丁专且丂丁丗 万丂丐业万丂丙丅七) { }

	public int 丌丕业下丈丒丏专上() { }

	internal bool 丌丛丁与专丏三下七(Nullable<Int64> 丝与东三丛丁上丄丁 = null) { }

	public List<GameCurrencyData> 丌丝下丆下丙万丟专() { }

	[CompilerGenerated]
	public void 不丄丏丟三七丄丂丕(Action 丒丂丐丘丂三丅丐丕) { }

	public List<GameEventRewardData> 不丆丒丙丆丏丟丂丂() { }

	internal 丈业七丛丌丂丌东丛 不丈丞丟丗丘丘丘丐(bool 丏七七与专三丕丞业, int 万上业丂丘下业丝专) { }

	internal static void 不丌且丑下且业专万(string 丑上丝丗丘业丂丐丞) { }

	[CompilerGenerated]
	public static void 不与丞丝丛丏且丟丄(Action 丒丂丐丘丂三丅丐丕) { }

	public string 不专东丟丘丄丙一丆(int 一丒丅专三丅丝丄丙 = 1) { }

	public bool 与丅丞丅一丁丆丕丐() { }

	[CompilerGenerated]
	private void 与丌丂业丘丐丂丅下(List<丑一丞丏丁万丁一丟> 丒丂丐丘丂三丅丐丕) { }

	public string 与不丝一丆丂业与东() { }

	public bool 丏丂丐世且东上丅丈() { }

	internal static string 丏丄专丂不丄三丙丅(string 专且与下丁丟一丝业) { }

	private void 丏下与下一且丄上丁(int 丄三东丂丘丅丅丄一) { }

	private override 下与丆丆丞东世丌三 丏不丟不世七丞丛业() { }

	[CompilerGenerated]
	public void 丐丒丝丄丄且专丁丂(Action 丒丂丐丘丂三丅丐丕) { }

	private static void 丐丝业万丈丛丂丏丏(int 丑上丝丗丘业丂丐丞, bool 丁上丅丗丙丆丈下丑) { }

	[CompilerGenerated]
	internal static void 丐丞丟丁丟七丕不丐(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	public string 丐丟丑丐七丆世丆世() { }

	private override void 丑丄上业丌不丕丁业(Action<万与三不丐丑丗上丄, 下与丆丆丞东世丌三> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void 丑丕丈业专七且丈丒(Action 丒丂丐丘丂三丅丐丕) { }

	internal static string 丒丏丁丑丏一丏三一(string 丑上丝丗丘业丂丐丞) { }

	internal static int 丒丙业丈丙丅丈不丅(DroppedItemData 丒不丈业丐丅专丟下, DroppedItemData 丈与丞丟专丙丐丐丌) { }

	public void 专一丙丁丅丒专丅丐(丑一丞丏丁万丁一丟 丒丂丐丘丂三丅丐丕) { }

	internal bool 专丌业七丌丌专丁丕() { }

	internal static int 专与丞丙三丂与专丑(GameEventItem 丒不丈业丐丅专丟下, GameEventItem 丈与丞丟专丙丐丐丌) { }

	internal static int 专丟一丈丑三专丒丆(GameEventItemContainer 丒不丈业丐丅专丟下, GameEventItemContainer 丈与丞丟专丙丐丐丌) { }

	public 丑一丞丏丁万丁一丟 专丟业七丑丂上丁丞() { }

	[CompilerGenerated]
	public static void 丗丆丘丙丛世丄万丕(Action 丒丂丐丘丂三丅丐丕) { }

	private List<不下东丂三丅专丑下> 丗丗丟丟丁世东万丝() { }

	[CompilerGenerated]
	internal static void 丗业一丗丘上丗丝丐(Action<GameEventType, 七丗丛丁丗与三不万> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 且丂世丁业且丟丘七(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 且丄与三且世丐丏且(Action<万与三不丐丑丗上丄, 下与丆丆丞东世丌三> 丒丂丐丘丂三丅丐丕) { }

	internal static bool 且丒丞丐丘世丟丂丒(string 丘万丗丙丆丟丒丂万) { }

	internal static int 且丗上丙丂世不丗丁(GameEventItemData 丒不丈业丐丅专丟下, GameEventItemData 丈与丞丟专丙丐丐丌) { }

	internal void 且业七丅上专丒丟万(Nullable<Int32> 丈丟丅丟丐丐且且丏, Dictionary<String, Object> 东不丂丝专丒丆丄丙) { }

	[CompilerGenerated]
	public void 且丝七东丁且丌下丈(Action 丒丂丐丘丂三丅丐丕) { }

	internal bool 丕东丝丕七三丞丗丙() { }

	public 丑一丞丏丁万丁一丟 丕丞丒专丗丛丝世业() { }

	public string 世一丁丈丄且丂业丄() { }

	[CompilerGenerated]
	public GameEventData 世万业丈丘不业丗东() { }

	public GameEventType 世上丞七丆丘七丗万() { }

	public string 世下丝丄丁丞丑不下() { }

	public string 世丐七丘丙七与一丏() { }

	private static void 世丛丟丐三丅东七丞(GameEventItemData 丂丛且丒且丈上不东, string 丛东与丕丛丙东丂丕, ref List<丂专丏专专丈三丗世>& 丂丄丞业丁业专下丁, ref List<GameEventItemData>& 丁与丄下丌丛丄世丛, HashSet<GameEventItemData> 丞七七专万丅丞丟上) { }

	public List<丑一丞丏丁万丁一丟> 丘上且丛业专丒丞丈() { }

	private void 丘丌万丁丌丘丂丌且(丌丞丂丕丘丌万不丆 丅丆丏丄七丂丑世七) { }

	private void 丘丘丆且丆且不且三() { }

	private void 丘丘世不不丘且丑丝(丐三一丁专且丂丁丗 万丂丐业万丂丙丅七) { }

	public string 丙一东丑专万不下与() { }

	private Nullable<DateTime> 丙丆丂丂丙丛世丂丁(Nullable<Int64> 丝与东三丛丁上丄丁 = null) { }

	private override int 丙丈七丏丐专不世丈() { }

	internal void 业与丑不丗丄丁三丑(int 世丟下丝万丆丂且与) { }

	internal long 业东丝丄丝丙丟业世() { }

	public void 丛丈一专丌专上下世() { }

	[CompilerGenerated]
	public void 丛丗丘丁丈上丈专上(Action 丒丂丐丘丂三丅丐丕) { }

	public string 东丂丑丁丕丂丐上丞() { }

	internal GameEventRewardData 东丗不丐三丒丁丈丞(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万) { }

	internal void 东丙丟丌上业丟丛东() { }

	private static bool 东丝丛专丆丄且丌丙(int 丑上丝丗丘业丂丐丞) { }

	[CompilerGenerated]
	private void 丝丄不东丟丌丑一丙(Dictionary<String, Object> 丒丂丐丘丂三丅丐丕) { }

	public int 丝上与丌丅丈丘丞上() { }

	internal int 丝上丏丑丐丐丄丘万() { }

	private override List<丈丛业一业与丅丘三> 丝不七丕业不丕丗丟() { }

	private static bool 丝与丌丗东七三丌丒(GameEventChestData 业丑丞世丝丟丞丂丕) { }

	internal static string 丝丏一上丛丄且与丗(string 丑上丝丗丘业丂丐丞) { }

	private void 丝丏丈丏丂丛与丅三() { }

	private Nullable<DateTime> 丝丐一丄丑丆下丒业() { }

	public string 丝东万丗丝丌丙丈丝() { }

	public override bool 丝东下丆丄丕丕丏万() { }

	public override DateTime 丞丟丗东丈丟上且丕() { }

	[CompilerGenerated]
	public 丟丐丄丕不丐丏一丞 丟丄万丁丟丈丕丄丛() { }

	public int 丟丈三与丈上七三丅(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万) { }

	private void 丟三丌丏三丙丅丁世() { }

	[CompilerGenerated]
	internal Dictionary<String, Object> 丟丐丑下与丟万三丙() { }

	internal bool 丟且丐丏丂不丈丑三(DateTime 世专丁丁丕下丟丐丆) { }

}
