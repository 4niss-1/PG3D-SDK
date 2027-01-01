namespace MTAssets.EasyMeshCombiner;

public class RuntimeMeshCombiner : MonoBehaviour
{
	private class 上丂丐丅万与丁丁丌
	{
		public GameObject 丕下且丘丄丏丌丄丈; //Field offset: 0x10
		public MeshFilter 东丄业丘丁丁丒业东; //Field offset: 0x18
		public MeshRenderer 丘上丁一丒丙丟上三; //Field offset: 0x20

		public 上丂丐丅万与丁丁丌(GameObject 丕下且丘丄丏丌丄丈, MeshFilter 东丄业丘丁丁丒业东, MeshRenderer 丘上丁一丒丙丟上三) { }

	}

	public enum 丌丝丂丕与丏七专丙
	{
		DisableOriginalMeshes = 0,
		DeactiveOriginalGameObjects = 1,
	}

	private class 且丅丝丆丕丅丌丙丈
	{
		public GameObject 丕下且丘丄丏丌丄丈; //Field offset: 0x10
		public bool 世且上丏丕上丛且丞; //Field offset: 0x18
		public MeshRenderer 丘上丁一丒丙丟上三; //Field offset: 0x20
		public bool 丛丆丕与七与丕不且; //Field offset: 0x28

		public 且丅丝丆丕丅丌丙丈(GameObject 丕下且丘丄丏丌丄丈, bool 世且上丏丕上丛且丞, MeshRenderer 丘上丁一丒丙丟上三, bool 丛丆丕与七与丕不且) { }

	}

	private class 丛丁不丐丕业丅七丆
	{
		public Transform 一丘丕丂与丐丘丅丂; //Field offset: 0x10
		public MeshFilter 东丄业丘丁丁丒业东; //Field offset: 0x18
		public MeshRenderer 丘上丁一丒丙丟上三; //Field offset: 0x20
		public int 丅丌丗业丆上专丒丁; //Field offset: 0x28

		public 丛丁不丐丕业丅七丆(Transform 一丘丕丂与丐丘丅丂, MeshFilter 东丄业丘丁丁丒业东, MeshRenderer 丘上丁一丒丙丟上三, int 丅丌丗业丆上专丒丁) { }

	}

	private int 丘丂丏专上丅丅丗业; //Field offset: 0x20
	private List<且丅丝丆丕丅丌丙丈> 丙丅丑丅丒业丛与丄; //Field offset: 0x28
	private bool 丗丘丐丞丄丙丄上业; //Field offset: 0x30
	[HideInInspector]
	public 丌丝丂丕与丏七专丙 afterMerge; //Field offset: 0x34
	[HideInInspector]
	public bool addMeshColliderAfter; //Field offset: 0x38
	[HideInInspector]
	public bool combineMeshesAtStartUp; //Field offset: 0x39
	[HideInInspector]
	public bool combineInChildren; //Field offset: 0x3A
	[HideInInspector]
	public bool combineInactives; //Field offset: 0x3B
	[HideInInspector]
	public bool recalculateNormals; //Field offset: 0x3C
	[HideInInspector]
	public bool recalculateTangents; //Field offset: 0x3D
	[HideInInspector]
	public List<GameObject> targetMeshes; //Field offset: 0x40
	[HideInInspector]
	public bool showDebugLogs; //Field offset: 0x48
	[HideInInspector]
	public bool garbageCollectorAfterUndo; //Field offset: 0x49
	public UnityEvent onDoneMerge; //Field offset: 0x50
	public UnityEvent onDoneUnmerge; //Field offset: 0x58

	public RuntimeMeshCombiner() { }

	public bool CombineMeshes() { }

	public bool isTargetMeshesMerged() { }

	private void Start() { }

	public bool UndoMerge() { }

	private 上丂丐丅万与丁丁丌[] 丟丙丘三丄丝丟丛丝() { }

}
