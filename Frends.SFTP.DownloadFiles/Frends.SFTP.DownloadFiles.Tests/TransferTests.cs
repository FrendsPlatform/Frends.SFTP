using NUnit.Framework;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using Frends.SFTP.DownloadFiles.Definitions;
using Frends.SFTP.DownloadFiles.Tests.Lib;
using Renci.SshNet;

namespace Frends.SFTP.DownloadFiles.Tests
{
    [TestFixture]
    class TransferTests : DownloadFilesTestBase
    {
        [Test]
        public async Task DownloadFiles_TestSimpleTransfer()
        {
            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
            Assert.AreEqual(Path.Combine(_destination.Directory, _source.FileName), result.TransferredDestinationFilePaths.ToList().FirstOrDefault());
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithoutSourceDirectoryShouldThrow()
        {
            var source = new Source
            {
                Directory = "",
                FileName = _source.FileName,
                Action = _source.Action,
                Operation = _source.Operation,
            };

            var ex = await Assert.ThrowsAsync<Exception>(async () => await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.Contains("No source"));
        }

        [Test]
        public async Task DownloadFiles_TestDownloadWithFileMask()
        {
            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(3, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestWithOperationLogDisabled()
        {
            var options = new Options
            {
                ThrowErrorOnFailure = true,
                RenameSourceFileBeforeTransfer = true,
                RenameDestinationFileDuringTransfer = true,
                CreateDestinationDirectories = true,
                PreserveLastModified = false,
                OperationLog = false
            };

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, _connection, options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(0, result.OperationsLog.Count);
        }

        [Test]
        public async Task DownloadFiles_TestWithMultipleSubdirectoriesInDestination()
        {
            var destination = new Destination
            {
                Directory = Path.Combine(_destWorkDir, "another\\folder"),
                Action = DestinationAction.Error,
            };

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
            Assert.IsTrue(File.Exists(Path.Combine(destination.Directory, _source.FileName)));
        }

        [Test]
        public async Task DownloadFiles_TestOneErrorInTransferWithMultipleFiles()
        {
            Directory.CreateDirectory(_destWorkDir);
            File.Copy(Path.Combine(_workDir, _source.FileName), Path.Combine(_destWorkDir, _source.FileName));

            var destination = new Destination
            {
                Directory = _destWorkDir,
                FileNameEncoding = FileEncoding.UTF8,
                EnableBomForFileName = true,
                Action = DestinationAction.Error,
            };

            var options = new Options
            {
                ThrowErrorOnFailure = false,
                RenameSourceFileBeforeTransfer = true,
                RenameDestinationFileDuringTransfer = true,
                CreateDestinationDirectories = true,
                PreserveLastModified = false,
                OperationLog = true
            };

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*.txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, options, new CancellationToken());
            Assert.IsFalse(result.Success);
            Assert.AreEqual(2, result.SuccessfulTransferCount);
            Assert.AreEqual(1, result.FailedTransferCount);
            Assert.IsTrue(result.UserResultMessage.Contains("2 files transferred:"));
        }

        [Test]
        public async Task DownloadFiles_TestSingleFileTransferWithError()
        {
            var options = new Options
            {
                ThrowErrorOnFailure = false,
                RenameSourceFileBeforeTransfer = true,
                RenameDestinationFileDuringTransfer = true,
                CreateDestinationDirectories = true,
                PreserveLastModified = false,
                OperationLog = true
            };

            Directory.CreateDirectory(_destWorkDir);
            File.Copy(Path.Combine(_workDir, _source.FileName), Path.Combine(_destWorkDir, _source.FileName));

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, _connection, options, new CancellationToken());
            Assert.IsFalse(result.Success);
            Assert.AreEqual(1, result.FailedTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestWithFileMaskWithFileAlreadyInDestination()
        {
            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*File1.txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing
            };

            var options = new Options
            {
                ThrowErrorOnFailure = false,
                RenameSourceFileBeforeTransfer = true,
                RenameDestinationFileDuringTransfer = true,
                CreateDestinationDirectories = true,
                PreserveLastModified = false,
                OperationLog = true
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);

            source.FileName = "*.txt";
            result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, options, new CancellationToken());
            Assert.IsFalse(result.Success);
            Assert.AreEqual(1, result.FailedTransferCount);
            Assert.AreEqual(2, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestDownloadWithOverwrite()
        {
            var destination = new Destination
            {
                Directory = Path.Combine(_workDir, "destination"),
                Action = DestinationAction.Overwrite,
            };

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);

            Assert.IsTrue(File.Exists(Path.Combine(destination.Directory, _source.FileName)));
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithRenameSourceEnabledRenameDestinationDisabled()
        {
            var destination = new Destination
            {
                Directory = Path.Combine(_workDir, "destination"),
                Action = DestinationAction.Overwrite,
            };

            var options = new Options
            {
                ThrowErrorOnFailure = true,
                RenameSourceFileBeforeTransfer = true,
                RenameDestinationFileDuringTransfer = false,
                CreateDestinationDirectories = true,
                PreserveLastModified = false,
                OperationLog = true
            };

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = destination, Info = _info }, _connection, options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);

            Assert.IsTrue(File.Exists(Path.Combine(destination.Directory, _source.FileName)));
        }

        [Test]
        public async Task DownloadFiles_ReplacesWindowsInvalidCharactersInDestinationFileName()
        {
            const string sourceFileName = "sample:report.txt";
            const string expectedFileName = "sample_report.txt";
            const string fileContents = "test content";

            using (var client = new SftpClient(_connection.Address, _connection.Port, _connection.UserName, _connection.Password))
            {
                client.Connect();
                await client.ChangeDirectoryAsync(_source.Directory);
                using (var content = new MemoryStream(Encoding.UTF8.GetBytes(fileContents)))
                    client.UploadFile(content, sourceFileName, true);
                client.Disconnect();
            }

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = sourceFileName,
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing
            };
            var destination = new Destination
            {
                Directory = _destWorkDir,
                Action = DestinationAction.Error,
                FileName = $"sub/{sourceFileName}"
            };
            Directory.CreateDirectory(Path.Combine(destination.Directory, "sub"));
            var options = new Options
            {
                ThrowErrorOnFailure = true,
                RenameSourceFileBeforeTransfer = true,
                RenameDestinationFileDuringTransfer = true,
                CreateDestinationDirectories = true,
                OperationLog = true,
                ReplaceInvalidCharsInDownloadFileName = true,
                InvalidCharReplacement = "_"
            };

            var result = await SFTP.DownloadFiles(
                new Input { Source = source, Destination = destination, Info = _info },
                _connection,
                options,
                CancellationToken.None);

            var expectedPath = Path.Combine(destination.Directory, "sub", expectedFileName);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
            Assert.AreEqual(expectedPath, result.TransferredDestinationFilePaths.Single());
            Assert.AreEqual(fileContents, await File.ReadAllTextAsync(expectedPath));
            Assert.IsTrue(Lib.Helpers.SourceFileExists($"{_source.Directory}/{sourceFileName}"));
        }

        [Test]
        public async Task DownloadFiles_NoSourceFilesAndIgnoreShouldNotThrowException()
        {
            var options = new Options
            {
                ThrowErrorOnFailure = true,
                RenameSourceFileBeforeTransfer = true,
                RenameDestinationFileDuringTransfer = true,
                CreateDestinationDirectories = true,
                PreserveLastModified = true,
                OperationLog = true
            };

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*.csv",
                Action = SourceAction.Ignore,
                Operation = SourceOperation.Delete
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, options, new CancellationToken());
            Assert.IsTrue(result.ActionSkipped);
            Assert.IsFalse(result.UserResultMessage.Contains("1 files transferred"));
            Assert.IsTrue(result.UserResultMessage.Contains("No files transferred"));
        }

        [Test]
        public async Task DownloadFiles_NoSourceFilesWithOtherEncodingAndIgnoreShouldNotThrowException()
        {
            var options = new Options
            {
                ThrowErrorOnFailure = true,
                CreateDestinationDirectories = true,
                OperationLog = true
            };

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*.csv",
                Action = SourceAction.Ignore,
                Operation = SourceOperation.Nothing
            };

            var destination = new Destination
            {
                Directory = _destination.Directory,
                Action = _destination.Action,
                FileNameEncoding = FileEncoding.Other,
                FileNameEncodingInString = "iso-8859-1"
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, options, new CancellationToken());
            Assert.IsTrue(result.ActionSkipped);
            Assert.IsTrue(result.UserResultMessage.Contains("No files transferred"));
        }

        [Test]
        public async Task DownloadFiles_InvalidEncodingNameShouldThrowClearError()
        {
            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*.csv",
                Action = SourceAction.Ignore,
                Operation = SourceOperation.Nothing
            };

            var destination = new Destination
            {
                Directory = _destination.Directory,
                Action = _destination.Action,
                FileNameEncoding = FileEncoding.Other,
                FileNameEncodingInString = "iso-invalid-encoding"
            };

            var ex = await Assert.CatchAsync<Exception>(async () => await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, new CancellationToken()));
            Assert.IsTrue(ex.Message.Contains("Unknown encoding: 'iso-invalid-encoding'"), ex.Message);
        }

        [Test]
        public async Task DownloadFiles_NoSourceFilesAndInfoShouldNotThrowException()
        {
            var options = new Options
            {
                ThrowErrorOnFailure = true,
                RenameSourceFileBeforeTransfer = true,
                RenameDestinationFileDuringTransfer = true,
                CreateDestinationDirectories = true,
                PreserveLastModified = true,
                OperationLog = true
            };

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*.csv",
                Action = SourceAction.Info,
                Operation = SourceOperation.Delete
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, options, new CancellationToken());
            Assert.IsTrue(result.ActionSkipped);
            Assert.IsFalse(result.UserResultMessage.Contains("1 files transferred"));
            Assert.IsTrue(result.UserResultMessage.Contains("No files transferred"));
        }

        [Test]
        public async Task DownloadFiles_TestNoSourceShouldNotCreateOperationsLogWhenSourceActionIsIgnore()
        {
            Directory.CreateDirectory(_destWorkDir);

            var source = new Source
            {
                Directory = "/upload/",
                FileName = _source.FileName,
                Action = SourceAction.Ignore,
                Operation = SourceOperation.Nothing,
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(0, result.OperationsLog.Count);
        }

        [Test]
        public async Task DownloadFiles_TestWithFilePaths()
        {
            var filePaths = Lib.Helpers.UploadTestFiles(_source.Directory, 3);

            var source = new Source
            {
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                FilePaths = filePaths
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.AreEqual(3, result.SuccessfulTransferCount);
            Assert.IsTrue(result.Success);
            Assert.AreNotEqual(filePaths[0], result.TransferredFileNames.ToList()[0]);
            Assert.AreEqual(Path.GetFileName(filePaths[0]), result.TransferredFileNames.ToList()[0]);
        }

        [TestCase("/upload/", "%SourceRelativeDirectory%")]
        [TestCase("./upload/", "%SourceRelativeDirectory%")]
        [TestCase("/upload/.", "%SourceRelativeDirectory%")]
        [TestCase("/upload/", "%sourcerelativedirectory%")]
        public async Task DownloadFiles_TestWithFilePathsPreservesSourceRelativeDirectory(string sourceDirectory, string macro)
        {
            Lib.Helpers.UploadTestFilesMultiDir(new Dictionary<string, List<string>>
            {
                { "/upload/", new List<string> { "root.txt" } },
                { "/upload/sub1/", new List<string> { "file1.txt" } },
                { "/upload/sub1/sub2/", new List<string> { "file2.txt" } }
            });

            var source = new Source
            {
                Directory = sourceDirectory,
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                FilePaths = new[] { "/upload/root.txt", "/upload/sub1/file1.txt", "/upload/sub1/sub2/file2.txt" }
            };
            var destination = new Destination
            {
                Directory = Path.Combine(_destWorkDir, macro),
                Action = DestinationAction.Error
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, CancellationToken.None);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(3, result.SuccessfulTransferCount);
            CollectionAssert.AreEquivalent(new[]
            {
                Path.Combine(_destWorkDir, "root.txt"),
                Path.Combine(_destWorkDir, "sub1", "file1.txt"),
                Path.Combine(_destWorkDir, "sub1", "sub2", "file2.txt")
            }, result.TransferredDestinationFilePaths);
            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "sub1", "sub2", "file2.txt")));
        }

        [Test]
        public async Task DownloadFiles_TestWithEmptyFilePathsAndMissingSourceDirectoryReturnsFailureWhenPreservingDirectory()
        {
            var source = new Source
            {
                Directory = "/upload/missing",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                FilePaths = Array.Empty<string>()
            };
            var destination = new Destination
            {
                Directory = Path.Combine(_destWorkDir, "%SourceRelativeDirectory%"),
                Action = DestinationAction.Error
            };
            _options.ThrowErrorOnFailure = false;

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, CancellationToken.None);

            Assert.IsFalse(result.Success);
            StringAssert.Contains("Directory '/upload/missing' doesn't exists.", result.UserResultMessage);
        }

        [Test]
        public async Task DownloadFiles_TestWithFilePathsPreservesDollarSequencesInDirectoryNames()
        {
            Lib.Helpers.UploadTestFilesMultiDir(new Dictionary<string, List<string>>
            {
                { "/upload/$&/", new List<string> { "file.txt" } }
            });

            var source = new Source
            {
                Directory = "/upload/",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                FilePaths = new[] { "/upload/$&/file.txt" }
            };
            var destination = new Destination
            {
                Directory = Path.Combine(_destWorkDir, "%SourceRelativeDirectory%"),
                Action = DestinationAction.Error
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, CancellationToken.None);

            Assert.IsTrue(result.Success);
            CollectionAssert.AreEqual(
                new[] { Path.Combine(_destWorkDir, "$&", "file.txt") },
                result.TransferredDestinationFilePaths);
        }

        [Test]
        public async Task DownloadFiles_TestWithFilePathsPreservesDirectoryWithoutSourceDirectory()
        {
            Lib.Helpers.UploadTestFilesMultiDir(new Dictionary<string, List<string>>
            {
                { "/upload/", new List<string> { "root.txt" } },
                { "/upload/sub1/", new List<string> { "file1.txt" } }
            });

            var source = new Source
            {
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                FilePaths = new[] { "/upload/root.txt", "/upload/sub1/file1.txt" }
            };
            var destination = new Destination
            {
                Directory = Path.Combine(_destWorkDir, "%SourceRelativeDirectory%"),
                Action = DestinationAction.Error
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, CancellationToken.None);

            Assert.IsTrue(result.Success);
            CollectionAssert.AreEquivalent(new[]
            {
                Path.Combine(_destWorkDir, "upload", "root.txt"),
                Path.Combine(_destWorkDir, "upload", "sub1", "file1.txt")
            }, result.TransferredDestinationFilePaths);
        }

        [Test]
        public async Task DownloadFiles_TestWithFilePathsEvenIfSourceFileIsAssigned()
        {
            var filePaths = Lib.Helpers.UploadTestFiles(_source.Directory, 3);

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = _source.FileName,
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                FilePaths = filePaths
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.AreEqual(3, result.SuccessfulTransferCount);
            Assert.IsTrue(result.Success);
        }

        [Test]
        public async Task DownloadFiles_TestWithEmptyFilePathsShouldNotThrow()
        {
            var filePaths = Array.Empty<string>();

            var source = new Source
            {
                Directory = "/",
                FileName = string.Empty,
                Action = SourceAction.Info,
                Operation = SourceOperation.Nothing,
                FilePaths = filePaths
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.AreEqual(0, result.SuccessfulTransferCount);
            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.ActionSkipped);
        }

        [Test]
        public async Task DownloadFiles_TestWithFileNotFoundInFilePaths()
        {
            var filePaths = new string[] { "/upload/fileThatdontexists.txt" };

            var source = new Source
            {
                Directory = "/",
                FileName = string.Empty,
                Action = SourceAction.Info,
                Operation = SourceOperation.Nothing,
                FilePaths = filePaths
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.AreEqual(0, result.SuccessfulTransferCount);
            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.ActionSkipped);
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithSpecialCharactersInFileNames()
        {
            // upload test files
            var files = new List<string> { "this is a test file.txt", "This_is(a test file).txt", "this is  { a test} file.txt" };
            Lib.Helpers.UploadTestFiles(_source.Directory, 0, null, files);

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "this is a test file.txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);

            source = new Source
            {
                Directory = _source.Directory,
                FileName = "This_is(a test file).txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
            };

            result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);

            source = new Source
            {
                Directory = _source.Directory,
                FileName = "this is  { a test} file.txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
            };

            result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFile_TestTimeoutWithValue0()
        {
            Lib.Helpers.UploadLargeTestFiles(_source.Directory, 10);

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = "*",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing
            };
            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, default);
            Assert.IsTrue(result.Success);
        }

        [Test]
        public async Task DownloadFiles_TestWithIncludeSubdirectories()
        {
            Lib.Helpers.UploadTestFiles("/upload/other", 1, null, new List<string> { "test1.txt" });
            Lib.Helpers.UploadTestFiles("/upload/test", 1, null, new List<string> { "test2.txt" });
            Lib.Helpers.UploadTestFiles("/upload/Upload", 1, null, new List<string> { "test3.txt" });
            Lib.Helpers.UploadTestFiles("/upload/Upload/another", 1, null, new List<string> { "test4.txt" });

            var source = new Source
            {
                Directory = "/upload",
                FileName = "*",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                IncludeSubdirectories = true
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = _destination, Info = _info }, _connection, _options, new CancellationToken());
            Assert.IsTrue(result.Success);
            Assert.AreEqual(4, result.SuccessfulTransferCount);
        }

        [Test]
        public async Task DownloadFiles_TestTransferWithWindowsInvalidCharactersInFileName()
        {
            var safeTempFileName = "backup_temp_file.conf";
            var sourceFileName = "backup_2024-01-22_10:30:45.conf";
            var destinationFileName = "backup_2024-01-22_103045.conf";

            // Upload test file with safe name first
            var files = new List<string> { safeTempFileName };
            Lib.Helpers.UploadTestFiles(_source.Directory, 0, null, files);

            Lib.Helpers.RenameFileOnSftpServer(_source.Directory, safeTempFileName, sourceFileName);

            var source = new Source
            {
                Directory = _source.Directory,
                FileName = sourceFileName,
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing
            };

            var destination = new Destination
            {
                Directory = _destination.Directory,
                FileName = destinationFileName,
                FileNameEncoding = FileEncoding.UTF8,
                Action = DestinationAction.Overwrite
            };

            var options = new Options
            {
                ThrowErrorOnFailure = true,
                RenameSourceFileBeforeTransfer = false,
                RenameDestinationFileDuringTransfer = false,
                CreateDestinationDirectories = true,
                PreserveLastModified = false,
                OperationLog = true
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, options, new CancellationToken());

            Assert.IsTrue(result.Success, "Should handle Windows-invalid characters in source filename");
            Assert.AreEqual(1, result.SuccessfulTransferCount);
            Assert.IsTrue(File.Exists(Path.Combine(destination.Directory, destinationFileName)),
                "Destination file should exist with Windows-safe filename");
        }

        [Test]
        public async Task DownloadFiles_TestWorkdirIsClearedAfterTransfer()
        {
            var workDir = Path.Combine(_workDir, "workdir");
            Directory.CreateDirectory(workDir);
            _info.WorkDir = workDir;

            var result = await SFTP.DownloadFiles(new Input { Source = _source, Destination = _destination, Info = _info }, _connection, _options, CancellationToken.None);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.SuccessfulTransferCount);
            Assert.IsFalse(Directory.EnumerateFileSystemEntries(workDir).Any());

        }

        [Test]
        public async Task DownloadFiles_TestPreserveDirectoryStructureWithMacro()
        {
            Lib.Helpers.UploadTestFilesMultiDir(new Dictionary<string, List<string>>
            {
                { "/upload/",                  new List<string> { "root.txt" } },
                { "/upload/sub1/",             new List<string> { "file1.txt" } },
                { "/upload/sub1/sub2/",        new List<string> { "file2.txt" } },
                { "/upload/sub1/sub2/sub3/",   new List<string> { "file3.txt" } },
            });

            var source = new Source
            {
                Directory = "/upload/",
                FileName = "*.txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                IncludeSubdirectories = true
            };

            var destination = new Destination
            {
                Directory = Path.Combine(_destWorkDir, "%SourceRelativeDirectory%"),
                Action = DestinationAction.Error,
                FileNameEncoding = FileEncoding.UTF8,
                EnableBomForFileName = true
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, new CancellationToken());

            Assert.IsTrue(result.Success, "Transfer should succeed");
            Assert.AreEqual(4, result.SuccessfulTransferCount, "Should transfer 4 files");

            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "root.txt")));
            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "sub1", "file1.txt")));
            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "sub1", "sub2", "file2.txt")));
            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "sub1", "sub2", "sub3", "file3.txt")));

            Assert.IsTrue(Directory.Exists(Path.Combine(_destWorkDir, "sub1")));
            Assert.IsTrue(Directory.Exists(Path.Combine(_destWorkDir, "sub1", "sub2")));
            Assert.IsTrue(Directory.Exists(Path.Combine(_destWorkDir, "sub1", "sub2", "sub3")));
        }

        [Test]
        public async Task DownloadFiles_TestRecursiveWithoutMacro()
        {
            Lib.Helpers.UploadTestFilesMultiDir(new Dictionary<string, List<string>>
            {
                { "/upload/",                  new List<string> { "root.txt" } },
                { "/upload/sub1/",             new List<string> { "file1.txt" } },
                { "/upload/sub1/sub2/",        new List<string> { "file2.txt" } },
            });

            var source = new Source
            {
                Directory = "/upload/",
                FileName = "*.txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                IncludeSubdirectories = true
            };

            var destination = new Destination
            {
                Directory = _destWorkDir,
                Action = DestinationAction.Error,
                FileNameEncoding = FileEncoding.UTF8,
                EnableBomForFileName = true
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, new CancellationToken());

            Assert.IsTrue(result.Success);
            Assert.AreEqual(3, result.SuccessfulTransferCount);
            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "root.txt")));
            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "file1.txt")));
            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "file2.txt")));

            Assert.IsFalse(Directory.Exists(Path.Combine(_destWorkDir, "sub1")));
            Assert.IsFalse(Directory.Exists(Path.Combine(_destWorkDir, "sub1", "sub2")));
        }

        [Test]
        public async Task DownloadFiles_TestWithoutIncludeSubdirectories_OnlyRootFiles()
        {

            Lib.Helpers.UploadTestFilesMultiDir(new Dictionary<string, List<string>>
            {
                { "/upload/",           new List<string> { "root1.txt", "root2.txt" } },
                { "/upload/sub1/",      new List<string> { "file1.txt" } },
                { "/upload/sub1/sub2/", new List<string> { "file2.txt" } }
            });

            var source = new Source
            {
                Directory = "/upload/",
                FileName = "*.txt",
                Action = SourceAction.Error,
                Operation = SourceOperation.Nothing,
                IncludeSubdirectories = false
            };

            var destination = new Destination
            {
                Directory = _destWorkDir,
                Action = DestinationAction.Error,
                FileNameEncoding = FileEncoding.UTF8,
                EnableBomForFileName = true
            };

            var result = await SFTP.DownloadFiles(new Input { Source = source, Destination = destination, Info = _info }, _connection, _options, new CancellationToken());

            Assert.IsTrue(result.Success, "Transfer should succeed");
            Assert.AreEqual(2, result.SuccessfulTransferCount, "Should transfer ONLY 2 files from root directory");

            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "root1.txt")),
                "root1.txt should be downloaded");
            Assert.IsTrue(File.Exists(Path.Combine(_destWorkDir, "root2.txt")),
                "root2.txt should be downloaded");

            Assert.IsFalse(File.Exists(Path.Combine(_destWorkDir, "file1.txt")),
                "file1.txt from subdirectory should NOT be downloaded");
            Assert.IsFalse(File.Exists(Path.Combine(_destWorkDir, "file2.txt")),
                "file2.txt from subdirectory should NOT be downloaded");

            Assert.IsFalse(Directory.Exists(Path.Combine(_destWorkDir, "sub1")),
                "sub1 directory should NOT be created");
        }
    }
}
