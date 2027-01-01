namespace UsingTheirs.RemoteInspector;

public static class HandlerApplyGameObject
{

	public static Component FindComponent(int instanceId, GameObject go) { }

	private static FieldInfo FindFieldInfo(string name, Component component) { }

	private static PropertyInfo FindPropertyInfo(string name, Component component) { }

	public static int HandlerMain(string jsonRequest, ref byte[] outBuf) { }

	private static void SetComponentEnabled(Component component, bool enabled) { }

}
