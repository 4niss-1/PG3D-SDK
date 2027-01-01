namespace PGCompany.Campaign.SubViews;

internal class ViewCampaignMatchResultAchievement
{
	internal enum 丞业丟丛丏丞丌丈三
	{
		None = 0,
		KilledAllMonsters = 1,
		WithoutDamage = 2,
		HardDifficulty = 3,
	}

	[SerializeField]
	private 丞业丟丛丏丞丌丈三 _type; //Field offset: 0x30
	[SerializeField]
	private GameObject _enabledIfGained; //Field offset: 0x38
	[SerializeField]
	private GameObject _enabledIfNotGained; //Field offset: 0x40

	public ViewCampaignMatchResultAchievement() { }

	private bool 丈东丙丈丛丝丐世丟(下世丛丆丑丒丝东丒 丒专丐不丌丄丙丆丂) { }

	protected override void 且丄丞丑不下与丄三() { }

}
