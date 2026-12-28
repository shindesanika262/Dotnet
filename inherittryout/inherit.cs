namespace system;

//parent class
class Animal{
    public void Eat(){
        Console.WriteLine("Animal is Eating");
    }

}

//child class

class Dog:Animal
{
  public void Bark(){
    Console.WriteLine("Dog is barking");

  }  

}