using MediatR;
using RL.Data;
using RL.Data.DataModels;

namespace RL.Backend.Commands.Handlers.Plans
{
    public class AssignUsersToPlanProcedureCommandHandler : IRequestHandler<AssignUsersToPlanProcedureCommand, bool>
    {
        private readonly RLContext _context;

        public AssignUsersToPlanProcedureCommandHandler(RLContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(AssignUsersToPlanProcedureCommand request, CancellationToken cancellationToken)
        {
            // Remove existing assignments for this plan/procedure
            var existing = _context.PlanProcedureUsers.Where(x => x.PlanId == request.PlanId && x.ProcedureId == request.ProcedureId);
            _context.PlanProcedureUsers.RemoveRange(existing);

            // Add new assignments
            var newAssignments = request?.UserIds?.Select(userId => new PlanProcedureUser
            {
                PlanId = request.PlanId,
                ProcedureId = request.ProcedureId,
                UserId = userId
            });

            await _context.PlanProcedureUsers.AddRangeAsync(newAssignments, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}