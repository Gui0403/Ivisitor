using IVisitor.Models;

namespace IVisitor.Repos
{
    public interface IVisitanteRepositorio
    {
        VisitorModel BuscarPorId(int id);
        List<VisitorModel> BuscarTodos();
        VisitorModel Adicionar(VisitorModel visitante);
        VisitorModel Atualizar(VisitorModel visitante);
        bool Delete(int id);
    }
}
