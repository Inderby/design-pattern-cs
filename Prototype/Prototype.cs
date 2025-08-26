using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using static System.Console;

namespace PrototypePattterns2
{
  public interface IDeepCopyable<T>
    where T : new()
  {
    void CopyTo(T target);
    public T DeepCopy()
    {
      T t = new T();
      CopyTo(t);
      return t;
    }
  }

  public class Address : IDeepCopyable<Address>
  {
    public string StreetName;
    public int HouseNumber;

    public Address()
    {
    }

    public Address(string streetName, int houseNumber)
    {
      StreetName = streetName;
      HouseNumber = houseNumber;
    }

    public void CopyTo(Address target)
    {
      target.StreetName = StreetName;
      target.HouseNumber = HouseNumber;
    } 

    public Address DeepCopy()
    {
      return (Address) MemberwiseClone();
    }
  }
  public class Person : IDeepCopyable<Person>
  {
    public string[] Names;
    public Address Address;

    public Person()
    {
      
    }
    public Person(string[] names, Address address)
    {
      Names = names;
      Address = address;
    }

    public void CopyTo(Person target)
    {
      target.Names = (string[])Names.Clone();
      target.Address = Address.DeepCopy();
    }

    public Person DeepCopy()
    {
      return new Person((string[])Names.Clone(), Address.DeepCopy());
    }
  }

  public class Employee : Person, IDeepCopyable<Employee>
  {
    public int Salary;

    public Employee()
    {
      
    }

    public Employee(string[] names, Address address, int salary) : base(names, address)
    {
      Salary = salary;
    }

    public void CopyTo(Employee target)
    {
      base.CopyTo(target);
      target.Salary = Salary;
    }

    Employee DeepCopy()
    {
      return new Employee((string[])Names.Clone(), Address.DeepCopy(), Salary);
    }
  }

  public static class ExtensionMethods
  {
    public static T DeepCopy<T>(this IDeepCopyable<T> item) where T : new()
    {
      return item.DeepCopy();
    }

    public static T DeepCopy<T>(this T person) where T : Person, new()
    {
      return ((IDeepCopyable<T>) person).DeepCopy();
    }
  }
  public static class Demo2
  {
    static void Main()
    {
      var john = new Employee();
      john.Names = new[] { "John", "Doe" };
      john.Address = new Address
      {
        HouseNumber = 123,
        StreetName = "London Road"
      };

      john.Salary = 321000;
      var e = john.DeepCopy<Employee>();
      var p = john.DeepCopy<Person>();

      e.Names[1] = "Smith";
      e.Address.HouseNumber++;
      e.Salary = 123000;
    }
  }
}