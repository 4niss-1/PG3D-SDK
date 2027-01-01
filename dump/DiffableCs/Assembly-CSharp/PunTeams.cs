//Type is in global namespace

public class PunTeams : MonoBehaviour
{
	public enum 丌丂万丂丁丑丅丐丄
	{
		none = 0,
		red = 1,
		blue = 2,
	}

	public static Dictionary<丌丂万丂丁丑丅丐丄, List<东丌不丁万万万丒七>> PlayersPerTeam; //Field offset: 0x0
	public const string TeamPlayerProp; //Field offset: 0x0

	public PunTeams() { }

	public void OnDisable() { }

	public void OnJoinedRoom() { }

	public void OnLeftRoom() { }

	public void OnPhotonPlayerConnected(东丌不丁万万万丒七 且丑丁丂丟丞丈丙丟) { }

	public void OnPhotonPlayerDisconnected(东丌不丁万万万丒七 下业丐丌丁与与下东) { }

	public void OnPhotonPlayerPropertiesChanged(object[] 丙丆一且丄世丛丐丁) { }

	public void Start() { }

	public void UpdateTeams() { }

}
