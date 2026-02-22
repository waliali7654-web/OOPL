using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginFunctions.cs

    {
        internal class Program
        {
            static int menu()
            {
                int option;
                Console.WriteLine("1. Signin");
                Console.WriteLine("2. Signup");
                Console.WriteLine("Enter option:");
                option = int.Parse(Console.ReadLine());
                return option;


            }
            static void readData(string path, string[] names, string[] password)
            {
                int x = 0;
                if (File.Exists(path))
                {
                    StreamReader fileVariable = new StreamReader(path);
                    string record;
                    while ((record = fileVariable.ReadLine()) != null)
                    {
                        names[x] = parseData(record, 1);
                        password[x] = parseData(record, 2);
                        x++;
                        if (x >= 5)
                        {
                            break;
                        }

                    }
                    fileVariable.Close();
                }

            }
            static string parseData(string record, int field)
            {
                int comma = 1;
                string item = "";
                for (int x = 0; x < record.Length; x++)
                {
                    if (record[x] == ',')
                    {
                        comma++;

                    }
                    else if (comma == field)
                    {
                        item = item + record[x];
                    }

                }
                return item;
            }

            static bool signin(string n, string p, string[] names, string[] passsword)
            {

                for (int x = 0; x < 5; x++)
                {
                    if (n == names[x] && p == passsword[x])
                    {
                        return true;

                    }
                }
                return false;

            }
            static bool signup(string path, string n, string p)
            {
                StreamWriter file = new StreamWriter(path, true);
                file.WriteLine(n + "," + p);
                file.Flush();
                file.Close();
                return true;

            }

            static void Main(string[] args)
            {
                string path = "/Users/user/Desktop/Done/users.txt";
                string[] names = new string[5];
                string[] password = new string[5];
                int option;
                do
                {
                    readData(path, names, password);
                    Console.Clear();
                    option = menu();
                    Console.Clear();
                    if (option == 1)
                    {
                        Console.WriteLine("Enter name:");
                        string n = Console.ReadLine();
                        Console.WriteLine("Enter password:");
                        string p = Console.ReadLine();
                        signin(n, p, names, password);
                        if (signin(n, p, names, password))
                        {
                            Console.WriteLine("SIGNIN SUCCESSFUL!!");
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("This user doesnot exists!!");
                            Console.ReadKey();

                        }


                    }
                    else if (option == 2)
                    {
                        Console.WriteLine("Enter new name:");
                        string n = Console.ReadLine();
                        Console.WriteLine("Enter new password:");
                        string p = Console.ReadLine();
                        signup(path, n, p);
                        if (signup(path, n, p))
                        {
                            Console.WriteLine("SIGNUP SUCCESSFUL!!");
                            Console.ReadKey();

                        }

                    }
                }
                while (option < 3);

            }
        }
    }
