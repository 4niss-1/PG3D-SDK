namespace HuaweiMobileServices.Game;

internal class GameSummaryClientWrapper : JavaObjectWrapper, IGameSummaryClient
{

	public ITask<GameSummary> GameSummary
	{
		 get { } //Length: 103
	}

	public ITask<GameSummary> LocalGameSummary
	{
		 get { } //Length: 103
	}

	public GameSummaryClientWrapper(AndroidJavaObject javaObject) { }

	public ITask<GameSummary> get_GameSummary() { }

	public ITask<GameSummary> get_LocalGameSummary() { }

}
