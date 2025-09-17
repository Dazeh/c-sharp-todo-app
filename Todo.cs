namespace  TodoList
{
    class Todo()
    {
        static List<string> _items = [];
        
        private static string Message(string message)
        {
            return "****************************\n" +
                   message + "\n" +
                   "****************************"; 
        }
        private static void PrintTodos()
        {
            Console.WriteLine("Your todos are:");
            
            //Check if there are any todos
            if (_items.Count == 0)
            {
                Console.WriteLine("Your list is empty.");
                
                StartScreen();
              
            } 
            
            int index = 1;
            //Loop through todos and print them. 
            foreach (string item in _items)
            {
                Console.WriteLine(index + ": " + item);
                index++;
            }
            
        }

        private static void AddTodo()
        {
            Console.WriteLine("****************************\n" +
                              "Enter your Todo item:\n");

            string? response;
            
            // Wait for a non-null or non-empty value 
            while(string.IsNullOrEmpty(response = Console.ReadLine()))
            {
                Console.WriteLine("You must enter a valid option.");
            }
            
            //Add item to list
            _items.Add(response);

            //Print the Todos to the screen
            PrintTodos();
            
            //Return the user to the start screen
            StartScreen();
            
        }

        private static string GetResponse()
        {
            string? response;
            
            // Wait for a non-null or non-empty value 
            while (string.IsNullOrEmpty(response = Console.ReadLine()))
            {
                Console.WriteLine(Message("You must enter a valid option."));
            }

            return response; 
        }

        private static void DeleteTodo()
        {

            while (true)
            {
                PrintTodos();
            
                Console.WriteLine(Message("Select a todo item to delete:"));
            
                string? input = Console.ReadLine();
                
                
                // Catch if input is null or empty
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine(Message("Please enter a value"));
                    continue;
                }

                // Try and parse the input, if true return var of index
                if (!int.TryParse(input, out int index))
                {
                    Console.WriteLine(Message("Not a valid input"));
                    continue;
                }
                
                //Minus 1, since we are using the array index as the ID. 
                index -= 1; // zero-based
                
                //Checking if the user entered a valid index. 
                if (index < 0 || index >= _items.Count())
                {
                    Console.WriteLine(Message("Item ID does not exist"));
                    continue;
                }
                
                //Remove the item at index
                _items.RemoveAt(index);
                     
                Console.WriteLine(Message("Todo removed successfully."));

                break; 
            }
            
            StartScreen();
        
        }
       
        private static void ViewListOptions()
        {
            PrintTodos();
            
            Console.WriteLine("****************************\n" +
                              "1. Delete a todo \n" +
                              "2. Edit a todo\n" +
                              "****************************");

            string? response = Console.ReadLine(); 
            
            switch (response)
            {
                case "1": DeleteTodo(); 
                    break;
                case "2": ViewListOptions(); 
                    break;
            }
            
        }

        private static void StartScreen()
        {
            Console.WriteLine(Message("Welcome to your todo list"));
            
            if (_items.Count > 0)
            {
                PrintTodos();
            }
            
            
            // Ask the user what they want to do. 
            Console.WriteLine("****************************\n" +
                              "Select an option: \n" +
                              "1. Add a todo \n" +
                              "2. View list options\n" +
                              "****************************");
            
            string response = GetResponse();
            
            switch (response)
            {
                case "1": AddTodo(); 
                    break;
                case "2": ViewListOptions(); 
                    break;
            }
            
        }

        private static void Main()
        {

           StartScreen(); 
            
        }
    }
}
