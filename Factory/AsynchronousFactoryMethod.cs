using System;
using static System.Console;

namespace FactoryPattern
{
  public class Foo
  {
    public static Task<Foo> CreateAsync()
    {
      var result = new Foo();
      return result.InitAsync();
    }
    public Foo()
    {
      //
    }

    public async Task<Foo> InitAsync()
    {
      await Task.Delay(1000);
      return this;
    }
  }

  public class Demo
  {
    public static async Task Main(string[] args)
    {
      var x = await Foo.CreateAsync();
    }
  }
}