using System.Net;
using System.Text.Json;
using EF03.Context;
using EF03.Models;
using Microsoft.EntityFrameworkCore;

namespace EF03;

internal class Program
{
    static void Main(string[] args)
    {
        #region Ingerince Mapp
        //using var context = new CompanyDbContext();
        // var partTime1 = new PartTimeEmployees
        //{
        //    name="Alic",
        //    Email="alice.gklrht@lgr",
        //    Address="132682820",
        //    HourWorked=20,
        //    HourlyRate=15.50m
        //};
        //var partTime2 = new PartTimeEmployees
        //{
        //    name = "tarek",
        //    Email = "tarek.gklrht@lgr",
        //    Address = "132682825",
        //    HourWorked = 25,
        //    HourlyRate = 17.25m
        //};
        //var fullTime1 = new FullTimeEmployees
        //{
        //    name = "krh",
        //    Email = "arg.gklrht@lgr",
        //    Address = "132682555820",
        //    MonthlaySalary=3000.00m,
        //};
        //var fullTime2 = new FullTimeEmployees
        //{
        //    name = "nade",
        //    Email = "nade.gklrht@lgr",
        //    Address = "52682820",
        //    MonthlaySalary = 3500.00m,
        //};
        ////context.Employees.AddRange(partTime1, partTime2, fullTime1, fullTime2);
        //context.fullTimeEmployees.AddRange( fullTime1, fullTime2);
        //context.partTimeEmployees.AddRange(partTime1, partTime2);
        //context.SaveChanges();
        ////foreach (var item in context.Employees.OfType<FullTimeEmployees>())
        ////{
        ////    Console.WriteLine(item);
        ////}
        #endregion
        #region Insertdata&relatedData
        //using var context = new CompanyDbContext();
        //var dept1 = new Department { name = "cs" };
        //var dept2 = new Department { name = "it" };
        //var dept3 = new Department { name = "is" };

        //var employees1 = new List<Employees>
        //{
        //new Employees{name="tarek",Email="tarek yske@ggrk5",Address="5388238"},
        //new Employees{name="nader",Email="nader yske@ggrk5",Address="535558238"},
        //new Employees{name="yasser",Email="yasser yske@ggrk5",Address="534124238"}
        //};
        //dept1.employees = employees1;
        //context.Departments.Add(dept1);
        //context.SaveChanges();

        //var employees3 = new List<Employees>
        //{
        //new Employees{name="tarek",Email="tarek yske@ggrk5",Address="5388238",department=dept3},
        //new Employees{name="nader",Email="nader yske@ggrk5",Address="535558238",department=dept3},
        //new Employees{name="yasser",Email="yasser yske@ggrk5",Address="534124238",department=dept3}
        //};
        //context.Employees.AddRange(employees3);
        //context.SaveChanges();
        #endregion
        #region  Data seeding&&Apply Migrations
        //using var context = new CompanyDbContext();
        //Json==> C# Object Deserialization
        // C3==>Json Serialization
        //if(context.Database.GetPendingMigrations().Any())
        //{
        //    context.Database.Migrate();

        //}
        //if(!context.Employees.Any())
        //{
        //    var employees = JsonSerializer.Deserialize<List<Employees>>("");
        //    context.Employees.AddRange(employees);
        //    context.SaveChanges();
        //}

        #endregion
        #region Load&&EngerLoading
        //1.load
        // using var context=new CompanyDbContext();
        //var employee = context.Employees.First(e => e.Id == 1);
        //var department = context.Departments.First();

        //context.Entry(employee).Reference(x => x.department).Load();
        //context.Entry(department).Collection(x=>x.employees).Load();
        //2 Eager Loading 




        //projection
        //var employees = context.Employees.Select(emp => new {

        //    emp.Id,
        //    emp.name,
        //  DepartmentName = emp.department.name,
        //  DepartmentId=emp.department.id,

        //}).Where(x=>x.DepartmentId==1);
        //foreach(var item in employees)
        //{
        //    Console.WriteLine(item);
        //}

        #endregion 

    }
}
