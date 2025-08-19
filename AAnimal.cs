public abstract class AAnimal
{
    protected string name;
    protected int age;

    abstract public void Move();
    public void PrintInfo()
    {
        Console.WriteLine($"Name: {name}, Age: {age}");
    }
    public virtual void Speak(){
        Console.WriteLine("I can make sound");
    }
}