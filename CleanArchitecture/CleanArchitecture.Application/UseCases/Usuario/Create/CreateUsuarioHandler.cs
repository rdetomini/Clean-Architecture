using CleanArchitecture.Domain.Interfaces;
using Mapster;
using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Wolverine.Attributes;

namespace CleanArchitecture.Application.UseCases.Usuario.Create
{
    public class CreateUsuarioHandler(IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork)
    {
        protected readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
        protected readonly IUnitOfWork _unitOfWork = unitOfWork;

        public Task<CreateUsuarioResponse> Handle(CreateUsuarioRequest usuarioRequest, CancellationToken cancellationToken)
        {
            Domain.Entities.Usuario usuarioMap = usuarioRequest.Adapt<Domain.Entities.Usuario>();

            _usuarioRepository.Create(usuarioMap);
            _unitOfWork.Commit(cancellationToken);

            CreateUsuarioResponse usuarioResponse = usuarioMap.Adapt<CreateUsuarioResponse>();

            return Task.FromResult(usuarioResponse);
        }
    }
}
