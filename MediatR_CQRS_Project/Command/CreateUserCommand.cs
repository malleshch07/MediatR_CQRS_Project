using MediatR;

namespace MediatR_CQRS_Project.Command
{
    public class CreateUserCommand:IRequest<int>
    {
        public int UserId { get; set; }
        public string UserName { get; set; }

        public decimal Salary { get; set; }
    }
}
