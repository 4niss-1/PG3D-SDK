namespace PGCompany;

internal sealed class ClanStoreBuffsController : PGBehaviour
{
	public struct BuffTimeExtendParams
	{
		[JsonProperty("et")]
		internal int ExpireTime; //Field offset: 0x0
		[JsonProperty("ite")]
		internal int IndexTimeToEnd; //Field offset: 0x4

		internal BuffTimeExtendParams(int 一丐且丗丅万丝三丑, int 丗七丗且丑丑下丁丅) { }

	}

	[CompilerGenerated]
	private sealed class 丟丘丒专东丙丅与下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 七丗丛丁丗与三不万 obtainItem; //Field offset: 0x20
		public ClanStoreBuffsController <>4__this; //Field offset: 0x60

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
		public 丟丘丒专东丙丅与下(int <>1__state) { }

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

	internal static readonly string 丅丆丐丕三丑业丕丘; //Field offset: 0x0
	internal static readonly string 丒世丌丘丈下下东七; //Field offset: 0x8
	internal static readonly List<String> 丕丛丗丄丑丌丒丑丌; //Field offset: 0x10
	internal static readonly Dictionary<String, 七丕丘丛丁丑世上业> 丕丁丂丆丅上丏丅丏; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 与万东丙丌丌丒丈丕; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<七丗丛丁丗与三不万> 专丕丅丂与丐上下丒; //Field offset: 0x28
	private static ClanStoreBuffsController 丏世丑丌且丂业丒世; //Field offset: 0x30
	[SerializeField]
	private Dictionary<Int32, BuffTimeExtendParams> _buffTimeExtend; //Field offset: 0x50
	private readonly Dictionary<Int32, 丗丕一万三丘丏丄丕> 丐丈丒丞丝丐丙丑丆; //Field offset: 0x58
	private readonly Dictionary<Int32, 丗丕一万三丘丏丄丕> 丂三丆三丅丙丁丑业; //Field offset: 0x60
	private readonly Dictionary<Int32, 丗丕一万三丘丏丄丕> 丅丄七万丛上专且丈; //Field offset: 0x68
	private readonly Dictionary<Int32, ClanStoreBuffSetting> 业且丗丘东丟丑丒七; //Field offset: 0x70
	[CompilerGenerated]
	private ClanStoreBuffsConfig <专三丆丛与下七一丝>k__BackingField; //Field offset: 0x78

	internal static event Action 与万东丙丌丌丒丈丕
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<七丗丛丁丗与三不万> 专丕丅丂与丐上下丒
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	private Dictionary<Int32, BuffTimeExtendParams> 丂东丑丅丁丐下丘丌
	{
		private get { } //Length: 43
	}

	internal List<丗丕一万三丘丏丄丕> 丈丏丛下丂丕与丙丌
	{
		internal get { } //Length: 1319
	}

	internal static ClanStoreBuffsController 下专专丆丞下东丂万
	{
		internal get { } //Length: 340
	}

	internal ClanStoreBuffsConfig 世丂丄丛丅与丟丏丛
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal List<丗丕一万三丘丏丄丕> 丘丝下丐专下上一上
	{
		internal get { } //Length: 95
	}

	private static ClanStoreBuffsController() { }

	public ClanStoreBuffsController() { }

	private void Awake() { }

	private void OnDestroy() { }

	internal List<丗丕一万三丘丏丄丕> 一三不丑丙业丛丆丙() { }

	internal void 丁七世与一丈丗业三(且丒丘丈上下一上丙 丌丈丗丏丕三专丄专) { }

	private void 七丑丕丕丝丕三丞七() { }

	private void 七丑丕丕丝丕三丞七(string 丞丌一丅丘丙丁下丂) { }

	[CompilerGenerated]
	internal static void 丄丗业丛万下丞三丘(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丄丞丛丌丏万东上七(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丅丏不丁上东丝丏丛() { }

	internal List<BuffData> 丅丝丑丈丑丌丗七丌() { }

	[IteratorStateMachine(typeof(丟丘丒专东丙丅与下))]
	private IEnumerator 丅丟业三下丈丘丂丂(七丗丛丁丗与三不万 丟丗丆丟与丕丆且下) { }

	private void 万不丅专丏丂丝丞专(object 丈丌与东不丁丌丏东, 不丄丟丐丙丘丈丕丟 世与丄不丕上世丄丆) { }

	internal ClanStoreBuffSetting 上丛不丌丅与下丘丙(int 丄三东丂丘丅丅丄一) { }

	private void 下业专下丄丂丝丗丕() { }

	internal int 丌丄丝业且世与下三() { }

	[CompilerGenerated]
	private void 与不丁丝丞专东三丏(ClanStoreBuffsConfig 丒丂丐丘丂三丅丐丕) { }

	internal static 且丄丂下丝丙丘业丒 丏专且丁与一丗丙丝() { }

	internal List<丗丕一万三丘丏丄丕> 丐一万丕丗且丈丒世() { }

	private void 丐与丅丅丗万丅丝与() { }

	private Dictionary<Int32, BuffTimeExtendParams> 丑丗一上业丂上上七() { }

	[CompilerGenerated]
	internal ClanStoreBuffsConfig 丒丙世上且丐世丏丙() { }

	internal static ClanStoreBuffsController 专丅丈丅丗七一丕丛() { }

	internal 丗丕一万三丘丏丄丕 丗丂丄业且丈丄丞一(int 丄三东丂丘丅丅丄一) { }

	internal void 丗丝丂丘且丆业下专(int 丄三东丂丘丅丅丄一) { }

	private void 世东丌丟丄丕丕丄丞(int 丄三东丂丘丅丅丄一, int 一丐且丗丅万丝三丑, int 丗七丗且丑丑下丁丅) { }

	private void 丘下丌丗丘丁丕丕丂() { }

	private void 丙丂与丐丌丛丅七与(丗丕一万三丘丏丄丕 丘丅丏丗业丄丏一丟, List<七丗丛丁丗与三不万> 丂丐与丑下丒丁世丆, 丑七万丄下丒丈丆一 东丄丝七丙丘不丕丏) { }

	internal bool 丙丅业与东丌丆丒东() { }

	internal static 且丄丂下丝丙丘业丒 丙丐世七丕丘七丈且() { }

	internal 丗丕一万三丘丏丄丕 丙世丗丗丅丁上东丆(int 丄三东丂丘丅丅丄一) { }

	private void 业丈七一丐丄业丛专(int 丄三东丂丘丅丅丄一) { }

	private void 业丈与丑丐丆丅丁丙() { }

	[CompilerGenerated]
	internal static void 东且丆七不专下丑丁(Action<七丗丛丁丗与三不万> 丒丂丐丘丂三丅丐丕) { }

	private void 丝丛丅丒丕丟丐丛丁() { }

	[CompilerGenerated]
	internal static void 丟世丕一丟丏丌专万(Action<七丗丛丁丗与三不万> 丒丂丐丘丂三丅丐丕) { }

}
