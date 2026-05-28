public class ConsoleMenu 
{
    public State CurrentState { get; set; }
    public Database Db;

    public ConsoleMenu(Database db) 
    { 
        Db = db;
        CurrentState = State.MAIN_MENU;
    }

    public string? GetInput()
    {
        return Console.ReadLine();
    }

    private void ProcessInput()
    {
        string? input = GetInput();
        if(input == null) 
        {
            Console.WriteLine("Invalid input");
            return;
        }
        if(input == "q" || input == "quit")
        {
            CurrentState = State.END;
        }
        switch(CurrentState) {
            case State.MAIN_MENU:
                if(input == "v")
                {
                    CurrentState = State.VIEW_MENU;
                }
                else if(input == "a")
                {
                    CurrentState = State.ADD_MENU;
                }
                else if(input == "e")
                {
                    CurrentState = State.EDIT_MENU;
                }
                else if(input == "d")
                {
                    CurrentState = State.DELETE_MENU;
                }
                break;
            case State.ADD_MENU:
                if(input == "b")
                {
                    CurrentState = State.MAIN_MENU;
                    return;
                }
                string[] inputs = input.Split(",");
                if(inputs.Count() == 4)
                {
                    if(int.TryParse(inputs[0], out int id) && int.TryParse(inputs[2], out int quantity) &&
                    double.TryParse(inputs[2], out double price))
                    {
                        bool success = Db.InsertItem(new Item(id, inputs[1], quantity, price));
                        if(success)
                        {
                            Console.WriteLine("Item " + id + " wrote to database!");
                        }
                        else
                        {
                            Console.WriteLine("This item id is already in the database!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid format!");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid format!");
                }
                break;
            case State.EDIT_MENU:
                if(input == "b")
                {
                    CurrentState = State.MAIN_MENU;
                    return;
                }
                string[] editInputs = input.Split(",");
                if(editInputs.Count() == 4)
                {
                    if(int.TryParse(editInputs[0], out int id) && int.TryParse(editInputs[2], out int quantity) &&
                    double.TryParse(editInputs[2], out double price))
                    {
                        bool success = Db.UpdateItem(id, editInputs[1], quantity, price);
                        if(success)
                        {
                            Console.WriteLine("Item " + id + " updated");
                        }
                        else
                        {
                            Console.WriteLine("This item id is already in the database!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid format!");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid format!");
                }
                break;
            case State.VIEW_MENU:
                if(input == "b")
                {
                    CurrentState = State.MAIN_MENU;
                    return;
                }
                else if(input == "a")
                {
                    List<Item> items = Db.GetAllItems();
                    if(items.Count == 0) 
                    {
                        Console.WriteLine("No items in database!");
                        return;
                    } 
                    for(int i = 0; i < items.Count; i++) {
                        items[i].PrintItem();
                    }
                }
                else if(int.TryParse(input, out int itemId))
                {
                    Item? item = Db.GetItem(itemId);
                    if(item == null)
                    {
                        Console.WriteLine("No item found with this id");
                        return;
                    }
                    item.PrintItem();
                }
                else
                {
                    Console.WriteLine("Invalid id, ids are a whole number");
                }
                break;
            case State.DELETE_MENU:
                if(input == "b")
                {
                    CurrentState = State.MAIN_MENU;
                }
                else if(input == "a")
                {
                    Db.DeleteDatabase();
                    Db.Init();
                }
                else if(int.TryParse(input, out int id))
                {
                    bool success = Db.DeleteItem(id);
                    if(success)
                    {
                        Console.WriteLine("Item " + id + " deleted!");
                    }
                    else
                    {
                        Console.WriteLine("No item found with this id");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid id, ids are a whole number");
                }
                break;
        }
    }

    public void DoLogic()
    {
        switch(CurrentState) {
            case State.MAIN_MENU:
                PrintMainMenu();
                break;
            case State.ADD_MENU:
                PrintAddItem();
                break;
            case State.EDIT_MENU:
                PrintEditItem();
                break;
            case State.VIEW_MENU:
                PrintViewDatabase();
                break;
            case State.DELETE_MENU:
                PrintDeleteMenu();
                break;
        }
        ProcessInput();
    }

    public void PrintMainMenu() {
        Console.WriteLine("---=== Main Menu ===---");
        Console.WriteLine("Type a letter and press enter to continue");
        Console.WriteLine("v: view database");
        Console.WriteLine("a: add item");
        Console.WriteLine("e: edit item");
        Console.WriteLine("d: delete item or database");
        Console.WriteLine("q: quit");
    }
    public void PrintDeleteMenu() {
        Console.WriteLine("type an id to delete it, a to delete the whole database and create a new one, or b to go back!");
    }


    public void PrintViewDatabase()
    {
        Console.WriteLine("type an id to view a specific item, a to print everything or b to go back");
    }

    public void PrintAddItem()
    {
        Console.WriteLine("please give item details in this format or type b to go back:");
        Console.WriteLine("id,name,quantity,price");
    }

    public void PrintEditItem()
    {
        Console.WriteLine("please give new item details in this format or type b to go back:");
        Console.WriteLine("id,updatedName,updatedQuantity,updatedPrice");
    }
}