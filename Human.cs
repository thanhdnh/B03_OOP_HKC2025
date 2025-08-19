public class Human : AAnimal
{
    public Human(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

  public override void Move()
  {
    Console.WriteLine("Tôi đi 2 chân");
  }
  public override void Speak()
  {
    Console.WriteLine("Tôi có thể nói");
  }
}