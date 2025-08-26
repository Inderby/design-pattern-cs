using System;
using static System.Console;

namespace DesignPatterns
{
  public class Person
  {
    public string Name;

    public string Position;

    public class Builder : PersonJobBuilder<Builder>
    {
    }

    public static Builder New => new Builder();

    public override string ToString()
    {
      return $"{nameof(Name)}: {Name}, {nameof(Position)}: {Position}";
    }
  }

  public class PersonInfoBuilder<SELF>
    : PersonBuilder
    where SELF : PersonInfoBuilder<SELF>
  {
    public SELF Call(string name)
    {
      person.Name = name;
      return (SELF)this;
    }
  }

  public class PersonJobBuilder<SELF> : PersonInfoBuilder<PersonJobBuilder<SELF>>
  where SELF : PersonJobBuilder<SELF>
  {
    public SELF WorkAsA(string position)
    {
      person.Position = position;
      return (SELF)this;
    }
  }

  public abstract class PersonBuilder
  {
    protected Person person = new Person();

    public Person Build()
    {
      return person;
    }
  }

  internal class Program
  {
    public static void Main()
    {
      var me = Person.New
      .Call("dimitri")
      .WorkAsA("quant")
      .Build();

      Console.WriteLine(me);
    }
  }
}