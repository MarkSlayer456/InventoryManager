using System;

class Program
{
    static void Main(string[] args)
    {
        Database db = new();
        ConsoleMenu cm = new(db);
        Item i = new(0, "Apple", 5, 1.25);
        db.InsertItem(i);
        while(cm.CurrentState != State.END) 
        {
            cm.DoLogic();
        }
    }
}
