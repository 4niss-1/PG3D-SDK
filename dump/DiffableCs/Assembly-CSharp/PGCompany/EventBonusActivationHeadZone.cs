namespace PGCompany;

public class EventBonusActivationHeadZone : EventBonusHeadZone, 丂丘东丈三丏专丈专
{
	public enum 丒一丘上丆丂业丛一 : byte
	{
		Off = 1,
		Activation = 2,
		Activated = 3,
		Reload = 4,
	}

	[CompilerGenerated]
	private static Action<EventBonusActivationHeadZone, 丒一丘上丆丂业丛一> 丁一万上万东专丑丞; //Field offset: 0x0
	[SerializeField]
	private float radiusActivation; //Field offset: 0x38
	[SerializeField]
	private GameObject offEffect; //Field offset: 0x40
	[SerializeField]
	private GameObject activationEffect; //Field offset: 0x48
	[SerializeField]
	private GameObject activatedEffect; //Field offset: 0x50
	[SerializeField]
	private GameObject reloadEffect; //Field offset: 0x58
	private 丒一丘上丆丂业丛一 丑专丄丏丆丞三丄且; //Field offset: 0x60
	private double 丄丅丞东丏东一丒丌; //Field offset: 0x68
	private double 丁丆丂业下一不与丐; //Field offset: 0x70
	private 丑丞业丌丕丝丁三下 丙丗丙丆丅东丝上一; //Field offset: 0x78

	internal static event Action<EventBonusActivationHeadZone, 丒一丘上丆丂业丛一> 丁一万上万东专丑丞
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal double 丙丌丟丙丐三七丙丟
	{
		internal get { } //Length: 6
	}

	public EventBonusActivationHeadZone() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	[CompilerGenerated]
	internal static void 丁不丛上丐丐丑丕丟(Action<EventBonusActivationHeadZone, 丒一丘上丆丂业丛一> 丒丂丐丘丂三丅丐丕) { }

	private void 丅七丑下且丝丄丑丛() { }

	internal void 丈万丛丗丟丅世且丐(bool 丆丕且与丂丈丂丌上 = false) { }

	internal double 专且丕丗丙丑丕丘丕() { }

	protected virtual void 且专业一丝丕万丆丏() { }

	internal bool 且丝七世丌丗丐丄丆() { }

	[CompilerGenerated]
	internal static void 丕丂丆丐三且世不下(Action<EventBonusActivationHeadZone, 丒一丘上丆丂业丛一> 丒丂丐丘丂三丅丐丕) { }

	private void 丘丘丑丐丗丏丆丁丗(丒一丘上丆丂业丛一 且专丆丑与丂丟不与, double 且专丅丆七丅业丈丅) { }

	internal bool 丝丐一业不东一丂且(float 一丘丄一丆三丛丝丏, out float 丈丞丁丟不上丝丂丒) { }

}
