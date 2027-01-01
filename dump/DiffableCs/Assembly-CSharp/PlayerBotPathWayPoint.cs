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
	private List<Vector3[]> 丑上下丛一专万丝丁; //Field offset: 0x40
	internal Transform 与上丏与下丛不东下; //Field offset: 0x48
	internal Color 七丟且万丄丅丅万七; //Field offset: 0x50
	private Color 丒丛丌专丞丞业丗世; //Field offset: 0x60
	private Color 丆丑丑丑专七丗专丐; //Field offset: 0x70

	public PlayerBotPathWayPoint() { }

	private void Awake() { }

	public Vector3 randomPoint(float 丗丘七丑丞丌丁丆丙) { }

}
