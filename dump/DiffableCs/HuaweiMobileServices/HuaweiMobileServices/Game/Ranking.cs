namespace HuaweiMobileServices.Game;

public class Ranking : JavaObjectWrapper
{
	public const int SCORE_VALUE_HIGH_BETTER; //Field offset: 0x0
	public const int SCORE_VALUE_SMALL_BETTER; //Field offset: 0x0

	public virtual string RankingDisplayName
	{
		 get { } //Length: 87
	}

	public virtual string RankingId
	{
		 get { } //Length: 87
	}

	public virtual string RankingImageUri
	{
		 get { } //Length: 87
	}

	public virtual int RankingScoreOrder
	{
		 get { } //Length: 103
	}

	public virtual IList<RankingVariant> RankingVariants
	{
		 get { } //Length: 166
	}

	public Ranking(AndroidJavaObject javaObject) { }

	public virtual string get_RankingDisplayName() { }

	public virtual string get_RankingId() { }

	public virtual string get_RankingImageUri() { }

	public virtual int get_RankingScoreOrder() { }

	public virtual IList<RankingVariant> get_RankingVariants() { }

}
