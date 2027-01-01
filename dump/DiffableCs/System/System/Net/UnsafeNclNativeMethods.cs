namespace System.Net;

internal static class UnsafeNclNativeMethods
{
	internal static class HttpApi
	{
		internal static class HTTP_REQUEST_HEADER_ID
		{
			private static string[] m_Strings; //Field offset: 0x0

			private static HTTP_REQUEST_HEADER_ID() { }

			internal static string ToString(int position) { }

		}

		private static string[] m_Strings; //Field offset: 0x0

		private static HttpApi() { }

	}

	internal static class SecureStringHelper
	{

		internal static SecureString CreateSecureString(string plainString) { }

		internal static string CreateString(SecureString secureString) { }

	}


}
