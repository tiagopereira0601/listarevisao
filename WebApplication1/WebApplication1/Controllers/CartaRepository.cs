using CartasPapaiNoelAPI.Models;
using System.Collections.Generic;

namespace CartasPapaiNoelAPI.Repositories
{
    public class CartaRepository : ICartaRepository
    {
        private readonly List<CartaModel> _cartas = new();

        public void AdicionarCarta(CartaModel carta)
        {
            _cartas.Add(carta);
        }

        public List<CartaModel> ObterTodasCartas()
        {
            return _cartas;
        }
    }
}
