namespace System.Data;

[DefaultProperty("ConstraintName")]
[TypeConverter(typeof(ConstraintConverter))]
public abstract class Constraint
{
	private string _schemaName; //Field offset: 0x10
	private bool _inCollection; //Field offset: 0x18
	private DataSet _dataSet; //Field offset: 0x20
	internal string _name; //Field offset: 0x28
	internal PropertyCollection _extendedProperties; //Field offset: 0x30

	[CLSCompliant(False)]
	protected virtual DataSet _DataSet
	{
		 get { } //Length: 5
	}

	[DefaultValue(null)]
	public virtual string ConstraintName
	{
		 get { } //Length: 5
		 set { } //Length: 545
	}

	[Browsable(False)]
	public PropertyCollection ExtendedProperties
	{
		 get { } //Length: 106
	}

	internal virtual bool InCollection
	{
		 get { } //Length: 5
		 set { } //Length: 87
	}

	internal string SchemaName
	{
		 get { } //Length: 62
		 set { } //Length: 57
	}

	public abstract DataTable Table
	{
		 get { } //Length: 0
	}

	protected Constraint() { }

	internal abstract bool CanBeRemovedFromCollection(ConstraintCollection constraint, bool fThrowException) { }

	internal abstract bool CanEnableConstraint() { }

	internal abstract void CheckCanAddToCollection(ConstraintCollection constraint) { }

	internal abstract void CheckConstraint(DataRow row, DataRowAction action) { }

	internal void CheckConstraint() { }

	internal abstract void CheckState() { }

	protected void CheckStateForProperty() { }

	internal abstract Constraint Clone(DataSet destination, bool ignoreNSforTableLookup) { }

	internal abstract Constraint Clone(DataSet destination) { }

	internal abstract bool ContainsColumn(DataColumn column) { }

	protected virtual DataSet get__DataSet() { }

	public virtual string get_ConstraintName() { }

	public PropertyCollection get_ExtendedProperties() { }

	internal virtual bool get_InCollection() { }

	internal string get_SchemaName() { }

	public abstract DataTable get_Table() { }

	internal abstract bool IsConstraintViolated() { }

	public virtual void set_ConstraintName(string value) { }

	internal virtual void set_InCollection(bool value) { }

	internal void set_SchemaName(string value) { }

	public override string ToString() { }

}
