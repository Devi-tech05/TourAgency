using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Employees;
using TourAgency.Services.RootServices;

namespace TourAgency.Services;

public class AdministratorService(IUnitOfWork unitOfWork) : BaseService<Administrator>(unitOfWork.AdministratorRepository), IAdministratorService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public TravelAgent AddAgent(CreateTravelAgentRequest request)
    {
        var agent = new TravelAgent
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Contact = new ContactInfo { Email = request.Email },
            Role = Role.TravelAgent
        };

        _unitOfWork.TravelAgentRepository.Add(agent);
        _unitOfWork.SaveChanges();

        return agent;
    }

    public void DeleteAgent(int id)
    {
        if(id <= 0)
            throw new ArgumentException("Id must be greater than zero.", nameof(id));

        var agent = _unitOfWork.TravelAgentRepository.GetById(id);
        if (agent is null)
            throw new InvalidOperationException($"Agent with id {id} was not found.");

        _unitOfWork.TravelAgentRepository.Delete(agent);
        _unitOfWork.SaveChanges();
    }

    public void AssignRole(int agentId, Role role)
    {
        if(agentId <= 0)
            throw new ArgumentException("Agent id must be greater than zero.", nameof(agentId));

        var agent = _unitOfWork.TravelAgentRepository.GetById(agentId);
        if (agent is null)
            throw new InvalidOperationException($"Agent with id {agentId} was not found.");

        agent.Role = role;
        _unitOfWork.SaveChanges();
    }
}
