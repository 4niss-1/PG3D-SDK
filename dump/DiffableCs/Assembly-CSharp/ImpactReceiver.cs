//Type is in global namespace

public class ImpactReceiver : MonoBehaviour
{
	[SerializeField]
	private bool useNewSchemeConsole; //Field offset: 0x20
	[SerializeField]
	private bool useNewSchemePrefab; //Field offset: 0x21
	[Range(10, 150)]
	[SerializeField]
	internal float maxImpactMagnitude; //Field offset: 0x24
	private bool 丂丐与丅丙丂专丄与; //Field offset: 0x28
	[Range(0.2, 1)]
	[SerializeField]
	internal float impulsePerFrameMultiplier; //Field offset: 0x2C
	private CharacterController 世丁丂丄三丄丈万丌; //Field offset: 0x30
	private Vector3 下东丌丘丈丕丅且丞; //Field offset: 0x38
	private float 一丈丄不东世下丑丂; //Field offset: 0x44
	private float 业丄丅丞下且丆上丏; //Field offset: 0x48
	private float 不丙七下且丁丟丒三; //Field offset: 0x4C
	private Vector3 丏丁丛万丆丘丏丑丗; //Field offset: 0x50
	[CompilerGenerated]
	private 丒与丈丕丒一丈丏业 <下七丟丑丒丄万丞丑>k__BackingField; //Field offset: 0x5C
	private Transform 与上丏与下丛不东下; //Field offset: 0x60
	private FirstPersonControlSharp 丟三丒业世万丌丒丁; //Field offset: 0x68
	private Vector3 世专且丑丁一丙丈七; //Field offset: 0x70
	private Func<WeaponSounds, Collider, Vector3, bool> 不丛丁丗丗丄丑丁丛; //Field offset: 0x80
	private WeaponSounds 东丆不丑下丏丄三丝; //Field offset: 0x88
	private Vector3 丛专丆丒三丒三丑上; //Field offset: 0x90
	private HashSet<Collider> 丞丛丑业丒丑丟丙且; //Field offset: 0xA0
	[CompilerGenerated]
	private Action 丄七专丐丞下丘万不; //Field offset: 0xA8
	[CompilerGenerated]
	private Action 丗丄七丑丂丞丘丒丂; //Field offset: 0xB0
	private float 丘丗世一业且不丆丟; //Field offset: 0xB8
	private bool 丒丅丌丝世专丆下丘; //Field offset: 0xBC
	private bool 业一丂丄丒一丏丛丕; //Field offset: 0xBD

	public event Action 丄七专丐丞下丘万不
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action 丗丄七丑丂丞丘丒丂
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal 丒与丈丕丒一丈丏业 一世七东世专不丅丆
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 丌上下丂七丞丆且下
	{
		 get { } //Length: 450
	}

	private bool 东丁丟丌不万丐丈业
	{
		 get { } //Length: 126
	}

	public ImpactReceiver() { }

	[CompilerGenerated]
	public void add_OnImpactEndedAction(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnImpactFinishedAction(Action 丁丗世下七丒丑丏丒) { }

	public void AddImpact(丒与丈丕丒一丈丏业 与丕世且三丘丆与丐, Vector3 丑万世业专七丅丄丑, float 三丌丛丙业万丁不丒, float 专上丆丁丙丌丄丁丄 = 5, float 下丐丌丟丆丈丁丐丆 = 0.2, WeaponSounds 丁三丞丂丞与丝丞丝 = null, Func<WeaponSounds, Collider, Vector3, bool> 三丕专丈丌丙丞下东 = null) { }

	private void Awake() { }

	[CompilerGenerated]
	public void remove_OnImpactEndedAction(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnImpactFinishedAction(Action 丁丗世下七丒丑丏丒) { }

	private void Update() { }

	internal bool 一丌丗上丙七下丌丛() { }

	[CompilerGenerated]
	internal 丒与丈丕丒一丈丏业 丁丌丄丛丕且丆丌丁() { }

	internal void 丁丛丙丆丟丆七丛上(Vector3 丒东万东丁东丗丆丗) { }

	private void 三丙丞世不丆东丒丐() { }

	[CompilerGenerated]
	private void 下丝丕东与丘丗专七(丒与丈丕丒一丈丏业 丁丗世下七丒丑丏丒) { }

	private void 丏丂下万丐七东且上() { }

	private void 丏专丘专丛丕丛丘丏() { }

	internal void 丐与与万丞一专丏丐() { }

	private void 丕丄世一不丁丑丘三() { }

	private void 丕丞丂丄丛丙丁世丗() { }

	internal void 世业丅丏丐丄七丑专() { }

	internal void 丘丐东丘专丏世丟万() { }

	private void 丙丅丝上丘一丗丞丅() { }

	private bool 丝丅丈丑上丗东与丞() { }

}
