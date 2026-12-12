using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplementationOfMethodLINQ
{
    internal class Program
    {
        public class Employee
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public int DepartmentID { get; set; }
        }

        public class Department
        {
            public int DepartmentID { get; set; }
            public string DepartmentName { get; set; }
        }
        public enum file
        {
            READ=0,
            WRITE=1,
            MODIFED=2,
            DELETE=3,
            SEND=4,
            ENCRYPTED=5,
            DECRYPTED=6
        }
        public enum Perm
        {
            
            Read = 0,
            Write = 1,
            Add = 2,
            Delete = 3,
            Update = 4,
            Grant = 5,
            Revoke = 6,
            Send = 7,
            Drop = 8,
            Insert = 9,
            ChangeManager=10,
            addProduct=11,
            deleteProduct=12,
            ChangePrice=13,
            DropEmp=14,
            AddEmp=15,
            changesalary=16
        }
        public class Emp
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public UserPermissions<Perm> Permissions { get; private set; }
            public Emp(string n,int a,UserPermissions<Perm> P)
            {
                this.Name = n;
                this.Age = a;
                this.Permissions = P;
            }
        }

        static void Main(string[] args)
        {
            //            List<string> names = new List<string>()
            //{
            //    "Ahmed",
            //    "Mohammad",
            //    "Ali",
            //    "Zain",
            //    "Omar",
            //    "Ahmad",
            //    "Khaled",
            //    "Mohammad",
            //    "Sara",
            //    "Noor",
            //    "Abdullah",
            //    "Aya"
            //};
            //            List<Employee> employees = new List<Employee>()
            //{
            //    new Employee { ID = 5, Name = "Khaled", DepartmentID = 2 },
            //    new Employee { ID = 1, Name = "Ahmed", DepartmentID = 1 },
            //    new Employee { ID = 2, Name = "Ali", DepartmentID = 2 },
            //    new Employee { ID = 3, Name = "Omar", DepartmentID = 1 },
            //    new Employee { ID = 4, Name = "Sara", DepartmentID = 3 },
            //    new Employee {ID=6,Name="Mohmmad",DepartmentID=5}
            //};

            //            List<Department> departments = new List<Department>()
            //{
            //    new Department { DepartmentID = 1, DepartmentName = "IT" },
            //    new Department { DepartmentID = 2, DepartmentName = "HR" },
            //    new Department { DepartmentID = 3, DepartmentName = "Finance" }
            //};
            ////  Console.WriteLine(names.OrderByDescending(n => n.Length).FirstOrDefault());
            //var r= names.OrderBy(n => n);
            //foreach (var name in r)
            //{
            //    Console.WriteLine(name);
            //}

            //Console.WriteLine("=================");
            //foreach (var name in r.ThenBy(n => n))
            //{
            //    Console.WriteLine(name);
            //}
            //var R = names.Where(n => n.StartsWith("Z",StringComparison.Ordinal))
            //             .SelectMany(n => n);
            //foreach (var item in R)
            //{
            //    Console.WriteLine(item);   
            //}
            //var RUnique = names.Distinct();
            //foreach (var item in RUnique)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("Paging ");
            //var Rpageing = names.OrderBy(n => n).Skip(3).Take(3);
            //foreach (var item in Rpageing)
            //{
            //    Console.WriteLine(item);
            //}

            //names.Select(n => n.Length).Average();

            //names.OrderByDescending(n => n.Length).FirstOrDefault();

            //bool Geter8 = names.Any(n=>n.Length>8);
            //var RE = employees.GroupBy(n => n.DepartmentID).Select(n=>new {DePId= n.Key,People= n.OrderBy(s=>s.Name),Count=n.Count() });
            //foreach (var item in RE)
            //{
            //    Console.WriteLine(item.DePId);


            //    Console.WriteLine("Counting Emp = " + item.Count);
            //    foreach (var item1 in item.People)
            //    {
            //        Console.WriteLine(" -- " + item1.Name);

            //    }

            //}
            //Console.WriteLine("==========================");
            //var RW = employees.GroupBy(n => n.DepartmentID);
            //foreach (var item in RW)
            //{
            //    Console.WriteLine(item.Key);


            //    Console.WriteLine("Counting Emp = " + item.Count());
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(" -- " + item1.Name);

            //    }

            //}
            //var employeeDetails = from e in employees
            //                      join d in departments on e.DepartmentID equals d.DepartmentID into DeptGroup
            //                      from d in DeptGroup.DefaultIfEmpty()
            //                      select new { e.Name, Department = d != null ? d.DepartmentName : "No Department" };

            //var R = employees.Join(departments, e => e.DepartmentID, d => d.DepartmentID, (e, d) => new
            //{
            //    e,
            //    d
            //});
            //foreach (var item in R)
            //{
            //    Console.WriteLine("======="+item.d.DepartmentName+"=======");
            //    Console.WriteLine(item.e.ID+" | "+item.e.Name);
            //}
            //foreach (var item in employeeDetails)
            //{
            //    Console.WriteLine(item);
            //}

            UserPermissions<Perm> p1 = new UserPermissions<Perm>();
            p1.GrantPermission(Perm.Add);
            p1.GrantPermission(Perm.Delete);
            p1.GrantPermission(Perm.Read);
            p1.GrantPermission(Perm.Write);
            p1.GrantPermission(Perm.deleteProduct , Perm.DropEmp , Perm.Drop);
            Emp e1 = new Emp("Mohmmad", 22, p1);
            e1.Permissions.GrantPermission(Perm.Send);
            e1.Permissions.RevokePermission(Perm.Delete,Perm.deleteProduct);
            //e1.Permissions.RevokePermission(Perm.deleteProduct);
            e1.Permissions.Print(true);
            //UserPermissions<Perm> p2 = new UserPermissions<Perm>();
            //p2.GrantPermission(Perm.Delete);
            //p2.GrantPermission(Perm.Read);

            //p1.GrantPermission(Perm.addProduct);
            //p1.Print();
            //p2.Print();


            //p1.CommonPermissions(p2);


            //UserPermissions<file> f = new UserPermissions<file>();
            //f.GrantPermission(file.READ);
            //f.GrantPermission(file.DELETE);
            //f.Print();


            //if (p1.HasPermission(Perm.addProduct))
            //{
            //    Console.WriteLine("YES Has");
            //}
            //else
            //{
            //    Console.WriteLine("NO");
            //}


            Console.WriteLine(e1.Permissions.ToString());
            Console.WriteLine(e1.Permissions.CountPermissionAllowed());
            e1.Permissions.GrantAllPermissions();
            Console.WriteLine(e1.Permissions.ToString());
            Console.WriteLine(e1.Permissions.CountPermissionAllowed());
            Console.WriteLine(e1.Permissions.GetNamePermission(5));










        }


    }
}
