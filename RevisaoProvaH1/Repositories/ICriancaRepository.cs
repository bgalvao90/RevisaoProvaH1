using RevisaoProvaH1.Models;

namespace RevisaoProvaH1.Repositories
{
    public interface ICriancaRepository
    {
        List<Crianca> ObterTodas();
        void Adicionar(Crianca crianca);
    }
}
