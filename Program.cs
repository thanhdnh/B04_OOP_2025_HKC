public interface IHuman
{
    public void Speak();
    public void Walk();
}
public abstract class AHuman:IHuman
{
    public abstract void Speak();
    public void Walk()
    {
        Console.WriteLine("Walking from AHuman");
    }
}
public class Person : IHuman
{
    public void Speak()
    {
        Console.WriteLine("Hello, I am speaking.");
    }

    public void Walk()
    {
        Console.WriteLine("I am walking.");
    }
}
public interface IIHuman : IHuman
{
    public void Eat();
}
public interface IDeviceCall
{
    public void Call();
}
public interface ISendSMS
{
    public void SendSMS();
}
public class Phone
{
    public void enterNumber()
    {
        Console.WriteLine("Entering number");
    }
}
public class SmartPhone : Phone, IDeviceCall, ISendSMS
{
  public void Call()
  {
    Console.WriteLine("Calling from SmartPhone");
  }

  public void SendSMS()
  {
    Console.WriteLine("Sending SMS from SmartPhone");
  }
}
public class Program
{
    public static void Main(string[] args)
    {
        SmartPhone sp = new SmartPhone();
        sp.enterNumber();
        sp.Call();
        sp.SendSMS();
    }
}