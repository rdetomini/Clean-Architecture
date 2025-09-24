using CleanArchitecture.Application.UseCases.Usuario.Create;
using CleanArchitecture.Domain.Interfaces;
using Mapster;
using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Usuario.Get
{
    public class GetUsuarioHandler(IUsuarioRepository usuarioRepository)
    {
        protected readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
        public async Task<GetUsuarioResponse> Handle(GetUsuarioRequest usuarioRequest, CancellationToken cancellation)
        {
            Domain.Entities.Usuario usuario = await _usuarioRepository.GetById(usuarioRequest.Id, cancellation);

            var usuarioMap = usuario.Adapt<GetUsuarioResponse>();
            return usuarioMap;
        }
    }
}
