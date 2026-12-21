namespace PGCompany;

public class EventBonusesController : PhotonEventBehaviour, 丂丘东丈三丏专丈专
{
	internal enum 与丞七不丑丌丕丘丂 : byte
	{
		UpdateCountInEventBonus = 0,
		UpdateBonusesInBackpack = 1,
		AddEventBonus = 3,
		AddTemplateEventBonus = 4,
		UpdateTemplateEventBonusesCollected = 5,
		InitializeTemplateEventBonusesCollected = 6,
	}

	[CompilerGenerated]
	private static EventBonusesController <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private GameObject _bonusPrefab; //Field offset: 0x30
	[CompilerGenerated]
	private Action<String, Int32, Int32> 丝东丞丏且三丛丒丅; //Field offset: 0x38
	protected Dictionary<Int32, EventBonus> 丆世丛东一丅丅且丐; //Field offset: 0x40
	private Dictionary<String, Int32> 丁专业与丐丆丏丒东; //Field offset: 0x48

	internal event Action<String, Int32, Int32> 丝东丞丏且三丛丒丅
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal static EventBonusesController 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public EventBonusesController() { }

	protected override void Awake() { }

	protected override void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void Start() { }

	internal int 七上东丛东丗丐丈丄(string 东一丒丛一丄世不丆) { }

	private void 七丐上丅丒丝丟下上(string 东一丒丛一丄世不丆, int 世丟下丝万丆丂且与) { }

	protected void 丈丈丘丗丞丏丟丟丏(EventBonus 丆丕东丛万业丗业下) { }

	private void 三丝上丐丌丟万丄万(int 丅丐丝与一丌丛丑丒, int 世丟下丝万丆丂且与) { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(EventBonusesController 丒丂丐丘丂三丅丐丕) { }

	internal void 丑且专丛世与丄丌丛() { }

	[CompilerGenerated]
	internal static EventBonusesController 专丅丈丅丗七一丕丛() { }

	[CompilerGenerated]
	internal void 丗且专丁上业上丒七(Action<String, Int32, Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丕业丅三丕丌专下三(Action<String, Int32, Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 世专丐丕不丐丝专世(int 丗丑丏丛丒专丈丞东, Vector3 七万丁丞丒丒丘丛万, int 世丟下丝万丆丂且与, double 丞丝丁世丐丗不丄东) { }

	private void 丘不不专业丘与专不() { }

}
