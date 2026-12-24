using System;
using MySqlConnector;
using MarkApp.Common;

namespace MarkApp.Repositories.SQL
{
    // all try catch garbage goes right here
    public static class CommandExecutor
    {
        public static Result<Error> ExecuteRead(MySqlCommand command, Action<MySqlDataReader> OnRowRetrieved)
        {
            try
            {
                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                    OnRowRetrieved(reader);

                return Result<Error>.Valid();
            }
            catch (Exception ex)
            {
                return Errors.Repository.SOME_SQL_FUCKING_ERROR_IDK;
            }
        }

        public static Result<Error> Execute(MySqlCommand command)
        {
            try
            {
                command.ExecuteNonQuery();
                return Result<Error>.Valid();
            }
            catch (Exception ex)
            {
                return Errors.Repository.SOME_SQL_FUCKING_ERROR_IDK;
            }
        }
    }
}
