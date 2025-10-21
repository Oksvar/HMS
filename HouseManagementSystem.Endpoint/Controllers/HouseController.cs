using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.EquipmentFolder;
using HouseManagementSystem.Logic.FlatFolder;
using HouseManagementSystem.Logic.FloorFolder;
using HouseManagementSystem.Logic.HouseFolder;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HouseController : Controller
    {
        IHouseLogic houseLogic;
        IFlatLogic flatLogic;
        IHubContext<SignalRHub> hubContext;
        IFloorLogic floorLogic;
        IEquipmentLogic equipmentLogic;
        public HouseController(IHouseLogic houseLogic, IHubContext<SignalRHub> hubContext, IFlatLogic flatLogic, IFloorLogic floorLogic, IEquipmentLogic equipmentLogic)
        {
            this.flatLogic = flatLogic;
            this.houseLogic = houseLogic;
            this.hubContext = hubContext;
            this.floorLogic = floorLogic;
            this.equipmentLogic = equipmentLogic;
        }
        [HttpGet]
        public IEnumerable<House> GetHouses()
        {
            return houseLogic.getHouses();
        }

        [HttpGet("{id}")]
        public House GetById(int id)
        {
            return houseLogic.getHouseById(id);
        }
        [HttpPost]
        public void addHouse([FromBody] HouseCreationDTO houseCreationDTO)
        {
            House house = houseCreationDTO.House;
            int floors = houseCreationDTO.NumberOfFloors;
            houseLogic.addHouse(house, floors);
            hubContext.Clients.All.SendAsync("HouseAdded", house);
        }
        [HttpDelete("{id}")]
        public void deleteHouse(int id)
        {
            houseLogic.deleteHouse(id);
            hubContext.Clients.All.SendAsync("HouseDeleted", id);
        }
        [HttpPut]
        public void updateHouse([FromBody] House House)
        {
            houseLogic.updateHouse(House.HouseId, House.Address,House.HRSZ);
            hubContext.Clients.All.SendAsync("HouseUpdated");
        }
        [HttpGet("{houseId}/flats")]
        public IList<Flat> getFlatInHouseId(int houseId)
        {
            return houseLogic.getFlatsByHouseId(houseId);
        }
        [HttpGet("{houseId}/floors")]
        public IList<Floor> getFloorByHouseid(int houseId)
        {
            return houseLogic.getFloorByHouseId(houseId);
        }
        [HttpGet("{houseId}/equipments")]
        public IList<Equipment> getEquipmentsByHouseId(int houseId)
        {
            return houseLogic.getEquipmentOfTheHouse(houseId);
        }
        [HttpGet("{houseId}/problems")]
        public IList<Problem> getProblemsByHouseId(int houseId)
        {
            return houseLogic.getProblemsOftheHouse(houseId);
        }
        [HttpGet("{houseId}/renovationNeed")]
        public IList<RenovationNeed> getRenovationNeedByHouseId(int houseId)
        {
            return houseLogic.GetRenovationNeedsOfTheHouse(houseId);
        }
        [HttpPost("{houseId}/keeper/{keeperid}")]
        public void addKeeperToHouse(int houseId, int keeperid)
        {
            houseLogic.addKeeperToHouse(houseId, keeperid);
            hubContext.Clients.All.SendAsync("HouseKeeperAdded");
        }
        [HttpDelete("{houseId}/keeper/{keeperid}")]
        public void deleteKeeperFromHouse(int houseId, int keeperid)
        {
            houseLogic.removeKeeperFromHouse(houseId, keeperid);
            hubContext.Clients.All.SendAsync("HouseKeeperDeleted");
        }
        [HttpPost("{houseId}/representative/{representativeid}")]
        public void addRepresentativeToHouse(int houseId, int representativeid)
        {
            houseLogic.addRepresentativeToHouse(houseId, representativeid);
            hubContext.Clients.All.SendAsync("HouseRepresentativeAdded");
        }

        [HttpDelete("{houseId}/representative/{representativeid}")]
        public void deleteRepresentativeFromHouse(int houseId, int representativeid)
        {
            houseLogic.removeRepresentativeFromHouse(houseId, representativeid);
            hubContext.Clients.All.SendAsync("HouseRepresentativeDeleted");
        }
        [HttpGet("{houseId}/representative")]
        public IList<Representative> getrepresentativeByHouseId(int houseId)
        {
            return houseLogic.getRepresentativesOfTheHouse(houseId);
        }
        [HttpGet("{houseId}/keeper")]
        public IList<Keeper> getkeeperByHouseId(int houseId)
        {
            return houseLogic.getKeepersOfTheHouse(houseId);
        }
        [HttpGet("/ResidentsAndStaffDTO")]
        public IEnumerable<ResidentsAndStaffDTO> GetResidentsAndStaffDTOMembers()
        {
            return houseLogic.getResidentsAndStaffDTO();
        }
        [HttpGet("SingleResident/{id}/{roleType}")]
        public ActionResult<ResidentsAndStaffDTO> GetResidentsAndStaffDTOById(int id, string roleType)
        {
            if (!Enum.TryParse<RoleType>(roleType, true, out var parsedRole))
                parsedRole = RoleType.Tenant;
            var resident = houseLogic.GetResidentAndStaffDTOById(id, parsedRole);
            return resident;
        }
    }
}
