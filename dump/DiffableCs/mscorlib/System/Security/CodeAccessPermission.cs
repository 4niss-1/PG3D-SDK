namespace System.Security;

[ComVisible(True)]
[MonoTODO("CAS support is experimental (and unsupported).")]
public abstract class CodeAccessPermission : IPermission, ISecurityEncodable
{

	protected CodeAccessPermission() { }

	internal static PermissionState CheckPermissionState(PermissionState state, bool allowUnrestricted) { }

	[Conditional("MONO_FEATURE_CAS")]
	public void Demand() { }

	[ComVisible(False)]
	public override bool Equals(object obj) { }

	[ComVisible(False)]
	public override int GetHashCode() { }

	public abstract bool IsSubsetOf(IPermission target) { }

	private void System.Security.IPermission.Demand() { }

	public override string ToString() { }

	public abstract SecurityElement ToXml() { }

}
