using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
using DBL;

namespace SmthAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PartyUserCharacterDBController : ControllerBase
    {
        [HttpGet]
        [ActionName("GetPartyUserCharacter")]
        public async Task<List<PartyUserCharacter>> GetCharacters()
        {
            PartyUserCharacterDB PartyUserCharacterDB = new PartyUserCharacterDB();
            List<PartyUserCharacter> characters = await PartyUserCharacterDB.GetAllAsync();
            return characters;
        }

        [HttpPost]
        [ActionName("InsertPartyUserCharacter")]
        public async Task<int> InsertCharacter([FromBody] PartyUserCharacter c)
        {
            PartyUserCharacterDB PartyUserCharacterDB = new PartyUserCharacterDB();
            int num = await PartyUserCharacterDB.InsertAsync(c);
            return num;
        }

        [HttpPost]
        [ActionName("UpdatePartyUserCharacter")]
        public async Task<int> UpdateCharacter([FromBody] PartyUserCharacter c)
        {
            PartyUserCharacterDB PartyUserCharacterDB = new PartyUserCharacterDB();
            int num = await PartyUserCharacterDB.UpdateAsync(c);
            return num;
        }

        [HttpPost]
        [ActionName("DeletePartyUserCharacter")]
        public async Task<int> DeleteCharacter([FromBody] int id)
        {
            PartyUserCharacterDB PartyUserCharacterDB = new PartyUserCharacterDB();
            int num = await PartyUserCharacterDB.DeleteAsync(id);
            return num;
        }

        [HttpPost]
        [ActionName("GetPartyCharacters")]
        public async Task<List<PartyUserCharacter>> GetPartyCharacters([FromBody] int id)
        {
            PartyUserCharacterDB PartyUserCharacterDB = new PartyUserCharacterDB();
            List<PartyUserCharacter> characters = await PartyUserCharacterDB.GetAllAsyncParty(id, "PartyID");
            return characters;
        }

        [HttpPost]
        [ActionName("GetUserCharacters")]
        public async Task<List<PartyUserCharacter>> GetUserCharacters([FromBody] int id)
        {
            PartyUserCharacterDB PartyUserCharacterDB = new PartyUserCharacterDB();
            List<PartyUserCharacter> characters = await PartyUserCharacterDB.GetAllAsyncParty(id, "UserID");
            return characters;
        }
    }
}