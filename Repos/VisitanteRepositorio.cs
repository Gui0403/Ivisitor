using IVisitor.Data;
using IVisitor.Models;

namespace IVisitor.Repos
{
    public class VisitanteRepositorio : IVisitanteRepositorio
    {
        private readonly BancoContext _bancoContext;

        public VisitanteRepositorio(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

        public VisitorModel BuscarPorId(int id)
        {
            return _bancoContext.Visitante.FirstOrDefault(x => x.Id == id);
        }

        public List<VisitorModel> BuscarTodos()
        {
            return _bancoContext.Visitante.ToList();
        }

        public VisitorModel Adicionar(VisitorModel visitante)
        {
            _bancoContext.Visitante.Add(visitante);
            _bancoContext.SaveChanges();
            return visitante;
        }

        public VisitorModel Atualizar(VisitorModel visitante)
        {
            VisitorModel visitanteDB = BuscarPorId(visitante.Id);
            if (visitante == null)
            {
                throw new System.Exception("Houve um erro ao atualizar o visitante.");
            }

            visitanteDB.posto = visitante.posto;
            visitanteDB.Nome = visitante.Nome;
            visitanteDB.om = visitante.om;
            visitanteDB.Idt = visitante.Idt;
            visitanteDB.visitado = visitante.visitado;

            _bancoContext.Visitante.Update(visitanteDB);
            _bancoContext.SaveChanges();

            return visitanteDB;
        }

        public bool Delete(int id)
        {
            VisitorModel visitante = BuscarPorId(id);
            if (visitante == null)
                throw new System.Exception("Houve um erro ao deletar o visitante.");

            _bancoContext.Visitante.Remove(visitante);
            _bancoContext.SaveChanges();
            return true;
        }
    }
}
