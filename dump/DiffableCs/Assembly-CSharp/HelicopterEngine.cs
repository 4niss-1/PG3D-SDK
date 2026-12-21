//Type is in global namespace

public class HelicopterEngine : TransportEngineBase
{
	public Transform body; //Field offset: 0x70
	public Transform centerOfMass; //Field offset: 0x78
	public BoxCollider[] skiColliders; //Field offset: 0x80
	public float minRotorForce; //Field offset: 0x88
	public float rotorForce; //Field offset: 0x8C
	public float maxRotorForce; //Field offset: 0x90
	public float tailRotorForce; //Field offset: 0x94
	public float rotorRotationVelocity; //Field offset: 0x98
	public float maxRotorSpeed; //Field offset: 0x9C
	public float startingDelayTime; //Field offset: 0xA0
	internal float 丆丘三世丕一上丞万; //Field offset: 0xA4
	private float 丄专丁丄丛专专一丝; //Field offset: 0xA8
	private bool 丟丙丆丆丐丒丏丒世; //Field offset: 0xAC
	private float 七丁丅丘不丅丑丗丅; //Field offset: 0xB0
	[Header("Настройки вертикального перемещения")]
	public float maxUpSpeed; //Field offset: 0xB4
	public float maxDownSpeed; //Field offset: 0xB8
	public float maxVerticalSpeedTime; //Field offset: 0xBC
	public float verticalSpeedLossTime; //Field offset: 0xC0
	public float descentDelayTime; //Field offset: 0xC4
	private float 上丆丏丞万丁不丌七; //Field offset: 0xC8
	private float 丕东丐丁丛丒世不丏; //Field offset: 0xCC
	private float 世一丒丁丞丁不专一; //Field offset: 0xD0
	private float 丐且丑丝丂丏业世丛; //Field offset: 0xD4
	private float 且且丘丞三丄丛丕丑; //Field offset: 0xD8
	[Header("Настройки вращения")]
	public float maxRotationSpeed; //Field offset: 0xDC
	public float maxRotationSpeedTime; //Field offset: 0xE0
	public float rotationSpeedLossTime; //Field offset: 0xE4
	private float 东丑丕丈丑丅不丑丆; //Field offset: 0xE8
	private float 与丕东丌与且丙业丂; //Field offset: 0xEC
	private float 丂丟专丛丈万上丐万; //Field offset: 0xF0
	private float 一丁与丆丒下丂丟丄; //Field offset: 0xF4
	[Header("Настройки горизонтального перемещения")]
	public float maxForwardSpeed; //Field offset: 0xF8
	public float maxBackwardSpeed; //Field offset: 0xFC
	public float maxHorizontalSpeedTime; //Field offset: 0x100
	public float horizontalSpeedLossTime; //Field offset: 0x104
	private float 世丁七丑上丑与丘丟; //Field offset: 0x108
	private float 且与丑丝且丟丞丘一; //Field offset: 0x10C
	private float 丒丈丘一且万三丌丑; //Field offset: 0x110
	private float 下下三丝下丌丏三七; //Field offset: 0x114
	private Vector3 丄丗一丑丐丘与丌七; //Field offset: 0x118
	private float 一丕丒丐万丝丐丞与; //Field offset: 0x124
	private float 下丕丆丕与业七丐丒; //Field offset: 0x128
	private float 专丈七丞丛丕丝丛万; //Field offset: 0x12C
	private bool 丕七丛丄丝丌万丐专; //Field offset: 0x130
	[CompilerGenerated]
	private float <专且丝丐三丝且丟丗>k__BackingField; //Field offset: 0x134
	[CompilerGenerated]
	private float <且丈丅丘丘专丝一下>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private float <丂丌丄丈丙不丂丞丑>k__BackingField; //Field offset: 0x13C
	[CompilerGenerated]
	private bool <丙世丁丂上丑丒上丏>k__BackingField; //Field offset: 0x140
	private HelicopterController 东东世东丆三丄丆丌; //Field offset: 0x148

	internal bool 七世不丒七丂丗下丛
	{
		internal get { } //Length: 45
	}

	private float 下与丛且不丒一东业
	{
		[CompilerGenerated]
		private get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	private float 不丝丘丕丁丅丟一七
	{
		[CompilerGenerated]
		private get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal bool 专且丂丑东万丕丌丁
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private float 丘丄丏专东丛丏丑丞
	{
		[CompilerGenerated]
		private get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal virtual float 丞丐丝丑东世丂丘丌
	{
		internal get { } //Length: 9
	}

	public HelicopterEngine() { }

	protected virtual void Awake() { }

	private void FixedUpdate() { }

	private void Start() { }

	private void Update() { }

	[CompilerGenerated]
	private float 丂且不丑丘且丈丆丈() { }

	internal bool 丄上世丗三一上丟丛() { }

	[CompilerGenerated]
	private void 不一丌三丁丆丕丈与(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private float 丏七丏一丂丕丟丆丘() { }

	private void 丑专东丒丝世丅丒三(Transform 丗丌一丄业七丐丕下, Vector3 下丅下丘业丞上丆七) { }

	private void 专丑丝七下一丑专丝(float 万丙上丗丙丅七丄丕, float 丌上七丏丂且万丝丑, float 专丁丆下丂且丂下且) { }

	[CompilerGenerated]
	private void 专世三与丘一不与专(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丗丄丌丙丐丑丙丞丂() { }

	private void 丗丞丝与一东丂七丂(float 万丙上丗丙丅七丄丕, float 丌上七丏丂且万丝丑, float 专丁丆下丂且丂下且) { }

	internal void 丗丞丝与一东丂七丂(七丄丄丌世丐丐丟丆 丗丕丘丞丙东丟丏世) { }

	private void 丕三与业七一丞万万() { }

	[CompilerGenerated]
	private void 世丁丙丁世丄一东一(float 丒丂丐丘丂三丅丐丕) { }

	private void 丙丁丌世丙万丁七丙(float 万丙上丗丙丅七丄丕) { }

	private void 丙丗丒丄万万丁丟丄() { }

	[CompilerGenerated]
	internal bool 东不不且丌丐丝三丂() { }

	[CompilerGenerated]
	private float 丞丈丄丏丘三丁万三() { }

	[CompilerGenerated]
	private void 丞丘丐丞万一与不丑(float 丒丂丐丘丂三丅丐丕) { }

	internal virtual float 丟丄上丑万丆专丝丂() { }

}
