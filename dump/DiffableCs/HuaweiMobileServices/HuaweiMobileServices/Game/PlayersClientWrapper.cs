namespace HuaweiMobileServices.Game;

internal class PlayersClientWrapper : JavaObjectWrapper, IPlayersClient
{

	public ITask<string> CachePlayerId
	{
		 get { } //Length: 103
	}

	public ITask<Player> CurrentPlayer
	{
		 get { } //Length: 103
	}

	public ITask<Player> GamePlayer
	{
		 get { } //Length: 103
	}

	public PlayersClientWrapper(AndroidJavaObject javaObject) { }

	public ITask<string> get_CachePlayerId() { }

	public ITask<Player> get_CurrentPlayer() { }

	public ITask<Player> get_GamePlayer() { }

	public ITask<Player> GetGamePlayer(bool isRequirePlayerId) { }

	public ITask<PlayerExtraInfo> GetPlayerExtraInfo(string transactionId) { }

	public ITask<Void> SavePlayerInfo(AppPlayerInfo paramAppPlayerInfo) { }

	public void SetGameTrialProcess(Action onTrialTimeOut, Action<bool> onCheckRealNameResult) { }

	public ITask<string> SubmitPlayerEvent(string playerId, string eventId, string eventType) { }

	public ITask<string> SubmitPlayerEvent(string eventId, string eventType) { }

}
