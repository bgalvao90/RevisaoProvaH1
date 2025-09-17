using RevisaoProvaH1.Models;

namespace RevisaoProvaH1.Repositories
{
    public class CriancaRepository : ICriancaRepository
    {
        private readonly List<Crianca> _criancas = new List<Crianca>();

        public CriancaRepository(List<Crianca> criancas)
        {
            _criancas = criancas;
        }


        public List<Crianca> ObterTodas()
        {
            return _criancas.ToList();
        }

        public void Adicionar(Crianca crianca)
        {
            _criancas.Add(crianca);
        }

    }
}
