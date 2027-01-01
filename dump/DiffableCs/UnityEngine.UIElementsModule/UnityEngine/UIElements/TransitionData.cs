namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct TransitionData : IStyleDataGroup<TransitionData>, IEquatable<TransitionData>
{
	public List<TimeValue> transitionDelay; //Field offset: 0x0
	public List<TimeValue> transitionDuration; //Field offset: 0x8
	public List<StylePropertyName> transitionProperty; //Field offset: 0x10
	public List<EasingFunction> transitionTimingFunction; //Field offset: 0x18

	public TransitionData Copy() { }

	public void CopyFrom(ref TransitionData other) { }

	public bool Equals(TransitionData other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(TransitionData lhs, TransitionData rhs) { }

}
