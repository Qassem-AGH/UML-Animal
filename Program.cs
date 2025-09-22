namespace UML_Animal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat cat = new Cat
            {
                Name = "Maja",
                Age = 3,
                CatColor = "Grå"
            };

            Dog dog = new Dog
            {
                Name = "Bosse",
                Age = 5,
                DogType = "Bulldog"
            };

            // Anropa MakeSound
            cat.MakeSound();
            dog.MakeSound(); 
             
        }

    }
}

