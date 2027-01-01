//Type is in global namespace

internal class DamageableObjectWithoutDeath : MonoBehaviour, 丙丁丒丆万丕丝丕丞, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class 丝七一东三七丅丑丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DamageableObjectWithoutDeath <>4__this; //Field offset: 0x20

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
		public 丝七一东三七丅丑丁(int <>1__state) { }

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
	private Action<float> 丝丗一丟专丐丟丏丐; //Field offset: 0x20
	[SerializeField]
	private PhotonView _photonView; //Field offset: 0x28
	[SerializeField]
	private BotChangeDamageMaterial _botChangerMaterial; //Field offset: 0x30
	[SerializeField]
	private bool enemyForMyPlayerToo; //Field offset: 0x38
	[CompilerGenerated]
	private int <丒丐东专丅丁与丂万>k__BackingField; //Field offset: 0x3C

	internal event Action<float> 丝丗一丟专丐丟丏丐
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public bool 一上丒丗业一丙世业
	{
		 get { } //Length: 3
	}

	public Transform 一丘丕丂与丐丘丅丂
	{
		 get { } //Length: 35
	}

	public int 丁世且与丛丑丗业东
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float 丆三丐专丅丟丅丙一
	{
		 get { } //Length: 4
	}

	public DamageableObjectWithoutDeath() { }

	public void ApplyDamage(float 下丝七丗业丁丒三一, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0, string 东与丑三丅丘业世东 = "", int 丑东丑丝丞三丙与世 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	public bool get_isLivingTarget() { }

	public float get_maxHealth() { }

	[CompilerGenerated]
	public int get_moduleResistShownFrame() { }

	public Transform get_transform() { }

	public void GetDamageRPC(float 丄丄丅丁丙丌丁丞丞) { }

	public bool IsDead() { }

	public bool IsEnemyTo(Player_move_c 丘丂三丕与丛东一业) { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	[CompilerGenerated]
	public void set_moduleResistShownFrame(int 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	[IteratorStateMachine(typeof(丝七一东三七丅丑丁))]
	private IEnumerator 丆丈丝丐上丙世丄丑() { }

	private void 丈一丑丏世丟专丑一(float 丄丄丅丁丙丌丁丞丞) { }

	[CompilerGenerated]
	internal void 专丗万丅且丗丆丌上(Action<float> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丙七丌万丆与丏丘丝(Action<float> 丁丗世下七丒丑丏丒) { }

}
