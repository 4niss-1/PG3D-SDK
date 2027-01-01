namespace UnityEngine.Playables;

public struct PlayableBinding
{
	[VisibleToOtherModules]
	internal delegate CreateOutputMethod
	{

		public CreateOutputMethod(object object, nint method) { }

		public virtual PlayableOutput Invoke(PlayableGraph graph, string name) { }

	}

	public static readonly PlayableBinding[] None; //Field offset: 0x0
	public static readonly double DefaultDuration; //Field offset: 0x8
	private string m_StreamName; //Field offset: 0x0
	private Object m_SourceObject; //Field offset: 0x8
	private Type m_SourceBindingType; //Field offset: 0x10
	private CreateOutputMethod m_CreateOutputMethod; //Field offset: 0x18

	public Object sourceObject
	{
		 get { } //Length: 7
	}

	private static PlayableBinding() { }

	[VisibleToOtherModules]
	internal static PlayableBinding CreateInternal(string name, Object sourceObject, Type sourceType, CreateOutputMethod createFunction) { }

	internal PlayableOutput CreateOutput(PlayableGraph graph) { }

	public Object get_sourceObject() { }

}
