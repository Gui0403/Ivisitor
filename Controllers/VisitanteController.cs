using System.Diagnostics;
using IVisitor.Models;
using IVisitor.Repos;
using Microsoft.AspNetCore.Mvc;

namespace IVisitor.Controllers;

public class VisitanteController : Controller
{
    private readonly IVisitanteRepositorio _visitanteRepositorio;

    public VisitanteController(IVisitanteRepositorio visitanteRepositorio)
    {
        _visitanteRepositorio = visitanteRepositorio;
    }

    public IActionResult Index()
    {
        List<VisitorModel> visitantes = _visitanteRepositorio.BuscarTodos();
        return View(visitantes);
    }

    public IActionResult Create()
    {
        return View();
    }

    public IActionResult Edit(int id)
    {
        VisitorModel visitante = _visitanteRepositorio.BuscarPorId(id);
        if (visitante == null)
        {
            return NotFound();
        }
        else
        {
            return View(visitante);
        }
    }

    public IActionResult DeleteConfirmacao(int id)
    {
        VisitorModel visitante = _visitanteRepositorio.BuscarPorId(id);
        return View(visitante);
    }

    public IActionResult Delete(int id)
    {
        try
        {
            bool excluido = _visitanteRepositorio.Delete(id);
            if (excluido)
            {
                TempData["SuccessMessage"] = "Visitante excluído com sucesso!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Ops, Não foi possível excluir o visitante. Ele pode não existir ou já ter sido excluído.";
            }
            return RedirectToAction("Index");
        }
        catch (System.Exception error)
        {
            TempData["ErrorMessage"] = $"Ops, algo deu errado! Detalhe do erro: {error.Message}";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Create(VisitorModel visitante)
    {
        try
        {
            if (ModelState.IsValid)
            {
                var Entrada = DateTime.Now;
                visitante.VisitEntry = Entrada;
                _visitanteRepositorio.Adicionar(visitante);
                TempData["SuccessMessage"] = "Visitante adicionado com Sucesso!";
                return RedirectToAction("Index");
            }
            return View(visitante);
        }
        catch (System.Exception error)
        {
            TempData["ErrorMessage"] = $"Ops, algo deu errado! Detalhe do erro: {error.Message}";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult ConfirmarSaida(int id)
    {
        var visitante = _visitanteRepositorio.BuscarPorId(id);
        if (visitante == null)
        {
            throw new Exception("Visitante não encontrado.");
        }
        var Saida = DateTime.Now;
        visitante.VisitExit = Saida;
        _visitanteRepositorio.Atualizar(visitante);

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Update(VisitorModel visitante)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _visitanteRepositorio.Atualizar(visitante);
                TempData["SuccessMessage"] = "Visitante atualizado com sucesso!";
                return RedirectToAction("Index");
            }
            return View("Edit", visitante);
        }
        catch (System.Exception error)
        {
            TempData["ErrorMessage"] = $"Ops, algo deu errado! Detalhe do erro: {error.Message}";
            return RedirectToAction("Index");
        }
    }
}
