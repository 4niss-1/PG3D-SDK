//Type is in global namespace

internal sealed class FortDamageableGenerator : PGBehaviour
{
	[SerializeField]
	private DamageableObject _damageableObject; //Field offset: 0x50
	[FormerlySerializedAs("_isInside")]
	[SerializeField]
	private BaseIsInside _isInsidePlayer; //Field offset: 0x58
	[SerializeField]
	private BaseIsInside _isInsideFortObject; //Field offset: 0x60
	private int 世下一丒不丘专丈与; //Field offset: 0x68
	[CompilerGenerated]
	private Action<Int32> 且丑丅专三与丄丐三; //Field offset: 0x70
	[CompilerGenerated]
	private Action<Boolean> 业丒下丌三与七七上; //Field offset: 0x78
	private bool 丘丌不丒一丅丛丅丆; //Field offset: 0x80
	[CompilerGenerated]
	private Action<Int32> 丝丂东下丒丏丆丂且; //Field offset: 0x88
	private int 下丕业且丘丏丘丙世; //Field offset: 0x90

	public event Action<Int32> 且丑丅专三与丄丐三
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<Boolean> 业丒下丌三与七七上
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<Int32> 丝丂东下丒丏丆丂且
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal DamageableObject 丆丐丂丙下丟上三下
	{
		internal get { } //Length: 5
	}

	public int 上上丂丆东丐丝七丂
	{
		 get { } //Length: 7
	}

	internal int 丏下丙上丛专丞丛丏
	{
		internal get { } //Length: 4
	}

	public FortDamageableGenerator() { }

	[CompilerGenerated]
	public void add_OnChangeMobCount(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_OnChangePlayerCount(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_OnEnterMyPlayer(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	private void Awake() { }

	public int get_NearCountEnemy() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_OnChangeMobCount(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_OnChangePlayerCount(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_OnEnterMyPlayer(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	private void Update() { }

	private void 丁丕丄丕不且丆丄专() { }

	internal bool 七世不丒七丂丗下丛() { }

	private void 丄丗东世专与丝丒丆() { }

	internal DamageableObject 丗丅丒丄丄不上七丘() { }

	private void 且丝丄丑不丆丂丆丗() { }

	internal int 世丘专丂丘专上丆丂() { }

}
