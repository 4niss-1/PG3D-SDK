//Type is in global namespace

internal sealed class BulletForBot : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 下下丒丄不七且丛丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BulletForBot <>4__this; //Field offset: 0x20
		public Vector3 force; //Field offset: 0x28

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
		public 下下丒丄不七且丛丅(int <>1__state) { }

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

	internal sealed class 东上丘且丌丝丛丈丈 : MulticastDelegate
	{

		public 东上丘且丌丝丛丈丈(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(GameObject 丅丐且不下丈丗七世, Vector3 东专丌丛丅三丄丗下, bool 丕且丞丟丁丆丈世丘, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(GameObject 丅丐且不下丈丗七世, Vector3 东专丌丛丅三丄丗下, bool 丕且丞丟丁丆丈世丘) { }

	}

	private float 且丐丙丙丅专丞丁丘; //Field offset: 0x20
	private Vector3 丆丟丞丙下世丄丝丕; //Field offset: 0x24
	private bool 世上七丏丌且丑丐丙; //Field offset: 0x30
	public string explosionName; //Field offset: 0x38
	private bool 上丒丟且丂丝丆丏丑; //Field offset: 0x40
	private float 下丁不丅丂且丌丆东; //Field offset: 0x44
	private Vector3 不不丕不丗一东丟丒; //Field offset: 0x48
	private bool 丕且丞丟丁丆丈世丘; //Field offset: 0x54
	[Header("Impulse")]
	public float radius; //Field offset: 0x58
	public float forceImpulse; //Field offset: 0x5C
	[Range(0, 1)]
	public float minForcePercent; //Field offset: 0x60
	[Range(0, 1)]
	public float maxForcePercent; //Field offset: 0x64
	public float lifeTime; //Field offset: 0x68
	public float gravitrapDps; //Field offset: 0x6C
	public float gravitrapRadius; //Field offset: 0x70
	public float gravitrapDuration; //Field offset: 0x74
	private Transform 世丙一丑丐上上下丑; //Field offset: 0x78
	[CompilerGenerated]
	private bool <丂丄一丛三丞丛世七>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <丝七丝丕东丈万丆下>k__BackingField; //Field offset: 0x81
	[SerializeField]
	private bool isCollisionWithSameTypeOfBulletEnabled; //Field offset: 0x82
	[CompilerGenerated]
	private 东上丘且丌丝丛丈丈 丑丙业丑丕业万丝三; //Field offset: 0x88
	private Rigidbody 丛丐业丗丁丁丙世丏; //Field offset: 0x90
	private BaseBot 丌丅丗丑万且丌丂丅; //Field offset: 0x98

	public event 东上丘且丌丝丛丈丈 丑丙业丑丕业万丝三
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public private bool 一丁丈丟不丈丄世一
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool 丅与丒丐丅丅上丅业
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private Transform 丆丈丟下丏丗下丟下
	{
		private get { } //Length: 124
	}

	public BulletForBot() { }

	[CompilerGenerated]
	public void add_OnBulletDamage(东上丘且丌丝丛丈丈 丒丂丐丘丂三丅丐丕) { }

	public void ApplyForceFroBullet(Vector3 世丄丈丄丅且专丅丗, Vector3 丒丘与丟丘上丛下且, bool 七七丏丅丅丈丞丅丆, float 且丌丙专丒七丗丙业, Vector3 丌丗丘且万丞专不且, bool 丕且丞丟丁丆丈世丘) { }

	[CompilerGenerated]
	public bool get_IsUse() { }

	[CompilerGenerated]
	public bool get_needDestroyByStop() { }

	private void OnCollisionEnter(Collision 不丟丄三丂万一丄一) { }

	private void OnTriggerEnter(Collider 不丟丄三丂万一丄一) { }

	[CompilerGenerated]
	public void remove_OnBulletDamage(东上丘且丌丝丛丈丈 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void set_needDestroyByStop(bool 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	public void StartBullet(Vector3 世丄丈丄丅且专丅丗, Vector3 丒丘与丟丘上丛下且, float 丛丛业与丗丂丑丅丘, bool 七七丏丅丅丈丞丅丆, bool 丕且丞丟丁丆丈世丘) { }

	private void Update() { }

	internal void 丁丂丕且丈下丏万且(BaseBot 东与丕丙丘丏丕丆丟) { }

	private static string 丂丝丞与万且上丘丂(string 丆万丘丑七专丆七且) { }

	[CompilerGenerated]
	private void 丄不丞丘丑丑专丐丕(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丅丛丈丘专专丗且丘() { }

	private void 下丅东丙上丙下丘丙(GameObject 丗丛与丝丂丟业上丗) { }

	private void 与丞丈丈丛丗丆丗且(GameObject 不丟丄三丂万一丄一) { }

	private void 丒丛丛一丞丁丞丈丟(bool 丙丆万一丁且丕丆丌) { }

	private Transform 专丐丈七丅丌且丆丂() { }

	private void 且下东丕专丄万丟丛() { }

	private void 丘丏且丈上丏丌丌丝(bool 丙丆万一丁且丕丆丌) { }

	[IteratorStateMachine(typeof(下下丒丄不七且丛丅))]
	private IEnumerator 丞丟丝丘下且丞丆世(Vector3 东三丅东丂下丐与世) { }

}
