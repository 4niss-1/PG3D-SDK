namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys; //Field offset: 0x0
	private static ResourceManager s_resourceManager; //Field offset: 0x8

	internal static string Arg_KeyNotFoundWithKey
	{
		 get { } //Length: 86
	}

	internal static string ArrayInitializedStateNotEqual
	{
		 get { } //Length: 86
	}

	internal static string ArrayLengthsNotEqual
	{
		 get { } //Length: 86
	}

	internal static string CapacityMustEqualCountOnMove
	{
		 get { } //Length: 86
	}

	internal static string CollectionModifiedDuringEnumeration
	{
		 get { } //Length: 86
	}

	internal static string DuplicateKey
	{
		 get { } //Length: 86
	}

	internal static string InvalidOperationOnDefaultArray
	{
		 get { } //Length: 86
	}

	internal static ResourceManager ResourceManager
	{
		 get { } //Length: 269
	}

	private static SR() { }

	[NullableContext(1)]
	internal static string Format(string resourceFormat, object p1) { }

	internal static string get_Arg_KeyNotFoundWithKey() { }

	internal static string get_ArrayInitializedStateNotEqual() { }

	internal static string get_ArrayLengthsNotEqual() { }

	internal static string get_CapacityMustEqualCountOnMove() { }

	internal static string get_CollectionModifiedDuringEnumeration() { }

	internal static string get_DuplicateKey() { }

	internal static string get_InvalidOperationOnDefaultArray() { }

	internal static ResourceManager get_ResourceManager() { }

	[NullableContext(1)]
	internal static string GetResourceString(string resourceKey, string defaultString = null) { }

	private static bool UsingResourceKeys() { }

}
