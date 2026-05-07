using OBSWebsocketDotNet;

namespace OBSBeRightBackToggle
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class Program
    {
        private static bool _active;
        private const string BrbScene = "BRB";
        private const string WorkScene = "RightHereIDE";

        private static OBSWebsocket? _obs = null;
        private static ConnectionCredentials? _credentials;

        static async Task Main(string[] args)
        {
            LoadCredentials();
            await TryConnect();
        }

        private static void LoadCredentials() => _credentials = ConfigurationManager.Load();

        // ReSharper disable once MethodTooLong
        private static async Task TryConnect()
        {
            if (_credentials == null)
            {
                return;
            }

            InitializeAndRequest();

            try
            {
                await PerformConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Fatal] Connection failed entirely. Is OBS running? Error: {ex.Message}");
            }
        }

        private static void InitializeAndRequest()
        {
            _obs = new OBSWebsocket();
            _obs.Connected += ObsOnConnected;

            _active = true;
        }

        private static async Task PerformConnection()
        {
            Console.WriteLine("Connecting to OBS...");
            {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                _obs.ConnectAsync(_credentials.Url, _credentials.Password);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            }

            // Just a tiny delay to ensure the async connection and event fire before the console app closes itself
            while (_active)
            {
                await Task.Delay(10);
            }
        }

        private static void ObsOnConnected(object? sender, EventArgs e)
        {
            try
            {
                if (_obs == null)
                {
                    _active = false;
                    return;
                }

                ChangeToTargetScene();
            }
            catch (Exception exception)
            {
                Console.WriteLine($"[Error] Failed to switch scene: {exception.Message}");
                throw;
            }
            finally
            {
                _obs?.Disconnect();
                _active = false;
            }
        }

        private static void ChangeToTargetScene()
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var currentScene = _obs.GetCurrentProgramScene();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            var targetScene = GetTargetScene(currentScene);

            _obs.SetCurrentProgramScene(targetScene);

            Console.WriteLine($"You switched scene to {targetScene}");
        }

        private static string GetTargetScene(string currentScene) => currentScene == BrbScene ? WorkScene : BrbScene;
    }
}