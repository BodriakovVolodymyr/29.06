using System.Xml.Linq;

namespace _29._06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 0
            //string text = "Hello world! This is a tests. Hello again.";
            //string[] words = text.Split(' ',',','.') ;
            //Dictionary<string,int>WorldCount = new Dictionary<string,int>() ;
            //foreach (string word in words)
            //{
            //    if (WorldCount.ContainsKey(word))
            //        WorldCount[word]++;
            //    else WorldCount[word] = 1 ;
            //}
            //foreach (var p in WorldCount)
            //{ 
            //    Console.WriteLine($"P-Key {p.Key}, P-Value {p.Value} ");
            //}
            #endregion
            #region Task 1 
            List<Employee> employees = new List<Employee>();
            employees.Add(new Employee("Ostapenko Ivan Petrovytch", "Manger", 38900, "@gmail.com"));
            employees.Add(new Employee("Hnatiuk Vasyl Ivanovytch", "Officiant", 22300, "@gmail.com"));
            employees.Add(new Employee("Ivanko Inna Fedorenko", "Officiant", 25300, "@gmail.com"));
            employees.Add(new Employee("Klemenko Afanasiy Heorhevich", "Practicant", 15200, "@gmail.com"));

            foreach (var item in employees)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~After change first employee position~~~~~~~~~~~~~~~~~~~~~");
            employees[0].Position = "St.Manager";
            Console.WriteLine(employees[0].ToString());
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~After sorting~~~~~~~~~~~~~~~~~~~~~");
            employees.Sort();
            foreach (var item in employees)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~After sorting payment~~~~~~~~~~~~~~~~~~~~~");
            employees.Sort(new SortByPayment());
            foreach (var item in employees)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~After delete first employee~~~~~~~~~~~~~~~~~~~~~");
            employees.RemoveAt(0);
            foreach (var item in employees)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~Find by name~~~~~~~~~~~~~~~~~~~~~");
            Employee emp = employees.Find(e => e.Name == "Ivanko Inna Fedorenko");
            if (emp != null)
                Console.WriteLine(emp);
            else
                Console.WriteLine("No employee with that name!");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~Find by position~~~~~~~~~~~~~~~~~~~~~");
            List<Employee> result = employees.FindAll(e => e.Position == "Officiant");
            if (result.Count != 0)
            {
                foreach (var item in result)
                {
                    Console.WriteLine(item);
                }
            }
            else
                Console.WriteLine("No employee with that position!");
            
            
            #endregion
        }
    }
    class Employee :IComparable<Employee>
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public int Payment { get; set; }
        public string Mail { get; set; }

        public Employee(string name, string position, int payment, string mail) 
        {
            Name = name; Position = position; Payment = payment; Mail = mail;
        }
        public override string ToString()
        {
            return $"Name: {Name}\n Position: {Position}\n Payment: {Payment}\n Mail: {Mail}\n";
        }

        public int CompareTo(Employee? other)
        {
            return Name.CompareTo(other.Name) ;
        }
    }
    class SortByPayment : IComparer<Employee>
    {
        public int Compare(Employee? x, Employee? y)
        {
            return x.Payment.CompareTo(y.Payment);
        }
    }

}
