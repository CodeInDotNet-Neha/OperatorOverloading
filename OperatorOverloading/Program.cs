Console.WriteLine("Operator Overloading Program");

Employee employee1 = new Employee(1800000);
Employee employee2 = new Employee(2000000);
Employee employee3 = employee1 + employee2;
Employee employee4 = new Employee();
employee4 = employee4 + employee3;

Console.WriteLine("Employee 1 salary = "+ employee1.Salary);
Console.WriteLine("Employee 2 salary = "+ employee2.Salary);
Console.WriteLine("Employee 3 salary = "+ employee3.Salary);
Console.WriteLine("Employee 4 salary = "+ employee4.Salary);




// key Rule - method should be static and operator keyword and operator symbol used

public class Employee
{
    public double Salary { get; set; }
    public Employee()
    {
        
    }
    public Employee(double sal)
    {
        Salary = sal;
    }

    // overload + operator
    public static Employee operator +(Employee emp1, Employee emp2)
    {
        Employee emp3 = new Employee();
        emp3.Salary = emp1.Salary + emp2.Salary;
        return emp3;    

    }
   
}


