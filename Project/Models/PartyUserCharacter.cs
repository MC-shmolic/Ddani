using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class PartyUserCharacter
    {
        public int PartyID { get; set; }
        public int UserID { get; set; }
        public int CharacterID { get; set; }

        public PartyUserCharacter()
        {
        }

        public PartyUserCharacter(int partyID, int userID, int characterID)
        {
            PartyID = partyID;
            UserID = userID;
            CharacterID = characterID;
        }
    }
}
