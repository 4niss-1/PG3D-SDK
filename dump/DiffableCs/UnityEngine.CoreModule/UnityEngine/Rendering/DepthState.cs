namespace UnityEngine.Rendering;

public struct DepthState : IEquatable<DepthState>
{
	private byte m_WriteEnabled; //Field offset: 0x0
	private sbyte m_CompareFunction; //Field offset: 0x1

	public bool Equals(DepthState other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

}
