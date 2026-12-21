namespace PGCompany.PGP_Port.Inapps.Core.Common;

public abstract class 七丌且万丂七与世丆 : Store, 丑丟业一专下丑丐三
{
	[CompilerGenerated]
	private sealed class 东丕丕丗丗丑三专与
	{
		public ProductDescription product; //Field offset: 0x10

		public 东丕丕丗丗丑三专与() { }

		internal bool 与丅丒上丆丝丅上丗(ProductDescription x) { }

	}

	[CompilerGenerated]
	private sealed class 丞下丌世业丂丄丙丑
	{
		public string transactionId; //Field offset: 0x10

		public 丞下丌世业丂丄丙丑() { }

		internal bool 丗丁丗丌丞丕丞一三(ProductDescription x) { }

	}

	private readonly Dictionary<String, ICart> 丘丅丝丝丅世三业丁; //Field offset: 0x58
	private readonly List<ProductDescription> 丌东东丁丕三东丄且; //Field offset: 0x60
	[CompilerGenerated]
	private ConnectionState <丄丑丛上丟丙丂丒丏>k__BackingField; //Field offset: 0x68

	internal abstract string 丆丞且下丛丈专丈丟
	{
		internal get { } //Length: 0
	}

	internal ConnectionState 三三丟丂丆丅丛丙丂
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected 丑丟业一专下丑丐三 专不业丘万万下丅丕
	{
		 get { } //Length: 4
	}

	protected 七丌且万丂七与世丆() { }

	public virtual void CheckEntitlement(ProductDefinition 丕上丙丆丒与丌丑丆) { }

	public virtual void Connect() { }

	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> 业丕且丝下东三丌丄) { }

	public virtual void FetchPurchases() { }

	public virtual void FinishTransaction(PendingOrder 丒七丈丝东丙与三丞) { }

	public virtual void Purchase(ICart 东丘丕丁专丘三丕不) { }

	[CompilerGenerated]
	internal ConnectionState 丁一一丁丈东丅丘丐() { }

	private ICart 丁世东丒且丂丐丝丝(string 丞丏丞丂丛万丞丂且) { }

	protected abstract void 丂东业丛丈丗丂丒一(ProductDefinition 丕上丙丆丒与丌丑丆, string 丟且东东丝丄万丙丂) { }

	protected abstract void 万世丆丛丑丗世与三(ReadOnlyCollection<ProductDefinition> 业丕且丝下东三丌丄) { }

	private override void 丈丝一一业丑且丆丆(丙丏丆丑丅丒丝世世 丁丄丘丂丄万一丕上) { }

	protected abstract void 下丙万三丛一丄与丛(ProductDefinition 丕上丙丆丒与丌丑丆, string 丟丏专丒一丙丘三丌) { }

	private override void 与与丌三世且丈上丅(string 与丏丂万一丌不万丂) { }

	private override void 与丗丟丕丒丘丄丆丗(string 丞丏丞丂丛万丞丂且, string 丑丟丆丝丁丈东丕丗, string 丟且东东丝丄万丙丂) { }

	private ICart 丐专丘专丒丑七丙丄(string 丞丏丞丂丛万丞丂且) { }

	[CompilerGenerated]
	private void 丒丗业丛东丐世丛丑(ConnectionState 丒丂丐丘丂三丅丐丕) { }

	protected 丑丟业一专下丑丐三 丒丘专专丑丑万东一() { }

	internal abstract string 世丟丁七丛丁丁丕丘() { }

	private override void 丝万丂丆专丁丗业七(List<ProductDescription> 业丕且丝下东三丌丄) { }

}
