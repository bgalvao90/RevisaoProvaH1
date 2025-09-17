using RevisaoProvaH1.Models;

namespace RevisaoProvaH1.Services
{
    public interface ICriancaService
    {
        List<Crianca> ObterTodos();
        Crianca Adicionar(Crianca crianca);
    }
}
