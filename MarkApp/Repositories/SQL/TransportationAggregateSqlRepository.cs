using System;
using System.Collections.Generic;
using MySqlConnector;
using MarkApp.Common;
using MarkApp.Models.Aggregates.Transportation;

namespace MarkApp.Repositories.SQL
{
    // id | type | parentId
    public class TransportationAggregateSqlRepository : ITransportationAggregateRepository
    {
        private readonly MySqlConnection m_connection;
        private readonly string m_tableName;

        public TransportationAggregateSqlRepository(MySqlConnection connection, string tableName)
        {
            m_connection = connection;
            m_tableName = tableName;
        }

        public Result<Error> Delete(PackageIdentifier id)
        {
            string command = $"DELETE FROM {m_tableName} WHERE id = {id} AND type = '{id}'";
            return CommandExecutor.Execute(new MySqlCommand(command, m_connection));
        }

        public Result<TransportationAggregate, Error> Get(PackageIdentifier id)
        {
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
    }
}
