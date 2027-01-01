namespace HuaweiMobileServices.Game;

public class RankingScore : JavaObjectWrapper
{
	public const int RANK_UNKNOWN; //Field offset: 0x0

	public virtual string DisplayRank
	{
		 get { } //Length: 87
	}

	public virtual long PlayerRank
	{
		 get { } //Length: 103
	}

	public virtual long PlayerRawScore
	{
		 get { } //Length: 103
	}

	public virtual string RankingDisplayScore
	{
		 get { } //Length: 87
	}

	public virtual string ScoreOwnerDisplayName
	{
		 get { } //Length: 87
	}

	public virtual string ScoreOwnerHiIconUri
	{
		 get { } //Length: 87
	}

	public virtual string ScoreOwnerIconUri
	{
		 get { } //Length: 87
	}

	public virtual Player ScoreOwnerPlayer
	{
		 get { } //Length: 103
	}

	public virtual long ScoreTimestamp
	{
		 get { } //Length: 103
	}

	public virtual string ScoreTips
	{
		 get { } //Length: 87
	}

	public virtual int TimeDimension
	{
		 get { } //Length: 103
	}

	public RankingScore(AndroidJavaObject javaObject) { }

	public virtual string get_DisplayRank() { }

	public virtual long get_PlayerRank() { }

	public virtual long get_PlayerRawScore() { }

	public virtual string get_RankingDisplayScore() { }

	public virtual string get_ScoreOwnerDisplayName() { }

	public virtual string get_ScoreOwnerHiIconUri() { }

	public virtual string get_ScoreOwnerIconUri() { }

	public virtual Player get_ScoreOwnerPlayer() { }

	public virtual long get_ScoreTimestamp() { }

	public virtual string get_ScoreTips() { }

	public virtual int get_TimeDimension() { }

}
