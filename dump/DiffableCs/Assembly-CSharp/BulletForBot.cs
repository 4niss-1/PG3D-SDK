//Type is in global namespace

internal sealed class BulletForBot : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 不丏丒一丞丘三丛丐 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BulletForBot <>4__this; //Field offset: 0x20
		public Vector3 force; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 不丏丒一丞丘三丛丐(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public delegate 与丈丘丞丞下丐丑丂
	{

		public 与丈丘丞丞下丐丑丂(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(GameObject 丞丗丆丆丆丏丛丅丏, Vector3 丆丐丗丐丅万丟不且, bool 丗丄丏丂丁上不丑下, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(GameObject 丞丗丆丆丆丏丛丅丏, Vector3 丆丐丗丐丅万丟不且, bool 丗丄丏丂丁上不丑下) { }

	}

	private float 下丙丄丘丘丐丐世不; //Field offset: 0x20
	private Vector3 丙丄丘东丝与七下丈; //Field offset: 0x24
	private bool 一丁丁丗丕上三丕丟; //Field offset: 0x30
	public string explosionName; //Field offset: 0x38
	private bool 三且丛丏三不丈上丕; //Field offset: 0x40
	private float 丗下专一专丐丑三丁; //Field offset: 0x44
	private Vector3 丒三丑丂业万丛丐丛; //Field offset: 0x48
	private bool 丗丄丏丂丁上不丑下; //Field offset: 0x54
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
	private Transform 不上丅丛丒东丙丘万; //Field offset: 0x78
	[CompilerGenerated]
	private bool <七丗丏世丂业一丝丛>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <世丁丁万七丁丙业三>k__BackingField; //Field offset: 0x81
	[SerializeField]
	private bool isCollisionWithSameTypeOfBulletEnabled; //Field offset: 0x82
	[CompilerGenerated]
	private 与丈丘丞丞下丐丑丂 丐七丙世万上丞万世; //Field offset: 0x88
	private Rigidbody 丁丛丌丌七下丕丟丑; //Field offset: 0x90
	private BaseBot 万丁丝丑丈丕丗丆且; //Field offset: 0x98

	public event 与丈丘丞丞下丐丑丂 丐七丙世万上丞万世
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	private Transform 丄丕丈丂丅丟丄丈七
	{
		 get { } //Length: 124
	}

	public bool 上丒一丕世丏丈丌丌
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool 东丛且丟丁丁丞与丙
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public BulletForBot() { }

	[CompilerGenerated]
	public void add_OnBulletDamage(与丈丘丞丞下丐丑丂 丁丗世下七丒丑丏丒) { }

	public void ApplyForceFroBullet(Vector3 丟丞丐下丆丐丌不与, Vector3 丆丗上一一丒丆下丑, bool 丕下丐丑下丈丘与丛, float 丏丛上东丙与丅下丑, Vector3 丗丁丅业丆丗丘世七, bool 丗丄丏丂丁上不丑下) { }

	[CompilerGenerated]
	public bool get_IsUse() { }

	[CompilerGenerated]
	public bool get_needDestroyByStop() { }

	private void OnCollisionEnter(Collision 世下丞丕丂专下不丙) { }

	private void OnTriggerEnter(Collider 世下丞丕丂专下不丙) { }

	[CompilerGenerated]
	public void remove_OnBulletDamage(与丈丘丞丞下丐丑丂 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_needDestroyByStop(bool 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	public void StartBullet(Vector3 丟丞丐下丆丐丌不与, Vector3 丆丗上一一丒丆下丑, float 丐丟下丗七丞丒丙丄, bool 丕下丐丑下丈丘与丛, bool 丗丄丏丂丁上不丑下) { }

	private void Update() { }

	private void 丂丘下丏万丒不丛三(bool 丁丒与丏七七丛下丝) { }

	private void 丈丙且丏不上丟不丈() { }

	private void 上上丟丗丝三丆专丂() { }

	[CompilerGenerated]
	private void 下丟一丙一丐丝丏丌(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(不丏丒一丞丘三丛丐))]
	private IEnumerator 不丞丆万丘丗世且丆(Vector3 三丌丛丙业万丁不丒) { }

	private void 丏专东业东业丂丘丆(GameObject 世丐不世不东万丘丈) { }

	private static string 丐丅丕丙下丛不丁丟(string 丐丆不丞丕东丂不一) { }

	private void 丑丁丘丙丌丌且丕三(GameObject 世下丞丕丂专下不丙) { }

	private void 丒丒一丌丞丐专下丝(bool 丁丒与丏七七丛下丝) { }

	private Transform 丛丞世丅丁丙丅与专() { }

	internal void 丟丘业丁丄业丟世一(BaseBot 丅丅丛丌一上世专业) { }

}
