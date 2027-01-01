namespace UnityEngine.Playables;

[NativeHeader("Modules/Director/ScriptBindings/PlayableSystems.bindings.h")]
[StaticAccessor("PlayableSystemsBindings", StaticAccessorType::DoubleColon (2))]
internal static class PlayableSystems
{
	[DefaultMember("Item")]
	private class DataPlayableOutputList : IReadOnlyList<DataPlayableOutput>, IEnumerable<DataPlayableOutput>, IEnumerable, IReadOnlyCollection<DataPlayableOutput>
	{
		private class DataPlayableOutputEnumerator : IEnumerator<DataPlayableOutput>, IEnumerator, IDisposable
		{
			private DataPlayableOutputList m_List; //Field offset: 0x10
			private int m_Index; //Field offset: 0x18

			public DataPlayableOutput Current
			{
				 get { } //Length: 437
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 84
			}

			public DataPlayableOutputEnumerator(DataPlayableOutputList list) { }

			public void Dispose() { }

			public DataPlayableOutput get_Current() { }

			public bool MoveNext() { }

			public void Reset() { }

			private object System.Collections.IEnumerator.get_Current() { }

		}

		private PlayableOutputHandle* m_Outputs; //Field offset: 0x10
		private int m_Count; //Field offset: 0x18

		public int Count
		{
			 get { } //Length: 4
		}

		public DataPlayableOutput Item
		{
			 get { } //Length: 329
		}

		public DataPlayableOutputList(PlayableOutputHandle* outputs, int count) { }

		public int get_Count() { }

		public DataPlayableOutput get_Item(int index) { }

		public IEnumerator<DataPlayableOutput> GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public delegate PlayableSystemDelegate
	{

		public PlayableSystemDelegate(object object, nint method) { }

		public virtual void Invoke(IReadOnlyList<DataPlayableOutput> outputs) { }

	}

	public enum PlayableSystemStage
	{
		FixedUpdate = 0,
		FixedUpdatePostPhysics = 1,
		Update = 2,
		AnimationBegin = 3,
		AnimationEnd = 4,
		LateUpdate = 5,
		Render = 6,
	}

	private static Dictionary<int, Type> s_SystemTypes; //Field offset: 0x0
	private static Dictionary<int, PlayableSystemDelegate> s_Delegates; //Field offset: 0x8
	private static ReaderWriterLockSlim s_RWLock; //Field offset: 0x10

	private static PlayableSystems() { }

	private static int CombineTypeAndIndex(int typeIndex, PlayableSystemStage stage) { }

	[RequiredByNativeCode]
	private static bool Internal_CallSystemDelegate(int systemIndex, PlayableSystemStage stage, nint outputsPtr, int numOutputs) { }

}
