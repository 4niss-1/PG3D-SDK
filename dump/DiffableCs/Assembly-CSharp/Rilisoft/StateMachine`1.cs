namespace Rilisoft;

internal abstract class StateMachine : VTableHolder
{
	internal abstract class 丄丅丐丒丙一丙三万
	{
		protected StateMachine<T> 丟丈三丄丄业业东与; //Field offset: 0x0
		[CompilerGenerated]
		private T <丞丆丂三丙丝丘丄丏>k__BackingField; //Field offset: 0x0

		public private T 且丐世丆与丏七东丅
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public 丄丅丐丒丙一丙三万(T 七丟丙丗丝丝丟七丝, StateMachine<T> 丅且下丛一丏世丗不) { }

		public override void In(T 万丗一且丒万丕七丘) { }

		public override void Out(T 七丁丟丄专万丆上万) { }

		public override void Update() { }

		[CompilerGenerated]
		public T 三丐丘东丘丆丟上丁() { }

		[CompilerGenerated]
		private void 丘丂丗专丐下丕业丝(T 丒丂丐丘丂三丅丐丕) { }

		protected void 东且丗下专世且世丘(T 且专丆丑与丂丟不与) { }

	}

	internal abstract class 万不丙专上丆下业专
	{
		protected StateMachine<T> 丟丈三丄丄业业东与; //Field offset: 0x0
		[CompilerGenerated]
		private T <丄丐不丞丐丄丘东丒>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private T <丈丈丘丄上丅丐丌丞>k__BackingField; //Field offset: 0x0

		public private T 不丙东三丆丐东世世
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private T 东且丗下专世且世丘
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public 万不丙专上丆下业专(T 丘丞丏下且丛丒上丈, T 丟丛上丗三丒丗丘丁, StateMachine<T> 丅且下丛一丏世丗不) { }

		public override void 丁丄不丝丑下丟丏丝() { }

		[CompilerGenerated]
		private void 不丂丅丁丝丄丂业丕(T 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		public T 与丐业丗丕丛业世下() { }

		[CompilerGenerated]
		private void 丒不丁不上不下丄世(T 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		public T 丙丅丐丏丑丌与丘丟() { }

	}

	[SerializeField]
	[TextArea(5, 10)]
	private string _callHistory; //Field offset: 0x0
	private List<String> 丞丒下七世丐与丘丝; //Field offset: 0x0
	private int 三丝世丑与丈丕世丆; //Field offset: 0x0
	private bool 丅不丒丈一丈且丞丛; //Field offset: 0x0
	private 丄丅丐丒丙一丙三万<T, T> 丌万丏不丁专丘丐丁; //Field offset: 0x0
	private Dictionary<T, 丄丅丐丒丙一丙三万<T, T>> 丑丌丑丗东丛上丒丝; //Field offset: 0x0
	private List<万不丙专上丆下业专<T, T>> 一一丐专上与业丘丈; //Field offset: 0x0
	[CompilerGenerated]
	private 丄丅丐丒丙一丙三万<T, T> <丐丆世丞丘丆专万丐>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action<T, T> 丁一万上万东专丑丞; //Field offset: 0x0

	public event Action<T, T> 丁一万上万东专丑丞
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public bool 万丗丐丞丗东丝丈万
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public private 丄丅丐丒丙一丙三万<T, T> 三丄丄丝上丒丐专丄
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StateMachine`1() { }

	[CompilerGenerated]
	public void add_OnStateChanged(Action<T, T> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public 丄丅丐丒丙一丙三万<T, T> get_CurrentState() { }

	public bool get_Enabled() { }

	[CompilerGenerated]
	public void remove_OnStateChanged(Action<T, T> 丒丂丐丘丂三丅丐丕) { }

	public void set_Enabled(bool 丒丂丐丘丂三丅丐丕) { }

	public void To(T 七丟丙丗丝丝丟七丝) { }

	protected override void 丂丘丟一丂且丆上东() { }

	protected void 下业丅东一丅丈业丗() { }

	protected StateMachine<T> 东专三不丕丝上万丝(万不丙专上丆下业专<T, T> 丏丄下丌丟丅丈丏丕) { }

	protected StateMachine<T> 丟与世丏丑丅下专七(丄丅丐丒丙一丙三万<T, T> 且专丆丑与丂丟不与) { }

	[CompilerGenerated]
	private void 丟世万丌丆丌丑丄丑(丄丅丐丒丙一丙三万<T, T> 丒丂丐丘丂三丅丐丕) { }

}
