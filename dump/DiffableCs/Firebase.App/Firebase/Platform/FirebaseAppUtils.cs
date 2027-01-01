namespace Firebase.Platform;

internal class FirebaseAppUtils : IFirebaseAppUtils
{
	private static FirebaseAppUtils instance; //Field offset: 0x0

	public static FirebaseAppUtils Instance
	{
		 get { } //Length: 78
	}

	private static FirebaseAppUtils() { }

	public FirebaseAppUtils() { }

	public static FirebaseAppUtils get_Instance() { }

	public PlatformLogLevel GetLogLevel() { }

	public void PollCallbacks() { }

	public void TranslateDllNotFoundException(Action action) { }

}
