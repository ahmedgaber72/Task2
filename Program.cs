using System.Transactions;

char choice=' ';

List <int> myList=new List<int> ();


do
{
    Console.WriteLine("P - Print numbers");
    Console.WriteLine("A - Add a number");
    Console.WriteLine("M - Display mean of the numbers");
    Console.WriteLine("S - Display the smallest number");
    Console.WriteLine("L - Display the largest number");
    Console.WriteLine("R - Reverse The List");
    Console.WriteLine("C - Clear The List");
    Console.WriteLine("W - Swap 2 Elements");
    Console.WriteLine("Q - Quit");
    Console.WriteLine("======================");
    Console.WriteLine("Enter Your Choice : ");
 
    choice = char.ToUpper( Convert.ToChar(Console.ReadLine()));
    if (choice != 'A' && choice != 'P' && choice != 'M' && choice != 'S' && choice != 'L' && choice != 'Q'&&choice!='R' && choice != 'C'&&choice!='W')
    {
        Console.WriteLine("Unknown selection, please try again");
        continue;
    }
    else
    {
        switch (char.ToUpper(choice))
        {
            case 'P':
                if (myList.Count == 0)
                {
                    Console.WriteLine("list is empty");

                }
                else
                {
                    Console.Write("[ ");
                    for (int i = 0; i < myList.Count; i++)
                    {
                        Console.Write($"{myList[i]} ");
                    }
                    Console.WriteLine("]");
                }
                break;

            case 'A':
                Console.WriteLine("Enter The number you want to add");
                int num = Convert.ToInt32(Console.ReadLine());
                bool dublicate = false;
                for (int i = 0;i<myList.Count; i++)
                {
                    if(myList[i] == num)
                        dublicate = true;

                }
                if (dublicate)
                    Console.WriteLine("Sorry The Number is Dublicated");
                else
                {
                    myList.Add(num);
                    Console.WriteLine("The number added Successfully ");
                }
                break;

            case 'M':
                if (myList.Count == 0)
                    Console.WriteLine("Unable to calculate the mean - no data");
                else
                {
                    
                    int sum = 0;
                    for (int i = 0; i < myList.Count; i++)
                        sum += myList[i];

                    double mean = Convert.ToDouble(sum) / myList.Count;

                    Console.WriteLine($"The mean = {mean}");
                }
                break;

            case 'S':
                if (myList.Count == 0)
                    Console.WriteLine("Unable to determine the smallest number - list is empty");
                else
                {
                    int min = myList[0];
                    for (int i = 0; i < myList.Count; i++)
                    {
                        if (myList[i] < min)
                        {
                            min = myList[i];
                        }
                    }
                    Console.WriteLine($"The Smallest Number is {min}");

                }
                break;

            case 'L':
                if (myList.Count == 0)
                    Console.WriteLine("Unable to determine The largest number - list is empty");
                else
                {
                    int max = myList[0];
                    for (int i = 0; i < myList.Count; i++)
                    {
                        if (myList[i] > max)
                        {
                            max = myList[i];
                        }
                    }
                    Console.WriteLine($"The Largest Number is {max}");


                }
                break;

            case 'R':
                if (myList.Count == 0)
                {
                    Console.WriteLine("list is empty");

                }
                else
                {
                    List<int> revList = new List<int>();
                    for (int i = myList.Count-1; i >=0; i--)
                    {
                        revList.Add(myList[i]);
                    }
                    Console.WriteLine("The Reversed List");
                    Console.Write("[ ");
                    for (int i = 0; i <revList.Count; i++)
                    {
                        Console.Write($"{revList[i]} ");
                    }
                    Console.WriteLine(" ]");

                }
                break;

            case 'C':
                if (myList.Count == 0)
                {
                    Console.WriteLine("list is empty");

                }
                myList.Clear();
                Console.WriteLine("The list cleared Successfully");
                
                break;

            case 'Q':
                Console.WriteLine("Good Bye !");
                break;


            case 'W':
                Console.WriteLine(" Enter Two numbers you want to swap (split by space)");
                string input = Console.ReadLine();
                string[] nums = input.Split(' ');

                int num1 = Convert.ToInt32(nums[0]);
                int num2 = Convert.ToInt32(nums[1]);

                int index1 = -1;
                int index2 = -1;


                int found = 0;
                for (int i = 0; i < myList.Count; i++)
                {
                    if (myList[i] == num1)
                    {
                        index1 = i;
                        found++;
                    }
                    else if(myList[i] == num2)
                    {
                        index2 = i;
                        found++;
                    }
               
                }
                if (found == 2)
                {
                    int temp = myList[index1];
                    myList[index1] = myList[index2];
                    myList[index2] = temp;

                    Console.WriteLine("Swapped Successfully !");
                    Console.Write("[ ");
                    for (int i = 0; i < myList.Count; i++)
                    {
                        Console.Write($"{myList[i]} ");
                    }
                    Console.WriteLine("]");
                }
                else
                {
                    Console.WriteLine("At least one of the two numbers is not found ");
                }
                break;

             
        }


    }

} while (char.ToUpper(choice) != 'Q');

