
public class Program
{
    public static void Main(string[] args)
    {
        AAnimal human = new Human("John", 30);
        human.PrintInfo();
        human.Move();
        human.Speak();
        //Human human = new Human("John", 30);

        AAnimal dog = new Dog("Buddy", 5);
        dog.PrintInfo();
        dog.Move();
        dog.Speak();
    }
}