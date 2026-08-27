using System.Security.Cryptography.X509Certificates;

namespace ClinicaVeterinaria
{
    public class Program
    {
        public static void Main()
        {
            Animal animal = new Animal();
            Tutor tutor = new Tutor();

            List<Animal> ListaAnimais = new List<Animal>();
            List<Tutor> ListaTutores = new List<Tutor>();

            //menu inicial (só com a função cadastrar animal e cadastrar tutor)
            Console.WriteLine("======= Clínica Veterinária =======");
            Console.WriteLine("=========== Menu Inicial ==========");
            Console.WriteLine(" 1 - Cadastrar Animal ");
            Console.WriteLine(" 2 - Cadastrar Tutor ");
            Console.Write(" Digite a opção escolhida: ");
            int opcaoMenu = int.Parse(Console.ReadLine()!);

            switch (opcaoMenu)
            {
                case 1:
                    animal.CadastrarAnimal();
                    break;
                case 2:
                    tutor.CadastrarTutor();
                    break;
                default:
                    Console.WriteLine("Opção Inválida");
                    break;
            }

        }
    }
}
