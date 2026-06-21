
using System.Net.Http.Headers;

namespace Movie_Ticket_Booking_System;

public class Ticket
{
    public String MovieName;
    public TicketType Type;
    public Seat seat;
    private double price;

    public Ticket(String movieName, TicketType type, Seat seat, double price)
    {
        MovieName = movieName;
        Type = type;
        this.seat = seat;
        this.price = price;
    }

    public Ticket(String movieName)
    {
        MovieName = movieName;
        Type = TicketType.Standard;
        seat = new Seat('A', 1);
        price = 50.0;
    }

    public double CalcTotall(double Tax)
    {
        return price + (price * (Tax / 100));
    }

    public double ApplyDiscount(ref double discountAmount)
    {
        if (discountAmount > 0 && discountAmount < price)
        {
            price -= discountAmount;
            discountAmount = 0;
        }
        return price;
    }

    public void PrintTicket(double discountBefore, double discountAmount)
    {
        Console.WriteLine("===== Ticket Info =====");
        Console.WriteLine("Movie   : " + MovieName);
        Console.WriteLine("Type    : " + Type);
        Console.WriteLine("Seat    : " + seat);
        Console.WriteLine("Price   : " + price);
        Console.WriteLine("Total (14% tax) : " + CalcTotall(14)); 

        Console.WriteLine();

        Console.WriteLine("===== After Discount =====");
        Console.WriteLine("Discount before : " + discountBefore);
        Console.WriteLine("Discount after  : " + discountAmount);
        Console.WriteLine("Movie   : " + MovieName);
        Console.WriteLine("Type    : " + Type);
        Console.WriteLine("Seat    : " + seat);
        Console.WriteLine("Price   : " + ApplyDiscount(ref discountAmount));
        Console.WriteLine("Total (14% tax) : " + CalcTotall(14));
    }
}

