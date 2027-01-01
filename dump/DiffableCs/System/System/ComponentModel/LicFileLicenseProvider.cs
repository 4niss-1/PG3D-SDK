namespace System.ComponentModel;

public class LicFileLicenseProvider : LicenseProvider
{
	private class LicFileLicense : License
	{
		private LicFileLicenseProvider _owner; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <LicenseKey>k__BackingField; //Field offset: 0x18

		public override string LicenseKey
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public LicFileLicense(LicFileLicenseProvider owner, string key) { }

		public override void Dispose() { }

		[CompilerGenerated]
		public override string get_LicenseKey() { }

	}


	public LicFileLicenseProvider() { }

	protected virtual string GetKey(Type type) { }

	public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions) { }

	protected virtual bool IsKeyValid(string key, Type type) { }

}
