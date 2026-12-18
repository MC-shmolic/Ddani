using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
using DBL;

namespace SmthAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PartyUserUserDBController : ControllerBase
    {
        [HttpGet]
        [ActionName("GetPartyUser")]
        public async Task<List<PartyUser>> GetCharacters()
        {
            PartyUserDB PartyUserDB = new PartyUserDB();
            List<PartyUser> characters = await PartyUserDB.GetAllAsync();
            return characters;
        }

        [HttpPost]
        [ActionName("InsertPartyUser")]
        public async Task<int> InsertCharacter([FromBody] PartyUser c)
        {
            PartyUserDB PartyUserDB = new PartyUserDB();
            int num = await PartyUserDB.InsertAsync(c);
            return num;
        }

        [HttpPost]
        [ActionName("UpdatePartyUser")]
        public async Task<int> UpdateCharacter([FromBody] PartyUser c)
        {
            PartyUserDB PartyUserDB = new PartyUserDB();
            int num = await PartyUserDB.UpdateAsync(c);
            return num;
        }

        [HttpPost]
        [ActionName("DeletePartyUser")]
        public async Task<int> DeleteCharacter([FromBody] int id)
        {
            PartyUserDB PartyUserDB = new PartyUserDB();
            int num = await PartyUserDB.DeleteAsync(id);
            return num;
        }

        [HttpPost]
        [ActionName("GetUsersParty")]
        public async Task<List<Users>> GetUsers([FromBody] int id )
        {
            //PartyUserDB PartyUserDB = new PartyUserDB();
            //List<PartyUser> characters = await PartyUserDB.GetAllAsync();
            UsersDBController ub = new UsersDBController();
            List<Users> usersParty = new List<Users>();

            //foreach (PartyUser user in characters)
            //{
            //    if (user.PartyID == id )
            //    {
            //        UsersDBController ub = new UsersDBController();
            //        Users u = await ub.GetUser(user.UserID);
            //        usersParty.Add(u);
            //    }
            //}

            //return usersParty;

            PartyUserDB PartyUserDB = new PartyUserDB();
            List<PartyUser> characters = await PartyUserDB.GetAllAsyncParty(id, "PartyID");
            foreach (PartyUser character in characters)
            {
                usersParty.Add(await ub.GetUser(character.UserID));
            }
            return usersParty;

        }

        [HttpPost]
        [ActionName("GetUserParty")]
        public async Task<int> IsUser([FromBody] int id)
        {
            PartyUserDB PartyUserDB = new PartyUserDB();
            List<PartyUser> characters = await PartyUserDB.GetAllAsyncParty(id, "UserID");
            if(characters.Count > 0)
            {
                return characters[0].PartyID;
            }

            return -1;
        }



    }
}
