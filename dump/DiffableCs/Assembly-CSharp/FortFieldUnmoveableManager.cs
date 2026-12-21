//Type is in global namespace

internal sealed class FortFieldUnmoveableManager : PGBehaviour
{
	public class FortCraftUnmoveablePlaces
	{
		[SerializeField]
		internal string subcategroyName; //Field offset: 0x10
		[SerializeField]
		internal List<Transform> places; //Field offset: 0x18
		internal List<GameObject> objectsOnPlaces; //Field offset: 0x20

		public FortCraftUnmoveablePlaces() { }

		private int 一丂丄不丕丅丝丞丆() { }

		internal void 业丈丈不东丘一丙丟(GameObject 丘丝丞与丅丄丂不丌) { }

	}

	[CompilerGenerated]
	private sealed class 丈丈丏丐丗且丟丕丗
	{
		public string subcategoryName; //Field offset: 0x10

		public 丈丈丏丐丗且丟丕丗() { }

		internal bool 丈不一丌丁上丄丏丌(FortCraftUnmoveablePlaces x) { }

	}

	internal static FortFieldUnmoveableManager 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	[SerializeField]
	private List<FortCraftUnmoveablePlaces> unmoveablePlaces; //Field offset: 0x50

	public FortFieldUnmoveableManager() { }

	private void Awake() { }

	internal void 丕丄上三下专丗万丄(string 三丁丙丛丝丐不下丂, GameObject 丘丝丞与丅丄丂不丌) { }

}
