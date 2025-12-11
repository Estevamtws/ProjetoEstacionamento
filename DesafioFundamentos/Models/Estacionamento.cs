namespace DesafioFundamentos.Models
{
    /// <summary>
    /// Classe responsável por gerenciar um estacionamento,
    /// incluindo cadastro, remoção e listagem de veículos.
    /// Também realiza o cálculo do valor a pagar.
    /// </summary>
    public class Estacionamento
    {
        /// <summary>
        /// Valor inicial cobrado ao estacionar um veículo.
        /// </summary>
        private decimal precoInicial = 0;

        /// <summary>
        /// Valor cobrado por hora de permanência.
        /// </summary>
        private decimal precoPorHora = 0;

        /// <summary>
        /// Lista que armazena as placas dos veículos estacionados.
        /// </summary>
        private List<string> veiculos = new List<string>();

        /// <summary>
        /// Construtor que recebe o preço inicial e o preço por hora
        /// e inicializa os valores do estacionamento.
        /// </summary>
        /// <param name="precoInicial">Preço inicial cobrado ao estacionar.</param>
        /// <param name="precoPorHora">Preço cobrado por hora de permanência.</param>
        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        /// <summary>
        /// Solicita ao usuário uma placa e adiciona o veículo à lista.
        /// </summary>
        public void AdicionarVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para estacionar:");
            veiculos.Add(Console.ReadLine());
        }

        /// <summary>
        /// Solicita a placa de um veículo, verifica se ele está estacionado,
        /// calcula o valor total a pagar e remove-o da lista.
        /// </summary>
        public void RemoverVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para remover:");

            string placa = "";
            placa = Console.ReadLine();

            /// <summary>
            /// Verifica se o veículo informado está presente na lista.
            /// </summary>
            if (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");

                int horas = 0;
                decimal valorTotal = 0;

                horas = Convert.ToInt32(Console.ReadLine());
                valorTotal = precoInicial + precoPorHora * horas;

                veiculos.Remove(placa);

                Console.WriteLine($"O veículo {placa} foi removido e o preço total foi de: R$ {valorTotal}");
            }
            else
            {
                Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente");
            }
        }

        /// <summary>
        /// Exibe todos os veículos atualmente estacionados.
        /// Caso não haja veículos, informa ao usuário.
        /// </summary>
        public void ListarVeiculos()
        {
            if (veiculos.Any())
            {
                Console.WriteLine("Os veículos estacionados são:");

                foreach (var veiculo in veiculos)
                {
                    Console.WriteLine(veiculo);
                }
            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.");
            }
        }
    }
}
