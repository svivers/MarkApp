using System.Collections.Generic;
using MySqlConnector;
using MarkApp.Common;
using MarkApp.Models.Mark;
using System.Text;

namespace MarkApp.Repositories.SQL
{
    // gtin serial key value weight
    public class MarkSqlRepository : IMarkRepository
    {
        private readonly MySqlConnection m_connection;
        private readonly string m_tableName;

        public MarkSqlRepository(MySqlConnection connection, string tableName)
        {
            m_connection = connection;
            m_tableName = tableName;
        }

        public Result<Error> Delete(MarkIdentifier id)
        {
            string command = $"DELETE FROM {m_tableName} WHERE gtin = {id.GTIN.AsString} AND serial = '{id.Serial.AsString}'";
            return CommandExecutor.Execute(new MySqlCommand(command, m_connection));
        }

        public Result<MarkingCode, Error> Get(MarkIdentifier id)
        {
            MarkingCode? mark = null;
            string command = $"SELECT * FROM {m_tableName} WHERE gtin = {id.GTIN.AsString} AND serial = '{id.Serial.AsString}'";
            Result<Error> result = CommandExecutor.ExecuteRead(new MySqlCommand(command, m_connection), (MySqlDataReader reader) =>
            {
                TryCreate(
                    reader.GetInt64("gtin"),
                    reader.GetString("serial"),
                    reader.GetString("key"),
                    reader.GetString("value"),
                    reader.GetString("weight"),
                    out mark);
            });

            if (result.IsError)
                return result.Error;

            if (mark == null)
                return Errors.Repository.PARSING_ERROR;

            return mark;
        }

        public Result<ICollection<MarkingCode>, Error> GetAll()
        {
            bool isParsingError = false;
            List<MarkingCode> marks = new List<MarkingCode>();
            string command = $"SELECT * FROM {m_tableName}";
            Result<Error> result = CommandExecutor.ExecuteRead(new MySqlCommand(command, m_connection), (MySqlDataReader reader) =>
            {
                TryCreate(
                    reader.GetInt64("gtin"),
                    reader.GetString("serial"),
                    reader.GetString("key"),
                    reader.GetString("value"),
                    reader.GetString("weight"),
                    out MarkingCode? mark);

                if (mark != null)
                    marks.Add(mark);
                else
                    isParsingError = true;
            });

            if (result.IsError)
                return result.Error;

            if (isParsingError)
                return Errors.Repository.PARSING_ERROR;

            return marks;
        }

        // well.... try reading that!
        // INSERT INTO table_name (gtin, serial, key, value, weight) VALUES(gtin, serial, key, value, weight) ON DUPLICATE KEY UPDATE key='newKey', value='newValue', weight='newWeight'
        public Result<Error> Save(MarkingCode mark)
        {
            StringBuilder command = new StringBuilder();
            command.Append("INSERT INTO ").Append(m_tableName).Append(" (gtin, serial, key, value, weight) ")
                .Append("VALUES(").Append($" {mark.Identifier.GTIN.AsString},").Append($" '{mark.Identifier.Serial.AsString}',")
                .Append($" '{mark.Tail.KeyAsString}',");

            if (mark.Tail.IsFull)
                command.Append($" '{mark.Tail.ValueAsString}',");
            else
                command.Append(" NULL,");

            if (mark.HasWeight)
                command.Append($" {mark.Weight.AsString})");
            else
                command.Append(" NULL)");

            command.Append("ON DUPLICATE KEY UPDATE ").Append($"key='{mark.Tail.KeyAsString}', ");

            if (mark.Tail.IsFull)
                command.Append($"value='{mark.Tail.ValueAsString}', ");
            else
                command.Append("value=NULL, ");

            if (mark.HasWeight)
                command.Append($"weight={mark.Weight.AsString}");
            else
                command.Append("weight=NULL");

            return CommandExecutor.Execute(new MySqlCommand(command.ToString(), m_connection));
        }

        private bool TryCreate(long gtin, string serial, string key, string value, string weight, out MarkingCode? mark)
        {
            GTIN? GTIN = null;
            SerialNumber? serialNumber = null;
            CryptoTail? tail = null;
            Weight? weightOptional = null;
            mark = null;

            if (!GTIN.TryParse(gtin, out GTIN))
                return false;

            if (!SerialNumber.TryCreate(serial, out serialNumber))
                return false;

            if (string.IsNullOrEmpty(value))
            {
                if (!CryptoTail.TryCreateShort(key, out tail))
                    return false;
            }
            else
            {
                if (!CryptoTail.TryCreateFull(key, value, out tail))
                    return false;
            }

            Weight.TryParse(weight, out weightOptional);

            if (weightOptional == null)
                mark = MarkingCode.Create(new MarkIdentifier(GTIN, serialNumber), tail);
            else
                mark = MarkingCode.Create(new MarkIdentifier(GTIN, serialNumber), tail, weightOptional);

            return true;
        }
    }
}
