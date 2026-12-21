//Type is in global namespace

public class TerrainObjectsPull : MonoBehaviour
{
	internal class Chunk
	{
		public List<String> objectsInChunk; //Field offset: 0x10
		public MyDictionaryOfVector3 positions; //Field offset: 0x18
		public MyDictionaryOfQuaternion rotations; //Field offset: 0x20
		public MyDictionaryOfVector3 scales; //Field offset: 0x28
		public Rect rect; //Field offset: 0x30
		public Vector2 id; //Field offset: 0x40

		public Chunk() { }

	}

	internal class MyDictionaryOfInts : SerializableDictionary<String, Int32>
	{

		public MyDictionaryOfInts() { }

	}

	internal class MyDictionaryOfPoolObjects : SerializableDictionary<String, PoolObjListHolder>
	{

		public MyDictionaryOfPoolObjects() { }

	}

	internal class MyDictionaryOfQuaternion : SerializableDictionary<String, QuaternionListHolder>
	{

		public MyDictionaryOfQuaternion() { }

	}

	internal class MyDictionaryOfVector3 : SerializableDictionary<String, Vector3ListHolder>
	{

		public MyDictionaryOfVector3() { }

	}

	internal class PoolObj
	{
		public Transform obj; //Field offset: 0x10
		private bool _inUse; //Field offset: 0x18
		public int currentChunk; //Field offset: 0x1C
		[HideInInspector]
		[SerializeField]
		private Collider[] _coliders; //Field offset: 0x20
		[HideInInspector]
		[SerializeField]
		private Renderer[] _renderers; //Field offset: 0x28
		[HideInInspector]
		[SerializeField]
		private LODGroup _lodGroup; //Field offset: 0x30
		private bool _needTurnOnColliders; //Field offset: 0x38
		private int _collidersRecalculationFrame; //Field offset: 0x3C

		public bool inUse
		{
			 get { } //Length: 5
			 set { } //Length: 17
		}

		private bool NeedTurnOnColliders
		{
			private get { } //Length: 364
		}

		public PoolObj() { }

		public bool get_inUse() { }

		private bool get_NeedTurnOnColliders() { }

		public void set_inUse(bool 丒丂丐丘丂三丅丐丕) { }

		public void 丂丟丑丝丏东丙丑三(bool 丟丁丈世丒丌上世丄) { }

		public void 万下丈丈丈丕丒七与(Transform 业世丂丆丈丐丙丒万) { }

		public void 万下丈丈丈丕丒七与(Transform 业世丂丆丈丐丙丒万, bool 丟丂不丐丛专丆丌丈) { }

		public void 且七丘不不七丏万不() { }

	}

	internal class PoolObjListHolder
	{
		public List<PoolObj> entityList; //Field offset: 0x10

		public PoolObjListHolder() { }

	}

	internal class QuaternionListHolder
	{
		public List<Quaternion> entityList; //Field offset: 0x10

		public QuaternionListHolder() { }

	}

	internal class Vector3ListHolder
	{
		public List<Vector3> entityList; //Field offset: 0x10

		public Vector3ListHolder() { }

	}

	[CompilerGenerated]
	private sealed class 且与丕七与不丕三丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TerrainObjectsPull <>4__this; //Field offset: 0x20
		public float framesDelay; //Field offset: 0x28
		public int chunkID; //Field offset: 0x2C
		private int <i>5__2; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 且与丕七与不丕三丅(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public int minInstances; //Field offset: 0x20
	public Vector3 terrainMinBounds; //Field offset: 0x24
	public Vector3 terrainMaxBounds; //Field offset: 0x30
	public bool CheckOnly; //Field offset: 0x3C
	public MyDictionaryOfPoolObjects pool; //Field offset: 0x40
	public MyDictionaryOfInts poolUseCounter; //Field offset: 0x48
	private List<Int32> 下丅丗丐业丌下一丛; //Field offset: 0x50
	private List<Int32> 专一一丈丅下丁丘丘; //Field offset: 0x58
	private List<String> 丏世丐专丘且丞丕丗; //Field offset: 0x60
	private List<PoolObj> 丑下丝丗三不丑一丐; //Field offset: 0x68
	private WaitForEndOfFrame 万丝丘丗且不东且世; //Field offset: 0x70
	public int Grid; //Field offset: 0x78
	public float size; //Field offset: 0x7C
	public Chunk[] chunks; //Field offset: 0x80
	public List<String> Names; //Field offset: 0x88

	public TerrainObjectsPull() { }

	private void OnDrawGizmosSelected() { }

	public void PlaceObjects(int 且三业与丅一丐丒丝, int 丞丘丞丒丅三三丞丅) { }

	private void 丁丟上丅丌万丑三东() { }

	private int 七丈专万丐丕七丟业(int 且三业与丅一丐丒丝, int 丞丘丞丒丅三三丞丅, string 丝丘丆丗丞丆丏丂丁) { }

	private int 丄丛丅丆世丑万一一(Vector2 不丄丘不丆丂上下丟) { }

	private void 丅丞丞三丂东丘七丏() { }

	private void 三一丄丁丈丂一丑东(int 丐专一世不丘丗丟丐) { }

	[IteratorStateMachine(typeof(且与丕七与不丕三丅))]
	private IEnumerator 丗一丐丏丕丂丄且丁(int 丐专一世不丘丗丟丐, float 丝丈丅丈不丌丝丏丑) { }

	private void 且七丘不不七丏万不() { }

	private int 且丆丝丙丅三丟丟丆(int 且三业与丅一丐丒丝, int 丞丘丞丒丅三三丞丅, int 业且丙丕三三下丛丑) { }

	private int 丕丐丘丘业丗丌丕丌(int 且三业与丅一丐丒丝, int 丞丘丞丒丅三三丞丅, string 丝丘丆丗丞丆丏丂丁) { }

	private float 丛丆与丈丈丞丞丁东(float 且三业与丅一丐丒丝, float 丟一专丐专丝专上丄, float 上丅丏丐丁世丗丌东, float 丞与不丞业与不且且, float 丙丕且三丒丗丛丁丟) { }

	private int 丞丌一丄丐三丛丕世(Vector3 丈万一丗丕专丌丌丑) { }

	private void 丞丏不一且万丗专丝(int 丐专一世不丘丗丟丐) { }

	private void 丟丞丟丟东不丂丆丞(List<PoolObj> 丝七丐丟丟丏下不丁, int 世丟下丝万丆丂且与) { }

}
