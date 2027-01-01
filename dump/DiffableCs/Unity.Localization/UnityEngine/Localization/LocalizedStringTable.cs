namespace UnityEngine.Localization;

public class LocalizedStringTable
{

	protected override LocalizedDatabase<StringTable, StringTableEntry> Database
	{
		 get { } //Length: 48
	}

	public LocalizedStringTable() { }

	public LocalizedStringTable(TableReference tableReference) { }

	protected override LocalizedDatabase<StringTable, StringTableEntry> get_Database() { }

}
