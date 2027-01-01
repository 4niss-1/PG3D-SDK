namespace Unity.Mathematics;

[DebuggerTypeProxy(typeof(DebuggerProxy))]
[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
public struct float4 : IEquatable<float4>, IFormattable
{
	internal sealed class DebuggerProxy
	{

	}

	public float x; //Field offset: 0x0
	public float y; //Field offset: 0x4
	public float z; //Field offset: 0x8
	public float w; //Field offset: 0xC

	public float4(float3 xyz, float w) { }

	public bool Equals(float4 rhs) { }

	public override bool Equals(object o) { }

	public override int GetHashCode() { }

	public static Vector4 op_Implicit(float4 v) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}
