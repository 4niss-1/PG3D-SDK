//Type is in global namespace

public class ExplosionObjectRespawnController : MonoBehaviour
{
	internal static List<GameObject> 丞丅丙丂且丟丄丒业; //Field offset: 0x0
	private GameObject 丏业与丈丘丘与丑丄; //Field offset: 0x20
	private bool 万业丑丂下丘丏万丝; //Field offset: 0x28
	[Header("Object settings")]
	public GameObject explosionObjectPrefab; //Field offset: 0x30
	[Header("Time settings")]
	public float timeToNextRespawn; //Field offset: 0x38

	private static ExplosionObjectRespawnController() { }

	public ExplosionObjectRespawnController() { }

	private void CreateExplosionObject() { }

	private void OnDestroy() { }

	private void Start() { }

	public void StartProcessNewRespawn() { }

}
