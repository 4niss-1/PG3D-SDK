namespace PGCompany.Campaign.SubViews;

internal class ViewCampaignMatchResultAchievement : ViewComponent<东丄丕上丅丁丘丘丛>
{
	public enum 丅丁万丞业丟丛业上 : int
	{
		None = 0,
		KilledAllMonsters = 1,
		WithoutDamage = 2,
		HardDifficulty = 3,
	}

	[SerializeField]
	private 丅丁万丞业丟丛业上 _type; //Field offset: 0x30
	[SerializeField]
	private GameObject _enabledIfGained; //Field offset: 0x38
	[SerializeField]
	private GameObject _enabledIfNotGained; //Field offset: 0x40

	public ViewCampaignMatchResultAchievement() { }

	protected virtual void 不万丐业丄丘丁不丝() { }

	private bool 丒万丌丕丆丈世东丈(东丄丕上丅丁丘丘丛 丅且下丛一丏世丗不) { }

}
