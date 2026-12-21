namespace RilisoftBot;

internal class SwitchLogicBaseBot : MonoBehaviour
{
	internal class LogicInfoBaseBot
	{
		public float percentHealth; //Field offset: 0x10
		public BaseBot baseBot; //Field offset: 0x18
		public float mechanicalTime; //Field offset: 0x20
		public AnimationClip clip; //Field offset: 0x28

		public LogicInfoBaseBot() { }

	}

	public List<LogicInfoBaseBot> listLogicMob; //Field offset: 0x20
	private List<LogicInfoBaseBot> 丆丁下丗七丛丐丄丟; //Field offset: 0x28
	public BotAiController botController; //Field offset: 0x30
	[CompilerGenerated]
	private Action<BaseBot> 丈丌丒上丙丈一丄万; //Field offset: 0x38
	[CompilerGenerated]
	private Action 丆丄丝专丁丑丏不丘; //Field offset: 0x40
	private BaseBot 不丅上丙三丐丌丗丒; //Field offset: 0x48
	public Animation animation; //Field offset: 0x50
	private float 专业一丘丟万丐世一; //Field offset: 0x58
	private bool 丆丌丐万七丛丕三丄; //Field offset: 0x5C

	internal event Action 丆丄丝专丁丑丏不丘
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<BaseBot> 丈丌丒上丙丈一丄万
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public SwitchLogicBaseBot() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private LogicInfoBaseBot 一下不丘丆东丗且下() { }

	[CompilerGenerated]
	internal void 丁丟丅丄丁专世丂丕(Action<BaseBot> 丒丂丐丘丂三丅丐丕) { }

	private void 万万与丑丘七下且且(BaseBot 三专三与丝丏不丏丟, float 丟丄丒万专丙且丄丙, bool 丗丂丕丞丅万丈丂丕 = true, 丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅 = 0) { }

	[CompilerGenerated]
	internal void 万丙丐丄丙丙丝东丘(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 与丈丝万丗丐丙万一(Action 丒丂丐丘丂三丅丐丕) { }

	private LogicInfoBaseBot 且丁丈丞丆丕丝丒丁() { }

	[CompilerGenerated]
	internal void 且专丐丙下三丏丑不(Action<BaseBot> 丒丂丐丘丂三丅丐丕) { }

	private void 丘业丂丝丙丌丘丙丝(LogicInfoBaseBot 与下丞东丝世七业一) { }

	private void 东丈丆丑丗丏丆丆丙(BaseBot 三专三与丝丏不丏丟, float 丁丝专东丗一丈七三) { }

}
