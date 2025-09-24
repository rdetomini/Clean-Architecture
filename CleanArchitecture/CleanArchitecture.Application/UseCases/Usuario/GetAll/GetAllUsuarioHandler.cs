using CleanArchitecture.Domain.Interfaces;
using Mapster;
using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Usuario.GetAll
{
    public class GetAllUsuarioHandler(IUsuarioRepository usuarioRepository)
    {
        protected readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
        public async Task<List<GetAllUsuarioResponse>> GetAllHandle(GetAllUsuarioRequest command, CancellationToken cancellationToken)
        {
            var usuarios = await _usuarioRepository.GetAll(cancellationToken);
            return usuarios.Adapt<List<GetAllUsuarioResponse>>();
        }
    }
}
