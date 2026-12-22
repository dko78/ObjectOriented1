using ObjectOriented_1.OopAssociation;

namespace ObjectOriented_1
{
    internal class Installer
    {
        private readonly Logger _logger;

        public Installer(Logger logger)
        {
            _logger = logger;
        }

        public void Install()
        {
            _logger.Log("Installation started.");
        }
    }
}
