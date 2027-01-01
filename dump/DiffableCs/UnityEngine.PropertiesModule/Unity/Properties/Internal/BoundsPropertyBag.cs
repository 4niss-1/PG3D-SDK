namespace Unity.Properties.Internal;

internal class BoundsPropertyBag
{
	private class CenterProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override string Name
		{
			 get { } //Length: 44
		}

		public CenterProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3 GetValue(ref Bounds container) { }

		public override void SetValue(ref Bounds container, Vector3 value) { }

	}

	private class ExtentsProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override string Name
		{
			 get { } //Length: 44
		}

		public ExtentsProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3 GetValue(ref Bounds container) { }

		public override void SetValue(ref Bounds container, Vector3 value) { }

	}


	public BoundsPropertyBag() { }

}
