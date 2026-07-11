using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Services.DTOs.Employees;
using TourAgency.Services.Services.RootServices;

namespace TourAgency.Services.Services;

public class AdministratorService(IUnitOfWork unitOfWork) : BaseService<Administrator>(unitOfWork.AdministratorRepository), IAdministratorService
{
    private readonly IUnitOfWork _unitOfWork;

    public TravelAgent AddAgent(CreateTravelAgentDto request)
    {
        var agent = new TravelAgent
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Contact = new ContactInfo { Email = request.Email },
            Role = request.Role
        };

        _unitOfWork.TravelAgentRepository.Add(agent);
        _unitOfWork.SaveChanges();

        return agent;
    }

    public void DeleteAgent(int id)
    {
        var agent = _unitOfWork.TravelAgentRepository.GetById(id);
        if (agent is null)
            throw new InvalidOperationException($"Agent with id {id} was not found.");

        _unitOfWork.TravelAgentRepository.Delete(agent);
        _unitOfWork.SaveChanges();
    }

    public void AssignRole(int agentId, Role role)
    {
        var agent = _unitOfWork.TravelAgentRepository.GetById(agentId);
        if (agent is null)
            throw new InvalidOperationException($"Agent with id {agentId} was not found.");

        agent.Role = role;
        _unitOfWork.SaveChanges();
    }
}
