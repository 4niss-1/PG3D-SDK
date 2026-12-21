namespace PGCompany.GameModeEvents;

internal class 业专与业不七上丄丈
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<一且下丅丙丂一丒丕, Boolean> <>9__25_0; //Field offset: 0x8
		public static Func<一且下丅丙丂一丒丕, Boolean> <>9__33_0; //Field offset: 0x10
		public static Func<Object, Int32> <>9__41_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丄下上丛东七世丅丐(一且下丅丙丂一丒丕 e) { }

		internal bool 且三丑世业丛丛丄一(一且下丅丙丂一丒丕 e) { }

		internal int 丟丛丅丘丙丞丗且丕(object e) { }

	}

	public class GMEEventPlayerState
	{
		[SerializeField]
		internal int EventId; //Field offset: 0x10
		[SerializeField]
		internal bool Completed; //Field offset: 0x14
		[SerializeField]
		internal List<String> GettedRewards; //Field offset: 0x18
		[SerializeField]
		internal int GettedTime; //Field offset: 0x20

		internal GMEEventPlayerState() { }

		internal GMEEventPlayerState(GMEEventPlayerState 丕丅丆丘东丘万丙丑) { }

		internal void 丂丑专丝丕丏丈业三(GMEEventPlayerState 丕丅丆丘东丘万丙丑) { }

	}

	public class GMEPlayerState : ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<Int32> _keys; //Field offset: 0x10
		[SerializeField]
		private List<GMEEventPlayerState> _values; //Field offset: 0x18
		[CompilerGenerated]
		private Dictionary<Int32, GMEEventPlayerState> <EventsState>k__BackingField; //Field offset: 0x20

		internal Dictionary<Int32, GMEEventPlayerState> EventsState
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		internal GMEPlayerState() { }

		[CompilerGenerated]
		internal Dictionary<Int32, GMEEventPlayerState> get_EventsState() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		[CompilerGenerated]
		private void set_EventsState(Dictionary<Int32, GMEEventPlayerState> 丒丂丐丘丂三丅丐丕) { }

		internal void 丟上一丗下丐业下丑(int 丙丅丂丂丆丛一丁丏, GMEEventPlayerState 三上上丁丈与丆丑丅) { }

	}

	public class GMERewardConditionProgressContainer
	{
		[SerializeField]
		public List<GMERewardSavedConditions> ConditionsContainer; //Field offset: 0x10

		public GMERewardConditionProgressContainer() { }

	}

	public class GMERewardSavedConditions
	{
		[SerializeField]
		public string ConditionId; //Field offset: 0x10
		[SerializeField]
		public GMERewardConditionProgress Progress; //Field offset: 0x18

		internal GMERewardSavedConditions() { }

		internal GMERewardSavedConditions(GMERewardSavedConditions 丞丗上东丈丈丅丛丌) { }

		internal bool 丕丕丌丄丕专丄不丞(GMERewardSavedConditions 丞丗上东丈丈丅丛丌) { }

		internal void 东丅丅万丅世丞丛丗(GMERewardSavedConditions 丞丗上东丈丈丅丛丌) { }

	}

	public class SavedParamsContainer
	{
		[SerializeField]
		internal List<Int32> EventsIds; //Field offset: 0x10

		public SavedParamsContainer() { }

	}

	[CompilerGenerated]
	private sealed class 一万丅丙丞三一丐丄
	{
		public 丅丐不丈丐下丒丝丈 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 一万丅丙丞三一丐丄() { }

		internal bool 丅世上世丟七丙与丗(一且下丅丙丂一丒丕 e) { }

		internal bool 专东丐上丙丒万丗七(一且下丅丙丂一丒丕 e) { }

	}

	[CompilerGenerated]
	private sealed class 丂丁专丌丈上丐丛丟
	{
		public 丅丐不丈丐下丒丝丈 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 丂丁专丌丈上丐丛丟() { }

		internal bool 上丒丌丙丁丙上丘七(一且下丅丙丂一丒丕 e) { }

		internal bool 丒丆世丘与专丟上丈(一且下丅丙丂一丒丕 e) { }

	}

	[CompilerGenerated]
	private sealed class 上丟上七丌七丗丆丌
	{
		public int eventId; //Field offset: 0x10

		public 上丟上七丌七丗丆丌() { }

		internal bool 丛丂丟丛三丏且丈丆(GMERewardSavedConditions c) { }

	}

	[CompilerGenerated]
	private sealed class 下丄丁万世丅丞丑七
	{
		public int id; //Field offset: 0x10

		public 下丄丁万世丅丞丑七() { }

		internal bool 丗世丌业一丗与一下(一且下丅丙丂一丒丕 x) { }

	}

	[CompilerGenerated]
	private sealed class 下丐业万专丁丝与丙
	{
		public string map; //Field offset: 0x10

		public 下丐业万专丁丝与丙() { }

		internal bool 丌丁丟专丛与丕丞东(一且下丅丙丂一丒丕 e) { }

	}

	[CompilerGenerated]
	private sealed class 丏丘世一东丄且丌丟
	{
		public 丅丐不丈丐下丒丝丈 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 丏丘世一东丄且丌丟() { }

		internal bool 丑丕一不不万七丁丛(一且下丅丙丂一丒丕 e) { }

		internal bool 丘丗丛七丅丕丟丅上(一且下丅丙丂一丒丕 e) { }

	}

	[CompilerGenerated]
	private sealed class 丒且丕丈且三万丙丏
	{
		public int id; //Field offset: 0x10

		public 丒且丕丈且三万丙丏() { }

		internal bool 世丟一且业三下丏丄(一且下丅丙丂一丒丕 e) { }

	}

	[CompilerGenerated]
	private sealed class 丒业七丙丙一丙丟丁
	{
		public int id; //Field offset: 0x10

		public 丒业七丙丙一丙丟丁() { }

		internal bool 丛丆丒一丘万丙与丑(一且下丅丙丂一丒丕 e) { }

	}

	[CompilerGenerated]
	private sealed class 丘东上丄丘丄丆丞丐
	{
		public string rawData; //Field offset: 0x10

		public 丘东上丄丘丄丆丞丐() { }

		internal object 业丏丌丛丕丘丆业丌() { }

	}

	[CompilerGenerated]
	private sealed class 业丁一丞一专丁与不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 业专与业不七上丄丈 <>4__this; //Field offset: 0x20
		public ConfigId configId; //Field offset: 0x28
		private 丘东上丄丘丄丆丞丐 <>8__1; //Field offset: 0x30
		private 丟丌业丑丘一一丂三 <>8__2; //Field offset: 0x38
		private int <version>5__2; //Field offset: 0x40
		private Task<Object> <parse>5__3; //Field offset: 0x48
		private Nullable<DateTime> <currentTime>5__4; //Field offset: 0x50
		private List<Object> <rootEvents>5__5; //Field offset: 0x60
		private int <i>5__6; //Field offset: 0x68
		private Enumerator<Int32, Dictionary<String, Dictionary`2<String, Object>>> <>7__wrap6; //Field offset: 0x70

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
		public 业丁一丞一专丁与不(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[CompilerGenerated]
	private sealed class 丟丌业丑丘一一丂三
	{
		public bool imgUpdated; //Field offset: 0x10

		public 丟丌业丑丘一一丂三() { }

		internal void 一丈丑且丘丄丙世东() { }

	}

	internal const string 丈丞上丐与丌且世丛; //Field offset: 0x0
	internal const string 丒世丆丑丌丄一丁七; //Field offset: 0x0
	internal const string 万丐丛丌丟下丂业丒; //Field offset: 0x0
	internal static readonly HashSet<String> 丌世丌丏业与三丘上; //Field offset: 0x0
	private const string 丆丘上万丅三与专上; //Field offset: 0x0
	private static 业专与业不七上丄丈 丏世丑丌且丂业丒世; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丛丛丗丛丟丕丝上丙; //Field offset: 0x10
	[CompilerGenerated]
	private static bool <七万上丝丕丝丁丑专>k__BackingField; //Field offset: 0x18
	private Coroutine 与专丕七一丗丙专东; //Field offset: 0x10
	private Dictionary<Int32, Dictionary`2<String, Dictionary`2<String, Object>>> 东丕丐七上业不丌上; //Field offset: 0x18
	private List<一且下丅丙丂一丒丕> 世丐丒丛丑丛七丂丐; //Field offset: 0x20
	private readonly Dictionary<ConfigId, Int32> 丄丙丞丐丗丟丂下丈; //Field offset: 0x28
	private 一且下丅丙丂一丒丕 七丝丒七业丕丝丄丞; //Field offset: 0x30
	private 上丞丄丗专丄不丂七<GMERewardConditionProgressContainer> 丘丙丛上丆与丒丌世; //Field offset: 0x38
	private 上丞丄丗专丄不丂七<GMEPlayerState> 丂世丈万世丝丘一丑; //Field offset: 0x40
	private 上丞丄丗专丄不丂七<SavedParamsContainer> 下一丐丕东丄丁万丐; //Field offset: 0x48

	internal static event Action 丛丛丗丛丟丕丝上丙
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal IEnumerable<一且下丅丙丂一丒丕> 一丒业丙三不不不丞
	{
		internal get { } //Length: 300
	}

	internal 一且下丅丙丂一丒丕 丁丁丌丕七三丌业丝
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	internal static bool 七丞丈丌丟丒丅一丛
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	internal static 业专与业不七上丄丈 下专专丆丞下东丂万
	{
		internal get { } //Length: 177
	}

	internal List<一且下丅丙丂一丒丕> 丗丛丆七丗上丟丕丐
	{
		internal get { } //Length: 5
	}

	private static 业专与业不七上丄丈() { }

	private 业专与业不七上丄丈() { }

	internal 一且下丅丙丂一丒丕 七丁丕世丅且丞万三() { }

	internal 一且下丅丙丂一丒丕 丅下丁丆丘丘丞与业(string 丂丛且丒且丈上不东) { }

	internal bool 万丁七万丏丂业东丏(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东, string 业上业一丝不丞万且 = null) { }

	private void 万不丅专丏丂丝丞专(object 丈丌与东不丁丌丏东, 不丄丟丐丙丘丈丕丟 世与丄不丕上世丄丆) { }

	internal IEnumerable<一且下丅丙丂一丒丕> 万丑丏不丙不三丒丟(string 业上业一丝不丞万且 = null) { }

	internal List<Int32> 丈丁丕与丅丞万丒丑() { }

	private void 上且丛丘万与丕丌丅(ConfigId 丅丈丘上一上丄万上) { }

	private List<String> 下丝丞一丞丑丅上丑() { }

	internal List<一且下丅丙丂一丒丕> 丌万东丗不丑不不丌() { }

	internal bool 丌世丅丘丌丈上丘丈() { }

	private int 与丈世不丑丘七丒丂(一且下丅丙丂一丒丕 且三业与丅一丐丒丝, 一且下丅丙丂一丒丕 丞丘丞丒丅三三丞丅) { }

	internal IEnumerable<一且下丅丙丂一丒丕> 与东专世丌丐三丂丂(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东, string 业上业一丝不丞万且 = null) { }

	internal List<一且下丅丙丂一丒丕> 丐专专专三丑世丛业() { }

	internal List<GMERewardSavedConditions> 丐专丟丝丏丑丌不丟() { }

	internal IEnumerable<一且下丅丙丂一丒丕> 丐业与下与丞丁丑下(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东, string 业上业一丝不丞万且 = null) { }

	internal void 丑上三丕丐业与万下(一且下丅丙丂一丒丕 丒丂丐丘丂三丅丐丕) { }

	private void 丑丑丁七万东与上丅() { }

	[CompilerGenerated]
	private bool 丒丘专东丙万一上丞(int 丅丐丝与一丌丛丑丒) { }

	internal static 业专与业不七上丄丈 专丅丈丅丗七一丕丛() { }

	[CompilerGenerated]
	private static void 专上业七丈丑丝丙丁(bool 丒丂丐丘丂三丅丐丕) { }

	private static 丈丝且丅与上丙丄下 专丕丗世万丒丗丒丄(string 丕丑丄东丒丅丛丞丝, string 丝丈万丕丌专专丆丂) { }

	private GMERewardConditionProgress 丗七下业丝世上丟丛(int 丑上丝丗丘业丂丐丞) { }

	[CompilerGenerated]
	internal static void 且万丟丝下丟且丕丏(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static bool 且丙业丗下一七万丛() { }

	[IteratorStateMachine(typeof(业丁一丞一专丁与不))]
	private IEnumerator 且业丈丌丐丙丟丛不(ConfigId 丅丈丘上一上丄万上) { }

	[CompilerGenerated]
	internal static void 丕世丑丁上专与丈丗(Action 丒丂丐丘丂三丅丐丕) { }

	internal List<一且下丅丙丂一丒丕> 世丏丆丁不东丘丟丅() { }

	private void 世业丐丏丞东丈东丌() { }

	internal T 丘丄丟丁丅丈丝丅世(int 丑上丝丗丘业丂丐丞, string 丂不万丛不且七且一, string 专丟业万丟七丒丌丑 = null) { }

	internal bool 丙丁丐丛丛三业三丙(string 且丑一丆丁丆丁丂丏, int 丑上丝丗丘业丂丐丞, bool 七丌丂丒丗丝丞丗丗 = true) { }

	private void 丙且丌丌丕丐丄与一(一且下丅丙丂一丒丕 丐七丌丕丟丅上七丁, bool 世丙丑丆丅丌万丟下) { }

	internal void 丙世丞七且丞丄且丒(string 丂丂丕丞一丟下丛三, GMERewardConditionProgress 丛三与丟七丙丘丘丕) { }

	internal 一且下丅丙丂一丒丕 业上丝丟丞丞业丟上(int 丅丐丝与一丌丛丑丒) { }

	internal IEnumerable<一且下丅丙丂一丒丕> 业上丞丅下丗丟一丑() { }

	internal 一且下丅丙丂一丒丕 业东丞一一丗丒一丛() { }

	internal void 业丞丟丌丗丂七丆丞(int 丑上丝丗丘业丂丐丞) { }

	internal bool 东丐丒丗专丟丅与一(一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞) { }

	internal static void 东丕七丅七与丙丅丕(Dictionary<String, Object> 丞丈三丒丒上且不丟, Nullable<丌丟丏丏丑丈丙丞专> 上丏七三丗世丗与丐, int 丑上丝丗丘业丂丐丞, ref List<丏七丞丛下丘丏东丙>& 丂丅丞一与丆丏丏七, ref List<与丛丐东下丗丌东丆>& 丞一三且丘世东不丄) { }

	internal 一且下丅丙丂一丒丕 丝丛丄丗丞丕丑世丞(int 丅丐丝与一丌丛丑丒) { }

	internal List<GMERewardSavedConditions> 丞丈丄丅丑七丙且丙() { }

	public void 丞东丞丁世丕丂丞专() { }

	internal GMEPlayerState 丟下丛丞丈丕万一丘() { }

	internal IEnumerable<一且下丅丙丂一丒丕> 丟与丝丈丙不丏丏丕() { }

}
