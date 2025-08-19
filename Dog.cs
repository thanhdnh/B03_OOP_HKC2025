
public class Dog : AAnimal
{
    public Dog(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

    public override void Move()
    {
        Console.WriteLine("Tôi đi 4 chân");
    }
    public override void Speak()
    {
        Console.WriteLine("Woof! Woof!");
    }
}