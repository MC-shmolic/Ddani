
using Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBL
{
    public class PartyDB : BaseDB<Party>
    {
        protected override string GetPrimaryKeyName()
        {
            return "PartyID";
        }

        protected override string GetTableName()
        {
            return "Party";
        }

        public async Task<List<Party>> GetAllAsync()
        {
            return (List<Party>)await SelectAllWhereAsync(
                "CurrentMembers < MaxMembers", 1);
        }

        protected override Party CreateModel(object[] row)
        {
            Party p = new Party();

            p.PartyID = int.Parse(row[0].ToString());
            p.AdminID = int.Parse(row[1].ToString());
            p.PartyName = row[2].ToString();
            p.CurrentMembers = int.Parse(row[3].ToString());
            p.MaxMembers = int.Parse(row[4].ToString());

            return p;
        }

        public async Task<int> InsertAsync(Party party)
        {
            cmd.Parameters.Clear();

            cmd.CommandText = @"
        INSERT INTO Party (AdminID, PartyName, CurrentMembers, MaxMembers)
        VALUES (@AdminID, @PartyName, @CurrentMembers, @MaxMembers);";

            cmd.Parameters.AddWithValue("@AdminID", party.AdminID);
            cmd.Parameters.AddWithValue("@PartyName", party.PartyName);
            cmd.Parameters.AddWithValue("@CurrentMembers", party.CurrentMembers);
            cmd.Parameters.AddWithValue("@MaxMembers", party.MaxMembers);

            await conn.OpenAsync();

            try
            {
                await cmd.ExecuteNonQueryAsync();

                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT LAST_INSERT_ID();";

                int partyID = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                return partyID;
            }
            finally
            {
                await conn.CloseAsync();
            }
        }

        public async Task<int> UpdateAsync(Party party)
        {
            Dictionary<string, object> fields =
                new Dictionary<string, object>();

            fields.Add("AdminID", party.AdminID);
            fields.Add("PartyName", party.PartyName);
            fields.Add("CurrentMembers", party.CurrentMembers);
            fields.Add("MaxMembers", party.MaxMembers);

            return await base.UpdateAsync(fields, party.PartyID);
        }
    }
}
