namespace Unity.Properties.Internal;

internal class BoundsIntPropertyBag
{
	private class PositionProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override string Name
		{
			 get { } //Length: 44
		}

		public PositionProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3Int GetValue(ref BoundsInt container) { }

		public override void SetValue(ref BoundsInt container, Vector3Int value) { }

	}

	private class SizeProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override string Name
		{
			 get { } //Length: 44
		}

		public SizeProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3Int GetValue(ref BoundsInt container) { }

		public override void SetValue(ref BoundsInt container, Vector3Int value) { }

	}


	public BoundsIntPropertyBag() { }

}
