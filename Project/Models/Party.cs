using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Models
{
    public class Party
    {
        public int PartyID { get; set; }
        public int AdminID { get; set; }
        public string PartyName { get; set; }
        public int CurrentMembers { get; set; }
        public int MaxMembers { get; set; }

        public Party() { }

        public Party(int partyID, int adminID, string partyName,
                     int currentMembers, int maxMembers)
        {
            PartyID = partyID;
            AdminID = adminID;
            PartyName = partyName;
            CurrentMembers = currentMembers;
            MaxMembers = maxMembers;
        }
    }
}

