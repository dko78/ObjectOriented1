using System;

namespace ObjectOriented_1.taskPolimorfism
{
    // Predstavlja vezu s bazom Oracle.
    public class OracleConnection : DbConnection
    {
        public OracleConnection(string connectionString)
            // Prosljeđuje connection string konstruktoru bazne klase DbConnection.
            : base(connectionString)
        {
        }

        public override void Open()
        {
            Console.WriteLine("Opening Oracle connection.");
        }

        public override void Close()
        {
            Console.WriteLine("Closing Oracle connection.");
        }
    }
}
