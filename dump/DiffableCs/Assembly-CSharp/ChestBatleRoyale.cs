//Type is in global namespace

internal class ChestBatleRoyale : MonoBehaviour, 丙丁丒丆万丕丝丕丞
{
	[CompilerGenerated]
	private sealed class 丒丈丌世业万一下丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ChestBatleRoyale <>4__this; //Field offset: 0x20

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
		public 丒丈丌世业万一下丆(int <>1__state) { }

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
	private sealed class 丕与丈丒且丕丐东丐 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ChestBatleRoyale <>4__this; //Field offset: 0x20
		private float <timer>5__2; //Field offset: 0x28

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
		public 丕与丈丒且丕丐东丐(int <>1__state) { }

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

	public enum 丙丛丈专丗且一丞万
	{
		Small = 0,
		Big = 1,
		Royale = 2,
		AirDrop = 3,
		Gadget = 4,
	}

	public enum 东业不丐丟丆丒丛丟
	{
		Off = 0,
		Chest = 1,
		End = 2,
	}

	public enum 丟丏丆与丗与丁丂一
	{
		None = 0,
		Weapon = 1,
		Gadget = 2,
		Consumable = 3,
		Portalium = 4,
	}

	public 丙丛丈专丗且一丞万 typeChest; //Field offset: 0x20
	private 丒七丘专丝丈丁与丞 丗丄与丛丙丏丂不丆; //Field offset: 0x28
	public float sqrDistanceMin; //Field offset: 0x30
	public short index; //Field offset: 0x34
	public AudioClip brokenAudio; //Field offset: 0x38
	public Transform chest; //Field offset: 0x40
	private Vector3 丌丂上丟下丛丛丞丛; //Field offset: 0x48
	public GameObject chestSmoke; //Field offset: 0x58
	[HideInInspector]
	public 东业不丐丟丆丒丛丟 state; //Field offset: 0x60
	private bool 丌丘世丗丄一丘丙业; //Field offset: 0x64
	public bool isBonusUsed; //Field offset: 0x65
	private Coroutine 丙与七下丄七三丒且; //Field offset: 0x68
	[CompilerGenerated]
	private Transform <丌万下丘丒丌丕丌专>k__BackingField; //Field offset: 0x70
	private Animation 三丌且丛丙与丏丗业; //Field offset: 0x78
	private bool 丛且七世丘丅专丟三; //Field offset: 0x80
	private 下三且丘业业上丟丆 丈丌丅丟东万丁丝下; //Field offset: 0x88
	private AudioSource 丁丒一丆七与丒丗丏; //Field offset: 0x90
	private SkinnedMeshRenderer 丘上丁一丒丙丟上三; //Field offset: 0x98
	[SerializeField]
	private GameObject royaleChest; //Field offset: 0xA0
	[SerializeField]
	private GameObject royaleChestLow; //Field offset: 0xA8
	[SerializeField]
	private GameObject marker; //Field offset: 0xB0
	private Coroutine 业上丝丆丙丁上上专; //Field offset: 0xB8
	private float 丗七业丌丌丄丆丅东; //Field offset: 0xC0
	public float progressLockMineBonus; //Field offset: 0xC4
	private float 丒不丈专丞丌丏丄不; //Field offset: 0xC8
	private float 丂专丈丗不丞与丟丆; //Field offset: 0xCC
	private float 万丐丑丗万世与万丄; //Field offset: 0xD0
	private bool 万丗丙丛下不与丕丒; //Field offset: 0xD4
	private float 业丄丄专且丑世不丅; //Field offset: 0xD8
	private bool 丄丛三丄丄世七与丐; //Field offset: 0xDC
	[CompilerGenerated]
	private int <丒丐东专丅丁与丂万>k__BackingField; //Field offset: 0xE0

	internal Transform 一丂七丘丘丟丅丛下
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool 一上丒丗业一丙世业
	{
		 get { } //Length: 3
	}

	public int 丁世且与丛丑丗业东
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float 丆三丐专丅丟丅丙一
	{
		 get { } //Length: 9
	}

	public bool 丛丝一七七七世丄专
	{
		 get { } //Length: 17
		 set { } //Length: 4
	}

	public ChestBatleRoyale() { }

	public void ApplyDamage(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0, string 东与丑三丅丘业世东 = "", int 丑东丑丝丞三丙与世 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	private void Awake() { }

	public bool get_IsActiveChest() { }

	public bool get_isLivingTarget() { }

	public float get_maxHealth() { }

	[CompilerGenerated]
	public int get_moduleResistShownFrame() { }

	public float GetGamePlayForBaseGamePlay(int 丛丝丈丘专与与丅上, int 专东丘丙丂东一丄丘) { }

	public void HideForce() { }

	public bool IsDead() { }

	public bool IsEnemyTo(Player_move_c 丘丂三丕与丛东一业) { }

	private void OnDestroy() { }

	private void OnDrawGizmos() { }

	public void set_IsActiveChest(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_moduleResistShownFrame(int 丁丗世下七丒丑丏丒) { }

	public void SetBonusState() { }

	public void UpdateChest(bool 丒三丅世丕丟不下万, bool 丕丌丁丅丄丏丆丕丂, float 丘丕丆丅丙丌丗下丂, bool 丁丟丟万丌丆丑丝业, Vector3 东丌下一业丗七东丏, bool 丑丌丅丞丟世丙丑丗) { }

	[CompilerGenerated]
	internal Transform 万专业丌丝三丟丌业() { }

	internal void 丈丗万一丒丝丄丌丌(byte 七上业丄丙七三丏下) { }

	internal void 不丕与丗丑丅丞与丁(bool 丏不丆三东丒丘丏上) { }

	internal byte 与丛丑丈且丁不丅丒() { }

	internal 三万一丈丝丑三丝丞 丑丞世丒上丑丐下丐(int 丗丝一下丞一丏丛且) { }

	[IteratorStateMachine(typeof(丒丈丌世业万一下丆))]
	private IEnumerator 丒丈上丒丄万丐丏丆() { }

	internal void 丗丙丝下丆与三三丑(丒七丘专丝丈丁与丞 丗丄与丛丙丏丂不丆) { }

	[IteratorStateMachine(typeof(丕与丈丒且丕丐东丐))]
	private IEnumerator 且丏丒丌七丂业丕丟() { }

	private Transform 丛专丝且东与丒丅丞() { }

	[CompilerGenerated]
	private void 东丏上且七不丕且丂(Transform 丁丗世下七丒丑丏丒) { }

	internal int 丝一七丄丂丂丙丞丑() { }

}
