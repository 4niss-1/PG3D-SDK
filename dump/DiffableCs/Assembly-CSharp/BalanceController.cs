//Type is in global namespace

public sealed class BalanceController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, 专丂世丛东下丐东业>, Boolean> <>9__9_0; //Field offset: 0x8
		public static Func<Int32, FilterMaps> <>9__43_0; //Field offset: 0x10
		public static Func<Int32, FilterMaps> <>9__227_0; //Field offset: 0x18
		public static Func<丆丟丏且丘下三万丞, Int32> <>9__520_0; //Field offset: 0x20
		public static Func<丆丟丏且丘下三万丞, Int32> <>9__520_1; //Field offset: 0x28
		public static Func<Object, String> <>9__528_0; //Field offset: 0x30
		public static Func<Object, String> <>9__529_0; //Field offset: 0x38
		public static Func<Dictionary`2<String, Object>, Object> <>9__559_0; //Field offset: 0x40
		public static Func<String, Boolean> <>9__559_1; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal object 丂丑丕丏丄丘丛且丙(Dictionary<String, Object> b) { }

		internal string 七丁丒丂上下不丅丙(object o) { }

		internal bool 丅三七下丞业与丈丛(string s) { }

		internal FilterMaps 丌业丈东丁丗丆业三(int x) { }

		internal FilterMaps 丒丂专丐丁丂丟丅万(int x) { }

		internal string 专世万丄专下丕丝丘(object o) { }

		internal int 且三三丟专不丕丏丝(丆丟丏且丘下三万丞 x) { }

		internal bool 丙丟丂丕丕丗丑丛丌(KeyValuePair<String, 专丂世丛东下丐东业> x) { }

		internal int 丞丏上业丑丌七丅丑(丆丟丏且丘下三万丞 x) { }

	}

	internal class GroupedActionData
	{
		[SerializeField]
		public int startIndex; //Field offset: 0x10
		[SerializeField]
		public int currentIndex; //Field offset: 0x14
		[SerializeField]
		public int boughtCount; //Field offset: 0x18
		[SerializeField]
		public List<String> cohorts; //Field offset: 0x20

		public GroupedActionData() { }

		public virtual string ToString() { }

	}

	internal class SavedBonusesContentData : ISerializationCallbackReceiver
	{
		internal class ValueObject
		{
			[SerializeField]
			public List<String> Ids; //Field offset: 0x10

			public ValueObject() { }

		}

		public Dictionary<String, ValueObject> Bonuses; //Field offset: 0x10
		[SerializeField]
		private List<String> _keys; //Field offset: 0x18
		[SerializeField]
		private List<ValueObject> _values; //Field offset: 0x20

		public SavedBonusesContentData() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

	}

	internal class ViewedBonusesDataObject
	{
		[SerializeField]
		public List<String> Collection; //Field offset: 0x10

		public ViewedBonusesDataObject() { }

	}

	public enum 七一丟丈丏三丑丆与 : int
	{
		None = 0,
		Gatcha = 1,
		Set = 2,
		Weapon = 3,
		BR = 4,
	}

	private sealed class 丄丅一丆丄不丐丁七 : IEqualityComparer<七一丟丈丏三丑丆与>
	{

		public 丄丅一丆丄不丐丁七() { }

		public override bool Equals(七一丟丈丏三丑丆与 丘丛三丛丁上丂丁丅, 七一丟丈丏三丑丆与 丘丁三且丙丂丌世丄) { }

		public override int GetHashCode(七一丟丈丏三丑丆与 丐世一丞专丆丑专丈) { }

	}

	[CompilerGenerated]
	private sealed class 丈丐丟丐一丌专一上 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public BalanceController <>4__this; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x30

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
		public 丈丐丟丐一丌专一上(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 上丐世丞丘丄不丆且
	{
		public KeyValuePair<String, Dictionary`2<String, Object>> kv; //Field offset: 0x10

		public 上丐世丞丘丄不丆且() { }

		internal bool 上三丝丐世丐丝下不(Dictionary<String, Object> b) { }

	}

	private class 下与万丘丂七丑上丒
	{
		internal 丆一一丐丒丙丞丂丕 丟丄丒万专丙且丄丙; //Field offset: 0x10
		internal 丆一一丐丒丙丞丂丕 丁丝专东丗一丈七三; //Field offset: 0x1C
		internal 丅丂丈丄丆丟专丟万 丕丟与丞下不一专丟; //Field offset: 0x28
		internal 丅丂丈丄丆丟专丟万 丅东丆丐丆七丛丂专; //Field offset: 0x30
		internal 丆一一丐丒丙丞丂丕 丒丗丐丁丝丛丁丁丝; //Field offset: 0x38
		internal 丆一一丐丒丙丞丂丕 万丐丙丝下丛丁丛业; //Field offset: 0x44
		internal List<丅丂丈丄丆丟专丟万> 上丒丐专东丐丏七丑; //Field offset: 0x50
		internal List<丅丂丈丄丆丟专丟万> 丐丄丏丒丁且丕丘丏; //Field offset: 0x58
		internal List<丘东丏不丟七丌一一> 三丑专东丏丛丗丙丑; //Field offset: 0x60

		public 下与万丘丂七丑上丒() { }

	}

	public enum 不丁与丙下上丒丆一 : int
	{
		Embedded = 0,
		Server = 1,
		Fallback = 2,
	}

	private class 专丂世丛东下丐东业
	{
		[CompilerGenerated]
		private string <上万丈丛丅丞丑丑专>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private ItemRarity <丑下丛丐世丐丝丗丌>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private 丅丂丈丄丆丟专丟万 <丛万丗业业丐丄丂丛>k__BackingField; //Field offset: 0x1C
		[CompilerGenerated]
		private 丅丂丈丄丆丟专丟万 <丌丙丗丛丈东丙丑七>k__BackingField; //Field offset: 0x24
		[CompilerGenerated]
		private 丅丂丈丄丆丟专丟万 <一丛丐丆丌上丝万东>k__BackingField; //Field offset: 0x2C
		[CompilerGenerated]
		private string <万丙下专丒下丒丘丙>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private 丆一一丐丒丙丞丂丕 <丁万且三丞不丘与丟>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		private 丆一一丐丒丙丞丂丕 <丝世七与丕丛万不世>k__BackingField; //Field offset: 0x4C
		[CompilerGenerated]
		private 丅丂丈丄丆丟专丟万 <三丝七万专丑丞专专>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		private 丅丂丈丄丆丟专丟万 <丛业一东业业上业丙>k__BackingField; //Field offset: 0x60
		[CompilerGenerated]
		private List<丟丐丐东三丙丏丛丗> <下世丑丑丗世丑且丛>k__BackingField; //Field offset: 0x68

		internal string 丁丙丛不丏三万丙业
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 13
		}

		internal bool 丂丄丑东丌七丙世丐
		{
			internal get { } //Length: 35
		}

		internal 丆一一丐丒丙丞丂丕 丂专丕世丞三丙丟七
		{
			[CompilerGenerated]
			internal get { } //Length: 19
			[CompilerGenerated]
			internal set { } //Length: 16
		}

		internal string 七上丛丑不丟七业上
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 13
		}

		internal string 万三丌万丕下丞不丁
		{
			internal get { } //Length: 82
		}

		internal ItemRarity 丈世丑丗丆丐丗丟一
		{
			[CompilerGenerated]
			internal get { } //Length: 4
			[CompilerGenerated]
			internal set { } //Length: 4
		}

		internal 丅丂丈丄丆丟专丟万 上三丙丌丕丘丌东丂
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 5
		}

		internal 丆一一丐丒丙丞丂丕 上丕丄不丗丗三东上
		{
			[CompilerGenerated]
			internal get { } //Length: 19
			[CompilerGenerated]
			internal set { } //Length: 16
		}

		internal 丅丂丈丄丆丟专丟万 与不且丌且丛丑丙下
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 5
		}

		internal 丅丂丈丄丆丟专丟万 专东万一丐三一丅丕
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 5
		}

		internal 丅丂丈丄丆丟专丟万 丕与上丕丘丛丛丑与
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 5
		}

		internal 丅丂丈丄丆丟专丟万 丘七丝丆丛三东万丒
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 5
		}

		internal bool 东且丘不专丘下丛东
		{
			internal get { } //Length: 35
		}

		internal List<丟丐丐东三丙丏丛丗> 丝丟丑七且丑丕丁丕
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 13
		}

		public 专丂世丛东下丐东业() { }

		[CompilerGenerated]
		internal 丅丂丈丄丆丟专丟万 一一丈丕丈上一三丒() { }

		[CompilerGenerated]
		internal void 一丗丌丞万万丆丛七(丅丂丈丄丆丟专丟万 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丁丁丂七丟丗丟丞七(丅丂丈丄丆丟专丟万 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal 丆一一丐丒丙丞丂丕 丁丂与丞东丆丌世丈() { }

		[CompilerGenerated]
		internal 丆一一丐丒丙丞丂丕 丂业丏丙下丛专业丞() { }

		[CompilerGenerated]
		internal ItemRarity 丆丟丙世丏三丒上丗() { }

		[CompilerGenerated]
		internal 丅丂丈丄丆丟专丟万 万丑丗丑丝世不东丞() { }

		internal string 丈上丏业上丆且世丙() { }

		[CompilerGenerated]
		internal 丅丂丈丄丆丟专丟万 丈不与丕专丂世业丝() { }

		[CompilerGenerated]
		internal string 丈丗东丟世丐业与丒() { }

		[CompilerGenerated]
		internal List<丟丐丐东三丙丏丛丗> 上一丏下丞丞一丆丝() { }

		internal bool 丌下与丑丟丅不丟丌() { }

		[CompilerGenerated]
		internal void 丌丟业七丆且不且丘(丅丂丈丄丆丟专丟万 丒丂丐丘丂三丅丐丕) { }

		internal bool 不下丆丅上且万下丒() { }

		[CompilerGenerated]
		internal 丅丂丈丄丆丟专丟万 丏下丅丒专丕丂丐丏() { }

		[CompilerGenerated]
		internal 丅丂丈丄丆丟专丟万 丐丂丅丝丛下丁丐丅() { }

		[CompilerGenerated]
		internal string 丑与下丆丗七丈丟丝() { }

		[CompilerGenerated]
		internal void 丒丂丁与丗丙丂丅丐(丅丂丈丄丆丟专丟万 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丒丄丁丙专丁专丌丁(string 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丒丞丘东丐丙丛不万(string 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 且丂东丁丈丗且且丐(ItemRarity 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 东丞丟一丁一东且不(丅丂丈丄丆丟专丟万 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丝丑丞丝丏丌丏丗不(List<丟丐丐东三丙丏丛丗> 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丝业丌丕丐七丗下上(丆一一丐丒丙丞丂丕 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丞丒丛丏专万丟丄且(丆一一丐丒丙丞丂丕 丒丂丐丘丂三丅丐丕) { }

	}

	[CompilerGenerated]
	private sealed class 世三世丑丑世丄丄丂
	{
		public float _dps; //Field offset: 0x10

		public 世三世丑丑世丄丄丂() { }

		internal bool 专丂不丘不丘丐丗一(丑三丈东三东下丈一 p) { }

	}

	[CompilerGenerated]
	private sealed class 世丏丆丌且且丛专上
	{
		public 丙东丛丅七业丁丑丐 currentSeg; //Field offset: 0x10

		public 世丏丆丌且且丛专上() { }

		internal bool 三丐三上上丅七丕上(KeyValuePair<String, 丙东丛丅七业丁丑丐> x) { }

	}

	[CompilerGenerated]
	private sealed class 世丟丟丄东与丄丆丒 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 世丟丟丄东与丄丆丒(int <>1__state) { }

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
	private sealed class 业与丙丘丒丄丌万丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BalanceController <>4__this; //Field offset: 0x20
		private IEnumerator <>7__wrap1; //Field offset: 0x28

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
		public 业与丙丘丒丄丌万丛(int <>1__state) { }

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

	private class 丝业丌且不丙丒丏不
	{
		[CompilerGenerated]
		private string <上万丈丛丅丞丑丑专>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private 丅丂丈丄丆丟专丟万 <丌业下丂丆万丂万丙>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private string <万丙下专丒下丒丘丙>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private 丅丂丈丄丆丟专丟万 <丛万丗业业丐丄丂丛>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private bool <专专丐丐丗专丑丐不>k__BackingField; //Field offset: 0x30

		internal string 丁丙丛不丏三万丙业
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 13
		}

		internal string 七上丛丑不丟七业上
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 13
		}

		internal 丅丂丈丄丆丟专丟万 与不且丌且丛丑丙下
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 5
		}

		internal 丅丂丈丄丆丟专丟万 丑丛且且三丁丒丛丏
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 5
		}

		internal bool 且丕丁万丕下丐东丁
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 4
		}

		public 丝业丌且不丙丒丏不() { }

		[CompilerGenerated]
		internal 丅丂丈丄丆丟专丟万 丆丗丝三丗丈丛一专() { }

		[CompilerGenerated]
		internal 丅丂丈丄丆丟专丟万 丈不与丕专丂世业丝() { }

		[CompilerGenerated]
		internal string 丈丗东丟世丐业与丒() { }

		[CompilerGenerated]
		internal bool 三丑东丁丅上一丈丆() { }

		[CompilerGenerated]
		internal string 丑与下丆丗七丈丟丝() { }

		[CompilerGenerated]
		internal void 丒丄丁丙专丁专丌丁(string 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丒丞丘东丐丙丛不万(string 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丙丂丟世丌丌七万丝(bool 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 丛丙上丘丟与一下且(丅丂丈丄丆丟专丟万 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		internal void 东丞丟一丁一东且不(丅丂丈丄丆丟专丟万 丒丂丐丘丂三丅丐丕) { }

	}

	private class 丝丝三丞业一丙丒且
	{
		internal 丆一一丐丒丙丞丂丕 丟丄丒万专丙且丄丙; //Field offset: 0x10
		internal 丆一一丐丒丙丞丂丕 业丁七三丗世丒丅丕; //Field offset: 0x1C
		internal 丆一一丐丒丙丞丂丕 丙丕丝上丛专且丕丘; //Field offset: 0x28
		internal 丆一一丐丒丙丞丂丕 丝七丞丂与东丕丏丂; //Field offset: 0x34
		internal 丆一一丐丒丙丞丂丕 丂与丑丙丒丘丗且丟; //Field offset: 0x40
		internal 丅丂丈丄丆丟专丟万 三丕三丈东万七业丅; //Field offset: 0x4C
		internal List<Int32> 丅且万丅丐下与丁丞; //Field offset: 0x58
		internal 丅丂丈丄丆丟专丟万 丅东丆丐丆七丛丂专; //Field offset: 0x60
		internal ItemRarity 丕丆丐专丅一专上专; //Field offset: 0x68
		internal 丝丂与世东丑丌丗不 丂丞丈丝丂丏丒且丟; //Field offset: 0x6C
		internal string 三七且丘三专丅东七; //Field offset: 0x70
		internal string 丂丂丑与万丝丆丞丕; //Field offset: 0x78
		internal float 世业三丙一丅丅丈丛; //Field offset: 0x80
		internal List<丅丂丈丄丆丟专丟万> 丝东下丛东丞上丒下; //Field offset: 0x88
		internal List<丅丂丈丄丆丟专丟万> 丐下丈丅与丗丛丄丙; //Field offset: 0x90
		internal bool 丁三丒丐丑一丂丁七; //Field offset: 0x98
		internal List<丅丂丈丄丆丟专丟万> 专丂下不丄丂且下丑; //Field offset: 0xA0

		public 丝丝三丞业一丙丒且() { }

	}

	[CompilerGenerated]
	private static Action 丌一下上丒一丐业丑; //Field offset: 0x0
	internal const string 丐丌丟丕三丞丝丞东; //Field offset: 0x0
	internal const string 丁东丗东业下丐业业; //Field offset: 0x0
	internal const string 东丙丐上丗丌一东专; //Field offset: 0x0
	internal const string 丟丕世东丈万丑与东; //Field offset: 0x0
	internal const string 丂世丝丈丟丞丙丏丄; //Field offset: 0x0
	internal const string 上丆业丛不丅丝一丕; //Field offset: 0x0
	internal const string 丏专丐万丒上且一丑; //Field offset: 0x0
	private const string 丘业丄丈丁丒万丑且; //Field offset: 0x0
	internal const string 丑东业丁丞丗丅世七; //Field offset: 0x0
	internal const string 丐不下丛丆丁丘丁丈; //Field offset: 0x0
	internal const string 业万业丙丗丂丒下业; //Field offset: 0x0
	internal const string 丕丘与丆丒丟万不丛; //Field offset: 0x0
	internal const string 丁三丈丄与丑丏丙丐; //Field offset: 0x0
	internal const string 丌丟业丁专万丞丞丐; //Field offset: 0x0
	internal const string 丂万东丄世丒东与三; //Field offset: 0x0
	internal const string 丕丑万丕丕丙丐与专; //Field offset: 0x0
	internal const string 与专丙丏丝丆丙丅七; //Field offset: 0x0
	private const string 丟丛不世不丗东丝丂; //Field offset: 0x0
	private const int 丞丞丑丏丗丑丆东丙; //Field offset: 0x0
	internal static Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丐业丛丗丏专丞丛丑; //Field offset: 0x8
	internal static Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丁上上丁万不丌丞丞; //Field offset: 0x10
	internal static Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丒一万业不世业且下; //Field offset: 0x18
	internal static 一丆丌丌丙丅与丈丟 东世三一专丗丝上与; //Field offset: 0x20
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 东丆不一丈丗下丐丏; //Field offset: 0x28
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 不丟丕下丐不丄不业; //Field offset: 0x30
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 三专万丘丂丅丏丆丛; //Field offset: 0x38
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 万不丕丕丈丛下丐丟; //Field offset: 0x40
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丈丗丏专上丌丅丆世; //Field offset: 0x48
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丅一丒东东丙丘专世; //Field offset: 0x50
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 下与丛业丌业不丐丒; //Field offset: 0x58
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丙丆丁丘万一丑三一; //Field offset: 0x60
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 三专业丝丄七与东丞; //Field offset: 0x68
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丘与丐丛世丅万世丐; //Field offset: 0x70
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 上七丈业丝丁丁丄丁; //Field offset: 0x78
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 三世三丁丈丗丘上丙; //Field offset: 0x80
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丑丂丛丟丘丂丌上丆; //Field offset: 0x88
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 世万东丑三七丟丂丈; //Field offset: 0x90
	private static readonly Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丛丐丅丟专丙上丅丅; //Field offset: 0x98
	internal static 丅丂丈丄丆丟专丟万 丆丏丞万不丛丒丈丁; //Field offset: 0xA0
	internal static List<ConfigId> 丝七丐万丞东丂丙丘; //Field offset: 0xA8
	internal static bool 丌丐丈丕丟丕丛丌下; //Field offset: 0xB0
	internal static bool 丒丒专丁三丘丑丕丙; //Field offset: 0xB1
	internal static bool 丕东丒丆丞七丂丏丐; //Field offset: 0xB2
	internal static bool 上丘丟丞丈丌丝不丗; //Field offset: 0xB3
	internal static int 丛且不丗丞丈下丕丄; //Field offset: 0xB4
	internal static 丅丂丈丄丆丟专丟万 不丆世且上且丙丄世; //Field offset: 0xB8
	internal static bool 丅丞一世丝东丑丝丝; //Field offset: 0xC0
	internal static BalanceController 业丈丌丄丗丄丆丏专; //Field offset: 0xC8
	[CompilerGenerated]
	private static Action 丐且且丂丐丞上丆不; //Field offset: 0xD0
	[CompilerGenerated]
	private static Action 丝丂丗丁丝丑丛世丙; //Field offset: 0xD8
	[CompilerGenerated]
	private static bool <丏东世丑且一一万下>k__BackingField; //Field offset: 0xE0
	internal static readonly List<KeyValuePair`2<Int32, Int32>> 万与且丌丞丛丝丗丏; //Field offset: 0xE8
	internal static long 丏丂世丅丅丆丕丈三; //Field offset: 0xF0
	internal static List<Int32> 不七一专丞与丆且丗; //Field offset: 0xF8
	internal static List<Int32> 丒丏丘专丕东不一七; //Field offset: 0x100
	internal static List<Int32> 东三丆丘丟且丆丙万; //Field offset: 0x108
	internal static List<Int32> 丂丈一三七丗上丑丕; //Field offset: 0x110
	internal static int 万丌丈丁丙丄世东丘; //Field offset: 0x118
	internal static float 丝三丟万丟丂一丂上; //Field offset: 0x11C
	internal static float 东万上业丌与七丙且; //Field offset: 0x120
	internal static bool 下业丐丄不丂丌丞丁; //Field offset: 0x124
	private static 丒一七丑丝丒丛丞丘 七丆丒丗丅万丝丐丌; //Field offset: 0x128
	private static 万东上丆丌业一丟丌 丕丘丟业丆丗丗丒七; //Field offset: 0x12C
	private static int 丝丄丐下丅丏东丝丙; //Field offset: 0x130
	private static List<String> 丒丅世东丑上万丘丆; //Field offset: 0x138
	private static bool 丗丄丁下丘丄上丂丙; //Field offset: 0x140
	internal static float 专世丞丘七丅东业丅; //Field offset: 0x144
	internal static float 丌丑丞丛且丕丟丁丈; //Field offset: 0x148
	internal static float 丗丁上丌丙丕丙丅不; //Field offset: 0x14C
	internal static bool 丝丈不且丕丆丙丘世; //Field offset: 0x150
	internal static bool 上丗丛丟丛丕丙东丑; //Field offset: 0x151
	internal static 丘东丏不丟七丌一一 丒不丕丝丈丙万丘东; //Field offset: 0x158
	internal static 丘东丏不丟七丌一一 丐丛丕丛丙丂不丌且; //Field offset: 0x160
	internal static int 东丘丁丛丂丌丌丘丌; //Field offset: 0x168
	internal static int 丅丒且丑丁七一丐丈; //Field offset: 0x16C
	internal static int 丘丝丂丒丏丑一且丒; //Field offset: 0x170
	internal static List<Int32> 万丕世不业不丞丝上; //Field offset: 0x178
	internal static int 丟丈不七不上七且丆; //Field offset: 0x180
	private static int 上丕与丐三不下业丒; //Field offset: 0x184
	private static 丅丂丈丄丆丟专丟万 丂丆丌丆与丕丟丛东; //Field offset: 0x188
	private static 丅丂丈丄丆丟专丟万 丏七丞上丐丞专丟东; //Field offset: 0x190
	private static 丘东丏不丟七丌一一 丆丏业丅一业业丏丁; //Field offset: 0x198
	internal static 丘东丏不丟七丌一一 丐丅专丌丌丂丘下三; //Field offset: 0x1A0
	private static 丘东丏不丟七丌一一 丕丝丕丅丝专丞专丈; //Field offset: 0x1A8
	private static 丘东丏不丟七丌一一 七丗三丏丟七丕业丈; //Field offset: 0x1B0
	private static float 七丏与丆丘丒丕丌丄; //Field offset: 0x1B8
	private static List<GameCurrencyData> 丑丈丏不一丈世丛丂; //Field offset: 0x1C0
	private static Dictionary<String, List`1<GameCurrencyData>> 丂业丏丑丁丕丕丌七; //Field offset: 0x1C8
	private static List<GameCurrencyData> 丙丑且七业万丗业上; //Field offset: 0x1D0
	private static double 丙专东丏丑丁下丑丈; //Field offset: 0x1D8
	private static bool 丕丕与专下丂丞上丝; //Field offset: 0x1E0
	internal static int 上丈万与三上万东三; //Field offset: 0x1E4
	internal static int 不丐业丂丞业丘一不; //Field offset: 0x1E8
	internal static float 丗下世业业丗三丁上; //Field offset: 0x1EC
	internal static bool 丙七丛丅丒不下丑丝; //Field offset: 0x1F0
	internal static HashSet<String> 七一且丙七丘下不丕; //Field offset: 0x1F8
	internal static float 七下丟丐三丄丝丟丛; //Field offset: 0x200
	internal static float 丁业丕且丘三与丄与; //Field offset: 0x204
	internal static float 丝与丑丑七丟丁丆丆; //Field offset: 0x208
	private static 丅丂丈丄丆丟专丟万 丕丅万丟丙丒丆丞丘; //Field offset: 0x20C
	private static 丅丂丈丄丆丟专丟万 丛丙丛丁下丒丈上丁; //Field offset: 0x214
	private static 丅丂丈丄丆丟专丟万 业七丈丕丙丘且丁丝; //Field offset: 0x21C
	private static 丅丂丈丄丆丟专丟万 万丑世丅万丕不丌丂; //Field offset: 0x224
	private static 丅丂丈丄丆丟专丟万 下与丄丄丝丕丅一丄; //Field offset: 0x22C
	internal static readonly Dictionary<丅丐不丈丐下丒丝丈, Int32> 丈丁世丙丞东丅丄丗; //Field offset: 0x238
	internal static int 万丟丛专万且丐上业; //Field offset: 0x240
	internal static int 且丂丝丁丕丈下丑丅; //Field offset: 0x244
	internal static int 且丌丂丟丄丅丒且专; //Field offset: 0x248
	internal static int 丗与丂丟丞丘丗丁与; //Field offset: 0x24C
	internal static int 丛丁丅与丙丄下丐上; //Field offset: 0x250
	private static int 丞不丘丌与丆不且丞; //Field offset: 0x254
	private static int 丝丛丅且一丟七不丟; //Field offset: 0x258
	internal static int 丏丟丑丛丁丘业丟丄; //Field offset: 0x25C
	internal static int 丄且与丈万丌丝丌东; //Field offset: 0x260
	internal static int 上七下世不七丏与丏; //Field offset: 0x264
	internal static int 丒与三丗不七丁丐丑; //Field offset: 0x268
	internal static int 丂丁丂丗专丂丅丟丒; //Field offset: 0x26C
	internal static int 丘丈丐丆丅世丏丄丆; //Field offset: 0x270
	internal static int 丝不丆一下丒丙业丈; //Field offset: 0x274
	private static int 世丑业七丙万东上丑; //Field offset: 0x278
	internal static int 下东丐丒世丛丞三与; //Field offset: 0x27C
	internal static Dictionary<Int32, Dictionary`2<String, Int32>> 丞专且下丁万且世三; //Field offset: 0x280
	internal static Dictionary<Int32, Dictionary`2<String, Int32>> 丆丕丌丈丆不一七丑; //Field offset: 0x288
	internal static Dictionary<Int32, Dictionary`2<String, Int32>> 丐丆业上丕丈丙上不; //Field offset: 0x290
	internal static Dictionary<Int32, Int32> 丛丅丙丂丆丛丈丒丈; //Field offset: 0x298
	internal static Dictionary<Int32, Int32> 丘丌与丝丛丒丝三下; //Field offset: 0x2A0
	internal static Dictionary<Int32, Int32> 不丒丑世且丛丌东东; //Field offset: 0x2A8
	internal static Dictionary<Int32, Int32> 三不丟东业一丛丏丛; //Field offset: 0x2B0
	private static Dictionary<丅丐不丈丐下丒丝丈, 丅专丏丆丌丒一且丐> 丝一丈丕丌且世丆丄; //Field offset: 0x2B8
	internal static Dictionary<String, 丆一一丐丒丙丞丂丕> 丏三丏下丆丝丏不且; //Field offset: 0x2C0
	private static readonly Dictionary<String, 丝丝三丞业一丙丒且> 丏丛万三万下七万丐; //Field offset: 0x2C8
	private static readonly Dictionary<String, 专丂世丛东下丐东业> 丒丂东三不丕丅丕丙; //Field offset: 0x2D0
	private static readonly Dictionary<String, 丝业丌且不丙丒丏不> 且丂且丈丐东东丝下; //Field offset: 0x2D8
	internal static Dictionary<String, 丕七万丂丄丑丅丞丝> 丆专丞丁丛丄丘丞万; //Field offset: 0x2E0
	private static readonly Dictionary<String, 下与万丘丂七丑上丒> 丈丒丘七业业丒东丅; //Field offset: 0x2E8
	internal static List<丅丂丈丄丆丟专丟万> 丈世丐七丌一下业丞; //Field offset: 0x2F0
	internal static List<丅丂丈丄丆丟专丟万> 与丈丈丐与且丈丈丘; //Field offset: 0x2F8
	private static readonly Dictionary<String, 丌丐丌业世丁丐丟不> 东七丌丙不丐与世丗; //Field offset: 0x300
	private static List<Int32> 丄丌专丏丗丙下丗下; //Field offset: 0x308
	internal static Dictionary<String, Int32> 三丐业丐上上七丝下; //Field offset: 0x310
	internal static Dictionary<String, Int32> 业丞上丘专丕上业东; //Field offset: 0x318
	internal static Dictionary<String, 丘东丏不丟七丌一一> 丝丏七丈丆丛丑且丅; //Field offset: 0x320
	internal static Dictionary<String, 丘东丏不丟七丌一一> 丒上世丕丙丑下丁且; //Field offset: 0x328
	internal static Dictionary<String, 丘东丏不丟七丌一一> 东丗丒丄一丟丌丗东; //Field offset: 0x330
	internal static Dictionary<String, Int32> 丌丌丏丄丞东丙丝丏; //Field offset: 0x338
	internal static List<丆丟丏且丘下三万丞> 丑不丈东七丆上三丝; //Field offset: 0x340
	internal static Dictionary<String, 丙东丛丅七业丁丑丐> 丟且丝丕丑丈世上丏; //Field offset: 0x348
	internal static int 丂丙丄丒业万丘丄丕; //Field offset: 0x350
	internal static int 一万丆丁丙业丅丘三; //Field offset: 0x354
	internal static bool 丗丟丂丒丘丛丒东丐; //Field offset: 0x358
	internal static 丅丂丈丄丆丟专丟万 丞丈东一丕丕丝丑七; //Field offset: 0x35C
	internal static 丅丂丈丄丆丟专丟万 不丌丁丁与且丘丘一; //Field offset: 0x364
	internal static 丅丂丈丄丆丟专丟万 丙东丝七万丂下丞与; //Field offset: 0x36C
	internal static 丘东丏不丟七丌一一 丂丄丆丗三世丂丞丗; //Field offset: 0x378
	internal static int 丐与丕丈丈丞丁丂丗; //Field offset: 0x380
	internal static bool 三丑上丙下丈三丝丕; //Field offset: 0x384
	private static Dictionary<String, 丘东丏不丟七丌一一> 丗且丘东丐万万东丒; //Field offset: 0x388
	private static Dictionary<String, Int32> 丛丁丝与三丗丆万且; //Field offset: 0x390
	internal static float 业丟与丂丟丐丙丟丙; //Field offset: 0x398
	private static Dictionary<String, Dictionary`2<String, 丟丞专丕丕与三三业>> 与上丘下丈丞业丈丞; //Field offset: 0x3A0
	private static bool 万丒且三丐一丄丁丄; //Field offset: 0x3A8
	internal static List<Single> 丞上丂一丙丂丙丐丆; //Field offset: 0x3B0
	internal static Dictionary<Int32, 万丌丘且下且丗丗丞> 一丛丒丞丏丞丈不业; //Field offset: 0x3B8
	internal static Dictionary<Int32, 丕丙专东丗丆丄丏丘> 七丗丙业丆不东下丁; //Field offset: 0x3C0
	internal static float 丞下与丙不丑业三丒; //Field offset: 0x3C8
	internal static Dictionary<ItemRarity, List`1<Int32>> 丙丑且七丙丌丌丙丈; //Field offset: 0x3D0
	internal static Dictionary<Int32, 七丈且丒业丗丏丘上> 东丆七丆丄丗丒七丝; //Field offset: 0x3D8
	internal static readonly Dictionary<String, LobbyBundleRewardData> 丐丝丅专七丞万丅三; //Field offset: 0x3E0
	private static Dictionary<String, 丅丂丈丄丆丟专丟万> 丞丈丁丌丂且丂丗丒; //Field offset: 0x3E8
	private static Dictionary<String, 丅丂丈丄丆丟专丟万> 世万丘丁丙丈且丘丂; //Field offset: 0x3F0
	private static Dictionary<String, 丅丂丈丄丆丟专丟万> 上丘丑丝一丙丌专一; //Field offset: 0x3F8
	private static Dictionary<String, 丅丂丈丄丆丟专丟万> 丘世业丘丒与七丂业; //Field offset: 0x400
	private static Dictionary<String, 丘东丏不丟七丌一一> 丄与上丄丒丞丘丑下; //Field offset: 0x408
	private static readonly IEqualityComparer<七一丟丈丏三丑丆与> 丄丈世七万丙丟丒丘; //Field offset: 0x410
	internal static readonly Dictionary<七一丟丈丏三丑丆与, Dictionary`2<ItemRarity, 丅丂丈丄丆丟专丟万>> 专上丙丐丛丞不业丂; //Field offset: 0x418
	private static Dictionary<String, List`1<丘东丏不丟七丌一一>> 丙丈一丝三七专丒丕; //Field offset: 0x420
	internal static Dictionary<Int32, 丘东丏不丟七丌一一> 万上丘丞世上万丄丘; //Field offset: 0x428
	internal static List<Int32> 丘丈丗丏丗丅一丕丐; //Field offset: 0x430
	internal static Dictionary<Int32, ItemRarity> 一东丞与丄丆丁丛专; //Field offset: 0x438
	private static Dictionary<String, List`1<专业丆丄丟不丗丄丗>> 万丈丆丝世下丞丅丙; //Field offset: 0x440
	private static string 与丅丆专丆丝丟三丈; //Field offset: 0x448
	private static readonly HashSet<Int32> 与丏丌丛业丝丒上丒; //Field offset: 0x450
	internal static float 丌丝一丑丅丐丅丂丝; //Field offset: 0x458
	internal static Int32[] 且丈丑丆世丟业丕丒; //Field offset: 0x460
	internal static Single[] 不丒且丑丏丗丗丂业; //Field offset: 0x468
	internal static Single[] 丑万与丁丈丛一丅丑; //Field offset: 0x470
	[CompilerGenerated]
	private static bool <丁东丕丑丕丘一丛丟>k__BackingField; //Field offset: 0x478
	[CompilerGenerated]
	private static int <丐丌与丗专丞丁万丁>k__BackingField; //Field offset: 0x47C
	[CompilerGenerated]
	private static int <丛丐丕丅丑丙丆丟三>k__BackingField; //Field offset: 0x480
	[CompilerGenerated]
	private static List<Content> <三不不丞丁上东东丛>k__BackingField; //Field offset: 0x488
	internal static float 且万丑丆丞丛丘丌丞; //Field offset: 0x490
	internal static float 丂七丗东且世丐丈一; //Field offset: 0x494
	internal static float 万丙东且东丛丏丑不; //Field offset: 0x498
	internal static int 丏丌丛丘丐丅丕三丙; //Field offset: 0x49C
	internal static int 丟一丁一三万丙一七; //Field offset: 0x4A0
	[CompilerGenerated]
	private static Action 丗丞丆下丄丐丒丂下; //Field offset: 0x4A8
	internal static int 丘东一世与与东七丟; //Field offset: 0x4B0
	internal static readonly List<String> 丄世丙丕丙三丄丝丂; //Field offset: 0x4B8
	internal static Dictionary<String, GroupedActionData> 丘丝三下上三丆专丙; //Field offset: 0x4C0
	private static bool 丐丁丑世丙业丌丄一; //Field offset: 0x4C8
	private static Coroutine 三下且丏三不丑丘一; //Field offset: 0x4D0
	private static string 东丞东丒下丌丐一丏; //Field offset: 0x4D8
	private static readonly List<Dictionary`2<String, Object>> 下下丑丅世丁丝丐丐; //Field offset: 0x4E0
	private static readonly List<Dictionary`2<String, Object>> 丅丁且丑专丂下下丞; //Field offset: 0x4E8
	private static long 不丒丒丟上丟丄业丕; //Field offset: 0x4F0
	private static long 丘丙万三丅丆丗丛丆; //Field offset: 0x4F8
	private static Dictionary<String, Dictionary`2<String, Object>> 世丟七丒上上东丙三; //Field offset: 0x500
	private static Dictionary<String, Int32> 与下丁丈一世丌丛丏; //Field offset: 0x508
	private static Dictionary<String, Int64> 丒丟丒丘业丒丑丕三; //Field offset: 0x510
	private static 上丞丄丗专丄不丂七<ViewedBonusesDataObject> 丅丒丐丈七丁丆世丐; //Field offset: 0x518
	private static 上丞丄丗专丄不丂七<SavedBonusesContentData> 丑丈东丛丒丐不东业; //Field offset: 0x520
	internal static Dictionary<Int32, List`1<万丗丛丛丟丑丗一不>> 丕丟丈丛丌丟三丈上; //Field offset: 0x528
	internal static Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 一丁万丘丛丙专东丑; //Field offset: 0x530
	internal static List<丑三丈东三东下丈一> 丕业丛世丄丈一上丟; //Field offset: 0x538
	internal static Dictionary<ItemRarity, List`1<Int32>> 丌丞丌丞丟三上丅与; //Field offset: 0x540
	internal static List<丑三丈东三东下丈一> 下三东丙三业且丒丒; //Field offset: 0x548
	private bool 一且与不业且一丝专; //Field offset: 0x20
	[HideInInspector]
	public string configV12; //Field offset: 0x28

	internal static event Action 丌一下上丒一丐业丑
	{
		[CompilerGenerated]
		internal add { } //Length: 238
		[CompilerGenerated]
		internal remove { } //Length: 238
	}

	internal static event Action 丐且且丂丐丞上丆不
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static event Action 丗丞丆下丄丐丒丂下
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static event Action 丝丂丗丁丝丑丛世丙
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static bool 丁丈丂丁世东丙下七
	{
		internal get { } //Length: 178
	}

	internal static int 丂丗丘丐丞上丌三万
	{
		internal get { } //Length: 85
	}

	internal static int 丅世与丕丙世丒丁七
	{
		[CompilerGenerated]
		internal get { } //Length: 81
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal static int 万丆丝丑丈丛丘下丆
	{
		internal get { } //Length: 6
	}

	internal static int 万丝丝丟丌丆且不丝
	{
		internal get { } //Length: 85
	}

	private static bool 丈专丒下上丐丘万丟
	{
		private get { } //Length: 193
	}

	internal static int 丈丘丒丗不丘丕丞与
	{
		[CompilerGenerated]
		internal get { } //Length: 81
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal static float 上丂丁上丙丆丐丅且
	{
		internal get { } //Length: 83
		internal set { } //Length: 96
	}

	internal static bool 上丆丂丁且七上丄丝
	{
		internal get { } //Length: 94
	}

	internal static int 下丆丆专丂丕丞三且
	{
		internal get { } //Length: 6
	}

	internal static 丘东丏不丟七丌一一 丏丟丐三一且且丂丙
	{
		internal get { } //Length: 82
	}

	internal static 丘东丏不丟七丌一一 丑丕丒不与丏下世与
	{
		internal get { } //Length: 82
	}

	internal static 丘东丏不丟七丌一一 丗七业万丄丌丝万且
	{
		internal get { } //Length: 82
	}

	internal bool 丗丙丆丄一丛专丈东
	{
		internal get { } //Length: 5
	}

	internal static bool 且丁丏三丆一与不一
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		internal set { } //Length: 87
	}

	internal static List<Content> 丕丝丒丂丏丐丆且业
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		private set { } //Length: 116
	}

	internal static Dictionary<String, List`1<丘东丏不丟七丌一一>> 世上业万丄丂专丂丑
	{
		internal get { } //Length: 82
		internal set { } //Length: 116
	}

	internal static bool 世不丁丆丁丄丐世丘
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		private set { } //Length: 87
	}

	internal static int 丙丒专丈且丙丘与一
	{
		internal get { } //Length: 85
	}

	internal static int 丛下丒丆与丞丘丕丆
	{
		internal get { } //Length: 85
	}

	internal static IEqualityComparer<七一丟丈丏三丑丆与> 东丄丏东丘丒丑丂丞
	{
		internal get { } //Length: 82
	}

	internal static Dictionary<String, Int32> 东丗丐三丕万丑专且
	{
		internal get { } //Length: 82
	}

	internal static int 丝丛丄丈万一丂丂丗
	{
		internal get { } //Length: 85
	}

	internal static int 丞三丗丅丁丑丛不业
	{
		internal get { } //Length: 85
	}

	internal static Dictionary<String, 丘东丏不丟七丌一一> 丟三丏丙下丈世丒上
	{
		internal get { } //Length: 82
		internal set { } //Length: 116
	}

	private static BalanceController() { }

	public BalanceController() { }

	private void Awake() { }

	private void OnDestroy() { }

	[IteratorStateMachine(typeof(业与丙丘丒丄丌万丛))]
	private IEnumerator Start() { }

	private void Update() { }

	internal static int 一一七世东七三丙世(int 丐业三三丛丙丗丁丟) { }

	internal static int 一七丕丕一丅世七业(float 丗丟丕丝一丁上丅世, ItemRarity 丆丆丈丒一丟上丁丆) { }

	internal static int 一上丅丗不丌东东丐(string 丘丝丛丌丌七丏东丗, int 丗丘丈丌丗丛丗丒丌) { }

	private void 一丌七一业且丁丅丒(string 专丝丝且不不与东丁) { }

	internal static bool 一丏丝业丛丈丐上与(int 丄三东丂丘丅丅丄一) { }

	private static int 一丒丄丈丗丟与丙业(ItemRarity 丕丆丐专丅一专上专, int 丕业业丟丙万一丏丁, string 丘万丗丙丆丟丒丂万) { }

	internal static int 一专丝下丗丟一丅专(string 丑丟丐丙世三万丂上) { }

	internal static 丘东丏不丟七丌一一 一丙丐下丈丂丂专上(string 与丏丛一不丆七丅丞) { }

	internal static int 丁丄丙丐丅丗丕三丒(int 丄三东丂丘丅丅丄一) { }

	internal static int 丁丆丑丒丛丅丏上专() { }

	private static void 丁下东丆丅丌丙丏丌(Dictionary<String, Object> 丐丂丗丐丞丁七丝上) { }

	internal static int 丁下丝万专丕丒丆与(string 丘丝丛丌丌七丏东丗, int 丗丘丈丌丗丛丗丒丌) { }

	internal static int 丁丌业丒东专三丝丛(string 与丏丛一不丆七丅丞) { }

	internal static 丘东丏不丟七丌一一 丁不一丝丈丏丑业丌(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, string 丕丘专丝万丟丂丐丟, bool 丘丑下丕丑丗丗上丝) { }

	private static string 丁不丈丐丞丟丒世七(string 丝丏丘专丆业与万丅, List<Object> 业丟丂七丗丂丈丆且) { }

	internal static int 丁丐下丝丑万丂丙丅() { }

	private static void 丁丒丙万丆丒丗丙与(丅丐不丈丐下丒丝丈 丐丙丗与丟丅丁东不, int 丟七下专不丒丄丂万, Int32[] 丆丟丛且丌不丅且且, int 丈上丄丂丗万世丝世, int 下丛丞世且丒万世丈 = -1) { }

	internal static float 丁丗丅七业丞丘上丈() { }

	internal static 丘东丏不丟七丌一一 丁世丆丟丒丂丈东丌(string 与丏丛一不丆七丅丞) { }

	internal static float 丁丙丁丅丄丄且七丛(string 丘丝丛丌丌七丏东丗) { }

	[CompilerGenerated]
	internal static void 丁丙下丆上三上丞丞(Action 丒丂丐丘丂三丅丐丕) { }

	private static int 丁东丞丈丗且丒丄丂(int 丄三东丂丘丅丅丄一, int 丈丐丑丌丕丒丏丂与, bool 丘丑下丕丑丗丗上丝) { }

	internal static List<String> 丁东丞世东东丅业万() { }

	private static void 丁丝世上丄丈丞三业(Dictionary<String, Object> 上东丝上下丘丏丞一) { }

	internal static float 丂七专业丈丝丒七丘(int 丐业三三丛丙丗丁丟) { }

	internal static bool 丂丄丑东丌七丙世丐(int 丄三东丂丘丅丅丄一) { }

	internal static float 丂丈丏丙一丅东三不(string 丘丝丛丌丌七丏东丗) { }

	[CompilerGenerated]
	internal static void 丂不世丕与不下丞丑(Action 丒丂丐丘丂三丅丐丕) { }

	private static void 丂与丄丛世丗三且丕(string 丘丕上丐一丕丐丌丑, List<String> 世丞丙丅下万不丆丙) { }

	internal static float 丂丑丄丛丌下且丐七(string 丘业丒下丁专丑三且) { }

	private void 丂世丆丈丛丗丌且丙(Dictionary<String, Object> 业丈丞丑丗万丄三丂) { }

	internal static bool 丂丞丅丕丙且丒世下(int 丄三东丂丘丅丅丄一) { }

	internal static List<Dictionary`2<String, Object>> 丂丞万丟一丁丒丗丆() { }

	internal static void 丂丞丐世丒丏丏世丞() { }

	internal static 丘东丏不丟七丌一一 七丂万且丏丘丘专丒(string 丘丝丛丌丌七丏东丗, int 丗丘丈丌丗丛丗丒丌) { }

	internal static 丘东丏不丟七丌一一 七丈上丕丛世丐丄丗() { }

	private void 七上七丛丌专丅丝东(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	private void 七丕丈丄丝下丝丏七(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	[CompilerGenerated]
	internal static void 七丝一七丐下丌丒丅(Action 丒丂丐丘丂三丅丐丕) { }

	internal static float 丄丂丗丛丈上丅万丟(int 丄三东丂丘丅丅丄一, 丙丛丗丗与上下丘丙 丗丘丈丌丗丛丗丒丌, int 专丏丛丐且世上东下) { }

	private static int 丄万丆丆丞上一丒三(ItemRarity 丕丆丐专丅一专上专, int 丕丌丒丛丅一丒东丐, string 丘万丗丙丆丟丒丂万) { }

	internal static bool 丄三丑一丛专丙一业(string 丘下万丘丐业三专不) { }

	private static int 丄与丛丅丒丞丒丄七(ItemRarity 丕丆丐专丅一专上专, int 丈世东下丒丂不丘丙, Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丒丂丅专丈丒且丂三) { }

	internal static float 丄丗世丐七丅丛丗丒(string 丘下万丘丐业三专不) { }

	internal static ItemRarity 丄丙上丄一专且丐丂(int 丄三东丂丘丅丅丄一) { }

	internal static float 丄业万七业丐丐丞下(int 丐业三三丛丙丗丁丟) { }

	internal static float 丄业东丆丞下丛丗东(string 丐丙丄丒丆三且不丝) { }

	private void 丄丞丁三丘且丅丂丌(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	internal static int 丅丁七丕丈丈丒丐丅(int 丁丂且丁业且三丂下) { }

	internal static int 丅七丆丅丐七三丅丝(string 丟丄业七上丞丞丆一, long 丆丕且与丂丈丂丌上, long 丞丒丐且不与不三丘, long 三丙丟丝且万丌下世, int 丈丄与专东上丘丑丐) { }

	[IteratorStateMachine(typeof(丈丐丟丐一丌专一上))]
	private IEnumerable 丅七三丒丒三专丆丁() { }

	private static string 丅丄世丞丛专丝且丆(string 丘丕上丐一丕丐丌丑) { }

	internal static int 丅丆丐丐与东丙丝丅(int 丁丂且丁业且三丂下, int 东万上世丂丘丈上丆, bool 丘丑下丕丑丗丗上丝) { }

	internal static void 丅丐丄丆丝且丈下不(bool 丁世与下丒丅上三丝) { }

	internal static 丘东丏不丟七丌一一 丅丑东丗丐一丆丞万(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, string 丕丘专丝万丟丂丐丟) { }

	private static int 丅且丑丌丐东世丐不(ItemRarity 丕丆丐专丅一专上专, int 丕业业丟丙万一丏丁, string 丘万丗丙丆丟丒丂万) { }

	internal static 丘东丏不丟七丌一一 丅世与丐东丘下丂丒(int 丄三东丂丘丅丅丄一, int 丈丐丑丌丕丒丏丂与, bool 丘丑下丕丑丗丗上丝) { }

	internal static void 丅丛丄丙且且与丌丏(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕, ref Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>>& 丟丛上丗三丒丗丘丁) { }

	internal static float 丅东丗丛业三丝东丅(string 丘丝丛丌丌七丏东丗) { }

	internal static float 丅丟丄世丘一三丆与(string 丘下万丘丐业三专不, int 丕业业丟丙万一丏丁, int 丛丐丑丑丒丐丌丞丁) { }

	internal static float 丅丟丄世丘一三丆与(string 丘下万丘丐业三专不) { }

	internal static float 丆一丂业丄丕丞丙丟(string 丘丝丛丌丌七丏东丗) { }

	[CompilerGenerated]
	private static void 丆丁丁丕世业东万且(bool 丒丂丐丘丂三丅丐丕) { }

	internal static List<String> 丆丁丘丕与上丅世与() { }

	private static 丘东丏不丟七丌一一 丆三丝丒丙丐专丆丘(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, string 丕丘专丝万丟丂丐丟, bool 丘丑下丕丑丗丗上丝) { }

	[CompilerGenerated]
	internal static bool 丆上丆丙丂万丒东丈() { }

	internal static 丘东丏不丟七丌一一 丆上万不丝丗丛丝与() { }

	private static int 丆丏且丄丕丛一丆万(ItemRarity 丕丆丐专丅一专上专, int 丈世东下丒丂不丘丙, Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> 丒丂丅专丈丒且丂三) { }

	internal static 丞丁业丝丁丒七一丏 丆丗丝丏丈世丌上丙(string 丐业三三丛丙丗丁丟, 丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, bool 丘丑下丕丑丗丗上丝, bool 丁丗不丝丕专丌丏丟, out 丘东丏不丟七丌一一 丆业丄万且丛丟东丂) { }

	internal static 丞丁业丝丁丒七一丏 丆丗丝丏丈世丌上丙(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, bool 丘丑下丕丑丗丗上丝 = false) { }

	private void 丆丛万与七丆世丆丙(Dictionary<String, Object> 下且丂丂专下业丁丙) { }

	internal static float 万三一丟与丈东业不(int 丐业三三丛丙丗丁丟) { }

	private static float 万不丐丆万三东丐上(int 丄三东丂丘丅丅丄一) { }

	private static List<String> 万丏丐上且三丑丆丁(string 丝丏丘专丆业与万丅, List<Object> 业丟丂七丗丂丈丆且) { }

	private static bool 万丐丁丟不下丄下丆(List<String> 丅丁丆上丙丞丏丂丛, List<String> 丏下专上东丞丏专丑) { }

	internal static int 万丑专专丈专下七三(long 丆丕且与丂丈丂丌上, long 丞丒丐且不与不三丘, long 三丙丟丝且万丌下世, int 丈丄与专东上丘丑丐) { }

	internal static void 万丑丝丝丐丁丞三下(Dictionary<String, 丘东丏不丟七丌一一> 丒丂丐丘丂三丅丐丕) { }

	internal static int 万且上世丘丑且丑丗(int 丁丂且丁业且三丂下) { }

	internal static int 万且上世丘丑且丑丗(string 丘业丒下丁专丑三且) { }

	internal static List<FilterMaps> 万丕丟丈丆七一丛丕(string 丘下万丘丐业三专不) { }

	internal static int 万东丆一丅世丐丑下(int 丄三东丂丘丅丅丄一, int 丕业业丟丙万一丏丁) { }

	[IteratorStateMachine(typeof(世丟丟丄东与丄丆丒))]
	private static IEnumerator 丈丁三丛丝丙丝下一() { }

	internal static int 丈丄丑丈丕专丘丕丅() { }

	internal static 丘东丏不丟七丌一一 丈三万世东下丙丄丑(int 丄三东丂丘丅丅丄一) { }

	internal static int 丈三丒丈丅丟上不丝(string 丘丝丛丌丌七丏东丗, int 丗丘丈丌丗丛丗丒丌) { }

	private void 丈下东丌东世丈世丛(Dictionary<String, Object> 丐丂丗丐丞丁七丝上) { }

	private static 丆丟丏且丘下三万丞 丈丐丄丈与丌丌丑一(Dictionary<String, Object> 丅丞丅丒丏丑丈丄丆) { }

	internal static int 丈专不丂丝东丗丗七(string 丘丝丛丌丌七丏东丗, int 丗丘丈丌丗丛丗丒丌) { }

	internal static float 丈丗上一丐丘上丝丟(int 丐业三三丛丙丗丁丟) { }

	internal static float 丈丘且东七世东丅丄(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, bool 丒东丛且丅丐丗丁丄 = false) { }

	internal static int 丈丞三丌东丝丁丙下(string 与丏丛一不丆七丅丞) { }

	internal static int 三七丙丘不七丗不丐(int 丐业三三丛丙丗丁丟) { }

	internal static Dictionary<String, List`1<丘东丏不丟七丌一一>> 三丄丐丕三三丄专一() { }

	internal static bool 三三丈三丄丆七丁丘() { }

	internal static float 三丑三丙丈丑世丌丟(string 丘下万丘丐业三专不) { }

	internal static int 三丗丕丕专世下丂丂(string 丘丝丛丌丌七丏东丗, int 丈丐丑丌丕丒丏丂与) { }

	internal static int 三丕专丁丛丗丘丝丌(七一丟丈丏三丑丆与 下世丞丒丄丈七丂丞, ItemRarity 东丏丆丏丄与丅丟丑) { }

	internal static 一丑东丌东万业万丙 上丅三万丝丌丁一丗(float 丏专万七丛专且丒业, ItemRarity 丕丆丐专丅一专上专) { }

	internal static int 上上丈丘与世丆丑丆() { }

	private static string 上丏丐丟七七丙丌丝(Dictionary<String, GroupedActionData> 业丑丞世丝丟丞丂丕) { }

	private static GameObject[] 上专一丌不丙丙丕与() { }

	internal static Nullable<Single> 上丗上上丘丙丂丁丆(int 丐业三三丛丙丗丁丟) { }

	internal static float 上丘丅丆丄东丞且万(string 丘丝丛丌丌七丏东丗) { }

	internal static float 上业东丁丞丂丙丒三(string 丘下万丘丐业三专不, int 丕业业丟丙万一丏丁) { }

	private void 上东丁丌丈丏丗三业(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	[CompilerGenerated]
	internal static void 下一丁丟丝丒丌丁丝(Action 丒丂丐丘丂三丅丐丕) { }

	internal static int 下丈一丆七丘东与与(int 丄三东丂丘丅丅丄一, int 丈丐丑丌丕丒丏丂与, bool 丘丑下丕丑丗丗上丝) { }

	internal 一丑东丌东万业万丙 下丈三丌丕丘丒丐且(int 丄三东丂丘丅丅丄一, 丙丛丗丗与上下丘丙 丙专专丌上丒丄丝丕, int 七丒与七业丘丈丘丐) { }

	internal static 丘东丏不丟七丌一一 下丌丐上下丏且丈与(int 丄三东丂丘丅丅丄一) { }

	internal static ItemRarity 下丗丅一七世丈万丞(int 丄三东丂丘丅丅丄一) { }

	internal static 丒一七丑丝丒丛丞丘 下丙万万丕丗丑丙丞() { }

	private static bool 下丝丅丟丟丆丏丗业(List<String> 业丟丂七丗丂丈丆且) { }

	private static int 下丝三世丐不丂丙丞(int 丄三东丂丘丅丅丄一) { }

	internal static int 丌一丏世丟丒丗丝丆(int 丄三东丂丘丅丅丄一) { }

	internal static int 丌一业丏丌三下丛万(int 丄三东丂丘丅丅丄一, int 丕丌丒丛丅一丒东丐, int 丛丐丑丑丒丐丌丞丁) { }

	internal static float 丌三不丟丛东丑丒下(string 丘丝丛丌丌七丏东丗) { }

	internal static int 丌与东丆七丂丞丙丝() { }

	internal static float 丌丐世一专专丞丐丌(丙丛丗丗与上下丘丙 丗丘丈丌丗丛丗丒丌, string 丑一丞丙三丁丕丏丏) { }

	internal static int 丌丐世丌业丗上丛丒() { }

	internal static float 丌丑丌三丙丁万业丙(string 丘下万丘丐业三专不, int 丕业业丟丙万一丏丁, int 丛丐丑丑丒丐丌丞丁) { }

	private void 丌专丁丗三丌丌一丟(Dictionary<String, Object> 业丈丞丑丗万丄三丂) { }

	internal static void 丌丗丕东丛丛丛业丘(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕, ref Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>>& 丟丛上丗三丒丗丘丁) { }

	private static bool 丌丝丟丙三不丈下丑() { }

	private void 不丄丝世丝丆丗七丑(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	internal static Nullable<Single> 不丆与专丐丞且丗丕(int 丗上丌世丗丛丅丈东) { }

	internal static void 不不万丛丌专下下丑() { }

	internal static IEqualityComparer<七一丟丈丏三丑丆与> 不专丏丒丌丗丐东丙() { }

	internal static int 不且丄丗丒丝下丐丕(int 丐业三三丛丙丗丁丟) { }

	internal static 万东上丆丌业一丟丌 不丘丌万丁丟不三上() { }

	private void 不丛专专丑丐与丒丒(Dictionary<String, Object> 世上丞丟丝不三下丈) { }

	internal static bool 不丞世丄丄世丘丝丏(int 且业七上丈丁丞丌专) { }

	[CompilerGenerated]
	internal static void 不丟丟一丆世丕丌丐(Action 丒丂丐丘丂三丅丐丕) { }

	private static 下与万丘丂七丑上丒 与丅丒不丗上三丅丛(string 丘业丒下丁专丑三且) { }

	private static 下与万丘丂七丑上丒 与丅丒不丗上三丅丛(int 丁丂且丁业且三丂下) { }

	internal static float 与丅丙丛世丁丏丆丕(string 丐丙丄丒丆三且不丝) { }

	private void 与三上东下丅丛丄丑(Dictionary<String, Object> 下世万丏丆丑丈且三) { }

	internal static void 与上丏一东且丕丂且(string 一丟丄丒且丐丝丄丏) { }

	[CompilerGenerated]
	internal static void 与下上专七丕丑且丕(bool 丒丂丐丘丂三丅丐丕) { }

	internal static float 与丏丗丑丘万业世专(string 丐丙丄丒丆三且不丝) { }

	internal static int 与专丝东丁丈丆丑丐(int 丁丂东丂一丗业丟且, ItemRarity 丝丗丁三三东七丒且) { }

	internal List<Int32> 与且世丟丁丑丆业不() { }

	private void 与丙丟丞丕丅与上不(Dictionary<String, Object> 丗丈东下丂丄丞丐丕) { }

	private static string 丏丈与不丙丄与七世(string 丝丏丘专丆业与万丅, List<Object> 业丟丂七丗丂丈丆且) { }

	internal static float 丏上东不丌丘丂七世(string 丘下万丘丐业三专不, int 丕业业丟丙万一丏丁, int 丛丐丑丑丒丐丌丞丁) { }

	internal static int 丏不丛丟万七丂丙不(int 丈丐丑丌丕丒丏丂与) { }

	internal static void 丏丒世丗不丁丁一世() { }

	[CompilerGenerated]
	private static void 丏丕丂一且丄一东世(int 丒丂丐丘丂三丅丐丕) { }

	private void 丏丕七丙丏业三不丙(Dictionary<String, Object> 丐丂丗丐丞丁七丝上) { }

	internal static 丘东丏不丟七丌一一 丏丕不世东东丄丝丑(string 丘丝丛丌丌七丏东丗, int 一丘下丗丝七万丅七) { }

	internal static float 丏丝丞丒丈丞丅丝七(int 丈丐丑丌丕丒丏丂与) { }

	internal static float 丐万专东丑丌七丂七(int 丄三东丂丘丅丅丄一) { }

	private static void 丐丌丈丐丘东世丝上(string 一且丂业丕万且丆与, int 丟七下专不丒丄丂万, Int32[] 丆丟丛且丌不丅且且, int 丈上丄丂丗万世丝世, int 下丛丞世且丒万世丈 = -1) { }

	private static void 丐丑丝业丕丛丒万丏(int 丄三东丂丘丅丅丄一) { }

	internal static int 丐丗丐世丁一丘业丞(int 丐业三三丛丙丗丁丟) { }

	internal static bool 丐丘下丟丅世东丗业() { }

	internal static float 丐丙丗下丏丑不不且(string 丘丝丛丌丌七丏东丗) { }

	internal static long 丐丞东丗丒丞与七丁() { }

	internal static int 丑一三丈丗且丙丕丟(string 丘丝丛丌丌七丏东丗, int 丗丘丈丌丗丛丗丒丌) { }

	internal static float 丑丁下丟丆丂丈世丗(string 丘业丒下丁专丑三且) { }

	internal static int 丑丅丟且七与丟丅下() { }

	private void 丑万丟世丒丅与丈业(List<Object> 世丘丝丛丙丐丟丟丕) { }

	private void 丑上且与丛与丐业三(object 丈丌与东不丁丌丏东, 不丄丟丐丙丘丈丕丟 世与丄不丕上世丄丆) { }

	internal static 丘东丏不丟七丌一一 丑上丘丂专丅丈七万() { }

	[CompilerGenerated]
	private static void 丑下世丙丐丄丙世丒(int 丒丂丐丘丂三丅丐丕) { }

	internal static 丘东丏不丟七丌一一 丑专东丁丘且业丑丝(int 丄三东丂丘丅丅丄一, int 上丙丞丞丗东丛丙丂, bool 丘丑下丕丑丗丗上丝) { }

	private void 丒丁专丈丆下上下东(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	internal static float 丒丁世丗丞丌丌与万(string 丘下万丘丐业三专不) { }

	internal static int 丒丂专世丟世丗世丕() { }

	internal static List<FilterMaps> 丒七丝丟丒丈丅丕丂(int 丐业三三丛丙丗丁丟) { }

	internal static float 丒下下与丛丟丝丞丙(string 丘业丒下丁专丑三且) { }

	internal static List<Dictionary`2<String, Object>> 丒丑丐丞丈丆丂丆不() { }

	internal static float 丒丗一丙丛丐丒丂丈(string 丘下万丘丐业三专不) { }

	private static bool 丒丗丈丄七上丁下不(List<String> 丅丁丆上丙丞丏丂丛, List<String> 丟丞丛丞丄且与丗丆) { }

	internal static int 丒丗丒丘丑业东丞下() { }

	internal static void 丒丘丘丞万七丞一丕(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕, ref Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>>& 丟丛上丗三丒丗丘丁) { }

	[CompilerGenerated]
	private static void 丒业丗丌下丄丈丆不(List<Content> 丒丂丐丘丂三丅丐丕) { }

	internal static float 专丁下丕丕丈丌丒丙(int 丐业三三丛丙丗丁丟) { }

	private static List<丘东丏不丟七丌一一> 专丅七丝下丏丏丕丁(List<String> 且七且丄上丌丂上东) { }

	private static List<丘东丏不丟七丌一一> 专丅七丝下丏丏丕丁(object 丗丕丘七丘丕丘东且) { }

	private static decimal 专丈丗业丁丒丒丟与(int 一业世丑与丌下世丒) { }

	internal bool 专三下丝丞三丁丒万() { }

	internal static void 专三丙不不丛东上丅(Dictionary<String, List`1<丘东丏不丟七丌一一>> 丒丂丐丘丂三丅丐丕) { }

	private void 专丐丌丆丗专万丕专(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	private void 专且丆丐丁丂丟丗丕(Dictionary<String, Object> 丗且丝下丏且丟丆丞) { }

	internal static int 专业三丒丕丘世下万(int 丘丈丌丗不丏世丆不, int 丛丐丑丑丒丐丌丞丁) { }

	internal static 丘东丏不丟七丌一一 丗一丆业丌不与三世(int 丄三东丂丘丅丅丄一) { }

	internal static Nullable<Boolean> 丗丄丂且丄丙世丝世(int 丐业三三丛丙丗丁丟) { }

	internal static float 丗丅一丂万且丘且与(int 不丙业与丗且丟丏丏, ItemRarity 丆丆丈丒一丟上丁丆) { }

	internal static int 丗丈丒丒与丟丛下丅() { }

	internal static int 丗三丄东一丕丝丈丑(int 丄三东丂丘丅丅丄一) { }

	[CompilerGenerated]
	internal static void 丗下丒东丈且丐万世(Action 丒丂丐丘丂三丅丐丕) { }

	internal static float 丗不丈丗丒七丙丆一(string 丘丝丛丌丌七丏东丗) { }

	internal static float 丗与丘丘丑丘不丑丆(string 丘下万丘丐业三专不, int 丕业业丟丙万一丏丁) { }

	private void 丗丑与丐东一世世丆(Dictionary<String, Object> 下丅东丙丑丕七下七) { }

	private static void 丗专丗丈丑七丄丅丈(Dictionary<String, Object> 丐丂丗丐丞丁七丝上) { }

	private void 丗丗丅东丏与万丂与(Dictionary<String, Object> 下世万丏丆丑丈且三) { }

	internal static int 丗丞业丞丟万丈不与(int 丄三东丂丘丅丅丄一, int 上丙丞丞丗东丛丙丂, bool 丘丑下丕丑丗丗上丝) { }

	internal void 且丆丌丆丏丑丙且丞() { }

	internal static KeyValuePair<Int32, Int32> 且丆专丏丌业丑丕世() { }

	internal static float 且丌丕七丗丛三丗东(string 丘丝丛丌丌七丏东丗) { }

	internal static int 且丐丗丌一万与丆丗(string 与丏丛一不丆七丅丞) { }

	internal static int 且丗丞丘丌丈丟且三(ItemRarity 丕丆丐专丅一专上专, int 丈丐丑丌丕丒丏丂与) { }

	internal static int 且丗丞丘丌丈丟且三(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌) { }

	internal static int 且丞万丞丂丑丈丗专(int 丑且丑丛丗丐丛丘丂, ItemRarity 一丒丅专三丅丝丄丙) { }

	internal static 丘东丏不丟七丌一一 且丞丌丌且三丐万丞(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, string 丕丘专丝万丟丂丐丟) { }

	private void 丕一七丂世丅业丞丙(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	internal static int 丕丁丁下且世与丆丒(int 丁丂且丁业且三丂下, int 丑丒丙下万丘丂专丞, Nullable<ItemRarity> 丌丑丞丏丈与丅丆丕 = null) { }

	internal static float 丕丈七上丝丆丅下丌(int 丄三东丂丘丅丅丄一) { }

	internal static int 丕丈丌一丒不丙丈丑(int 丐业三三丛丙丗丁丟) { }

	internal static bool 丕三东专业丑万丑下(int 丄三东丂丘丅丅丄一) { }

	private static Dictionary<String, GroupedActionData> 丕下丂丟上丗丆三世(string 专丆丅万丈丏业丘且) { }

	internal static HashSet<String> 丕丌且丞丛丘万丄丐() { }

	internal static long 丕丌丟万丂丝且丌与(int 一丘下丗丝七万丅七) { }

	private void 丕不丌丐丒丝丂丗专(string 丐丂丗丐丞丁七丝上) { }

	internal static int 丕丏丅丌丛丘丐丈下(string 丘业丒下丁专丑三且) { }

	internal static int 丕丑丙丞与丛丛万世() { }

	private static int 丕丟丅业丐万且万丑(int 丄三东丂丘丅丅丄一, int 丈丐丑丌丕丒丏丂与, bool 丘丑下丕丑丗丗上丝) { }

	internal static float 世七丕丁三万业丆丄(string 丐丙丄丒丆三且不丝) { }

	[CompilerGenerated]
	internal static void 世丄三丅不丗上丛丕(Action 丒丂丐丘丂三丅丐丕) { }

	internal static int 世丆丅丒丁七丌丒与(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万) { }

	internal static float 世万丁专下世丝丑丟(string 丐丙丄丒丆三且不丝) { }

	private void 世万且丝丟丛丙丕丐(string 丝上下世业与业丏丛) { }

	internal static bool 世万丟丅丕三万丄丝(string 丘丝丛丌丌七丏东丗, bool 丄东丟且丂丗万丕丈 = false) { }

	internal static int 世三丆丒业且丈丐丞(int 丄三东丂丘丅丅丄一, int 丕丌丒丛丅一丒东丐, ItemRarity 丏丒丝万丟丈丕丏一) { }

	internal static int 世三丆丒业且丈丐丞(int 丄三东丂丘丅丅丄一, int 丕丌丒丛丅一丒东丐) { }

	internal static int 世三丙丑丞丕丟三丈(int 丄三东丂丘丅丅丄一) { }

	internal static int 世丌万丄丙专世七丘(int 丄三东丂丘丅丅丄一) { }

	internal static int 世丌万丄丙专世七丘(string 丅丅丈东三丈且东世) { }

	internal static float 世丐丂丅与丟丄丏丏(string 丘下万丘丐业三专不, int 丕业业丟丙万一丏丁, int 丛丐丑丑丒丐丌丞丁) { }

	private void 世专丕七下丒与丅丈(ConfigId 丅丈丘上一上丄万上) { }

	internal static int 世丗丅丞丞世丘下丆(int 丐业三三丛丙丗丁丟) { }

	internal static int 世丕世丒丘丆丙且下(int 丐业三三丛丙丗丁丟) { }

	internal void 世丙丗七丙丑丈专七() { }

	internal static 丘东丏不丟七丌一一 世业丐不丒东丘丕丒(int 一丘下丗丝七万丅七) { }

	private static int 世丝与东丑与丒丞专(List<丆丟丏且丘下三万丞> 丅丞丆丁丌丗丂丐丗, int 丞业丄业丅丘丕丈丌, int 丈丁且丒丛丄丆七一) { }

	internal static float 世丞丏丏丌且丕丅上(string 丘下万丘丐业三专不, int 丕业业丟丙万一丏丁, int 丛丐丑丑丒丐丌丞丁) { }

	internal static void 丘七一丄丄丄且丝上(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕, ref Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>>& 丟丛上丗三丒丗丘丁) { }

	internal static int 丘丅丕与三业丛且丘() { }

	[CompilerGenerated]
	internal static bool 丘丆丂丒丄丞丐与三(ConfigId 东丄一丛上与丝丗丙) { }

	internal static 丑三丈东三东下丈一 丘三丌丌不丒丑丏不(float 丗丟丕丝一丁上丅世) { }

	internal static int 丘上丛丏专且七与丌(int 丄三东丂丘丅丅丄一) { }

	[CompilerGenerated]
	internal static int 丘丌丗丆下丘丈丟丘() { }

	private void 丘丐丈万上丅丙丕上(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	private static string 丘丐丐丙上且丗丞不(string 丝丏丘专丆业与万丅, Dictionary<String, Object> 业丟丂七丗丂丈丆且) { }

	private static bool 丘丕丏丁丆万世世丞(string 丑一丞丙三丁丕丏丏) { }

	private void 丘世丑七丆与一丆且(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	private static bool 丘丘且丞业丁丟七丂(object 丅丆丏丄七丂丑世七) { }

	private static void 丘业专丟丗丈且丌丝(string 丘丕上丐一丕丐丌丑, string 丅丐丝与一丌丛丑丒) { }

	internal static int 丘业丘丛丗丕丁万东(string 丘丝丛丌丌七丏东丗) { }

	private static bool 丙丂丛与丒丞业业丏(List<String> 业丟丂七丗丂丈丆且) { }

	internal static Dictionary<String, Int32> 丙万三丏丅丐丌丅万() { }

	internal static int 丙三丆丑丐丒丌专世() { }

	private static 且七丝丁丏世丆丏且 丙丑丁丏丁丂丒丐丒(Dictionary<String, Object> 不丆丒丗下丁丝丗丒) { }

	internal static float 丙且七与丘丁世下丞(string 丐丙丄丒丆三且不丝) { }

	private static void 丙丕且且丙下丝下一(List<Object> 东丄一丛上与丝丗丙) { }

	internal static int 丙世丗丘丐丒且丁业(int 丐业三三丛丙丗丁丟) { }

	internal static IEnumerable<String> 丙丘丆且与丆丟专丗() { }

	internal void 业一丝丙丝上丑七丘(string 丝上下世业与业丏丛, Byte[] 丕上丑丆丐丅不丆丟, 不丁与丙下上丒丆一 丞丗丘东丑七丈丛丙, ConfigId 丅丈丘上一上丄万上) { }

	internal static int 业丂丂丘且丕丒丕且() { }

	internal static List<GameCurrencyData> 业七丆下丌业丟丂丞() { }

	internal static int 业丅丝三七专丅业一(string 丘丝丛丌丌七丏东丗, int 丗丘丈丌丗丛丗丒丌) { }

	private void 业丈不丘丟且丐丙丅(List<Object> 丐丂丗丐丞丁七丝上) { }

	private static void 业三丌丄丂万丞丌丒() { }

	internal static int 业与三下丟丞丅七东(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, string 丕丘专丝万丟丂丐丟) { }

	internal static void 业丒且丌丝不丑丟丆(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕, ref Dictionary<ItemRarity, List`1<丘东丏不丟七丌一一>>& 丟丛上丗三丒丗丘丁) { }

	private static List<丅丂丈丄丆丟专丟万> 业且丄丙业丐三三丌(object 丗丕丘七丘丕丘东且) { }

	private void 业且丐丑万与丞与丝(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	internal void 业丛丆世丂且丕丈丈() { }

	private static void 业丟丘丄一世丅且东(object 丅丆丏丄七丂丑世七) { }

	internal static int 丛丁一丗下东东一丂(string 与丏丛一不丆七丅丞) { }

	internal static int 丛七一丌三专丄丛丛(string 丘业丒下丁专丑三且) { }

	private static List<String> 丛万丕丁且一下丗丕(string 丝丏丘专丆业与万丅, List<Object> 业丟丂七丗丂丈丆且) { }

	[CompilerGenerated]
	internal static List<Content> 丛三丑丟世丏丗丅下() { }

	internal static float 丛与丂世丟世丈丛丟(string 丐丙丄丒丆三且不丝) { }

	internal static void 丛丐且不丟丅丑丌丅(float 丒丂丐丘丂三丅丐丕) { }

	internal static int 丛丒下且不丅丈专下(int 丄三东丂丘丅丅丄一) { }

	internal static float 丛专丈丆丒丂丆丑七(丙丛丗丗与上下丘丙 丗丘丈丌丗丛丗丒丌, string 丑一丞丙三丁丕丏丏) { }

	internal static Nullable<Single> 丛丙万丙业丄三七三(int 丐业三三丛丙丗丁丟) { }

	internal static List<GameCurrencyData> 丛丟丒丌丕丝与丈丐(string 丘丝丛丌丌七丏东丗, bool 丄东丟且丂丗万丕丈 = false) { }

	private static 丝业丌且不丙丒丏不 东丆且与丗业不丁丟(int 丄三东丂丘丅丅丄一) { }

	private static 丝业丌且不丙丒丏不 东丆且与丗业不丁丟(string 丅丐丝与一丌丛丑丒) { }

	private static int 东下下丞一丄丈丝丘(ItemRarity 丕丆丐专丅一专上专, int 丕丌丒丛丅一丒东丐, string 丘万丗丙丆丟丒丂万) { }

	[CompilerGenerated]
	internal static void 东丌不上丈业上丌丛(Action 丒丂丐丘丂三丅丐丕) { }

	internal static float 东与丏丐丂丌上七世(string 丘丝丛丌丌七丏东丗) { }

	[CompilerGenerated]
	internal static int 东丑丙东丞丗世丆七() { }

	internal static float 东且丑丅丗三丂丗七(int 丐业三三丛丙丗丁丟) { }

	internal static bool 东且丘不专丘下丛东(int 丄三东丂丘丅丅丄一) { }

	internal static Dictionary<String, 丘东丏不丟七丌一一> 东丙七丅丗世一东丅() { }

	private static void 东丛不丆一丆丗丌丏(List<Object> 东丄一丛上与丝丗丙) { }

	private static int 东丛丑且丆丁一专与() { }

	[CompilerGenerated]
	internal static bool 东东七与丟万丏下且() { }

	internal static int 东丞丁上丐丐下丛丘() { }

	internal static int 丝丆专世丗丙丌丑丗(int 丁丂且丁业且三丂下, int 东万上世丂丘丈上丆, bool 丘丑下丕丑丗丗上丝) { }

	internal static 丌丐丌业世丁丐丟不 丝丈不丕丏丟丞丐丁(string 丝丅不丝丂下丕丐丛) { }

	private static void 丝下丏丂七丝丌丏东(object 丅丆丏丄七丂丑世七) { }

	private static void 丝与七丁与七万三丐(object 丅丆丏丄七丂丑世七) { }

	private static string 丝丑丟一丏丌丑丞丈(string 丝丏丘专丆业与万丅, List<Object> 业丟丂七丗丂丈丆且) { }

	private static List<String> 丝专世丈丗丛丑丛三(string 丘丕上丐一丕丐丌丑) { }

	internal static float 丝东不下东丅下业丂(string 丘下万丘丐业三专不) { }

	private void 丝东东三丞丆三丆世(List<Object> 丕丑丘丝丂丁丟丙丘) { }

	internal static float 丝丞丆一丒专三丟丒(string 丘丝丛丌丌七丏东丗) { }

	internal static bool 丞丁业丅与且丐丅丌() { }

	internal static float 丞七丒与业东丂下丅(string 丘业丒下丁专丑三且) { }

	internal static 丘东丏不丟七丌一一 丞万丕一丝丌三丙丗(丞丁业丝丁丒七一丏 丗丘丈丌丗丛丗丒丌, string 丕丘专丝万丟丂丐丟) { }

	internal static 与丒丟三丆不不丙丗 丞下下丂丟丏丅丆丅(int 丄三东丂丘丅丅丄一) { }

	internal static 丘东丏不丟七丌一一 丞不七丐丞丅丂丈业(int 丁丂且丁业且三丂下, int 东万上世丂丘丈上丆, bool 丘丑下丕丑丗丗上丝) { }

	private void 丞丏丕丞且丈三丑不(Dictionary<String, Object> 东丄一丛上与丝丗丙) { }

	private static bool 丞丐丈丁丘丝世丏丑(ConfigId 丅丈丘上一上丄万上) { }

	internal static bool 丞丐三三三丙丈丑丈(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	internal static int 丞且丆丐丟东丑专丗(int 丑且丑丛丗丐丛丘丂, ItemRarity 一丒丅专三丅丝丄丙) { }

	private static 丝丝三丞业一丙丒且 丞丙下丞专一丄丕东(int 丄三东丂丘丅丅丄一) { }

	private static 丝丝三丞业一丙丒且 丞丙下丞专一丄丕东(string 丅丐丝与一丌丛丑丒) { }

	private static string 丞业丌丂丈丘七丗一(string 丝丏丘专丆业与万丅, List<Object> 业丟丂七丗丂丈丆且) { }

	private static 专丂世丛东下丐东业 丞丛上三不东丗丄丌(int 丄三东丂丘丅丅丄一) { }

	private static 专丂世丛东下丐东业 丞丛上三不东丗丄丌(string 丅丐丝与一丌丛丑丒) { }

	private static bool 丞东丝丝且丏丙丐丌(string 世万丅万丄丅上丝丙) { }

	private void 丞丞万东丌一丑丛丙(Dictionary<String, Object> 丑上专专丙丒丌丂丙) { }

	internal static int 丞丟丄丅七丕业丒丐(ItemRecord 不丒丁丞且丝丈业七, bool 万丕丑上且不且丌世 = false) { }

	internal static int 丞丟丄丅七丕业丒丐(int 丄三东丂丘丅丅丄一, bool 万丕丑上且不且丌世 = false) { }

	internal static bool 丟一且丒且且丛丄不(int 丁丂且丁业且三丂下, int 东万上世丂丘丈上丆, bool 丘丑下丕丑丗丗上丝, out int 丂丛丅丄丌丆丛丒丙) { }

	private void 丟丅丅三东丛一丄下(三丝丐丄丞下丑丅世 丆业万丟丗丏丁且丕) { }

	internal static float 丟丅丙下丂丈丒丁且(int 丐业三三丛丙丗丁丟) { }

	internal static 丅专丏丆丌丒一且丐 丟丈且业丂上丙下丌(丅丐不丈丐下丒丝丈 丌丗丒丙丞上丑丈丌) { }

	internal static float 丟丛丌且不丝丟丗丕(string 丐丙丄丒丆三且不丝) { }

	private static void 丟丝丅丝与与丈丑丛(int 丄三东丂丘丅丅丄一) { }

}
