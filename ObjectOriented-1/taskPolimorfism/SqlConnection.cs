using System;

namespace ObjectOriented_1.taskPolimorfism
{
    // Predstavlja vezu s bazom SQL Server.
    public class SqlConnection : DbConnection
    {
        public SqlConnection(string connectionString)
            // Prosljeđuje connection string konstruktoru bazne klase DbConnection.
            : base(connectionString)
        {
        }

        public override void Open()
        {
            Console.WriteLine("Opening SQL Server connection.");
        }

        public override void Close()
        {
            Console.WriteLine("Closing SQL Server connection.");
        }
    }
}
