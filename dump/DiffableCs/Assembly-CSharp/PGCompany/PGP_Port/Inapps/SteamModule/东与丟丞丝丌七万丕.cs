namespace PGCompany.PGP_Port.Inapps.SteamModule;

internal sealed class 东与丟丞丝丌七万丕 : 丆丆丐丆与丞三一丈
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool> <>9__15_0; //Field offset: 0x8
		public static Func<bool> <>9__16_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 七丟不一丛专丑丄上() { }

		internal bool 丗丂丁不世与一丕上() { }

	}

	[CompilerGenerated]
	private struct 丈丌丐丂丆丐下专世 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		private 专丅专丟世一丛丌世 <>8__1; //Field offset: 0x10
		public 东与丟丞丝丌七万丕 <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 丌三丌万且世丟上丒
	{
		public bool initTxnResponseReceived; //Field offset: 0x10
		public string orderIdInitTxn; //Field offset: 0x18
		public string transactionId; //Field offset: 0x20
		public bool microtransactionCallbackReceived; //Field offset: 0x28
		public bool overlayCallbackFired; //Field offset: 0x29
		public bool declinedInOverlay; //Field offset: 0x2A
		public Nullable<MicroTxnAuthorizationResponse_t> callbackResult; //Field offset: 0x30
		public bool finalizeTxnResponseReceived; //Field offset: 0x50
		public Nullable<bool> finalizeTxnResponseResult; //Field offset: 0x51

		public 丌三丌万且世丟上丒() { }

		internal bool 丁丈专丆丈丏七丑世() { }

		internal bool 丂不丆丁专丒丕丟丞() { }

		internal void 七与七丏丝不丂世三(GameOverlayActivated_t pCallback) { }

		internal void 丆丈丛丄丏不世下丘(Dictionary<string, object> response, Dictionary<object, object> request, List<byte[]> attachments) { }

		internal bool 三万专下丆丟一丟专() { }

		internal bool 三丏丐下不业丑丁丕() { }

		internal void 上三丁万三丈业丈与(MicroTxnAuthorizationResponse_t pCallback) { }

		internal void 东业丝丝丅下万下专(Dictionary<string, object> response, Dictionary<object, object> request, List<byte[]> attachments) { }

	}

	[CompilerGenerated]
	private struct 丑不丂丌丅丒丆丁专 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public 东与丟丞丝丌七万丕 <>4__this; //Field offset: 0x10
		public ProductDefinition product; //Field offset: 0x18
		private 丌三丌万且世丟上丒 <>8__1; //Field offset: 0x20
		private string <steamId>5__2; //Field offset: 0x28
		private string <languageCode>5__3; //Field offset: 0x30
		private string <productId>5__4; //Field offset: 0x38
		private string <description>5__5; //Field offset: 0x40
		private int <serverPrice>5__6; //Field offset: 0x48
		private 丗丞丄丏丘上丐万世 <initTransactionCallback>5__7; //Field offset: 0x50
		private Callback<GameOverlayActivated_t> <overlayCallback>5__8; //Field offset: 0x58
		private Callback<MicroTxnAuthorizationResponse_t> <microtransactionCallback>5__9; //Field offset: 0x60
		private 丗丞丄丏丘上丐万世 <finalizeTransactionCallback>5__10; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x70
		private Awaiter<int> <>u__2; //Field offset: 0x80

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class 专丅专丟世一丛丌世
	{
		public string currency; //Field offset: 0x10

		public 专丅专丟世一丛丌世() { }

		internal ProductDescription 丁丛丐东专业上丟丞(KeyValuePair<string, 东丄丒三丒丆与丙丙> kvp) { }

	}

	private const string 七丒丌丟丞丌丝丅世; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <上丞专丏世丗丕丐丞>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private 与与专与丕丕且丄且 <专丟三丑丛下世丛丘>k__BackingField; //Field offset: 0x78

	private string 丅丂丐丌下丌丙七七
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal override string 万业丄丛丁专丄业丙
	{
		 get { } //Length: 44
	}

	private 与与专与丕丕且丄且 专丄东丗不丐万丛万
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal 东与丟丞丝丌七万丕() { }

	private void 丅世丌丈上丑一不丗() { }

	protected override void 丆且丈丌丒七七上丁(ProductDefinition 丈丁丘七丟七万丛丏, string 丏业且且东丘专业丆) { }

	private static string 丆业丘且丗丌一丕丄(一七丕一丂丝世丛三 丈丑丛且丌丄上东丄) { }

	[CompilerGenerated]
	private 与与专与丕丕且丄且 丈丘丐丈丞丕与业丛() { }

	[CompilerGenerated]
	private void 下丕下丌三业丕丕万(Dictionary<string, object> 丁丂丈万且丂不丟丌, Dictionary<object, object> 丝一丗丂万丂下七丂, List<byte[]> 下下与丕丛丟丘专丘) { }

	[AsyncStateMachine(typeof(丈丌丐丂丆丐下专世))]
	private UniTaskVoid 不丘丘且丆丒世丙丐() { }

	[CompilerGenerated]
	private void 丐丂丈不丑丙上丆专(与与专与丕丕且丄且 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private string 专丘丑东万上万下丒() { }

	internal override string 且丌下与七丐丕丂三() { }

	protected override void 丕丞与专丘世丙丟丄(ReadOnlyCollection<ProductDefinition> 万上业且不丐丐下下) { }

	protected override void 业上丑世丐七丝且东(ProductDefinition 丈丁丘七丟七万丛丏, string 丂上丁万三丂专且东) { }

	[AsyncStateMachine(typeof(丑不丂丌丅丒丆丁专))]
	private UniTaskVoid 丝丗丝不一上业上丈(ProductDefinition 丈丁丘七丟七万丛丏) { }

}
