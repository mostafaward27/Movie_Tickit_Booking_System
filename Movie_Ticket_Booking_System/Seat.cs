public struct Seat
{
    public char Row;
    public int Number;

    public Seat(char row, int number)
    {
        Row = row;
        Number = number;
    }

    public override string ToString()
    {
        return $"{Row}{Number}";
    }
}