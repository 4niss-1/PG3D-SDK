namespace PGCompany.GameModeHub;

internal sealed class GMHCategoryTournamentComponent : ViewComponentGMHEntityBase
{
	public enum 三万丌下丏不下丏丑 : int
	{
		ActiveFirstEnter = 0,
		ActiveDefault = 1,
		ActiveCollectReward = 2,
		EndedCollectReward = 3,
	}

	[SerializeField]
	private GameObject enabledState; //Field offset: 0x58
	[SerializeField]
	private GameObject disableIfLockedByXP; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> state_Active_FirstEnter; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> state_Active_Default; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> state_Active_CollectReward; //Field offset: 0x78
	[SerializeField]
	private List<GameObject> state_Ended_CollectReward; //Field offset: 0x80
	[SerializeField]
	private UILabel seasonLabel; //Field offset: 0x88
	[SerializeField]
	private UILabel titleLabel; //Field offset: 0x90
	[SerializeField]
	private TimerUI untilEndTimerUI; //Field offset: 0x98
	[SerializeField]
	private UILabel placeLabel; //Field offset: 0xA0
	[SerializeField]
	private GameObject toTopContainer; //Field offset: 0xA8
	[SerializeField]
	private UILabel toTopLabel; //Field offset: 0xB0
	private 业丄丄丝丄不丛与丙 三丆上丘丌丆不与丗; //Field offset: 0xB8

	public GMHCategoryTournamentComponent() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void Setup(不世业丑不丂与不丈 三丁丛丁丂不下上丝) { }

	private void 万丈丆丁丕丞丈与万() { }

	internal static 三万丌下丏不下丏丑 三丂丁丅世专不丌东(bool 专不下专丁丕丞万丌, bool 丛丂丄丙丞万丑七七, bool 丞丛丆丁丌丙丗丒一, bool 万丈丟丘丕万丏不丛) { }

	private void 上世丗丏丈丁世丛丌(与丌上万丆七丙且丂 丗丐一丕丏丌丕且丐) { }

	[CompilerGenerated]
	private void 上东丘一世丞万万丑() { }

	private void 丌丗丏丒上丟丆丛丌() { }

	private void 丒丝专下专丐丛丛专() { }

	private void 丗丐丘丈一且丄丅丄() { }

	private void 丕丛丁丕丗丘丁专上() { }

}
