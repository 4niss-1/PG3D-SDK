namespace Unity.Services.Core;

internal static class UnityServicesBuilder
{
	internal delegate CreationDelegate
	{

		public CreationDelegate(object object, nint method) { }

		public virtual IUnityServices Invoke(string servicesId) { }

	}

	[CompilerGenerated]
	private static CreationDelegate <InstanceCreationDelegate>k__BackingField; //Field offset: 0x0

	internal static CreationDelegate InstanceCreationDelegate
	{
		[CompilerGenerated]
		 set { } //Length: 81
	}

	internal static void ResetStaticsOnLoad() { }

	[CompilerGenerated]
	internal static void set_InstanceCreationDelegate(CreationDelegate value) { }

}
