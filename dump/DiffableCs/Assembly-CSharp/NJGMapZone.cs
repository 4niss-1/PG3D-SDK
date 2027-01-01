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
	private NJGMapBase 丟丅丞丅业万丞万一; //Field offset: 0x48

	public Color 一丁专丄丑专丄七丐
	{
		 get { } //Length: 167
	}

	public SphereCollider 丅上丟一丒且万丘世
	{
		 get { } //Length: 243
	}

	private static NJGMapZone() { }

	public NJGMapZone() { }

	private void Awake() { }

	public Color get_color() { }

	public SphereCollider get_zoneCollider() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnTriggerEnter(Collider 世丈与丂丙丟丁丆专) { }

}
