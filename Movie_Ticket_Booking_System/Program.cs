
using Movie_Ticket_Booking_System;

Console.WriteLine("Enter Movie Name: ");
string movieName = Console.ReadLine();
Console.WriteLine("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ):");
int ticketType = int.Parse(Console.ReadLine());
Console.WriteLine("Enter Seat Row (A, B, C...): ");
char seatRow = char.Parse(Console.ReadLine());
Console.WriteLine("Enter Seat Number: ");
int seatNumber = int.Parse(Console.ReadLine());
Console.WriteLine("Enter Price: ");
double price = double.Parse(Console.ReadLine());
Console.WriteLine("Enter Discount Amount :");
double discountAmount = double.Parse(Console.ReadLine());
Console.WriteLine();

double discountBefore = discountAmount;
Ticket ticket = new Ticket(movieName, (TicketType)ticketType, new Seat(seatRow, seatNumber), price);
ticket.PrintTicket(discountBefore, discountAmount);
