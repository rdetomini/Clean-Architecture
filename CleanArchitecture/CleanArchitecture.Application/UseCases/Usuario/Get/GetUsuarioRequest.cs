using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Usuario.Get
{
    public sealed record GetUsuarioRequest
    {
        public long Id { get; set; }
    }
}
