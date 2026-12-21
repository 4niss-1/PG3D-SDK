//Type is in global namespace

[ExecuteInEditMode]
public class PlayerBotPathWayPoint : MonoBehaviour
{
	[SerializeField]
	internal float radius; //Field offset: 0x20
	[Range(0, 50)]
	[SerializeField]
	internal int weight; //Field offset: 0x24
	[SerializeField]
	internal bool isDefence; //Field offset: 0x28
	[Obsolete("This is deprecated!")]
	[SerializeField]
	internal List<PlayerBotPath> startedPaths; //Field offset: 0x30
	[SerializeField]
	internal List<PlayerBotPathWayPoint> reachableWayPoints; //Field offset: 0x38
	private List<Vector3[]> 丞丂丗丐丙丌丆丐丛; //Field offset: 0x40
	internal Transform 东丙七丁一丟丗世丑; //Field offset: 0x48
	internal Color 丕丘丏一丙丂丄丆不; //Field offset: 0x50
	private Color 丒一万不丌一丌不丅; //Field offset: 0x60
	private Color 丟丆丙丛世丞上丌丆; //Field offset: 0x70

	public PlayerBotPathWayPoint() { }

	private void Awake() { }

	public Vector3 randomPoint(float 东丅三丙丟丅一丘下) { }

}
