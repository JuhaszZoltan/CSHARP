class PassengerCategory
{
    public string Name { get; set; }
    public int Surviving { get; set; }
    public int Missing { get; set; }

    public override string ToString()
        => $"{Name+':', -24} {Surviving + Missing, 3} ppl";

    public PassengerCategory(string row)
    {
        var v = row.Split(';');
        Name = v[0];
        Surviving = int.Parse(v[1]);
        Missing = int.Parse(v[2]);
    }
}
