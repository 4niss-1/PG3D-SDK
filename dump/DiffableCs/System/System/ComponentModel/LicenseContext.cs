namespace System.ComponentModel;

public class LicenseContext : IServiceProvider
{

	public virtual LicenseUsageMode UsageMode
	{
		 get { } //Length: 3
	}

	public LicenseContext() { }

	public virtual LicenseUsageMode get_UsageMode() { }

	public virtual string GetSavedLicenseKey(Type type, Assembly resourceAssembly) { }

	public virtual object GetService(Type type) { }

	public virtual void SetSavedLicenseKey(Type type, string key) { }

}
