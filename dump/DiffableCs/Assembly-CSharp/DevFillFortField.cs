//Type is in global namespace

internal sealed class DevFillFortField : PGBehaviour
{
	[Flags]
	public enum 丙东业丄专丌丌丄丑
	{
		Default = 1,
		Medium = 2,
		Strong = 4,
	}

	public 丙东业丄专丌丌丄丑 fortType; //Field offset: 0x50

	public DevFillFortField() { }

	public void U_FillFort() { }

}
