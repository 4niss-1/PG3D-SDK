namespace PGCompany.PGP_Port.Inapps.SteamModule;

internal sealed class 与丞且丙世不七丏丅 : 七丌且万丂七与世丆
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__15_0; //Field offset: 0x8
		public static Func<Boolean> <>9__16_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丈专万且三丅且丙万() { }

		internal bool 专业丒丙不业丁不丘() { }

	}

	[CompilerGenerated]
	private struct 丆丁丕丘世世丄丒丘 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public 与丞且丙世不七丏丅 <>4__this; //Field offset: 0x10
		public ProductDefinition product; //Field offset: 0x18
		private 丑世丒丂丈丝丝东丐 <>8__1; //Field offset: 0x20
		private string <steamId>5__2; //Field offset: 0x28
		private string <languageCode>5__3; //Field offset: 0x30
		private string <productId>5__4; //Field offset: 0x38
		private string <description>5__5; //Field offset: 0x40
		private int <serverPrice>5__6; //Field offset: 0x48
		private 业一一一丈世不七不 <initTransactionCallback>5__7; //Field offset: 0x50
		private Callback<GameOverlayActivated_t> <overlayCallback>5__8; //Field offset: 0x58
		private Callback<MicroTxnAuthorizationResponse_t> <microtransactionCallback>5__9; //Field offset: 0x60
		private 业一一一丈世不七不 <finalizeTransactionCallback>5__10; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x70
		private Awaiter<Int32> <>u__2; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 下丛丘丟丂丘丛丝丝 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		private 丌丗且业东丐世且东 <>8__1; //Field offset: 0x10
		public 与丞且丙世不七丏丅 <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丌丗且业东丐世且东
	{
		public string currency; //Field offset: 0x10

		public 丌丗且业东丐世且东() { }

		internal ProductDescription 丄上丑丈丗丟一丁丈(KeyValuePair<String, 丑丞不世丂业且丘与> kvp) { }

	}

	[CompilerGenerated]
	private sealed class 丑世丒丂丈丝丝东丐
	{
		public bool initTxnResponseReceived; //Field offset: 0x10
		public string orderIdInitTxn; //Field offset: 0x18
		public string transactionId; //Field offset: 0x20
		public bool microtransactionCallbackReceived; //Field offset: 0x28
		public bool overlayCallbackFired; //Field offset: 0x29
		public bool declinedInOverlay; //Field offset: 0x2A
		public Nullable<MicroTxnAuthorizationResponse_t> callbackResult; //Field offset: 0x30
		public bool finalizeTxnResponseReceived; //Field offset: 0x50
		public Nullable<Boolean> finalizeTxnResponseResult; //Field offset: 0x51

		public 丑世丒丂丈丝丝东丐() { }

		internal bool 七上丒上丒世丏丛丞() { }

		internal bool 七丒不且且七丈七丅() { }

		internal void 丈丏丐丙丌丘世丛丘(GameOverlayActivated_t pCallback) { }

		internal void 专一丘一三丕业且丙(MicroTxnAuthorizationResponse_t pCallback) { }

		internal void 丕下丞业丁丄业三丛(Dictionary<String, Object> response, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

		internal void 丙丘丞丛七丘丘丌丙(Dictionary<String, Object> response, Dictionary<Object, Object> request, List<Byte[]> attachments) { }

		internal bool 业世丈丄丐丟丅且丕() { }

		internal bool 丞丆丑不丏业丄下丌() { }

	}

	private const string 丌且丅业不且丗丆丄; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <丘万丞丐丁丅东丛丄>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private 丆三丐丏世七丗丏下 <七丕不丕丒七七世世>k__BackingField; //Field offset: 0x78

	private 丆三丐丏世七丗丏下 七丙丄世下与七丂丞
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal virtual string 丆丞且下丛丈专丈丟
	{
		internal get { } //Length: 44
	}

	private string 丌丄与世丏丂丅丏丗
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	internal 与丞且丙世不七丏丅() { }

	protected virtual void 丂东业丛丈丗丂丒一(ProductDefinition 丕上丙丆丒与丌丑丆, string 丟且东东丝丄万丙丂) { }

	private void 丅丆不三专专丂丄丝() { }

	[CompilerGenerated]
	private 丆三丐丏世七丗丏下 丆丛丂上丟丗不七丟() { }

	protected virtual void 万世丆丛丑丗世与三(ReadOnlyCollection<ProductDefinition> 业丕且丝下东三丌丄) { }

	protected virtual void 下丙万三丛一丄与丛(ProductDefinition 丕上丙丆丒与丌丑丆, string 丟丏专丒一丙丘三丌) { }

	private static string 丌下一丗东三一丅丛(丑丈丗不丛业丗丅丐 东丄一丛上与丝丗丙) { }

	[CompilerGenerated]
	private void 丌丗丐七丌丗丞三一(Dictionary<String, Object> 专丂业七三万东三且, Dictionary<Object, Object> 三丝丈一东丒丄丆世, List<Byte[]> 与丗且丙专丛丘世丘) { }

	[CompilerGenerated]
	private void 丐丆丒专丌丆上世专(丆三丐丏世七丗丏下 丒丂丐丘丂三丅丐丕) { }

	[AsyncStateMachine(typeof(下丛丘丟丂丘丛丝丝))]
	private UniTaskVoid 丑丘万三丕丒不丑丝() { }

	internal virtual string 世丟丁七丛丁丁丕丘() { }

	[CompilerGenerated]
	private string 丘丂丟万丕万丆丝丕() { }

	[AsyncStateMachine(typeof(丆丁丕丘世世丄丒丘))]
	private UniTaskVoid 东上下丛丗专万与丝(ProductDefinition 丕上丙丆丒与丌丑丆) { }

}
