

using VeiculoApp.Data;

namespace VeiculoApp.Controllers
{
    internal class VeiculosControllers
    {
        private readonly AppDbContext _context;
        private object x;

        public IEnumerable<object> Veiculo { get; private set; }

        public VeiculosControllers(AppDbContext context)
        {
            _context = context;



        }  // Métodos para gerenciar usuários podem ser adicionados aqui


        public void AdicionarVeiculo()
        {
            Console.Clear();
            Console.WriteLine("--- Adicionar Novo Veiculo ---");

            Console.Write(" Nome do Modelo: ");
            string Modelo = Console.ReadLine() ?? "";

            Console.Write(" Nome da Marca: ");
            string Marca = Console.ReadLine() ?? "";


            var NovoVeiculo = new Models.Veiculo
            {
                Modelo = Modelo,
                Marca = Marca
            };
            _context.Add(NovoVeiculo);
            _context.SaveChanges();
            Console.WriteLine(" Veículo adicionado com sucesso! ");
            Console.WriteLine(" Pressione qualquer tecla para continuar... ");
            Console.ReadKey();

        }
    }
}

Console console = Console;

public void ListarVeiculos()
        {
    console.Clear();
    Console.WriteLine("--- Lista de Veículos ---");
    var veiculos = _context.Veiculos.ToList();
    if (veiculos.Count == 0)
    {
        Console.WriteLine(" Nenhum veículo cadastrado. ");
    }
    else
            {
        foreach (var veiculo in veiculos)
                {
                    Console.WriteLine($" ID: {veiculo.Id} | Modelo: {veiculo.Modelo} | Marca: {veiculo.Marca} ");
                }
            }
            Console.WriteLine(" Pressione qualquer tecla para continuar... ");
            Console.ReadKey();
}


