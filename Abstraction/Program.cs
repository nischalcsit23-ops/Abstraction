//Declare Enum for Employee Type
enum EmployeeType
{
    Manager,
    Developer,
    Designer
}
struct Employee
{
    public int Id;
    public string Name;
}
interface IPayment
{
    public void Pay();
}
abstract class Person 
{
    public abstract void work();
}

class Developer : Person, IPayment
{
    public void Pay()
    {
        Console.WriteLine("salary paid is rs 400");
    }
    public override void work()
   
    {
        Console.WriteLine("Developer is writing code");
    }
}
//Sealed class
public sealed class Company
{
    public void Show()
    {
        Console.WriteLine("This is sealed class");
    }
}
class Program
{
    public static void Main()
    {
        Employee employee;
        employee.Id = 1;
        employee.Name = "John Doe";
        Console.WriteLine($"Employee ID: {employee.Id}, Name: {employee.Name}");
        //enum EmployeeType
        EmployeeType employeeType = EmployeeType.Developer;
        Console.WriteLine($"Employee Type: {employeeType}");
       
        Developer developer = new Developer();
        developer.work();
        developer.Pay();

        //sealed class
        Company company = new Company();
        company.Show();

        Console.WriteLine("Program has been terminated");

    }
}

