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

	private void 专上丌丕与七东丞七(GameObject 七丙丛丕丘七且丒不, bool 下上丞丐专三丁三丕) { }

}
