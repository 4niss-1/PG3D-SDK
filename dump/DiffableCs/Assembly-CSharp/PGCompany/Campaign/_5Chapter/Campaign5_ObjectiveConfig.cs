namespace PGCompany.Campaign._5Chapter;

[CreateAssetMenu(fileName = "Campaign5_ObjectiveConfig", menuName = "Campaign/Campaign5 Objective Config")]
public class Campaign5_ObjectiveConfig : ScriptableObject
{
	public class Campaign5Objective
	{
		[SerializeField]
		private string _lvlTitle; //Field offset: 0x10
		[SerializeField]
		private 世丆丑丝丐丅万一一 _stageId; //Field offset: 0x18
		[SerializeField]
		private StarRule _firstStarRule; //Field offset: 0x20
		[SerializeField]
		private StarRule _secondStarRule; //Field offset: 0x28
		[SerializeField]
		private StarRule _thirdStarRule; //Field offset: 0x30

		public StarRule FirstStarRule
		{
			 get { } //Length: 5
		}

		public string LvlTitle
		{
			 get { } //Length: 77
		}

		public string SceneName
		{
			 get { } //Length: 288
		}

		public StarRule SecondStarRule
		{
			 get { } //Length: 5
		}

		public 世丆丑丝丐丅万一一 StageId
		{
			 get { } //Length: 4
		}

		public StarRule ThirdStarRule
		{
			 get { } //Length: 5
		}

		public Campaign5Objective() { }

		public StarRule get_FirstStarRule() { }

		public string get_LvlTitle() { }

		public string get_SceneName() { }

		public StarRule get_SecondStarRule() { }

		public 世丆丑丝丐丅万一一 get_StageId() { }

		public StarRule get_ThirdStarRule() { }

	}

	public class StarRule
	{
		[SerializeField]
		private 上丄丗不上丟专业专 _conditionType; //Field offset: 0x10
		[SerializeField]
		private string _starLocalizeKey; //Field offset: 0x18
		[SerializeField]
		private float _floatValue; //Field offset: 0x20

		public 上丄丗不上丟专业专 ConditionType
		{
			 get { } //Length: 4
		}

		public float FloatValue
		{
			 get { } //Length: 6
		}

		public string StarLocalizeKey
		{
			 get { } //Length: 5
		}

		public StarRule() { }

		public 上丄丗不上丟专业专 get_ConditionType() { }

		public float get_FloatValue() { }

		public string get_StarLocalizeKey() { }

	}

	public enum 上丄丗不上丟专业专
	{
		LegacyDefault = 0,
		Win = 1,
		MaxDifficulty = 2,
		WithoutHits = 3,
		FinishUnderTime = 4,
		KillAtLeastEnemies = 5,
		WithoutKills = 6,
		BuildBaseAtLeastPercent = 7,
		CollectAllGems = 8,
		NoDeaths = 9,
		NoMistakes = 10,
		IsBaseGetDamaged = 11,
		ParkourTotalEnemiesToKill = 12,
		IsEnoughMobsKilled = 13,
		ParkourTimeForGetThreeStars = 14,
		IsEnoughSecretSniperHeadshots = 15,
		MaxDifficultyOrWithoutHits = 16,
	}

	public enum 世丆丑丝丐丅万一一
	{
		None = 0,
		Level1_Campaign5 = 1,
		Level1_Additional_Campaign5 = 2,
		Level2_Campaign5 = 3,
		Level3_Campaign5 = 4,
		Level4_Campaign5 = 5,
		Level4_2stage_Campaign5 = 6,
		Level4_3stage_Campaign5 = 7,
		Level4_4stage_Campaign5 = 8,
		Level4_5stage_Campaign5 = 9,
		Level5_Campaign5 = 10,
		Level6_Campaign5 = 11,
	}

	[SerializeField]
	private List<Campaign5Objective> _campaign5Objectives; //Field offset: 0x18
	private Dictionary<string, Campaign5Objective> _lookup; //Field offset: 0x20

	public Campaign5_ObjectiveConfig() { }

	public static string 丂丟世丆丕东丄丏下(世丆丑丝丐丅万一一 且丞丏丟一世丌业丘) { }

	private void 丈一丟丒丕丗一丑丅() { }

	public bool 业丂万不丞丛丏丈丌(string 丟丄丗丆丟丗丗丅一, out Campaign5Objective 万三下不丌丁下与下) { }

}
