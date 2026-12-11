using System;
using AgendaApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgendaApp.Data.Mapping;

public class TarefaMap : IEntityTypeConfiguration<Tarefas>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Tarefas> builder)
    {
        builder.ToTable("TAREFA");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("ID");

        builder.Property(t => t.Nome)
            .HasColumnName("NOME")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(t => t.Data)
            .HasColumnName("DATA")
            .HasColumnType("date")
            .IsRequired();
        
        builder.Property(t => t.Hora)
            .HasColumnName("HORA")
            .HasColumnType("time")
            .IsRequired();

        builder.Property(t => t.Prioridade)
            .HasColumnName("PRIORIDADE")
            .IsRequired();

        builder.Property(t => t.CategoriaId)
            .HasColumnName("CATEGORIAID")
            .IsRequired();

        builder.HasOne(t => t.Categoria)
            .WithMany(c => c.Tarefas)
            .HasForeignKey(t => t.CategoriaId);
    }
}
