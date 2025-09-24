using CleanArchitecture.Domain.Interfaces;
using Mapster;
using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Usuario.Update
{
    public class UpdateUsuarioHandler(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
    {
        protected readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
        protected readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<UpdateUsuarioResponse> Handle(UpdateUsuarioRequest usuarioRequest, CancellationToken cancellationToken)
        {
            var usuarioMap = usuarioRequest.Adapt<Domain.Entities.Usuario>();
            _usuarioRepository.Update(usuarioMap);
            await _unitOfWork.Commit(cancellationToken);

            return usuarioMap.Adapt<UpdateUsuarioResponse>();
        }
    }
}
