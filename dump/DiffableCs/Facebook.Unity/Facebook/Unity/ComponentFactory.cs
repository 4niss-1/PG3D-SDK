namespace Facebook.Unity;

internal class ComponentFactory
{
	internal enum IfNotExist
	{
		AddNew = 0,
		ReturnNull = 1,
	}

	private static GameObject facebookGameObject; //Field offset: 0x0

	private static GameObject FacebookGameObject
	{
		 get { } //Length: 220
	}

	public static T AddComponent() { }

	private static GameObject get_FacebookGameObject() { }

	public static T GetComponent(IfNotExist ifNotExist = 0) { }

}
