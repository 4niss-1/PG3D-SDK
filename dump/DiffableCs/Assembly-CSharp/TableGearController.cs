//Type is in global namespace

public class TableGearController : MonoBehaviour
{
	private enum TypeGear : int
	{
		Turret = 0,
		Mech = 1,
		Jetpack = 2,
		InvisibilityPotion = 3,
	}

	internal static TableGearController 业丈丌丄丗丄丆丏专; //Field offset: 0x0
	public TimePotionUpdate[] potionLables; //Field offset: 0x20
	public UITable table; //Field offset: 0x28
	public UILabel activatePotionLabel; //Field offset: 0x30
	private String[] 丌且丕丌不丝丟专专; //Field offset: 0x38
	private String[] 丏且丘业丛丟丂丒专; //Field offset: 0x40
	private float 七与丛丈丏下丂丙丂; //Field offset: 0x48

	public TableGearController() { }

	private void OnDestroy() { }

	public void ReactivatePotion(string 丘丂不丅丕与与业丁) { }

	private void Start() { }

	private void Update() { }

	private void 丑丁万与丟丘丁丐与() { }

}
