namespace Org.BouncyCastle.Crypto.Tls;

public class NewSessionTicket
{
	protected readonly long mTicketLifetimeHint; //Field offset: 0x10
	protected readonly byte[] mTicket; //Field offset: 0x18

	public virtual byte[] Ticket
	{
		 get { } //Length: 5
	}

	public virtual long TicketLifetimeHint
	{
		 get { } //Length: 5
	}

	public NewSessionTicket(long ticketLifetimeHint, byte[] ticket) { }

	public virtual void Encode(Stream output) { }

	public virtual byte[] get_Ticket() { }

	public virtual long get_TicketLifetimeHint() { }

	public static NewSessionTicket Parse(Stream input) { }

}
