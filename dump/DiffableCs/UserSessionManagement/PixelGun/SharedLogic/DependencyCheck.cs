namespace PixelGun.SharedLogic;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DependencyCheck : IDependencyCheck
{

	public DependencyCheck() { }

	private Type PixelGun.SharedLogic.IDependencyCheck.GetILoggerType() { }

	private string PixelGun.SharedLogic.IDependencyCheck.TestJson(string jsonString) { }

	private bool PixelGun.SharedLogic.IDependencyCheck.TryLog(object logger, string message, out string explanation) { }

}
