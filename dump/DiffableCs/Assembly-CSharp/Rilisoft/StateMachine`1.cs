namespace Rilisoft;

internal abstract class StateMachine`1 : VTableHolder
{
	public abstract class 丂丂丙丟东三丈丗万
	{
		protected StateMachine<T> 丄丄丅丐三专业丈丝; //Field offset: 0x0
		[CompilerGenerated]
		private T <丁丕丛下业世丐丁万>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private T <丞丛业丆东丈专七上>k__BackingField; //Field offset: 0x0

		public T 丅上三丂与丐丞丑丗
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public T 丗东丏下世丏丄丂丌
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public 丂丂丙丟东三丈丗万(T 丑丗丛专东丐下专丐, T 下丛丏且丒丕丄丒丕, StateMachine<T> 丒专丐不丌丄丙丆丂) { }

		public virtual void 丆一丘丂丐丙丕丗专() { }

		[CompilerGenerated]
		private void 与专丞七丄与下东丙(T 丁丗世下七丒丑丏丒) { }

		[CompilerGenerated]
		private void 丑丛不丟丌专一丐丝(T 丁丗世下七丒丑丏丒) { }

		[CompilerGenerated]
		public T 丒丞丅丂世丙丁丞东() { }

		[CompilerGenerated]
		public T 丛丆丕丄且丝世三七() { }

	}

	public abstract class 丝丌七上丘万万丕丗
	{
		protected StateMachine<T> 丄丄丅丐三专业丈丝; //Field offset: 0x0
		[CompilerGenerated]
		private T <丏万丆上丕东上丈不>k__BackingField; //Field offset: 0x0

		public T 丅丆丈下丗与丗丝丕
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public 丝丌七上丘万万丕丗(T 丅与丙丕丏丁丁丕丝, StateMachine<T> 丒专丐不丌丄丙丆丂) { }

		public virtual void In(T 丌丕丁三东三下丟一) { }

		public virtual void Out(T 专与与丒且丆丅丛丕) { }

		public virtual void Update() { }

		[CompilerGenerated]
		public T 丑丕世三丛丅丗丄三() { }

		protected void 丗东丏下世丏丄丂丌(T 下上丞丐专三丁三丕) { }

		[CompilerGenerated]
		private void 业丐丘与世三丂丆丟(T 丁丗世下七丒丑丏丒) { }

	}

	[SerializeField]
	[TextArea(5, 10)]
	private string _callHistory; //Field offset: 0x0
	private List<string> 丞万一上且三且专专; //Field offset: 0x0
	private int 一丆万万万丟世丗丝; //Field offset: 0x0
	private bool 丐丙丛丒丙丞丅丅世; //Field offset: 0x0
	private 丝丌七上丘万万丕丗<T, T> 丕万丈一上丛丈丟丑; //Field offset: 0x0
	private Dictionary<T, 丝丌七上丘万万丕丗<T, T>> 丑丐丆业丛丝上丆丝; //Field offset: 0x0
	private List<丂丂丙丟东三丈丗万<T, T>> 丕世专丙一丙东丁丞; //Field offset: 0x0
	[CompilerGenerated]
	private 丝丌七上丘万万丕丗<T, T> <丑专与丌下下丟丕丏>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action<T, T> 一与丑丗且丆丕不丕; //Field offset: 0x0

	public event Action<T, T> 一与丑丗且丆丕不丕
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public 丝丌七上丘万万丕丗<T, T> 丈世丆上丝丄丞一万
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool 丘世业专下与丞丒丒
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public StateMachine`1() { }

	[CompilerGenerated]
	public void add_OnStateChanged(Action<T, T> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public 丝丌七上丘万万丕丗<T, T> get_CurrentState() { }

	public bool get_Enabled() { }

	[CompilerGenerated]
	public void remove_OnStateChanged(Action<T, T> 丁丗世下七丒丑丏丒) { }

	public void set_Enabled(bool 丁丗世下七丒丑丏丒) { }

	public void To(T 丅与丙丕丏丁丁丕丝) { }

	[CompilerGenerated]
	private void 七业丌丟业万丆丟丕(丝丌七上丘万万丕丗<T, T> 丁丗世下七丒丑丏丒) { }

	protected void 丆上丄上不丒丌万专() { }

	protected virtual void 专丄丈丛丛丙一丗丂() { }

	protected StateMachine<T> 世丗丐专与丕丕丗丑(丂丂丙丟东三丈丗万<T, T> 下丟丞丂三丒三丞万) { }

	protected StateMachine<T> 丙丐且丝七丘下丗丛(丝丌七上丘万万丕丗<T, T> 下上丞丐专三丁三丕) { }

}
