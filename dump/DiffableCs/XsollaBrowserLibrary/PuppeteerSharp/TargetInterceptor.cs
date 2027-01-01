namespace PuppeteerSharp;

internal delegate TargetInterceptor
{

	public TargetInterceptor(object object, nint method) { }

	public virtual void Invoke(Target createdTarget, Target parentTarget) { }

}
