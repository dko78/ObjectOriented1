using System;

namespace ObjectOriented_1.taskPolimorfism
{
    // Predstavlja naredbu koju treba izvršiti preko neke DB veze.
    public class DbCommand
    {
        private readonly DbConnection _connection;
        private readonly string _instruction;

        public DbCommand(DbConnection connection, string instruction)
        {
            // Naredba ne može raditi bez veze s bazom.
            if (connection == null)
                throw new ArgumentNullException("connection");

            // Naredba mora sadržavati instrukciju za slanje bazi.
            if (string.IsNullOrWhiteSpace(instruction))
                throw new ArgumentException("Instruction cannot be null or empty.", "instruction");

            _connection = connection;
            _instruction = instruction;
        }

        public void Execute()
        {
            // Poziva se implementacija Open za stvarni tip veze,
            // primjerice SqlConnection ili OracleConnection (polimorfizam).
            _connection.Open();

            try
            {
                // U ovom zadatku simuliramo izvršavanje ispisom instrukcije.
                Console.WriteLine("Executing instruction: " + _instruction);
            }
            finally
            {
                // Veza se zatvara i ako ispis instrukcije ne uspije.
                _connection.Close();
            }
        }
    }
}
