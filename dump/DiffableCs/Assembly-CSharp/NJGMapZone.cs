//Type is in global namespace

[AddComponentMenu("NJG MiniMap/Map Zone")]
[ExecuteInEditMode]
[RequireComponent(typeof(SphereCollider))]
public class NJGMapZone : MonoBehaviour
{
	public static List<NJGMapZone> list; //Field offset: 0x0
	public string triggerTag; //Field offset: 0x20
	public string zone; //Field offset: 0x28
	public string level; //Field offset: 0x30
	public int colliderRadius; //Field offset: 0x38
	public bool generateOnTrigger; //Field offset: 0x3C
	[SerializeField]
	private SphereCollider mCollider; //Field offset: 0x40
	private NJGMapBase 业上业一丝不丞万且; //Field offset: 0x48

	public SphereCollider 万丗丘丛不万丑下丕
	{
		 get { } //Length: 243
	}

	public Color 丌丆丗丙专丄东与丕
	{
		 get { } //Length: 167
	}

	private static NJGMapZone() { }

	public NJGMapZone() { }

	private void Awake() { }

	public Color get_color() { }

	public SphereCollider get_zoneCollider() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnTriggerEnter(Collider 专世丅世且三东丟丏) { }

}
