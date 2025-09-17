using RevisaoProvaH1.Models;
using RevisaoProvaH1.Repositories;

namespace RevisaoProvaH1.Services
{
    public class CriancaService : ICriancaService
    {
        private readonly ICriancaRepository _criancaRepository;

        public CriancaService(ICriancaRepository criancaRepository)
        {
            _criancaRepository = criancaRepository;
        }


        public List<Crianca> ObterTodos()
        {
            var criancas = _criancaRepository.ObterTodas();
            if(criancas is null)
                throw new Exception("Nenhuma criança encontrada");

            return criancas.ToList();
        }


        public Crianca Adicionar(Crianca crianca)
        {
            if(crianca is null)
                throw new Exception("Criança inválida");

            _criancaRepository.Adicionar(crianca);
            return crianca;
        }
    }
}
