using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using DesignPatternss;
using static System.Console;

namespace PrototypePattterns
{
  public static class ExtensionMethods
  {
    // Not recommend because of Security weakness.
    // public static T DeepCopy<T>(this T self)
    // {
    //   var stream = new MemoryStream();
    //   var formatter = new BinaryFormatter();
    //   formatter.Serialize(stream, self);
    //   stream.Seek(0, SeekOrigin.Begin);
    //   object copy = formatter.Deserialize(stream);
    //   stream.Close();
    //   return (T)copy;
    // }

    public static T DeepCopyXml<T>(this T self)
    {
      using (var ms = new MemoryStream())
      {
        var s = new XmlSerializer(typeof(T));
        s.Serialize(ms, self);
        ms.Position = 0;
        return (T)s.Deserialize(ms);
      }
    }
  }

  [Serializable]
  public class Person
  {
    public string[] Names;
    private Address Address;

    public Person()
    {
      
    }
    public Person(string[] names, Address address)
    {
      Names = names;
      Address = address;
    }

    public Person(Person other)
    {
      Names = other.Names;
      Address = new Address(other.Address);
    }
  }

  [Serializable]
  public class Address
  {
    public string StreetName;
    public int HouseNumber;

    public Address()
    {
      
    }

    public Address(Address other)
    {
      StreetName = other.StreetName;
      HouseNumber = other.HouseNumber;
    }

    public Address(string streetName, int houseNumber)
    {
      StreetName = streetName;
      HouseNumber = houseNumber;
    }
  }

  static class Program
  {
    static void Main(string[] args){
      {
        var john = new Person(new[] { "John", "Smith" },
          new Address("London Road", 123));

        var jane = new Person(john);
        jane.Names[0] = "Jane";
        WriteLine(john);
      }
    }
  }
}