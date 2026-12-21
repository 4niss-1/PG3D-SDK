//Type is in global namespace

internal sealed class ClanBuildingProgress : PGBehaviour
{
	internal enum 丐丘东丆丌丏丞且丗 : int
	{
		None = 0,
		Normal = 1,
		NeedUpgrade = 2,
		MaxLevel = 3,
	}

	[SerializeField]
	private GameObject state_Normal; //Field offset: 0x50
	[SerializeField]
	private GameObject state_NeedUpgrade; //Field offset: 0x58
	[SerializeField]
	private GameObject state_MaxLevel; //Field offset: 0x60
	[SerializeField]
	private ClanBuildingPointsView pointsView; //Field offset: 0x68
	[SerializeField]
	private ClanBuildingUpgradeBanner upgradeBanner; //Field offset: 0x70
	[SerializeField]
	private UILabel needLevelLabel; //Field offset: 0x78
	[SerializeField]
	private GameObject fortIcon; //Field offset: 0x80
	[SerializeField]
	private GameObject tankIcon; //Field offset: 0x88
	[SerializeField]
	private GameObject devUI; //Field offset: 0x90
	private 丐丘东丆丌丏丞且丗 下万丏丘丕丌三一不; //Field offset: 0x98
	private 丐丘东丆丌丏丞且丗 世丅丕丏丕上丞且下; //Field offset: 0x9C
	internal 东七丗专丌丟丛丅丐 丒丆丗万不丙丛丒丘; //Field offset: 0xA0

	public ClanBuildingProgress() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_DEV_LevelDown() { }

	public void U_DEV_LevelUp() { }

	public void U_ShowInfo() { }

	private void 丂丈丒且丆一丘上业() { }

	private void 丂与丄专不世世不丐() { }

	private void 三丅丁丘不丕不专丞(int 三丙丅丅与且丏上不) { }

	private void 丒丝专下专丐丛丛专() { }

	private void 丗专丑东上东丂且不() { }

	private void 世丑丗丛万丐丒丑万() { }

	internal void 丘丅业丅不丑丟丗丟(东七丗专丌丟丛丅丐 丒下丆丂丂专专且丈) { }

	private 丐丘东丆丌丏丞且丗 丘与上万丞丅丟专下() { }

}
