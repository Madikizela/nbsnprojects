using backend.Services.Interfaces;

namespace backend.Services
{
    /// <summary>
    /// Mock virus scanning service — DEVELOPMENT ONLY.
    /// In production: replace with a real AV integration (ClamAV, Defender, etc.).
    /// This service checks magic bytes for executable signatures and blocks
    /// obviously dangerous files; it does NOT scan for actual malware.
    /// </summary>
    public class MockVirusScanningService : IVirusScanningService
    {
        private readonly ILogger<MockVirusScanningService> _logger;
        private readonly Random _random = new();

        // Simulated malicious file patterns for testing
        private readonly string[] _maliciousPatterns = {
            "EICAR-STANDARD-ANTIVIRUS-TEST-FILE",
            "X5O!P%@AP[4\\PZX54(P^)7CC)7}$EICAR",
            "malware.exe",
            "virus.bat",
            "trojan.scr"
        };

        public MockVirusScanningService(ILogger<MockVirusScanningService> logger)
        {
            _logger = logger;
        }

        public async Task<VirusScanResult> ScanFileAsync(string filePath)
        {
            var startTime = DateTime.UtcNow;
            
            try
            {
                _logger.LogInformation("Starting mock virus scan for file: {FilePath}", filePath);

                if (filePath == null || filePath.Contains(".."))
                {
                    throw new ArgumentException("Invalid file path");
                }

                // Simulate scanning delay
                await Task.Delay(_random.Next(100, 500));

                if (!File.Exists(filePath))
                {
                    return new VirusScanResult
                    {
                        IsClean = false,
                        ScanCompleted = false,
                        ErrorMessage = "File not found",
                        ScanDuration = DateTime.UtcNow - startTime,
                        ScanTimestamp = DateTime.UtcNow,
                        ScannerVersion = "MockScanner v1.0"
                    };
                }

                var fileName = Path.GetFileName(filePath);
                var fileContent = await File.ReadAllBytesAsync(filePath);
                
                return await ScanContentAsync(fileContent, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during mock virus scan for file: {FilePath}", filePath);
                
                return new VirusScanResult
                {
                    IsClean = false,
                    ScanCompleted = false,
                    ErrorMessage = $"Scan error: {ex.Message}",
                    ScanDuration = DateTime.UtcNow - startTime,
                    ScanTimestamp = DateTime.UtcNow,
                    ScannerVersion = "MockScanner v1.0"
                };
            }
        }

        public async Task<VirusScanResult> ScanContentAsync(byte[] fileContent, string fileName)
        {
            var startTime = DateTime.UtcNow;
            
            try
            {
                _logger.LogInformation("Starting mock virus scan for content: {FileName} ({Size} bytes)", 
                    fileName, fileContent.Length);

                // Simulate scanning delay based on file size
                var scanDelay = Math.Min(fileContent.Length / 1000, 2000); // Max 2 seconds
                await Task.Delay(scanDelay);

                // Block files with executable magic bytes regardless of extension
                var isInfected = false;
                string? threatName = null;

                // MZ (Windows PE), ELF (Linux), Mach-O, shell scripts
                var dangerousHeaders = new byte[][]
                {
                    new byte[] { 0x4D, 0x5A },              // MZ — Windows PE
                    new byte[] { 0x7F, 0x45, 0x4C, 0x46 }, // ELF — Linux binary
                    new byte[] { 0xCA, 0xFE, 0xBA, 0xBE }, // Mach-O
                    new byte[] { 0x23, 0x21 },              // #! — shebang/script
                };
                foreach (var header in dangerousHeaders)
                {
                    if (fileContent.Length >= header.Length &&
                        fileContent.Take(header.Length).SequenceEqual(header))
                    {
                        isInfected = true;
                        threatName = "Blocked.ExecutableMagicBytes";
                        break;
                    }
                }

                // Also check simulated malicious filename patterns
                if (!isInfected)
                {
                foreach (var pattern in _maliciousPatterns)
                {
                    if (fileName.ToLower().Contains(pattern.ToLower()))
                    {
                        isInfected = true;
                        threatName = $"Blocked.SuspiciousFilename.{pattern.Replace(".", "_")}";
                        break;
                    }
                }
                }

                // Remove random false positives — unreliable in production
                var result = new VirusScanResult
                {
                    IsClean = !isInfected,
                    ScanCompleted = true,
                    ThreatName = threatName,
                    ScanDuration = DateTime.UtcNow - startTime,
                    ScanTimestamp = DateTime.UtcNow,
                    ScannerVersion = "MockScanner v1.0",
                    AdditionalInfo = new Dictionary<string, object>
                    {
                        { "FileSize", fileContent.Length },
                        { "FileName", fileName },
                        { "ScanEngine", "Mock" },
                        { "PatternsChecked", _maliciousPatterns.Length }
                    }
                };

                if (isInfected)
                {
                    _logger.LogWarning("Mock virus scan detected threat: {ThreatName} in file: {FileName}", 
                        threatName, fileName);
                }
                else
                {
                    _logger.LogInformation("Mock virus scan completed - file clean: {FileName}", fileName);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during mock virus scan for content: {FileName}", fileName);
                
                return new VirusScanResult
                {
                    IsClean = false,
                    ScanCompleted = false,
                    ErrorMessage = $"Scan error: {ex.Message}",
                    ScanDuration = DateTime.UtcNow - startTime,
                    ScanTimestamp = DateTime.UtcNow,
                    ScannerVersion = "MockScanner v1.0"
                };
            }
        }

        public async Task<bool> IsServiceAvailableAsync()
        {
            // Simulate service check delay
            await Task.Delay(50);
            
            // Mock service is always available
            _logger.LogInformation("Mock virus scanning service is available");
            return true;
        }

        public async Task<VirusDefinitionInfo> GetVirusDefinitionInfoAsync()
        {
            // Simulate service check delay
            await Task.Delay(100);
            
            var info = new VirusDefinitionInfo
            {
                Version = "MockDefs-2024.01.01",
                LastUpdated = DateTime.UtcNow.AddDays(-_random.Next(0, 7)), // Random within last week
                DefinitionCount = 1000000 + _random.Next(0, 100000), // Simulate growing definition count
                Source = "Mock Virus Definition Provider"
            };

            _logger.LogInformation("Mock virus definitions: Version {Version}, Last Updated: {LastUpdated}", 
                info.Version, info.LastUpdated);
            
            return info;
        }

        public async Task<bool> UpdateVirusDefinitionsAsync()
        {
            _logger.LogInformation("Starting mock virus definition update");
            
            // Simulate update process
            await Task.Delay(_random.Next(1000, 3000));
            
            // Simulate 95% success rate
            var success = _random.Next(1, 101) <= 95;
            
            if (success)
            {
                _logger.LogInformation("Mock virus definition update completed successfully");
            }
            else
            {
                _logger.LogWarning("Mock virus definition update failed");
            }
            
            return success;
        }
    }

    /// <summary>
    /// Configuration options for virus scanning service
    /// </summary>
    public class VirusScanningOptions
    {
        public bool EnableScanning { get; set; } = true;
        public bool QuarantineInfectedFiles { get; set; } = true;
        public int ScanTimeoutSeconds { get; set; } = 30;
        public string QuarantineDirectory { get; set; } = "quarantine";
        public bool AutoUpdateDefinitions { get; set; } = true;
        public int MaxFileSizeForScanMB { get; set; } = 100;
        public string[] ExcludedExtensions { get; set; } = Array.Empty<string>();
        public bool LogScanResults { get; set; } = true;
    }
}