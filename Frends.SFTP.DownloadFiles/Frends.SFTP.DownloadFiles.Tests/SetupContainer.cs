using System;
using System.IO;
using System.Threading.Tasks;
using dotenv.net;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using NUnit.Framework;

namespace Frends.SFTP.DownloadFiles.Tests
{
    [SetUpFixture]
    public sealed class SetupContainer
    {
        private const int SftpPort = 22;
        private IFutureDockerImage _image;
        private static IContainer _container;

        internal static string Host => _container.Hostname;
        internal static int Port => _container.GetMappedPublicPort(SftpPort);
        internal static string UserName { get; private set; }
        internal static string Password { get; private set; }
        internal static string Passphrase { get; private set; }

        [OneTimeSetUp]
        public async Task StartAsync()
        {
            var projectDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            var variables = DotEnv.Read(options: new DotEnvOptions(
                envFilePaths: new[] { Path.Combine(projectDirectory, ".env") },
                ignoreExceptions: false));

            UserName = Required(variables, "USER");
            Password = Required(variables, "PASS");
            Passphrase = Required(variables, "PASSPHRASE");

            _image = new ImageFromDockerfileBuilder()
                .WithDockerfileDirectory(projectDirectory)
                .WithDockerfile("Dockerfile")
                .WithBuildArgument("SFTP_USER", UserName)
                .Build();

            await _image.CreateAsync();
            _container = new ContainerBuilder(_image)
                .WithPortBinding(SftpPort, true)
                .WithCommand($"{UserName}:{Password}:::upload")
                .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(SftpPort))
                .Build();

            await _container.StartAsync();
        }

        [OneTimeTearDown]
        public async Task StopAsync()
        {
            if (_container != null)
                await _container.DisposeAsync();
            if (_image != null)
                await _image.DisposeAsync();
        }

        private static string Required(System.Collections.Generic.IDictionary<string, string> variables, string name)
        {
            if (!variables.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"Missing required test setting: {name}");
            return value;
        }
    }
}
