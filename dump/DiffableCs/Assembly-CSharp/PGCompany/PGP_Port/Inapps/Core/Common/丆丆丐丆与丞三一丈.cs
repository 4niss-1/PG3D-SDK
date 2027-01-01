namespace PGCompany.PGP_Port.Inapps.Core.Common;

public abstract class 丆丆丐丆与丞三一丈 : Store, 丞与七东丏丕丘丝下
{
	[CompilerGenerated]
	private sealed class 丄不与专上丅丙丙丟
	{
		public ProductDescription product; //Field offset: 0x10

		public 丄不与专上丅丙丙丟() { }

		internal bool 丙丛万下下丛上世丂(ProductDescription x) { }

	}

	[CompilerGenerated]
	private sealed class 世业三三业丟一丆下
	{
		public string transactionId; //Field offset: 0x10

		public 世业三三业丟一丆下() { }

		internal bool 世丘丒丒上丘丏丝三(ProductDescription x) { }

	}

	private readonly Dictionary<string, ICart> 丏下丄丛万东不丏丌; //Field offset: 0x58
	private readonly List<ProductDescription> 丁丗专丝丛丅世丟东; //Field offset: 0x60
	[CompilerGenerated]
	private ConnectionState <东专业七专丆三丅丈>k__BackingField; //Field offset: 0x68

	internal ConnectionState 丄万丐丅丏东七七东
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal abstract string 万业丄丛丁专丄业丙
	{
		 get { } //Length: 0
	}

	protected 丞与七东丏丕丘丝下 丞丙丆且丁东七丛七
	{
		 get { } //Length: 4
	}

	protected 丆丆丐丆与丞三一丈() { }

	public override void CheckEntitlement(ProductDefinition 丈丁丘七丟七万丛丏) { }

	public override void Connect() { }

	public override void FetchProducts(IReadOnlyCollection<ProductDefinition> 万上业且不丐丐下下) { }

	public override void FetchPurchases() { }

	public override void FinishTransaction(PendingOrder 丌丒丐东丂一七丆丟) { }

	public override void Purchase(ICart 上丕不下丝丟丞万丈) { }

	private void 七丂专丘丆丄万丁丆(丗丒世专丙丞丄丑东 一丂丈丅丗且上世丗) { }

	protected 丞与七东丏丕丘丝下 丅与不丆上丏与丕七() { }

	protected abstract void 丆且丈丌丒七七上丁(ProductDefinition 丈丁丘七丟七万丛丏, string 丏业且且东丘专业丆) { }

	private ICart 丌丛丈丄丕丗七丄丘(string 下丕丐丐丑且丗丏丐) { }

	private void 与丅丈丁丗丞不丂专(string 下丕丐丐丑且丗丏丐, string 业且丟丏丄丟丑万三, string 丂上丁万三丂专且东) { }

	private void 丏万丄专丗丕丛东东(List<ProductDescription> 万上业且不丐丐下下) { }

	private void 丗丞丙万七丑三丕丅(string 世业东丏三七丂丂丈) { }

	internal abstract string 且丌下与七丐丕丂三() { }

	private ICart 且专丟丞丙三丞丈丞(string 下丕丐丐丑且丗丏丐) { }

	protected abstract void 丕丞与专丘世丙丟丄(ReadOnlyCollection<ProductDefinition> 万上业且不丐丐下下) { }

	protected abstract void 业上丑世丐七丝且东(ProductDefinition 丈丁丘七丟七万丛丏, string 丂上丁万三丂专且东) { }

	[CompilerGenerated]
	private void 丛丅丅丟丌丘丕丐丁(ConnectionState 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal ConnectionState 丝下不丙与丑东丗丁() { }

}
