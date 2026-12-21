namespace MTAssets.EasyMeshCombiner;

public class RuntimeMeshCombiner : MonoBehaviour
{
	internal enum 七世丒丟丑丌丕专丏 : int
	{
		DisableOriginalMeshes = 0,
		DeactiveOriginalGameObjects = 1,
	}

	private class 万丕丛丏不丌丁上丄
	{
		public GameObject 丒丑丈丞丐丗丁不不; //Field offset: 0x10
		public MeshFilter 丌丗下丙七世丙丟一; //Field offset: 0x18
		public MeshRenderer 一一三丑一一丘丙东; //Field offset: 0x20

		public 万丕丛丏不丌丁上丄(GameObject 丒丑丈丞丐丗丁不不, MeshFilter 丌丗下丙七世丙丟一, MeshRenderer 一一三丑一一丘丙东) { }

	}

	private class 丐专丛丝丂丒丟丕丂
	{
		public Transform 丌丁丘丁与丞丅上三; //Field offset: 0x10
		public MeshFilter 丌丗下丙七世丙丟一; //Field offset: 0x18
		public MeshRenderer 一一三丑一一丘丙东; //Field offset: 0x20
		public int 丂三丞不丗丆丙丒丗; //Field offset: 0x28

		public 丐专丛丝丂丒丟丕丂(Transform 丌丁丘丁与丞丅上三, MeshFilter 丌丗下丙七世丙丟一, MeshRenderer 一一三丑一一丘丙东, int 丂三丞不丗丆丙丒丗) { }

	}

	private class 丘丅丆丆万丑丝丒丅
	{
		public GameObject 丒丑丈丞丐丗丁不不; //Field offset: 0x10
		public bool 且丟一丈丁下丛丈丐; //Field offset: 0x18
		public MeshRenderer 一一三丑一一丘丙东; //Field offset: 0x20
		public bool 且专丝丑丝丘一丂丑; //Field offset: 0x28

		public 丘丅丆丆万丑丝丒丅(GameObject 丒丑丈丞丐丗丁不不, bool 且丟一丈丁下丛丈丐, MeshRenderer 一一三丑一一丘丙东, bool 且专丝丑丝丘一丂丑) { }

	}

	private int 丒丕万丗丐专丆世丗; //Field offset: 0x20
	private List<丘丅丆丆万丑丝丒丅> 丂丟万丅丌丕丞专不; //Field offset: 0x28
	private bool 丝丟丛不七丂丝七丄; //Field offset: 0x30
	[HideInInspector]
	public 七世丒丟丑丌丕专丏 afterMerge; //Field offset: 0x34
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

	private 万丕丛丏不丌丁上丄[] 丝上丟丗专丘上丛丆() { }

}
