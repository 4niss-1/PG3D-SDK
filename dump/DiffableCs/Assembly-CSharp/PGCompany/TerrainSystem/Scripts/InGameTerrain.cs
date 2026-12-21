namespace PGCompany.TerrainSystem.Scripts;

public class InGameTerrain : MonoBehaviour
{
	internal struct MeshInstance
	{
		public MeshRenderer mr; //Field offset: 0x0
		public MeshFilter mf; //Field offset: 0x8
		public Mesh mesh; //Field offset: 0x10
		public Transform trans; //Field offset: 0x18
		[FormerlySerializedAs("useCommonMaterial")]
		public bool usePreviewMaterial; //Field offset: 0x20
		public bool canMove; //Field offset: 0x21
		public int gridi; //Field offset: 0x24

	}

	[CompilerGenerated]
	private sealed class 丂丟丙丈丝丞丅世上
	{
		public int pX; //Field offset: 0x10
		public int pY; //Field offset: 0x14
		public InGameTerrain <>4__this; //Field offset: 0x18

		public 丂丟丙丈丝丞丅世上() { }

		internal Tuple<Int32[], Vector3[], Vector2[]> 东丞丆丌丞丄丞丞丛() { }

	}

	[CompilerGenerated]
	private sealed class 丄且丝丞丅业丘丛丆
	{
		public Task<Tuple`3<Int32[], Vector3[], Vector2[]>> task; //Field offset: 0x10

		public 丄且丝丞丅业丘丛丆() { }

		internal bool 丂三丞丑丏丛丞丘丌() { }

	}

	[CompilerGenerated]
	private sealed class 丅丆丞丞万丑且东丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameTerrain <>4__this; //Field offset: 0x20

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
		public 丅丆丞丞万丑且东丐(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丆七丞丝东下业上世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Vector2 texcoords; //Field offset: 0x20
		public InGameTerrain <>4__this; //Field offset: 0x28
		private 丟丝东上丙不丏丂一 <>8__1; //Field offset: 0x30
		private int <gridx>5__2; //Field offset: 0x38
		private int <gridy>5__3; //Field offset: 0x3C
		private int <i>5__4; //Field offset: 0x40
		private int <gridi>5__5; //Field offset: 0x44
		private int <index>5__6; //Field offset: 0x48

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
		public 丆七丞丝东下业上世(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丌丐丟七丂上丗世丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameTerrain <>4__this; //Field offset: 0x20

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
		public 丌丐丟七丂上丗世丂(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 不丌丈丈一丏万与万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameTerrain <>4__this; //Field offset: 0x20
		public Vector2 texcoords; //Field offset: 0x28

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
		public 不丌丈丈一丏万与万(int <>1__state) { }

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

	private struct 与丙丈丅丂丕世丗丈
	{
		public int 丝世丁丌丘下丙丁丈; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class 丐丌丝丙三专丝七丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameTerrain <>4__this; //Field offset: 0x20
		private float <offset>5__2; //Field offset: 0x28
		private int <y>5__3; //Field offset: 0x2C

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
		public 丐丌丝丙三专丝七丆(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丒丞丒七丕丛丌丏丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Vector2 texcoords; //Field offset: 0x20
		public InGameTerrain <>4__this; //Field offset: 0x28
		private 丄且丝丞丅业丘丛丆 <>8__1; //Field offset: 0x30
		private int <gridx>5__2; //Field offset: 0x38
		private int <gridy>5__3; //Field offset: 0x3C
		private int <i>5__4; //Field offset: 0x40
		private int <gridi>5__5; //Field offset: 0x44
		private int <index>5__6; //Field offset: 0x48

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
		public 丒丞丒七丕丛丌丏丘(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 且丕丌丙丝业丁丈丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public InGameTerrain <>4__this; //Field offset: 0x28
		private int <count>5__2; //Field offset: 0x30
		private Transform[] <>7__wrap2; //Field offset: 0x38
		private int <>7__wrap3; //Field offset: 0x40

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
		public 且丕丌丙丝业丁丈丙(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 业东丞上东万下万丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameTerrain <>4__this; //Field offset: 0x20
		public Vector2 texcoords; //Field offset: 0x28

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
		public 业东丞上东万下万丘(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丞与丄丄丐丏丒世丅
	{
		public int pX; //Field offset: 0x10
		public int pY; //Field offset: 0x14
		public InGameTerrain <>4__this; //Field offset: 0x18

		public 丞与丄丄丐丏丒世丅() { }

		internal Tuple<Int32[], Vector3[], Vector2[]> 上上下丏丙丝丆丂丆() { }

	}

	[CompilerGenerated]
	private sealed class 丟丛上不三丛上不上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameTerrain <>4__this; //Field offset: 0x20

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
		public 丟丛上不三丛上不上(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丟丝东上丙不丏丂一
	{
		public Task<Tuple`3<Int32[], Vector3[], Vector2[]>> task; //Field offset: 0x10

		public 丟丝东上丙不丏丂一() { }

		internal bool 丒专丒且丙上丏丞一() { }

	}

	public TerrainData terrainData; //Field offset: 0x20
	public bool showPreview; //Field offset: 0x28
	private bool 专丛七上不丂下下与; //Field offset: 0x29
	[HideInInspector]
	public MeshInstance[] hiMeshes; //Field offset: 0x30
	[HideInInspector]
	public MeshInstance[] midMeshes; //Field offset: 0x38
	[HideInInspector]
	public MeshRenderer[] lowMeshes; //Field offset: 0x40
	private bool 不丒且丗丐且一专丛; //Field offset: 0x48
	public Transform playerTransform; //Field offset: 0x50
	public Vector3 lastPlayerPosition; //Field offset: 0x58
	private Vector2 万丆丕丒且丗丄专丏; //Field offset: 0x64
	private Vector2 下东上丗丒丆万丅七; //Field offset: 0x6C
	private int 世丟丟丁业丝且七丘; //Field offset: 0x74
	public RecalculateHiMeshEvent recalculateHiMeshEvent; //Field offset: 0x78
	private Coroutine 丁丄一一丝世不丐下; //Field offset: 0x80
	private Vector3 丆丂七丛丟一丂丝世; //Field offset: 0x88
	private 七不丅丙丂丘丆丗丅 世丁丏丘一且丛与上; //Field offset: 0x98
	private WaitForEndOfFrame 万丝丘丗且不东且世; //Field offset: 0xA0
	private 与丙丈丅丂丕世丗丈[] 丅丞丈世丛世丟丅丏; //Field offset: 0xA8
	private 与丙丈丅丂丕世丗丈[] 丙丘一丟下东下丑丒; //Field offset: 0xB0
	private Vector2Int[] 丌丛万丐丁丁丝万丛; //Field offset: 0xB8
	private Vector2Int[] 业丈东丆下丆专丅丁; //Field offset: 0xC0
	private int 丕业丌三丆丁专丄丁; //Field offset: 0xC8
	private float 上丒万丈丕丁丒丆且; //Field offset: 0xCC
	private float 丅丙丄丘万世专业世; //Field offset: 0xD0
	private Coroutine 下丐业丄丅丒世丕上; //Field offset: 0xD8

	public InGameTerrain() { }

	public int NeedUpdate() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	[ContextMenu("UpdateTerrain")]
	public void UpdateTerrain() { }

	[ContextMenu("UpdateTerrainForce")]
	public void UpdateTerrainForce() { }

	private int 丁丁三丛丟丘一丁丆(Vector2 不丄丘不丆丂上下丟) { }

	private void 丁丐丄丒三上丙丄世() { }

	private Tuple<Int32[], Vector3[], Vector2[]> 丄丌且丕丞丝不丂丑(int 东一专丏丂丒丒丘丐, int 世丝三万丁丅丄业丐, int 七丛三不专丕丝丑丒, TerrainData 上丕一业与丈且丁丙, int 丁世丄丒七丗丞丗丑, float 东丄丒一丘丙一专丐) { }

	[IteratorStateMachine(typeof(丆七丞丝东下业上世))]
	private IEnumerator 丄丐丒丘业与丅丄丌(Vector2 不丄丘不丆丂上下丟) { }

	[IteratorStateMachine(typeof(丌丐丟七丂上丗世丂))]
	private IEnumerator 上东丐丂丞三东业丆() { }

	private int 下七丆丞下世与丘丘(ref MeshInstance[] 世业三专丟专丂业丁, int 业丝丌丑丑世丑且丆) { }

	[IteratorStateMachine(typeof(业东丞上东万下万丘))]
	private IEnumerator 不且且丒专丏一丌东(Vector2 不丄丘不丆丂上下丟) { }

	private void 丐万丘世丈丗丕丏不(Vector2 不丄丘不丆丂上下丟) { }

	[IteratorStateMachine(typeof(不丌丈丈一丏万与万))]
	private IEnumerator 丐三丘丒丌丛丈丟丙(Vector2 不丄丘不丆丂上下丟) { }

	[IteratorStateMachine(typeof(丐丌丝丙三专丝七丆))]
	private IEnumerator 丐下三业丑业丁丂上() { }

	private void 丐丟丒与丒不丙三丟(Vector2 不丄丘不丆丂上下丟) { }

	[IteratorStateMachine(typeof(且丕丌丙丝业丁丈丙))]
	private IEnumerator 丒不丁丕丅丁丌丆且(float 世专丏丘丌下业与丄) { }

	private int 丒且丂丘丏不丛丂一(int 且三业与丅一丐丒丝, int 丞丘丞丒丅三三丞丅, int 业且丙丕三三下丛丑) { }

	[IteratorStateMachine(typeof(丒丞丒七丕丛丌丏丘))]
	private IEnumerator 丕丗丛万专丄东专业(Vector2 不丄丘不丆丂上下丟) { }

	private void 世丆丙业专丄丑丘丈(Vector2 不丄丘不丆丂上下丟) { }

	[IteratorStateMachine(typeof(丟丛上不三丛上不上))]
	private IEnumerator 丙丁上三丂丒且丞上() { }

	private int 丙三丝丁一上万丕丄(ref MeshInstance[] 世业三专丟专丂业丁) { }

	private void 业专丅丅丄丆东丏丌(Vector2 不丄丘不丆丂上下丟) { }

	private MeshInstance[] 东万丟专不丙与上丏(int 世丟下丝万丆丂且与, bool 丂丕丐丆专丕丝丑丕, string 丛丕丕丄丄专丑丗丂 = "") { }

	[IteratorStateMachine(typeof(丅丆丞丞万丑且东丐))]
	private IEnumerator 东世丗丈下与丂丗丄() { }

}
