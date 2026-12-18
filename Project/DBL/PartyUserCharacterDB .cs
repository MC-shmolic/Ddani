using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBL
{
    public class PartyUserCharacterDB : BaseDB<PartyUserCharacter>
    {
        protected override string GetPrimaryKeyName()
        {
            return "UserID";
        }

        protected override string GetTableName()
        {
            return "PartyUserCharacter";
        }

        public async Task<List<PartyUserCharacter>> GetAllAsync()
        {
            return (List<PartyUserCharacter>)await SelectAllAsync();
        }

        public async Task<List<PartyUserCharacter>> GetAllAsyncParty(int id, string field)
        {
            return (List<PartyUserCharacter>)await SelectAllWhereAsync(field, id);
        }

        protected override PartyUserCharacter CreateModel(object[] row)
        {
            PartyUserCharacter p = new PartyUserCharacter();

            p.PartyID = int.Parse(row[0].ToString());
            p.UserID = int.Parse(row[1].ToString());
            p.CharacterID = int.Parse(row[2].ToString());

            return p;
        }

        public async Task<int> InsertAsync(PartyUserCharacter partyUserCharacter)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>();

            fields.Add("PartyID", partyUserCharacter.PartyID);
            fields.Add("UserID", partyUserCharacter.UserID);
            fields.Add("CharacterID", partyUserCharacter.CharacterID);

            return await InsertAsync(fields);
        }

        public async Task<int> UpdateAsync(PartyUserCharacter partyUserCharacter)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>();

            fields.Add("PartyID", partyUserCharacter.PartyID);
            fields.Add("CharacterID", partyUserCharacter.CharacterID);

            return await base.UpdateAsync(fields, partyUserCharacter.UserID);
        }
    }
}