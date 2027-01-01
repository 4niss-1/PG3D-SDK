//Type is in global namespace

public class TerrainObjectsPull : MonoBehaviour
{
	public class Chunk
	{
		public List<string> objectsInChunk; //Field offset: 0x10
		public MyDictionaryOfVector3 positions; //Field offset: 0x18
		public MyDictionaryOfQuaternion rotations; //Field offset: 0x20
		public MyDictionaryOfVector3 scales; //Field offset: 0x28
		public Rect rect; //Field offset: 0x30
		public Vector2 id; //Field offset: 0x40

		public Chunk() { }

	}

	public class MyDictionaryOfInts
	{

		public MyDictionaryOfInts() { }

	}

	public class MyDictionaryOfPoolObjects
	{

		public MyDictionaryOfPoolObjects() { }

	}

	public class MyDictionaryOfQuaternion
	{

		public MyDictionaryOfQuaternion() { }

	}

	public class MyDictionaryOfVector3
	{

		public MyDictionaryOfVector3() { }

	}

	public class PoolObj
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
			 get { } //Length: 364
		}

		public PoolObj() { }

		public bool get_inUse() { }

		private bool get_NeedTurnOnColliders() { }

		public void set_inUse(bool 丁丗世下七丒丑丏丒) { }

		public void 丄丑丅丄与丐与丑丅(bool 业专丅专丂丙丘丁丐) { }

		public void 专上丌丕与七东丞七(Transform 丐丑丌丕三丝万丁世) { }

		public void 专上丌丕与七东丞七(Transform 丐丑丌丕三丝万丁世, bool 世丝丛万丑丄丒丆丒) { }

		public void 世七一下七丏丄丐丐() { }

	}

	public class PoolObjListHolder
	{
		public List<PoolObj> entityList; //Field offset: 0x10

		public PoolObjListHolder() { }

	}

	public class QuaternionListHolder
	{
		public List<Quaternion> entityList; //Field offset: 0x10

		public QuaternionListHolder() { }

	}

	public class Vector3ListHolder
	{
		public List<Vector3> entityList; //Field offset: 0x10

		public Vector3ListHolder() { }

	}

	[CompilerGenerated]
	private sealed class 丆且丘丑一丐三丁专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TerrainObjectsPull <>4__this; //Field offset: 0x20
		public float framesDelay; //Field offset: 0x28
		public int chunkID; //Field offset: 0x2C
		private int <i>5__2; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丆且丘丑一丐三丁专(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public int minInstances; //Field offset: 0x20
	public Vector3 terrainMinBounds; //Field offset: 0x24
	public Vector3 terrainMaxBounds; //Field offset: 0x30
	public bool CheckOnly; //Field offset: 0x3C
	public MyDictionaryOfPoolObjects pool; //Field offset: 0x40
	public MyDictionaryOfInts poolUseCounter; //Field offset: 0x48
	private List<int> 不三丑丄不丂与丂丆; //Field offset: 0x50
	private List<int> 丛不七世丂不丌丅丆; //Field offset: 0x58
	private List<string> 上丐业丝丆丂丄丛丆; //Field offset: 0x60
	private List<PoolObj> 丏丛丘一业丝不丐丟; //Field offset: 0x68
	private WaitForEndOfFrame 且丌丗三丈丈丞丈丒; //Field offset: 0x70
	public int Grid; //Field offset: 0x78
	public float size; //Field offset: 0x7C
	public Chunk[] chunks; //Field offset: 0x80
	public List<string> Names; //Field offset: 0x88

	public TerrainObjectsPull() { }

	private void OnDrawGizmosSelected() { }

	public void PlaceObjects(int 丈丘专丁丒万丄丒丝, int 专丝丌不丞丁丕上丂) { }

	private void 万上丞下丞丏丛丘七() { }

	private int 且丛三丁丏丁丝丐业(Vector3 一一丛与丝丝丅丞丏) { }

	private void 丕三丟丙三不丐丗丅(List<PoolObj> 且丙与东丕世丝丘丆, int 丘丙丝与专丆东丞丘) { }

	private void 丕丒与丗七下丝丑丛(int 丆七一东丆丐一与丞) { }

	[IteratorStateMachine(typeof(丆且丘丑一丐三丁专))]
	private IEnumerator 丕丕与丕七丘丑世丘(int 丆七一东丆丐一与丞, float 丅万丁丂下与丟一丐) { }

	private void 世七一下七丏丄丐丐() { }

	private float 世不七丈业丕丝丂丞(float 丈丘专丁丒万丄丒丝, float 专丅丛丝丛丒丏丒丝, float 一一丈丂丙与世丂与, float 丁专丛下七丆业与一, float 丟东丑丗丒三丏丑丐) { }

	private void 世与丕丆丞丝丅七专() { }

	private int 丙丐七专专上丌且丘(Vector2 七丘丑下丞丘丞丟一) { }

	private int 业丄丘丈丆丒丂业东(int 丈丘专丁丒万丄丒丝, int 专丝丌不丞丁丕上丂, int 丌丈丟丗东专不丏丄) { }

	private int 丛下丆下丂丛丕丆上(int 丈丘专丁丒万丄丒丝, int 专丝丌不丞丁丕上丂, string 丄七下下一丙与丁三) { }

	private void 丛丐且三丝七丄丒下(int 丆七一东丆丐一与丞) { }

	private int 丟丆丄丁丂下丏丝丞(int 丈丘专丁丒万丄丒丝, int 专丝丌不丞丁丕上丂, string 丄七下下一丙与丁三) { }

}
