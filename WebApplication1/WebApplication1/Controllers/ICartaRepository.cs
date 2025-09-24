using CartasPapaiNoelAPI.Models;
using System.Collections.Generic;

namespace CartasPapaiNoelAPI.Repositories
{
    public interface ICartaRepository
    {
        void AdicionarCarta(CartaModel carta);
        List<CartaModel> ObterTodasCartas();
    }
}
