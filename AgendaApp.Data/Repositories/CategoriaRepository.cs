using System;
using AgendaApp.Data.Contexts;
using AgendaApp.Data.Entities;

namespace AgendaApp.Data.Repositories;

public class CategoriaRepository
{
    //Metodo para consultar todas as categorias
    public List<Categoria> GetAll()
    {
        using (var context = new DataContext())
        {
            return context.Set<Categoria>().OrderBy(c => c.Descricao).ToList();
        } 
    }
}
