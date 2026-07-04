using System.ComponentModel.DataAnnotations;
using static C__hm3.Program;

namespace C__hm3
{
    internal class Program
    {
        //Task 4
        public class Website
        {
            string _name;
            string _path;
            string _description;
            string _ip;

            public void setName(string name)
            {
                _name = name;
            }
            public string getName()
            {
                return _name;
            }
            public void setPath(string path)
            {
                _path = path;
            }
            public string getPath()
            {
                return _path;
            }
            public void setDescription(string description)
            {
                _description = description;
            }
            public string getDescription()
            {
                return _description;
            }
            public void setIp(string ip)
            {
                _ip = ip;
            }
            public string getIp()
            {
                return _ip;
            }
        }
        //TASK 5
        public class Journal
        {
            private string _name;
            private int _year;
            private string _description;
            private string _phone;
            private string _email;
            private int _employees;

            public void SetName(string name)
            {
                _name = name;
            }

            public string GetName()
            {
                return _name;
            }

            public void SetYear(int year)
            {
                _year = year;
            }

            public int GetYear()
            {
                return _year;
            }

            public void SetDescription(string description)
            {
                _description = description;
            }

            public string GetDescription()
            {
                return _description;
            }

            public void SetPhone(string phone)
            {
                _phone = phone;
            }

            public string GetPhone()
            {
                return _phone;
            }

            public void SetEmail(string email)
            {
                _email = email;
            }

            public string GetEmail()
            {
                return _email;
            }

            public int GetEmployees( )
            {
                return _employees;
            }

            public void setEmployees(int value)
            {
                _employees = value;
            }

            public static Journal operator +(Journal n, int value )
            {
                return new Journal ( n._name,n._year, n._description,n._phone,n._email, n._employees + value);
            }
            public static bool operator ==(Journal j1, Journal j2)
            {
                return j1._employees == j2._employees;
            }

            public static bool operator !=(Journal j1, Journal j2)
            {
                return j1._employees != j2._employees;
            }

            public static bool operator >(Journal j1, Journal j2)
            {
                return j1._employees > j2._employees;
            }
            public static bool operator <(Journal j1, Journal j2)
            {
                return j1._employees < j2._employees;
            }
            public override bool Equals(object obj)
            {
                if (obj is Journal j)
                    return this._employees == j._employees;

                return false;
            }
            public override int GetHashCode()
            {
                return _employees.GetHashCode();
            }

            public Journal(string name, int year, string description, string phone, string email, int employees)
            {
                _name = name;
                _year = year;
                _description = description;
                _phone = phone;
                _email = email;
                _employees = employees;
            }



            public void Print()
            {
                Console.WriteLine("=== Journal ===");
                Console.WriteLine($"Name: {_name}");
                Console.WriteLine($"Year: {_year}");
                Console.WriteLine($"Description: {_description}");
                Console.WriteLine($"Phone: {_phone}");
                Console.WriteLine($"Email: {_email}");
            }
            //Task 6
            public class Shop
            {
                private string _name;
                private string _address;
                private string _profile;
                private string _phone;
                private string _email;
                private double _square;
                public Shop(string name, string address, string profile, string phone, string email,double square)
                {
                    _name = name;
                    _address = address;
                    _profile = profile;
                    _phone = phone;
                    _email = email;
                    _square = square;
                }
                public static Shop operator +(Shop n, double value)
                {
                    return new Shop(n._name, n._address, n._profile, n._phone, n._email, n._square + value);
                }
                public static Shop operator -(Shop n, double value)
                {
                    return new Shop(n._name, n._address, n._profile, n._phone, n._email, n._square - value);
                }
                public static bool operator ==(Shop j1, Shop j2)
                {
                    return j1._square == j2._square;
                }

                public static bool operator !=(Shop j1, Shop j2)
                {
                    return j1._square != j2._square;
                }

                public static bool operator >(Shop j1, Shop j2)
                {
                    return j1._square > j2._square;
                }
                public static bool operator <(Shop j1, Shop j2)
                {
                    return j1._square < j2._square;
                }
                public override bool Equals(object obj)
                {
                    if (obj is Journal j)
                        return this._square == j._employees;

                    return false;
                }
                public override int GetHashCode()
                {
                    return _square.GetHashCode();
                }
                public void SetName(string name)
                {
                    _name = name;
                }

                public string GetName()
                {
                    return _name;
                }

                public void SetAddress(string address)
                {
                    _address = address;
                }

                public string GetAddress()
                {
                    return _address;
                }

                public void SetProfile(string profile)
                {
                    _profile = profile;
                }

                public string GetProfile()
                {
                    return _profile;
                }

                public void SetPhone(string phone)
                {
                    _phone = phone;
                }

                public string GetPhone()
                {
                    return _phone;
                }

                public void SetEmail(string email)
                {
                    _email = email;
                }

                public string GetEmail()
                {
                    return _email;
                }


                public void Input(string name, string address, string profile, string phone, string email)
                {
                    _name = name;
                    _address = address;
                    _profile = profile;
                    _phone = phone;
                    _email = email;
                }


                public void Print()
                {
                    Console.WriteLine("=== Shop ===");
                    Console.WriteLine($"Name: {_name}");
                    Console.WriteLine($"Address: {_address}");
                    Console.WriteLine($"Profile: {_profile}");
                    Console.WriteLine($"Phone: {_phone}");
                    Console.WriteLine($"Email: {_email}");
                }
            }

            //Task 7
            public class Reservoir
            {
                private double _volume;      
                private string _material;   
                private bool _isFull;       
                private double _currentAmount; 


                public Reservoir(double volume)
                {
                    _volume = volume;
                    _material = "Unknown";
                    _isFull = false;
                    _currentAmount = 0;
                }

                public Reservoir(double volume, string material)
                {
                    _volume = volume;
                    _material = material;
                    _isFull = false;
                    _currentAmount = 0;
                }

                public Reservoir(double volume, string material, bool isFull)
                {
                    _volume = volume;
                    _material = material;
                    _isFull = isFull;

                    _currentAmount = isFull ? volume : 0;
                }

                public void Fill(double amount)
                {
                    if (amount <= 0)
                    {
                        Console.WriteLine("Incorrect quantity");
                        return;
                    }

                    if (_currentAmount + amount > _volume)
                    {
                        Console.WriteLine("Overflow! Fill to the maximum.");
                        _currentAmount = _volume;
                        _isFull = true;
                    }
                    else
                    {
                        _currentAmount += amount;
                        if (_currentAmount == _volume)
                            _isFull = true;
                    }
                }

                public void Empty()
                {
                    _currentAmount = 0;
                    _isFull = false;
                }
                public void Print()
                {
                    Console.WriteLine("=== Reservoir ===");
                    Console.WriteLine($"Volume: {_volume}");
                    Console.WriteLine($"Material: {_material}");
                    Console.WriteLine($"Current: {_currentAmount}");
                    Console.WriteLine($"Is full: {_isFull}");
                }
            }

            //Task 1
            static void DrawQudrat(char symbol, int size)
            {
                for (int i = 0; i < size; i++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();

                for (int i = 0; i < size - 2; i++)
                {
                    Console.Write(symbol);
                    for (int j = 0; j < size - 2; j++)
                    {
                        Console.Write(" ");
                    }
                    Console.Write(symbol);
                    Console.WriteLine();
                }


                for (int i = 0; i < size; i++)
                {
                    Console.Write(symbol);
                }
            }
            //Task 2
            static bool isPalindrom(int number)
            {
                int original = number;
                int reversed = 0;

                while (number > 0)
                {
                    int digit = number % 10;
                    reversed = reversed * 10 + digit;
                    number /= 10;
                }

                return original == reversed;
            }
            //Task 3
            static int[] FilterMas(int[] original, int[] data)
            {
                int[] temp = new int[original.Length];
                int index = 0;

                for (int i = 0; i < original.Length; i++)
                {
                    bool found = false;

                    for (int j = 0; j < data.Length; j++)
                    {
                        if (original[i] == data[j])
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        temp[index] = original[i];
                        index++;
                    }
                }

                int[] result = new int[index];
                for (int i = 0; i < index; i++)
                {
                    result[i] = temp[i];
                }

                return result;
            }



            static void Main(string[] args)
            {
                int[] mas1 = new int[] { 1, 2, 3, 4, 5, 6, 3 };
                int[] mas2 = new int[] { 3, 1 };
                //Task 1
                Console.WriteLine("Hello, World!");
                DrawQudrat('*', 5);
                Console.WriteLine();
                //Task 2
                Console.WriteLine(isPalindrom(123321));
                // Task 3
                int[] masreturnded = FilterMas(mas1, mas2);
                for (int i = 0; i < masreturnded.Length; i++)
                {
                    Console.Write(masreturnded[i] + " ");
                }
                //Task 4
                Console.WriteLine();
                Website wb = new Website();
                wb.setDescription("dfdfdf");
                Console.WriteLine(wb.getDescription());
                //Task 5
                Journal j = new Journal("Tech World",
                2010,
                "IT and programming journal",
                "+49 123 456 789",
                "info@techworld.com",100);
                Journal j2 = new Journal("Tech World",
                    2010,
                    "IT and programming journal",
                    "+49 123 456 789",
                    "info@techworld.com", 110);
                Console.WriteLine(j.GetName());
                Console.WriteLine(j!=j2);
                Journal j3 = j + 10;
                Console.WriteLine(j3 == j2);
                Console.WriteLine(j > j2);
                Console.WriteLine(j < j2);
                Console.WriteLine(j3.Equals(j));
                //Task 6
                Shop s = new Shop(
                "Tech Store",
                "Berlin, Alexanderplatz",
                "Electronics shop",
                "+49 111 222 333",
                "info@techstore.com",100);

                s.Print();

                Reservoir r1 = new Reservoir(100);

                r1.Fill(40);
                r1.Fill(70); 

                r1.Print();

                r1.Empty();

                Console.WriteLine("\nAfter empty:");
                r1.Print();
            }



        }
    }
}
