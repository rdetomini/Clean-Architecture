using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Usuario.Get
{
    public sealed record GetUsuarioResponse
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
    }
}
