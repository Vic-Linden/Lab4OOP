namespace Lab4OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //skapar variabler av klassen Circle med olika radier.
            Circle circle1 = new Circle(5);
            Circle circle2 = new Circle(6);

            //Skriver ut arean för båda cirklarna och hämtar värdet från metoden GetArea.
            Console.WriteLine("Arean för cirkel med radien 5 är: "+ circle1.GetArea());
            Console.WriteLine("Arean för cirkel med radien 6 är: "+ circle2.GetArea());
        }

        
    }
}
