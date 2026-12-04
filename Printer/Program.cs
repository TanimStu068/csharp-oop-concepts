using System;
using System.Linq.Expressions;

class BasePrinter
{
    public void Print()
    {
        Console.WriteLine("BasePrinter: Printing a document...");
    }
}
class HiddenPrinter : BasePrinter
{
    public new void Print()
    {
        Console.WriteLine("HiddenPrinter: Printint (hidden version)...");
    }
}
class OverriddenPrinter : BasePrinter
{
    public new void Print()
    {
        Console.WriteLine("OverriddenPrinter: Printint (overridden version)...");
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Method Hiding Example ===");
        BasePrinter bp1 = new HiddenPrinter();
        bp1.Print();

        HiddenPrinter hp = new HiddenPrinter();
        hp.Print();

        Console.WriteLine("=== Method Overridding Example ===");
        BasePrinter bp2 = new OverriddenPrinter();
        bp2.Print();

        OverriddenPrinter op = new OverriddenPrinter();
        op.Print();
    }
}