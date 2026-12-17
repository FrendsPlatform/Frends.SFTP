using NUnit.Framework;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Frends.SFTP.DownloadFiles.Definitions;
using Frends.SFTP.DownloadFiles.Tests.Lib;

namespace Frends.SFTP.DownloadFiles.Tests
{
    [TestFixture]
    class ErrorTests : DownloadFilesTestBase
    {
        [Test]
        public async Task DownloadFiles_TestTransferThatExistsThrowsError()
        {
            Directory.CreateDirectory(_destWorkDir);
            File.Copy(Path.Combine(_workDir, _source.FileName), Path.Combine(_destWorkDir, _source.FileName));

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken()));
            Assert.That(ex.Message.StartsWith("SFTP transfer failed: 2 Errors: Failure in GetFile"),
                $"Actual message: {ex.Message}");
        }

        [Test]
        public async Task DownloadFiles_TestTransferThatThrowsIfFileNotExist()
        {
            var source = new Source
            {
                Directory = "/upload",
                FileName = "FileThatDontExist.txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
            };

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken()));
            Assert.IsTrue(
                ex.Message.StartsWith("SFTP transfer failed: 1 Errors: No source files found from directory"));
        }

        [Test]
        public async Task DownloadFiles_TestCustomErrorMessageOnFailure()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.Port = 51651;
            _options.ErrorMessageOnFailure = "Download failed";

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.AreEqual("Download failed", ex.Message);
            Assert.IsTrue(ex.InnerException.Message.StartsWith("SFTP transfer failed:"));
        }

        [Test]
        public async Task DownloadFiles_TestErrorIsReturnedWhenThrowErrorOnFailureIsFalse()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.Port = 51651;
            _options.ThrowErrorOnFailure = false;

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken());
            Assert.IsFalse(result.Success);
            Assert.AreEqual(result.UserResultMessage, result.Error.Message);
        }

        [Test]
        public async Task DownloadFiles_TestThrowsWithWrongPort()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.Port = 51651;

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.IsTrue(
                ex.Message.StartsWith("SFTP transfer failed: Unable to establish the socket: No such host is known"));
        }

        [Test]
        public async Task DownloadFiles_TestWithSubDirNameAsFileMask()
        {
            var path = "/upload/test";
            Lib.Helpers.CreateSubDirectory(path);
            var source = new Source
            {
                Directory = "/upload",
                FileName = "test",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
            };

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken()));
            Assert.IsTrue(
                ex.Message.StartsWith("SFTP transfer failed: 1 Errors: No source files found from directory"));
            Lib.Helpers.DeleteSubDirectory(path);
        }

        [Test]
        public async Task DownloadFiles_TestThrowsWithSourceMoveToNonExistingDirectoryShouldReturnUnsuccessfulTransfer()
        {
            Directory.CreateDirectory(_destWorkDir);

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = _source.FileName,
                Action = SourceAction.Error,
                Operation = SourceOperation.Move,
                DirectoryToMoveAfterTransfer = "/upload/test"
            };

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.Contains(
                $"Operation failed: Source file {_source.FileName} couldn't be moved to given directory {source.DirectoryToMoveAfterTransfer} because the directory didn't exist."));
            Assert.IsTrue(Lib.Helpers.SourceFileExists(_source.Directory + "/" + _source.FileName));
        }

        [Test]
        public async Task DownloadFiles_TestThrowsSourceMoveToDestinationFileExists()
        {
            Directory.CreateDirectory(_destWorkDir);
            Lib.Helpers.CreateSubDirectory("/upload/uploaded");
            File.Copy(Path.Combine(_workDir, _source.FileName), Path.Combine(_destWorkDir, _source.FileName));

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = _source.FileName,
                Action = SourceAction.Error,
                Operation = SourceOperation.Move,
                DirectoryToMoveAfterTransfer = "/upload/uploaded/"
            };

            var destination = new Destination
            {
                Directory = _destWorkDir,
                FileNameEncoding = FileEncoding.UTF8,
                EnableBomForFileName = true,
                Action = DestinationAction.Error,
            };

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, new CancellationToken()));
            Assert.That(ex.Message.StartsWith("SFTP transfer failed: 2 Errors: Failure in GetFile"),
                $"Actual message: {ex.Message}");
            Assert.IsTrue(
                Lib.Helpers.SourceFileExists(Path.Combine(_source.Directory, _source.FileName).Replace("\\", "/")));
        }

        [Test]
        public async Task DownloadFiles_TestThrowsSourceMoveToDestinationFileExistsWithRenameSourceFileBeforeTransfer()
        {
            Directory.CreateDirectory(_destWorkDir);
            Lib.Helpers.CreateSubDirectory("/upload/uploaded");
            File.Copy(Path.Combine(_workDir, _source.FileName), Path.Combine(_destWorkDir, _source.FileName));

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = _source.FileName,
                Action = SourceAction.Error,
                Operation = SourceOperation.Move,
                DirectoryToMoveAfterTransfer = "/upload/uploaded/"
            };

            var destination = new Destination
            {
                Directory = _destWorkDir,
                FileNameEncoding = FileEncoding.UTF8,
                EnableBomForFileName = true,
                Action = DestinationAction.Error,
            };

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, new CancellationToken()));
            Assert.That(ex.Message.StartsWith("SFTP transfer failed: 2 Errors: Failure in GetFile"),
                $"Actual message: {ex.Message}");
            Assert.IsTrue(
                Lib.Helpers.SourceFileExists(Path.Combine(_source.Directory, _source.FileName).Replace("\\", "/")));
        }

        [Test]
        public async Task DownloadFiles_TestErrorMessage()
        {
            var connection = Lib.Helpers.GetSftpConnection();
            connection.Password = Guid.NewGuid().ToString();

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.Contains(
                $"SFTP transfer failed: Authentication of SSH session failed: Permission denied (password)"));
        }

        [Test]
        public async Task DownloadFiles_TestCancellationToken()
        {
            Lib.Helpers.UploadLargeTestFiles(_source.Directory, 1);
            var connection = Lib.Helpers.GetSftpConnection();
            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "LargeTestFile1.bin",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
            };

            using var cancellationTokenSource = new CancellationTokenSource(500);
            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, connection, _options, cancellationTokenSource.Token));
            Assert.IsTrue(ex.Message.Contains("No files transferred."));
            Assert.That(ex.Message, Does.Contain("A task was canceled").IgnoreCase, $"Actual message: {ex.Message}");
            Assert.IsTrue(Lib.Helpers.SourceFileExists($"{source.Directory}/{source.FileName}"));
        }

        [Test]
        public async Task DownloadFiles_DownloadDoesNotBusyWaitOnCpu()
        {
            Lib.Helpers.UploadLargeTestFiles(_source.Directory, 1);
            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "LargeTestFile1.bin",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
            };

            var before = ThreadCpu();
            var sw = System.Diagnostics.Stopwatch.StartNew();

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, CancellationToken.None);

            sw.Stop();
            var after = ThreadCpu();
            var busiestThreadMs = after.Max(t => t.Value - before.GetValueOrDefault(t.Key));

            Assert.IsTrue(result.Success);
            TestContext.WriteLine($"Busiest thread CPU {busiestThreadMs} ms, wall {sw.Elapsed.TotalMilliseconds} ms");
            Assert.Less(busiestThreadMs / sw.Elapsed.TotalMilliseconds, 0.6, "A single thread used most of a core during download, indicating a busy-wait loop.");
        }

        private static Dictionary<int, double> ThreadCpu()
        {
            var result = new Dictionary<int, double>();
            foreach (System.Diagnostics.ProcessThread t in System.Diagnostics.Process.GetCurrentProcess().Threads)
            {
                try { result[t.Id] = t.TotalProcessorTime.TotalMilliseconds; }
                catch (Exception) { }
            }
            return result;
        }

        [Test]
        public async Task DownloadFiles_TestTimeout()
        {
            Lib.Helpers.UploadLargeTestFiles(_source.Directory, 1);
            var connection = Lib.Helpers.GetSftpConnection();
            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
            };

            var options = new Options
            {
                Timeout = 1,
                ThrowErrorOnFailure = true,
                RenameSourceFileBeforeTransfer = false,
                RenameDestinationFileDuringTransfer = true,
                CreateDestinationDirectories = true,
                PreserveLastModified = false,
                OperationLog = true
            };

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, connection, options, default));

            Assert.That(ex.Message, Does.Contain("canceled").IgnoreCase, $"Actual message: {ex.Message}");
            Assert.IsTrue(ex.Message.Contains("No files transferred."));
            Assert.IsTrue(Lib.Helpers.SourceFileExists($"{source.Directory}/LargeTestFile1.bin"));
        }

        [Test]
        public async Task DownloadFiles_ShouldFail_When_SourceMoveFileAlreadyExists_And_DestinationIsUnchanged()
        {
            Directory.CreateDirectory(_destWorkDir);
            const string archiveDir = "/upload/archive";
            Lib.Helpers.CreateSubDirectory(archiveDir);
            Lib.Helpers.UploadTestFiles(archiveDir, 1, null, [Path.Combine(_workDir, _source.FileName)]);

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = _source.FileName,
                Operation = SourceOperation.Move,
                DirectoryToMoveAfterTransfer = archiveDir
            };

            Assert.IsEmpty(Directory.GetFiles(_destWorkDir));
            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, CancellationToken.None));

            Assert.IsTrue(ex.Message.Contains("No files transferred."));
            Assert.IsEmpty(Directory.GetFiles(_destWorkDir));
        }

        [Test]
        public async Task DownloadFiles_ShouldFail_When_SourceMoveFileAlreadyExists_And_DestinationIsRestored()
        {
            Directory.CreateDirectory(_destWorkDir);
            const string archiveDir = "/upload/archive";
            Lib.Helpers.CreateSubDirectory(archiveDir);
            Lib.Helpers.UploadTestFiles(archiveDir, 1, null, [Path.Combine(_workDir, _source.FileName)]);
            File.WriteAllText(Path.Combine(_destWorkDir, _source.FileName), "Original file content");

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = _source.FileName,
                Operation = SourceOperation.Move,
                DirectoryToMoveAfterTransfer = archiveDir
            };

            var destination = new Destination
            {
                Directory = _destWorkDir,
                Action = DestinationAction.Append,
                FileNameEncoding = FileEncoding.UTF8,
                EnableBomForFileName = true
            };

            var contentBefore = File.ReadAllText(Path.Combine(_destWorkDir, _source.FileName));
            var ex = await Assert.ThrowsAsync<Exception>(async () =>
                await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, CancellationToken.None));

            var contentAfter = File.ReadAllText(Path.Combine(_destWorkDir, _source.FileName));
            Assert.IsTrue(ex.Message.Contains("No files transferred."));
            Assert.AreEqual(contentBefore, contentAfter);
        }
    }
}
