

//ASSIGNMENT 4

//PART 01
//Q1) static binding happens at compile time, used in non virtual methods and method overloading.
// dynamic binding happens at runtime. the method that executes depends on the actual object type, not the variable type. used with virtual methods, overriding, and polymorphism

//Q2) method overloading is multiple methods with the same name but different parameters, and occurs within the same class. it is resolved at compile time
//method overriding , the child class provides a new implementation of a method defined in the parent class. it is used with inheritance and is resolved at runtime

//Q3)the keywords used are :
//virtual-  which allows a method to be overridden in child classes
//override- provides a new implemmentation of a virtual method
//base- calls the parent class version of the method
//sealed override- prevents further overriding


//PART 02
public class Ticket
{
    private static int counter = 0;

    public int TicketId { get; }
    public string MovieName { get; set; }

    protected decimal price;

    public decimal PriceAfterTax
    {
        get { return price * 1.14m; }
    }

    public Ticket(string movieName, decimal price)
    {
        TicketId = ++counter;
        MovieName = movieName;
        this.price = price;
    }

    public static int GetTotalTickets()
    {
        return counter;
    }

    public virtual void PrintTicket()
    {
        Console.WriteLine($"Ticket #{TicketId}");
        Console.WriteLine($"{MovieName} | Price: {price} EGP | After Tax: {PriceAfterTax:F2} EGP");
    }

    public void SetPrice(decimal price)
    {
        this.price = price;
    }

    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        this.price = basePrice * multiplier;
    }
}

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movie, decimal price, string seat)
        : base(movie, price)
    {
        SeatNumber = seat;
    }

    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"Seat: {SeatNumber}");
    }
}

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; } = 50;

    public VIPTicket(string movie, decimal price, bool lounge)
        : base(movie, price)
    {
        LoungeAccess = lounge;
    }

    public override void PrintTicket()
    {
        decimal total = price + ServiceFee;

        Console.WriteLine($"Ticket #{TicketId}");
        Console.WriteLine($"{MovieName} | Price: {total} EGP | After Tax: {(total * 1.14m):F2} EGP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
    }
}

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movie, decimal price, bool is3D)
        : base(movie, is3D ? price + 30 : price)
    {
        Is3D = is3D;
    }

    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"IMAX 3D: {(Is3D ? "Yes" : "No")}");
    }
}

public sealed class Projector
{
    public void Start()
    {
        Console.WriteLine("Projector started.");
    }

    public void Stop()
    {
        Console.WriteLine("Projector stopped.");
    }
}

public class Cinema
{
    private Projector projector = new Projector();
    private Ticket[] tickets = new Ticket[20];

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                break;
            }
        }
    }

    public void PrintAllTickets()
    {
        foreach (Ticket t in tickets)
        {
            if (t != null)
                t.PrintTicket();
        }

        Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
    }

    public void OpenCinema()
    {
        Console.WriteLine("========== Cinema Opened =========");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine("========== Cinema Closed =========");
        projector.Stop();
    }

    // Polymorphism example
    public static void ProcessTicket(Ticket t)
    {
        t.PrintTicket();
    }
}

class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema();

        cinema.OpenCinema();

        StandardTicket t1 = new StandardTicket("Inception", 120, "A-5");
        VIPTicket t2 = new VIPTicket("Avengers", 158, true);
        IMAXTicket t3 = new IMAXTicket("Dune", 180, false);

        // Test overloading
        t1.SetPrice(120);
        t1.SetPrice(100, 1.2m);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        Cinema.ProcessTicket(t2);

        cinema.CloseCinema();
    }
}