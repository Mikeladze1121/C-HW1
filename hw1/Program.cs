using System.Net.Http.Headers;

public class Program
{
    public static void Main()
    {

        //1
        Console.WriteLine("sheiyvanet momkhmareblis asaki: ");
        int age = int.Parse(Console.ReadLine());

        if (age < 18)
        {
            Console.WriteLine("samwukharod khmis mitsemis ufleba jer ar gakvt");
        }
        else
        {
            Console.WriteLine("gilotsav!khmis mitsemis ufleba gakvt");
        }

        ;

        Console.WriteLine("sheiyvanet pirveli ricxvi: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.WriteLine("sheiyvanet meore ricxvi: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.WriteLine("sheiyvanet mesame ricxvi");
        int num3 = int.Parse(Console.ReadLine());

        int max;

        if (num1 >= num2 && num1 >= num3)
        {
            max = num1;
        }
        else if (num2 >= num1 && num2 >= num3)
        {
            max = num2;
        }
        else
        {
            max = num3;
        }

        Console.WriteLine($"udidesi ricvxi: {max}");


        Console.WriteLine("sheiyvanet pirveli ricxvi: ");
        int n1 = int.Parse(Console.ReadLine());

        Console.WriteLine("sheiyvanet meore ricxvi: ");
        int n2 = int.Parse(Console.ReadLine());
        
        if (n1 != n2)
        {
            Console.WriteLine("Shedegi: "+(n1 + n2));
        } else if (n1 == n2)
        {
            Console.WriteLine("Shedegi: "+(n1+n2)*3);
            
        }




    }


}