using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Frends.SFTP.DownloadFiles.Definitions;
using Frends.SFTP.DownloadFiles.Tests.Lib;

namespace Frends.SFTP.DownloadFiles.Tests
{
    [TestFixture]
    public class ServerFingerprintTests : DownloadFilesTestBase
    {
        internal string _MD5;
        internal string _Sha256Hex;
        internal string _Sha256Hash;

        [OneTimeSetUp]
        public override void OneTimeSetup()
        {
            base.OneTimeSetup();
            var (MD5, SHA, hostKey) = Lib.Helpers.GetServerFingerPrintsAndHostKey();
            _MD5 = MD5;
            _Sha256Hex = Lib.Helpers.ConvertToSHA256Hex(hostKey);
            _Sha256Hash = SHA;
        }

        [SetUp]
        public override void Setup()
        {
            base.Setup();
            Lib.Helpers.UploadTestFiles(_source.Directory, 3);
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithExpectedServerFingerprintAsHexSha256()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = _Sha256Hex;
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.IsFalse(result.ActionSkipped);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithExpectedServerFingerprintAsHexSha256WithAltercations()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;
            connection.ServerFingerPrint = _Sha256Hash.Replace("=", "");
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.IsFalse(result.ActionSkipped);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithExpectedServerFingerprintAsSha256()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = _Sha256Hash;
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.IsFalse(result.ActionSkipped);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithExpectedServerFingerprintAsMD5()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = _MD5;
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.IsFalse(result.ActionSkipped);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithExpectedServerFingerprintAsMD5ToLower()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = _MD5.ToLower();
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.IsFalse(result.ActionSkipped);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithExpectedServerFingerprintAsMD5Hash()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = _MD5.Replace(":", "");
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.IsFalse(result.ActionSkipped);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestThrowsTransferWithInvalidExpectedServerFingerprintAsMD5()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = "73:58:DF:2D:CD:12:35:AB:7D:00:41:F0:1E:62:15:E0";
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.Contains("Error when checking the server fingerprint"), ex.Message);
        }

        [Test]
        public async Task DownloadFiles_TestThrowsTransferWithInvalidExpectedServerFingerprintAsHexSha256()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = "c4b56fba6167c11f62e26b192c839d394e5c8d278b614b81345d037d178442f2";
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.Contains("Error when checking the server fingerprint"), ex.Message);
        }

        [Test]
        public async Task DownloadFiles_TestThrowsTransferWithInvalidExpectedServerFingerprintAsSha256()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = "nuDEsWN4tfEQ684+x+7RySiCwj+GXmX2CfBaBHeSqO8=";
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.Contains("Error when checking the server fingerprint"), ex.Message);
        }

        [Test]
        public async Task DownloadFiles_TestThrowsTransferWithInvalidExpectedServerFingerprint()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.ServerFingerPrint = "nuDEsWN4tfEQ684x7RySiCwjGXmX2CfBaBHeSqO8vfiurenvire56";
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.Contains("Error when checking the server fingerprint"), ex.Message);
            Assert.IsTrue(ex.Message.Contains("Expected server fingerprint was given in unsupported format."),
                ex.Message);
        }

        [Test]
        public async Task DownloadFiles_TestShouldThrowWithoutPromptAndResponse()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.Authentication = AuthenticationType.UsernamePrivateKeyFile;
            connection.PrivateKeyFile =
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../Volumes/ssh_host_rsa_key");
            connection.Password = null;
            connection.PrivateKeyPassphrase = _connection.PrivateKeyPassphrase;
            connection.UseKeyboardInteractiveAuthentication = true;
            connection.HostKeyAlgorithm = HostKeyAlgorithms.RSA;
            connection.ServerFingerPrint = _Sha256Hash.Replace("=", "");

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.StartsWith(
                "SFTP transfer failed: Failure in Keyboard-interactive authentication: No response given for server prompt request --> Password"));

            connection.Authentication = AuthenticationType.UsernamePrivateKeyString;
            connection.PrivateKeyFile = null;
            connection.PrivateKeyString = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "../../../Volumes/ssh_host_rsa_key"));
            connection.PrivateKeyPassphrase = _connection.PrivateKeyPassphrase;

            var destination = new Destination
            {
                Directory = Path.Combine(_workDir, "destination"),
                Action = DestinationAction.Overwrite,
                FileNameEncoding = FileEncoding.UTF8,
                EnableBomForFileName = true
            };

            ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.StartsWith(
                "SFTP transfer failed: Failure in Keyboard-interactive authentication: No response given for server prompt request --> Password"));
        }
    }
}
