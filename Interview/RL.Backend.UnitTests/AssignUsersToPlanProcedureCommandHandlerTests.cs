using FluentAssertions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RL.Backend.Commands;
using RL.Backend.Commands.Handlers.Plans;
using RL.Backend.Exceptions;
using RL.Data;
using RL.Data.DataModels;

namespace RL.Backend.UnitTests;

[TestClass]
public class AssignUsersToPlanProcedureCommandHandlerTests
{
    [TestMethod]
    [DataRow(-1)]
    [DataRow(0)]
    [DataRow(int.MinValue)]
    public async Task InvalidPlanId_ReturnsBadRequest(int planId)
    {
        var context = DbContextHelper.CreateContext();
        var sut = new AssignUsersToPlanProcedureCommandHandler(context);
        var request = new AssignUsersToPlanProcedureCommand
        {
            PlanId = planId,
            ProcedureId = 1,
            UserIds = new List<int> { 1 }
        };

        var result = await sut.Handle(request, new CancellationToken());

        result.Exception.Should().BeOfType<BadRequestException>();
        result.Succeeded.Should().BeFalse();
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(0)]
    [DataRow(int.MinValue)]
    public async Task InvalidProcedureId_ReturnsBadRequest(int procedureId)
    {
        var context = DbContextHelper.CreateContext();
        var sut = new AssignUsersToPlanProcedureCommandHandler(context);
        var request = new AssignUsersToPlanProcedureCommand
        {
            PlanId = 1,
            ProcedureId = procedureId,
            UserIds = new List<int> { 1 }
        };

        var result = await sut.Handle(request, new CancellationToken());

        result.Exception.Should().BeOfType<BadRequestException>();
        result.Succeeded.Should().BeFalse();
    }

    [TestMethod]
    public async Task PlanIdNotFound_ReturnsNotFound()
    {
        var context = DbContextHelper.CreateContext();
        var sut = new AssignUsersToPlanProcedureCommandHandler(context);
        context.Procedures.Add(new Procedure { ProcedureId = 1 });
        context.Users.Add(new User { UserId = 1 });
        await context.SaveChangesAsync();

        var request = new AssignUsersToPlanProcedureCommand
        {
            PlanId = 999,
            ProcedureId = 1,
            UserIds = new List<int> { 1 }
        };

        var result = await sut.Handle(request, new CancellationToken());

        result.Exception.Should().BeOfType<NotFoundException>();
        result.Succeeded.Should().BeFalse();
    }

    [TestMethod]
    public async Task ProcedureIdNotFound_ReturnsNotFound()
    {
        var context = DbContextHelper.CreateContext();
        var sut = new AssignUsersToPlanProcedureCommandHandler(context);
        context.Plans.Add(new Plan { PlanId = 1 });
        context.Users.Add(new User { UserId = 1 });
        await context.SaveChangesAsync();

        var request = new AssignUsersToPlanProcedureCommand
        {
            PlanId = 1,
            ProcedureId = 999,
            UserIds = new List<int> { 1 }
        };

        var result = await sut.Handle(request, new CancellationToken());

        result.Exception.Should().BeOfType<NotFoundException>();
        result.Succeeded.Should().BeFalse();
    }

    [TestMethod]
    public async Task AssignUsers_SuccessfullyAssignsUsers()
    {
        var context = DbContextHelper.CreateContext();
        var sut = new AssignUsersToPlanProcedureCommandHandler(context);
        context.Plans.Add(new Plan { PlanId = 1 });
        context.Procedures.Add(new Procedure { ProcedureId = 1 });
        context.Users.Add(new User { UserId = 1 });
        context.Users.Add(new User { UserId = 2 });
        await context.SaveChangesAsync();

        var request = new AssignUsersToPlanProcedureCommand
        {
            PlanId = 1,
            ProcedureId = 1,
            UserIds = new List<int> { 1, 2 }
        };

        var result = await sut.Handle(request, new CancellationToken());

        result.Value.Should().BeOfType<Unit>();
        result.Succeeded.Should().BeTrue();

        var assignments = await context.PlanProcedureUsers
            .Where(x => x.PlanId == 1 && x.ProcedureId == 1)
            .ToListAsync();

        assignments.Select(x => x.UserId).Should().BeEquivalentTo(new List<int> { 1, 2 });
    }

}