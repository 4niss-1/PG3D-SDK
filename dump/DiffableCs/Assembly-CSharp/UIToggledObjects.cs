//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Toggled Objects")]
public class UIToggledObjects : MonoBehaviour
{
	public List<GameObject> activate; //Field offset: 0x20
	public List<GameObject> deactivate; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private GameObject target; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private bool inverse; //Field offset: 0x38

	public UIToggledObjects() { }

	private void Awake() { }

	public void Toggle() { }

	private void 万下丈丈丈丕丒七与(GameObject 东丂东下丂与下丂与, bool 且专丆丑与丂丟不与) { }

}
