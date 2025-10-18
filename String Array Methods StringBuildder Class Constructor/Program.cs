

//using System.Security.Cryptography.X509Certificates;

//class ArrayMusbet
//{
//    public int[] Musbete_Çeviren(int[] arr)
//    {
//        for (int i = 0; i < arr.Length; i++)
//        {
//            if (arr[i] < 0)
//            {
//                arr[i] = -arr[i];
//            }
//        }
//        return arr;
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {

//            int[] ededler = { -5, 8, -3, 0, -12, 9 };
//            ArrayMusbet duzelt = new ArrayMusbet();

//            int[] yeniArray = duzelt.Musbete_Çeviren(ededler);
//            foreach (int eded in yeniArray)
//            {
//                Console.Write(eded + " ");
//            }

//        }
//    }

//}




//using System;

//class Program
//{
//    static string Repeat(string word, int count)
//    {
//        string result = "";

//        for (int i = 0; i < count; i++)
//        {
//            result += word;
//        }

//        return result;
//    }

//    static void Main(string[] args)
//    {
//        string netice = Repeat("Salam", 5);
//        Console.WriteLine(netice);
//    }
//}


//using System;

//class Program
//{
//    static bool IsPalindrome(string word)
//    {

//        word = word.Replace(" ", "").ToLower();
//        char[] letters = word.ToCharArray();
//        Array.Reverse(letters);
//        string reversed = new string(letters);

//        return word == reversed;
//    }

//    static void Main(string[] args)
//    {
//        string input = Console.ReadLine();

//        if (IsPalindrome(input))
//            Console.WriteLine("Bu söz palindromdur.");
//        else
//            Console.WriteLine("Bu söz palindrom deyil.");
//    }
//}


//string str = "Salam Dünya";
//string result = "";

//for (int i = 0; i < str.Length; i++)
//{
//    if (!result.Contains(str[i]))
//    {
//        result += str[i];
//    }
//}
//Console.WriteLine(result);


//string str = "Salam Dünya";
//char[] result=str.ToCharArray();
//result = result.Reverse().ToArray();

//Console.WriteLine(result);


//string cumle = "Salam Dünya";
//string[] sozler = cumle.Split(' ');
//foreach (string s in sozler)
//    {
//    Console.WriteLine(s);
//}


//string str = "Salam Dünya";
//string newStr = str.Substring(0, 4);
//Console.WriteLine(newStr);






//string email = "test@code.edu.az";
//string domain = email.Split('@')[1];
//Console.WriteLine("Domain: " + domain);


//static bool IsLetter(string a)
//{
//    foreach (char c in a)
//    {
//        if (!char.IsLetter(c))
//        {
//            return false;
//        }
//    }
//    return true;
//}
//string input = "Salam";
//Console.WriteLine(IsLetter(input));

//static string SozDuzenleyen(string str)
//{
//    string result = "";
//    result += char.ToUpper(str[0]);
//    for (int i = 1; i < str.Length; i++)
//    {
//        result += char.ToLower(str[i]);
//    }
//    return result;
//}
//string input = "sALAm";
//Console.WriteLine(SozDuzenleyen(input));


//static string OnlyName(string fullName)
//{
//    string[] parts = fullName.Split(' ');
//    return parts[0];
//}
//string input = "John Doe";
//Console.WriteLine(OnlyName(input));


//class Account
//{
//    public void Login(string username, string password)
//    {
//        if (username == "lorem123" && password == "password123456")
//        {
//            Console.WriteLine("Login successful!");
//        }
//        else
//        {
//            Console.WriteLine("Invalid username or password.");
//        }
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        Account account1 = new Account();
//        account1.Login("lorem123", "password123456");
//    }
//}

















