//Type is in global namespace

public class PlayerDeadStackItem : MonoBehaviour
{
	public class DeadTypeSetting
	{
		[SerializeField]
		internal int typeDeadIndex; //Field offset: 0x10
		[SerializeField]
		internal 世丆业三下丟一丙丈 typeDead; //Field offset: 0x14
		[SerializeField]
		private PlayerDeadModelController deadModel; //Field offset: 0x18
		[SerializeField]
		private PlayerDeadModelController deadModelForLowDevice; //Field offset: 0x20
		[SerializeField]
		[Tooltip("Текстура растворения")]
		internal Texture dissolveTex; //Field offset: 0x28
		[SerializeField]
		[Tooltip("Размер линии растворения")]
		internal float dissolveLineSize; //Field offset: 0x30
		[SerializeField]
		[Tooltip("Цвет растворения")]
		internal Color dissolveColor; //Field offset: 0x34
		[SerializeField]
		[Tooltip("Скорость растворения")]
		internal float dissolveSpeed; //Field offset: 0x44
		[SerializeField]
		[Tooltip("Время растворения")]
		internal float dissolveTime; //Field offset: 0x48
		[SerializeField]
		[Tooltip("Время перед растворением")]
		internal float waitTimeBeforeDissolve; //Field offset: 0x4C
		[SerializeField]
		[Tooltip("Начальное значение растворения")]
		internal float dissolveStartValue; //Field offset: 0x50
		[SerializeField]
		[Tooltip("Текстур скина")]
		internal Texture skinTexture; //Field offset: 0x58
		[SerializeField]
		[Tooltip("Заполнить, если нужно включать дополнительные партиклы")]
		internal ParticleSystem particles; //Field offset: 0x60
		[SerializeField]
		[Tooltip("Цвет партикля")]
		internal Color particlesColor; //Field offset: 0x68
		[Header("Настройки физики")]
		[SerializeField]
		internal float impulseForceMultiplier; //Field offset: 0x78
		[SerializeField]
		internal Vector3 forceDirection; //Field offset: 0x7C
		[SerializeField]
		internal float impulseTorqueMultiplier; //Field offset: 0x88
		[SerializeField]
		internal Vector3 torqueAxis; //Field offset: 0x8C
		[SerializeField]
		internal bool isGravity; //Field offset: 0x98
		[SerializeField]
		internal bool isKinematic; //Field offset: 0x99

		internal PlayerDeadModelController DeadModel
		{
			internal get { } //Length: 144
		}

		internal DeadTypeSetting(世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, Color 丙丑丛万丅丑丛三丄) { }

		internal PlayerDeadModelController get_DeadModel() { }

		internal float 丛丗一丗丙业丐一丕() { }

		internal float 丞丁与丙下丈丝丁不() { }

	}

	[SerializeField]
	private DeadTypeSetting[] deathTypeSettings; //Field offset: 0x20
	private Transform 丟丁丒丌不且丝丅丙; //Field offset: 0x28
	private DeadTypeSetting 丛东丗丆丗不丙丆丂; //Field offset: 0x30
	[CompilerGenerated]
	private bool <且丗丆下万下丏丒七>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private RoyaleAvatar <丄丂丟丝丞丘丑上丐>k__BackingField; //Field offset: 0x40

	internal bool 七丌专下丂下上丞丐
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal RoyaleAvatar 丛丄丈三且丗与与专
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PlayerDeadStackItem() { }

	private void Awake() { }

	private void Update() { }

	[CompilerGenerated]
	private void 丁世东丄丂一三丆丑(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丂丟丑丝丏东丙丑三(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丈丕丄丏不专丅专七(Vector3 丈万一丗丕专丌丌丑, Vector3 丗三业丝不丐丐世丄, Vector3 丑丝丑丆丆业丌三丟, Quaternion 丗丈东丟七三丞丟且, int 丙丒丕丕丙丝丅丗丛, bool 专下丕丟专不丙东丌, Texture 丗丙与丟丑丙丈丏下, string 丕丘专丝万丟丂丐丟, RoyaleAvatar 不七不业丘丞业三丗 = null) { }

	[CompilerGenerated]
	internal bool 丈丙丘丛丙丑丁世与() { }

	internal Vector3 且丝丝丘丘丞丄丁上() { }

	[CompilerGenerated]
	internal RoyaleAvatar 丘七丑专丁丅万与一() { }

	[CompilerGenerated]
	private void 丘丙丘丕万丟丟丙丂(RoyaleAvatar 丒丂丐丘丂三丅丐丕) { }

}
