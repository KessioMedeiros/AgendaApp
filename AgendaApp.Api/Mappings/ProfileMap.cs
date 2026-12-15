
/*CLASSE NÃO UTILIZADA NO NOMENTO*/

//TODO - IMPLEMENTAR AUTO MAPPER

using System;
using AgendaApp.Data.Entities;
using AutoMapper;
using Project.Dtos;

namespace Project.Mappings;

public class ProfileMap : Profile
{
    public ProfileMap()
    {
        CreateMap<Categoria, CategoriaResponseDto>();
    }
}

