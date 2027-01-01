//Type is in global namespace

public class PlayerDeadStackItem : MonoBehaviour
{
	internal class DeadTypeSetting
	{
		[SerializeField]
		internal int typeDeadIndex; //Field offset: 0x10
		[SerializeField]
		internal 丈且丙丄下世丄世七 typeDead; //Field offset: 0x14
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
			 get { } //Length: 144
		}

		internal DeadTypeSetting(丈且丙丄下世丄世七 丆业东丄丈下不丝丅, Color 专七丒丗万专丞丞丌) { }

		internal PlayerDeadModelController get_DeadModel() { }

		internal float 丂丞与万丕丂丙万与() { }

		internal float 万与丟丘且丆丌丒丘() { }

	}

	[SerializeField]
	private DeadTypeSetting[] deathTypeSettings; //Field offset: 0x20
	private Transform 东万万一丛七丛丒东; //Field offset: 0x28
	private DeadTypeSetting 三与世万丝下丁上丆; //Field offset: 0x30
	[CompilerGenerated]
	private bool <不业世不一丘七万丟>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private RoyaleAvatar <与丑东与丕且东丆丆>k__BackingField; //Field offset: 0x40

	internal bool 下丌且三丛丟七不丝
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal RoyaleAvatar 丌专丘丈不一丑下东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PlayerDeadStackItem() { }

	private void Awake() { }

	private void Update() { }

	internal void 丄丑丅丄与丐与丑丅(bool 丁丗世下七丒丑丏丒) { }

	internal void 上丈下丆一上三丑丁(Vector3 一一丛与丝丝丅丞丏, Vector3 丂专专丘丗丕专丘丁, Vector3 丌丐丐万七丑丒万东, Quaternion 不专且丕三丏丏丟专, int 丆业东丄丈下不丝丅, bool 丞不上丕三丙专且丗, Texture 且一丝且万三丒丘不, string 东与丑三丅丘业世东, RoyaleAvatar 世丏且丛丄丈万万丁 = null) { }

	[CompilerGenerated]
	private void 与丁丂专丒丗世丏一(RoyaleAvatar 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal RoyaleAvatar 专丒丒丆丘且业丝一() { }

	[CompilerGenerated]
	internal bool 且丁丕丝东三丝丅万() { }

	[CompilerGenerated]
	private void 世丁丏万丙丐丙与丅(bool 丁丗世下七丒丑丏丒) { }

	internal Vector3 丘丐丙丅丝不丗丑丐() { }

}
