namespace PGCompany.GameModeEvents;

internal class 丟上上下丆下业丏丄
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<上丐东丑三上丞一丐, bool> <>9__25_0; //Field offset: 0x8
		public static Func<上丐东丑三上丞一丐, bool> <>9__33_0; //Field offset: 0x10
		public static Func<object, int> <>9__41_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 一业专业丄丝丞丅且(object e) { }

		internal bool 上一丌丗东丈业丟丕(上丐东丑三上丞一丐 e) { }

		internal bool 丞丞丝世丑下丄丟丆(上丐东丑三上丞一丐 e) { }

	}

	internal class GMEEventPlayerState
	{
		[SerializeField]
		internal int EventId; //Field offset: 0x10
		[SerializeField]
		internal bool Completed; //Field offset: 0x14
		[SerializeField]
		internal List<string> GettedRewards; //Field offset: 0x18
		[SerializeField]
		internal int GettedTime; //Field offset: 0x20

		internal GMEEventPlayerState() { }

		internal GMEEventPlayerState(GMEEventPlayerState 丝丆丅丞万丌丂世丗) { }

		internal void 且丌丙丌丝丁三下丌(GMEEventPlayerState 丝丆丅丞万丌丂世丗) { }

	}

	internal class GMEPlayerState : ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<int> _keys; //Field offset: 0x10
		[SerializeField]
		private List<GMEEventPlayerState> _values; //Field offset: 0x18
		[CompilerGenerated]
		private Dictionary<int, GMEEventPlayerState> <EventsState>k__BackingField; //Field offset: 0x20

		internal Dictionary<int, GMEEventPlayerState> EventsState
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		internal GMEPlayerState() { }

		[CompilerGenerated]
		internal Dictionary<int, GMEEventPlayerState> get_EventsState() { }

		public void OnAfterDeserialize() { }

		public void OnBeforeSerialize() { }

		[CompilerGenerated]
		private void set_EventsState(Dictionary<int, GMEEventPlayerState> 丁丗世下七丒丑丏丒) { }

		internal void 一丘丘丝丛丌七世一(int 丆丆专专万专不且丝, GMEEventPlayerState 丘一专丞丝丂七不丘) { }

	}

	internal class GMERewardConditionProgressContainer
	{
		[SerializeField]
		public List<GMERewardSavedConditions> ConditionsContainer; //Field offset: 0x10

		public GMERewardConditionProgressContainer() { }

	}

	internal class GMERewardSavedConditions
	{
		[SerializeField]
		public string ConditionId; //Field offset: 0x10
		[SerializeField]
		public GMERewardConditionProgress Progress; //Field offset: 0x18

		internal GMERewardSavedConditions() { }

		internal GMERewardSavedConditions(GMERewardSavedConditions 不丑丅不世丐丏丟丞) { }

		internal bool 丂世业东七一业丟业(GMERewardSavedConditions 不丑丅不世丐丏丟丞) { }

		internal void 丕丘七不丏业丘丕世(GMERewardSavedConditions 不丑丅不世丐丏丟丞) { }

	}

	internal class SavedParamsContainer
	{
		[SerializeField]
		internal List<int> EventsIds; //Field offset: 0x10

		public SavedParamsContainer() { }

	}

	[CompilerGenerated]
	private sealed class 七业丈万丕丑丙丞丄
	{
		public int id; //Field offset: 0x10

		public 七业丈万丕丑丙丞丄() { }

		internal bool 丘丏丗丞丆东丝东丆(上丐东丑三上丞一丐 x) { }

	}

	[CompilerGenerated]
	private sealed class 丅不丄丅丌丈丞丌东
	{
		public 三丌业丏专七丘三丕 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 丅不丄丅丌丈丞丌东() { }

		internal bool 丂丄一不业丟丌业丕(上丐东丑三上丞一丐 e) { }

		internal bool 三业丌丗丆丕三万丒(上丐东丑三上丞一丐 e) { }

	}

	[CompilerGenerated]
	private sealed class 三丄上丄丈世丟丟丝
	{
		public string rawData; //Field offset: 0x10

		public 三丄上丄丈世丟丟丝() { }

		internal object 与丑世丐三丗业丕丒() { }

	}

	[CompilerGenerated]
	private sealed class 三丘丞丁丅业丁与丂
	{
		public int id; //Field offset: 0x10

		public 三丘丞丁丅业丁与丂() { }

		internal bool 丏一专专丅丞丌丟与(上丐东丑三上丞一丐 e) { }

	}

	[CompilerGenerated]
	private sealed class 下丒丒三丐万上与七
	{
		public int eventId; //Field offset: 0x10

		public 下丒丒三丐万上与七() { }

		internal bool 万丛东且专专与业丏(GMERewardSavedConditions c) { }

	}

	[CompilerGenerated]
	private sealed class 丑丑丟丌丈且丕业一
	{
		public 三丌业丏专七丘三丕 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 丑丑丟丌丈且丕业一() { }

		internal bool 丈丑丏下三世丘丑丁(上丐东丑三上丞一丐 e) { }

		internal bool 丌丈丑下一丗业丞专(上丐东丑三上丞一丐 e) { }

	}

	[CompilerGenerated]
	private sealed class 丒专丝丁下丏丂丄丛
	{
		public bool imgUpdated; //Field offset: 0x10

		public 丒专丝丁下丏丂丄丛() { }

		internal void 丞万丆丆不专不一丌() { }

	}

	[CompilerGenerated]
	private sealed class 丕三丞丛丘丑世丒下
	{
		public string map; //Field offset: 0x10

		public 丕三丞丛丘丑世丒下() { }

		internal bool 东丁丅丟丂丘丑不丌(上丐东丑三上丞一丐 e) { }

	}

	[CompilerGenerated]
	private sealed class 丕丝上丁上丞丘丙丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丟上上下丆下业丏丄 <>4__this; //Field offset: 0x20
		public ConfigId configId; //Field offset: 0x28
		private 三丄上丄丈世丟丟丝 <>8__1; //Field offset: 0x30
		private 丒专丝丁下丏丂丄丛 <>8__2; //Field offset: 0x38
		private int <version>5__2; //Field offset: 0x40
		private Task<object> <parse>5__3; //Field offset: 0x48
		private Nullable<DateTime> <currentTime>5__4; //Field offset: 0x50
		private List<object> <rootEvents>5__5; //Field offset: 0x60
		private int <i>5__6; //Field offset: 0x68
		private Enumerator<int, Dictionary<string, Dictionary<string, object>>> <>7__wrap6; //Field offset: 0x70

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
		public 丕丝上丁上丞丘丙丘(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[CompilerGenerated]
	private sealed class 丘丅丁丗世丘一专丅
	{
		public int id; //Field offset: 0x10

		public 丘丅丁丗世丘一专丅() { }

		internal bool 丂丐丝丞东丟丘与丒(上丐东丑三上丞一丐 e) { }

	}

	[CompilerGenerated]
	private sealed class 丙丄丗丈丕上丂丏丛
	{
		public 三丌业丏专七丘三丕 mode; //Field offset: 0x10
		public string map; //Field offset: 0x18

		public 丙丄丗丈丕上丂丏丛() { }

		internal bool 七丒东与丏一丄万世(上丐东丑三上丞一丐 e) { }

		internal bool 世丕丞与且丟与丏丌(上丐东丑三上丞一丐 e) { }

	}

	internal const string 一丄丒丑万丈丆丘丁; //Field offset: 0x0
	internal const string 业丕专丐丈丁丐丄丐; //Field offset: 0x0
	internal const string 与丗世丆世业上一东; //Field offset: 0x0
	internal static readonly HashSet<string> 上丄丘丒世万丝世丂; //Field offset: 0x0
	private const string 丕丞丌丑丒业丆丌丕; //Field offset: 0x0
	private static 丟上上下丆下业丏丄 丙丞三东丐丈下丛丝; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丈丝丛丌丁丈三上丌; //Field offset: 0x10
	[CompilerGenerated]
	private static bool <丒丝下丑丙七不专与>k__BackingField; //Field offset: 0x18
	private Coroutine 与丝丅丕三丁丄丒丑; //Field offset: 0x10
	private Dictionary<int, Dictionary<string, Dictionary<string, object>>> 七七丏丐丙丘丘业且; //Field offset: 0x18
	private List<上丐东丑三上丞一丐> 不丐与一丐丟丅不丆; //Field offset: 0x20
	private readonly Dictionary<ConfigId, int> 丈丞丑丟与世东丌不; //Field offset: 0x28
	private 上丐东丑三上丞一丐 丂丕下三业丅丕丌丌; //Field offset: 0x30
	private 万万丕专一丅丈七丂<GMERewardConditionProgressContainer> 丟丅丙丙丝丗东三丗; //Field offset: 0x38
	private 万万丕专一丅丈七丂<GMEPlayerState> 丆丈丟丄七丄与丟下; //Field offset: 0x40
	private 万万丕专一丅丈七丂<SavedParamsContainer> 一业丛一丏丒丟丟丗; //Field offset: 0x48

	internal static event Action 丈丝丛丌丁丈三上丌
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	internal 上丐东丑三上丞一丐 一丝丙世丐丂世丁丂
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	internal List<上丐东丑三上丞一丐> 丌丒丌丞世业世且丐
	{
		 get { } //Length: 5
	}

	internal static bool 丏丝丄丌丌丕丟丞一
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	internal IEnumerable<上丐东丑三上丞一丐> 丕丌丌丂丙与专丒丅
	{
		 get { } //Length: 300
	}

	internal static 丟上上下丆下业丏丄 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 177
	}

	private static 丟上上下丆下业丏丄() { }

	private 丟上上下丆下业丏丄() { }

	internal List<上丐东丑三上丞一丐> 一东丆与丞世业且丁() { }

	internal List<上丐东丑三上丞一丐> 丁三丆丞不丄世丅丞() { }

	internal IEnumerable<上丐东丑三上丞一丐> 丁丕下东业下七丟业(三丌业丏专七丘三丕 万上专东丝上下丐丆, string 丟丅丞丅业万丞万一 = null) { }

	internal T 丂丄丏世丘丈丁丝丄(int 丏不万丌万丄丁世万, string 且丗丘丟世丅丘丘业, string 丑丟专丏不且丁丏丆 = null) { }

	private void 丂丝丐丏丆丏与东东(上丐东丑三上丞一丐 丌不丐丅万万丆丐三, bool 丗丗七丕万丗丄丞丂) { }

	internal void 七不丟上丗丄丝丘专(string 丘东万丛三丁丗与丑, GMERewardConditionProgress 且且不丅丅丒丛世丙) { }

	[CompilerGenerated]
	internal static bool 七丏东且丟业丛三七() { }

	private int 七丕丅丅三与一丐丆(上丐东丑三上丞一丐 丈丘专丁丒万丄丒丝, 上丐东丑三上丞一丐 专丝丌不丞丁丕上丂) { }

	internal 上丐东丑三上丞一丐 七丞丑丆一丕业丝丐() { }

	internal IEnumerable<上丐东丑三上丞一丐> 丄与丄丄丌丅上丄丑(string 丟丅丞丅业万丞万一 = null) { }

	internal List<GMERewardSavedConditions> 丅丙丆下且丆世上三() { }

	internal List<GMERewardSavedConditions> 丆三丅上丕万丕且业() { }

	internal bool 丆世上丁三一七丟与(string 万丕三业丞丛丟丟丟, int 丏不万丌万丄丁世万, bool 丝七丗丟万且丛丛一 = true) { }

	private void 丆东丝不丙丈丕丅与() { }

	internal List<int> 丈丄丒丞丐专丄与丛() { }

	public void 丈三丝不丑万丘专业() { }

	internal bool 三丁三丐丁丛丐丗丞() { }

	internal 上丐东丑三上丞一丐 上丕专上丗丗丆丂万(int 不丟丏丑丆丄丝丛丑) { }

	private List<string> 下丒专丙丐与丈丕丘() { }

	internal void 下东三丞丅三丙七丅(int 丏不万丌万丄丁世万) { }

	[CompilerGenerated]
	private static void 丌丘七丟上丝丐与三(bool 丁丗世下七丒丑丏丒) { }

	internal static void 丌东一丁一下丒业丅(Dictionary<string, object> 丞丂丝丂丕丝丙丛丅, Nullable<不丌不万丈一东丞丁> 专丂丞丒三下东丂上, int 丏不万丌万丄丁世万, ref List<三业丈一丗七且丙丛> 下丘世丝丝丄且丁丁, ref List<不丕丄丄下丘万七丗> 丒丗丑业丝丈丅下丏) { }

	[IteratorStateMachine(typeof(丕丝上丁上丞丘丙丘))]
	private IEnumerator 与丁丆万丗丅丒丛专(ConfigId 丂丈丄不丘丅不丏东) { }

	internal bool 与丗丆丂下世丒丈丞(上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞) { }

	internal static 丟上上下丆下业丏丄 与丟丏丏丌丛丟专丝() { }

	internal GMEPlayerState 丏业下万丏丐世丒丒() { }

	internal 上丐东丑三上丞一丐 丐万丄丘丙不丂丕丟(int 不丟丏丑丆丄丝丛丑) { }

	private GMERewardConditionProgress 丐不丟丐丅丝丛丌丙(int 丏不万丌万丄丁世万) { }

	[CompilerGenerated]
	private bool 丒上丏丌丕东丂丂七(int 不丟丏丑丆丄丝丛丑) { }

	private void 且丌七丂下丒三下丈(ConfigId 丂丈丄不丘丅不丏东) { }

	internal void 且业专丙丅丘世丞丆(上丐东丑三上丞一丐 丁丗世下七丒丑丏丒) { }

	internal List<上丐东丑三上丞一丐> 丕丁上丄专下丝丟丕() { }

	internal 上丐东丑三上丞一丐 丕丆世丘丛丙丟东丙() { }

	private void 丘一且下一丘丐丛丁() { }

	private static 万丈丘丕三东丐世东 丘上丕且丄丄丆专东(string 三丄万丑丘丘丕丘丟, string 丁世七丏七与丙丑不) { }

	internal bool 丙七东丛丞世丂丄丕(三丌业丏专七丘三丕 万上专东丝上下丐丆, string 丟丅丞丅业万丞万一 = null) { }

	internal 上丐东丑三上丞一丐 业丆丂丘上丟丆丙丛(string 丂一丈七丈丂且丂丑) { }

	private void 业世丅下丙丗业丈专(object 丄世下七丄丏丟下丗, 丌专丂丟东丘丛丞丒 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	internal static void 东下业丙丂三丞丕三(Action 丁丗世下七丒丑丏丒) { }

	internal IEnumerable<上丐东丑三上丞一丐> 丝丁万三三且丏东丑() { }

	internal IEnumerable<上丐东丑三上丞一丐> 丝万三世下且丞世一(三丌业丏专七丘三丕 万上专东丝上下丐丆, string 丟丅丞丅业万丞万一 = null) { }

	[CompilerGenerated]
	internal static void 丝丛丁丛丗不万丅丑(Action 丁丗世下七丒丑丏丒) { }

	internal IEnumerable<上丐东丑三上丞一丐> 丞丝一丙丌丌世一丝() { }

}
