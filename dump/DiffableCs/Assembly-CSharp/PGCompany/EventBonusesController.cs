namespace PGCompany;

public class EventBonusesController : PhotonEventBehaviour, 业丐丌专七丞丙丘丌
{
	protected enum 丒丒丈专丒丆丁与丐
	{
		UpdateCountInEventBonus = 0,
		UpdateBonusesInBackpack = 1,
		AddEventBonus = 3,
		AddTemplateEventBonus = 4,
		UpdateTemplateEventBonusesCollected = 5,
		InitializeTemplateEventBonusesCollected = 6,
	}

	[CompilerGenerated]
	private static EventBonusesController <专且丈且下下丏上丂>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private GameObject _bonusPrefab; //Field offset: 0x30
	[CompilerGenerated]
	private Action<string, int, int> 丆上丌丁一上丈丂丄; //Field offset: 0x38
	protected Dictionary<int, EventBonus> 世丆丕万三一丂丄丁; //Field offset: 0x40
	private Dictionary<string, int> 丑七丏业世丄丕丛丒; //Field offset: 0x48

	internal event Action<string, int, int> 丆上丌丁一上丈丂丄
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal static EventBonusesController 丞丙丞丈东丝丛丅专
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public EventBonusesController() { }

	protected virtual void Awake() { }

	protected virtual void OnDestroy() { }

	public virtual bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void Start() { }

	protected void 丈丑世丛三丗丒业万(EventBonus 丏丑丗且三与丝上不) { }

	[CompilerGenerated]
	internal void 丈且下丁丞丄丟东丝(Action<string, int, int> 丁丗世下七丒丑丏丒) { }

	internal void 三丑丘世丑丁不丞丞() { }

	private void 下丂丘丂丄下丗世丕(int 不丟丏丑丆丄丝丛丑, int 丘丙丝与专丆东丞丘) { }

	internal int 与丂丁与丞一丆丘丌(string 丁丟丗一丁下丟不七) { }

	[CompilerGenerated]
	internal static EventBonusesController 与丟丏丏丌丛丟专丝() { }

	private void 丏丄丕且上丐丂丛丒() { }

	private void 丐世万丈世丅丄丂丛(string 丁丟丗一丁下丟不七, int 丘丙丝与专丆东丞丘) { }

	[CompilerGenerated]
	private static void 丑下丟东丌丟丕丝丑(EventBonusesController 丁丗世下七丒丑丏丒) { }

	private void 丕且丂丐丞丏丆一丐(int 七丌丌世一世丗万一, Vector3 丘丘丒下且七下丄丁, int 丘丙丝与专丆东丞丘, double 丞丗专世丘丈丄丘且) { }

	[CompilerGenerated]
	internal void 世丑丑丐三丑丙丛且(Action<string, int, int> 丁丗世下七丒丑丏丒) { }

}
