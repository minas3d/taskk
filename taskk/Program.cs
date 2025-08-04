#region task

List<int> mylist = new List<int>();
while (true)
{
    Console.WriteLine("Please choose the operation you want");
    Console.WriteLine(" A - add");
    Console.WriteLine(" p - print ");
    Console.WriteLine(" M - mean ");
    Console.WriteLine(" S - smallist "); 
    Console.WriteLine(" L - largest ");
    Console.WriteLine(" F - found ");
    Console.WriteLine(" C - clear  ");
    Console.WriteLine(" D  -sort Descending");
    Console.WriteLine(" E - sort Acscending");
    Console.WriteLine(" Q - Quit ");
    char your_choice = Convert.ToChar(Console.ReadLine());
    if (your_choice == 'Q')
        break;

    switch (your_choice)
    {
        case 'A':
            Console.WriteLine("plese enter numper to add");
            int x = Convert.ToInt32(Console.ReadLine());
            bool add2 = false;
            for (int i = 0; i < mylist.Count; i++)
            {
                if (x == mylist[i])
                {
                    Console.WriteLine("You cannot add this item because it has already been added before.");
                    add2 = true;
                }
            }
            if (!add2)
            {
                mylist.Add(x);
            }
            Console.WriteLine("==============================================================");
            break;

        case 'P':
            if (mylist.Count == 0)
            {
                Console.WriteLine("The list is empty. Press the 'A' key to add items.");
            }
            else
            {
                Console.WriteLine("The items in the list are:");

                for (int i = 0; i < mylist.Count; i++)
                {
                    Console.WriteLine(mylist[i]);
                }
            }
            Console.WriteLine("==============================================================");
            break;

        case 'M':
            int sum = 0;
            for (int i = 0; i < mylist.Count; i++)
            {
                sum += mylist[i];

            }
            double mean = sum / mylist.Count;
            Console.WriteLine($" the average is = {mean}");
            Console.WriteLine("==============================================================");
            break;

        case 'S':
            int smallest = mylist[0];
            for (int i = 1; i < mylist.Count; i++)
            {
                if (mylist[i] < smallest)
                {
                    smallest = mylist[i];
                }

            }
            Console.WriteLine($"the smallest is = {smallest}");
            Console.WriteLine("==============================================================");
            break;

        case 'L':
            int largest = mylist[0];
            for (int i = 1; i < mylist.Count; i++)
            {

                if (mylist[i] > largest)
                {
                    largest = mylist[i];
                }

            }
            Console.WriteLine($"the largest is = {largest}");
            Console.WriteLine("==============================================================");

            break;

        case 'F':
            Console.WriteLine("enter your number yo need to found it ");
            int found = Convert.ToInt32(Console.ReadLine());
            bool found2 = false;
            for (int i = 0; i < mylist.Count; i++)
            {
                if (mylist[i] == found)
                {
                    Console.WriteLine($"This number was found at index {i}");
                    found2 = true;

                }

            }
            if (!found2)
            {
                Console.WriteLine(" not found ");
            }
            Console.WriteLine("==============================================================");
            break;

        case 'C':

            mylist.Clear();
            Console.WriteLine("OK your list is now empty");
            Console.WriteLine("==============================================================");
            break;

        case 'D':
            for (int i = 0; i < mylist.Count; i++)
            {
                int max = i;
                for (int j = i; j < mylist.Count; j++)
                {
                    if (mylist[j] > mylist[max])
                        max = j;
                }

                int temp = mylist[i];
                mylist[i] = mylist[max];
                mylist[max] = temp;

            }
            Console.WriteLine("Sorting the items in descending order is");
            for (int i = 0; i < mylist.Count; i++)
            {
                Console.WriteLine(mylist[i]);
            }
            
            Console.WriteLine("==============================================================");
            break;

        case 'E':
            for (int i = 0; i < mylist.Count - 1; i++)
            {
                int mini = i;
                for (int j = i; j < mylist.Count; j++)
                {
                    if (mylist[j] < mylist[mini])
                        mini = j;
                }

                int temp = mylist[i];
                mylist[i] = mylist[mini];
                mylist[mini] = temp;

            }
            Console.WriteLine("Sorting the items in ascending order is:");
            for (int i = 0; i < mylist.Count; i++)
            {
                Console.WriteLine(mylist[i]);
            }
            
            Console.WriteLine("==============================================================");
            break;

        default:
            Console.WriteLine("This operation is not available");
            Console.WriteLine("==============================================================");
            break;

    }

}

#endregion




