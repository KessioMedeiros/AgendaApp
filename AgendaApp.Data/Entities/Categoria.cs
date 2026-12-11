using System;

namespace AgendaApp.Data.Entities;

public class Categoria
{
    public Guid Id { get; set; }
    public string? Descricao { get; set; }

    public List<Tarefas>? Tarefas { get; set; }
}
