namespace RilisoftBot;

internal class SwitchLogicBaseBot : MonoBehaviour
{
	public class LogicInfoBaseBot
	{
		public float percentHealth; //Field offset: 0x10
		public BaseBot baseBot; //Field offset: 0x18
		public float mechanicalTime; //Field offset: 0x20
		public AnimationClip clip; //Field offset: 0x28

		public LogicInfoBaseBot() { }

	}

	public List<LogicInfoBaseBot> listLogicMob; //Field offset: 0x20
	private List<LogicInfoBaseBot> 丗东东三丝东丏不丈; //Field offset: 0x28
	public BotAiController botController; //Field offset: 0x30
	[CompilerGenerated]
	private Action<BaseBot> 丁下东七丑丟上丅一; //Field offset: 0x38
	[CompilerGenerated]
	private Action 丈丐丈丆丒丄丟丞一; //Field offset: 0x40
	private BaseBot 丁丗丆与上丞与三丗; //Field offset: 0x48
	public Animation animation; //Field offset: 0x50
	private float 丂三丐丑业丂丕丅丕; //Field offset: 0x58
	private bool 丁丙丘七东业丅丂丌; //Field offset: 0x5C

	internal event Action<BaseBot> 丁下东七丑丟上丅一
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal event Action 丈丐丈丆丒丄丟丞一
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public SwitchLogicBaseBot() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 三不丞业丒且三与丌(LogicInfoBaseBot 与丐丌万丌三丘丟业) { }

	private LogicInfoBaseBot 上专丑世丙丐丈丄丅() { }

	private LogicInfoBaseBot 不丙不世丁丒七丑丞() { }

	private void 丏丁上丐且丒万丗丕(BaseBot 丐丑七丘丞丂三三丞, float 下丝七丗业丁丒三一, bool 丝丟丌三丅不上下丒 = true, 七丙丗专丂丆丙专丗 丙上丈业不东上与下 = 0) { }

	[CompilerGenerated]
	internal void 业丗丟丕丗丌一东丈(Action<BaseBot> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丛丑丈丐下东与业万(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丛丒一丝丝丌专丒上(Action<BaseBot> 丁丗世下七丒丑丏丒) { }

	private void 丝丂三丝万一丛丑不(BaseBot 丐丑七丘丞丂三三丞, float 丗专丏丟且且丁一世) { }

	[CompilerGenerated]
	internal void 丞丂丟丝丞丕丑丝万(Action 丁丗世下七丒丑丏丒) { }

}
