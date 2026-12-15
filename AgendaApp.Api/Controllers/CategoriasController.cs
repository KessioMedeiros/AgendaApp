using System.Xml.XPath;
using AgendaApp.Data.Entities;
using AgendaApp.Data.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Project.Dtos;

namespace Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var categoriaRepository = new CategoriaRepository();
            var categorias = categoriaRepository.GetAll();

            var result = new List<CategoriaResponseDto>();

            foreach(var item in categorias)
            {
                var response = new CategoriaResponseDto();
                response.Id = item.Id;
                response.Descricao = item.Descricao;

                result.Add(response);
            }

            return Ok(result);
        }
    }
}
