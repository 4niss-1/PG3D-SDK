//Type is in global namespace

public class BaseDummy : MonoBehaviour
{
	public enum 丁丈丂万丆丅丈专丄
	{
		AverageOnTier = 0,
		LowestOnTier = 1,
		HighestOnTier = 2,
	}

	public enum 七三下世丘东万不丒
	{
		None = 0,
		LowArmorOnTier = 1,
		TopArmorOnTier = 2,
	}

	[CompilerGenerated]
	private sealed class 万丏丗与丗下丛与三 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseDummy <>4__this; //Field offset: 0x20
		public bool poison; //Field offset: 0x28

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
		public 万丏丗与丗下丛与三(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 业丙丙业且专一世丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseDummy <>4__this; //Field offset: 0x20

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
		public 业丙丙业且专一世丏(int <>1__state) { }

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

	public float health; //Field offset: 0x20
	private float 丂丞丈丝丆丆与丅丗; //Field offset: 0x24
	public float awakeTime; //Field offset: 0x28
	public float hideTime; //Field offset: 0x2C
	private bool 丈丗丆丈上丆丕丅且; //Field offset: 0x30
	private bool 丏丆丑万万三丟东七; //Field offset: 0x31
	public bool flyTarget; //Field offset: 0x32
	public bool hidingTarget; //Field offset: 0x33
	private Animation 丆一专一与上丄丛与; //Field offset: 0x38
	private AudioSource 丁丒一丆七与丒丗丏; //Field offset: 0x40
	private float 东七丞丁丐世丌丑丆; //Field offset: 0x48
	private float 丑丄丅丅丗丐丒且丘; //Field offset: 0x4C
	public Collider[] colliders; //Field offset: 0x50
	public Transform armorArmLeft; //Field offset: 0x58
	public Transform armorArmRight; //Field offset: 0x60
	public Transform armorPoint; //Field offset: 0x68
	public 丁丈丂万丆丅丈专丄 healthType; //Field offset: 0x70
	public 七三下世丘东万不丒 armorType; //Field offset: 0x74
	public SkinnedMeshRenderer skinnedMesh; //Field offset: 0x78
	public Texture hitTexture; //Field offset: 0x80
	private Texture 不丏丘三丗三丛七丌; //Field offset: 0x88
	private Material 与丑与丂上丅且丑丅; //Field offset: 0x90
	public AudioClip hitSound; //Field offset: 0x98
	public AudioClip upSound; //Field offset: 0xA0
	public AudioClip downSound; //Field offset: 0xA8
	public Transform jetpackPoint; //Field offset: 0xB0
	public GameObject jetpackSounds; //Field offset: 0xB8
	public Transform explosionEffect; //Field offset: 0xC0

	public bool 七且丛业丝丏丑丘丒
	{
		 get { } //Length: 5
	}

	public BaseDummy() { }

	private void Awake() { }

	public bool get_isDead() { }

	private void OnDestroy() { }

	public void SetArmor(string 丈丈丑丝丕丙丄丞丙) { }

	public void SetTextureForBody(Texture 丁丘丛丘万东丝丙丏) { }

	private void Start() { }

	private void Update() { }

	internal void 丈一丑丏世丟专丑一(float 丛丁丈丗丘不丝丂丕, 七丙丗专丂丆丙专丗 丘业业上与丗丙丕万) { }

	private void 丈丐丒丆丗与丗世丈(int 丗与丙丗丌丅且丌丗) { }

	private void 丒一东丘丟业三丛丙() { }

	private void 且万丙丛丐丌上丛丄() { }

	[IteratorStateMachine(typeof(万丏丗与丗下丛与三))]
	private IEnumerator 丘丟丛丘一万业丏丕(bool 不丕一丏丁不丗东不) { }

	[IteratorStateMachine(typeof(业丙丙业且专一世丏))]
	private IEnumerator 丙专丑三万丂丄丁丑() { }

	private void 业丒不东上丂丂丁与() { }

	private void 丛万世万丝三丙丌丙() { }

}
