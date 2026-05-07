
using MediatR;
namespace MediatR_CQRS_Project.Command
{
    public class CreateUserHandler:IRequestHandler<CreateUserCommand,int>
    {

        public async Task<int> Handle(CreateUserCommand request,CancellationToken cancellationToken)
        {
            return 1;

            }
    }
}
