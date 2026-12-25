using System;
using System.Collections.Generic;
using MySqlConnector;
using MarkApp.Common;
using MarkApp.Models.Aggregates.Transportation;
using System.Text;
using MarkApp.Common.FluentParsing;
using MarkApp.Common.FluentParsing.Splits;
using MarkApp.Models.Aggregates;

// я буду этот класс писать вечно слишком много работы
// будем использовать простой мок - см. MockTransportationAggregateRepository
namespace MarkApp.Repositories.SQL
{
    // id | parent_id
    // id = type+[postfix]+identifier+[postfix]
    public class TransportationAggregateSqlRepository : ITransportationAggregateRepository
    {
        private const string POSTFIX = "\u001d";
        private const string TYPE_MARK = "mark";
        private const string TYPE_SSCC = "sscc";

        private readonly MySqlConnection m_connection;
        private readonly string m_tableName;
        private readonly StrictParser<int, char> m_parser;

        public TransportationAggregateSqlRepository(MySqlConnection connection, string tableName)
        {
            m_connection = connection;
            m_tableName = tableName;

            ISplit<int, char> type = new PostfixSplit<int, char>(0, POSTFIX.AsMemory());
            type = new TrimSplit<int, char>(type, 0, POSTFIX.Length);
            ISplit<int, char> id = new PostfixSplit<int, char>(1, POSTFIX.AsMemory());
            id = new TrimSplit<int, char>(id, 0, POSTFIX.Length);
            m_parser = StrictParser<int, char>.Create().Add(type).Add(id).Build();
        }

        public Result<Error> Delete(PackageIdentifier id)
        {
            string deleteAllChildrenAndSelf =
                $"WITH RECURSIVE children AS (" +
                $"SELECT id, parent_id" +
                $"FROM {m_tableName}" +
                $"WHERE parent_id={ToTableId(id)}" +
                $"UNION ALL" +
                $"SELECT child.id, child.parent_id" +
                $"FROM subTable child" +
                $"JOIN children c ON child.parent_id = c.id)" +
                $"DELETE FROM children" +
                $"DELETE FROM {m_tableName} WHERE id = {ToTableId(id)}";

            return CommandExecutor.Execute(new MySqlCommand(deleteAllChildrenAndSelf, m_connection));
        }

        public Result<TransportationAggregate, Error> Get(PackageIdentifier id)
        {
            Result<PackageIdentifier, Error>? identifierResult = null;
            Result<PackageIdentifier, Error>? parentResult = null;

            string command = $"SELECT * FROM {m_tableName} WHERE id='{ToTableId(id)}'";
            Result<Error> commandResult = CommandExecutor.ExecuteRead(new MySqlCommand(command, m_connection), (MySqlDataReader reader) => 
            {
                identifierResult = FromTableId(reader.GetString("id"));
                parentResult = FromTableId(reader.GetString("parent_id"));
            });

            throw new NotImplementedException();
        }
        
        public Result<ICollection<TransportationAggregate>, Error> GetAll()
        {
            throw new NotImplementedException();
        }

        public Result<Error> Save(TransportationAggregate agregate)
        {
            throw new NotImplementedException();
        }

        private string ToTableId(PackageIdentifier id)
        {
            StringBuilder builder = new StringBuilder();

            switch(id.Type)
            {
                case AgregateType.MarkIdentifier:
                    builder.Append(TYPE_MARK);
                    builder.Append(POSTFIX);
                    break;
                case AgregateType.SSCC:
                    builder.Append(TYPE_SSCC);
                    builder.Append(POSTFIX);
                    break;
            }

            builder.Append(id.Value);
            builder.Append(POSTFIX);
            return builder.ToString();
        }

        private Result<PackageIdentifier, Error> FromTableId(string tableId)
        {
            if (!m_parser.TryParse(tableId.AsMemory(), out FieldAccessor<int, char> accessor))
                return Errors.Repository.PARSING_ERROR;

            AgregateType type = default;

            switch(accessor[0].Value.ToString())
            {
                case TYPE_MARK:
                    type = AgregateType.MarkIdentifier;
                    break;
                case TYPE_SSCC:
                    type = AgregateType.SSCC;
                    break;
                default:
                    return Errors.Repository.PARSING_ERROR;
            }

            ReadOnlyMemory<char> id = accessor[1].Value;

            if (id.Length > PackageIdentifier.MAX_LENGTH || id.Length < PackageIdentifier.MIN_LENGTH)
                return Errors.Repository.PARSING_ERROR;

            return new PackageIdentifier(id.ToString(), type);
        }
    }
}
