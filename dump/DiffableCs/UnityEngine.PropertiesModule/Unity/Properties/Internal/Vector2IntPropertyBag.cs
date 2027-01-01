namespace Unity.Properties.Internal;

internal class Vector2IntPropertyBag
{
	private class XProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override string Name
		{
			 get { } //Length: 44
		}

		public XProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref Vector2Int container) { }

		public override void SetValue(ref Vector2Int container, int value) { }

	}

	private class YProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override string Name
		{
			 get { } //Length: 44
		}

		public YProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref Vector2Int container) { }

		public override void SetValue(ref Vector2Int container, int value) { }

	}


	public Vector2IntPropertyBag() { }

}
