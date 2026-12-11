using System;
using AgendaApp.Data.Enums;

namespace AgendaApp.Data.Entities;

public class Tarefas
{
    public Guid Id { get; set; }
    public string? Nome { get; set; }
    public DateTime Data { get; set; }
    public TimeSpan Hora { get; set; }
    public PrioridadeTarefa? Prioridade { get; set; }
    public Guid CategoriaId { get; set; }

    public Categoria? Categoria{ get; set; }
}
