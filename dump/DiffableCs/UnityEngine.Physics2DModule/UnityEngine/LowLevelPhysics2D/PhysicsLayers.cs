namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsLayers
{
	public class LayerNames : ISerializationCallbackReceiver
	{
		[SerializeField]
		internal string[] m_Names; //Field offset: 0x10
		private Dictionary<string, int> m_NameMap; //Field offset: 0x18

		internal static LayerNames DefaultLayerNames
		{
			 get { } //Length: 291
		}

		private Dictionary<string, int> NameMap
		{
			 get { } //Length: 127
		}

		private string[] Names
		{
			 get { } //Length: 97
		}

		public LayerNames() { }

		internal static LayerNames get_DefaultLayerNames() { }

		private Dictionary<string, int> get_NameMap() { }

		private string[] get_Names() { }

		public void OnAfterDeserialize() { }

		public void OnBeforeSerialize() { }

	}


}
