using System;
using System.Security.Cryptography.X509Certificates;
using static System.Console;

namespace FactoryPattern
{

  public static class PointFactory
  {
    public static Point NewCartesianPoint(double x, double y)
    {
      return new Point(x, y);
    }

    public static Point NewPolarPoint(double rho, double theta)
    {
      return new Point(rho * Math.Cos(theta), rho * Math.Sin(theta));
    }
  }

  public class Point
  {
    //factory method
    public static Point NewCartesianPoint(double x, double y)
    {
      return new Point(x, y);
    }



    private double x, y;

    private Point(double x, double y)
    {
      this.x = x;
      this.y = y;
    }

    public static class Factory
    {
      public static Point NewCartesianPoint(double x, double y)
      {
        return new Point(x, y);
      }

      public static Point NewPolarPoint(double rho, double theta)
      {
        return new Point(rho * Math.Cos(theta), rho * Math.Sin(theta));
      }
    }
  }
  
  public class Demo
    {
      static void Main(string[] args)
      {
        var point = Point.Factory.NewPolarPoint(1.0, Math.PI / 2);
      }
    }
}