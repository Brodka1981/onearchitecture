using Aruba.Business.ReadModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers
{
    public class SharedObjectStorageInterface
    {
        private readonly string _baseUrlApi;
        private readonly string _token;
        private readonly string _tenantName;
        private readonly string _clientId;
        private readonly string _appName;

        private const int ChunkSize = 15 * 1024 * 1024; // 15 MB in byte
        private const long MaxPartSize = 15 * 1024 * 1024; // 15 MB
        private const long MinPartSize = 5 * 1024 * 1024; // 5 MB in DEV/TEST/PROD
        public SharedObjectStorageInterface(string baseUrlApi, string token, string tenantName)
        {
            _baseUrlApi = baseUrlApi;
            _token = token;
            _tenantName = tenantName;
        }
        public SharedObjectStorageInterface(string baseUrlApi, string token, string tenantName, string clientId, string appName)
        {
            _baseUrlApi = baseUrlApi;
            _token = token;
            _tenantName = tenantName;
            _clientId = clientId;
            _appName = appName;
        }

        #region public methods
        /// <summary>
        /// Invia una richiesta POST al servizio Shared Object Storage.
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="fileNameToInsert"></param>
        /// <param name="attachment"></param>
        /// <returns></returns>
        /// <exception cref="HttpRequestException"></exception>
        public StorageObjectResponse PostStorageObject(Guid requestId, string fileNameToInsert, RequestChangeDataNoAuthAttachmentInternal attachment)
        {
            // Calcolo del checksum SHA256
            string checksumSha256;
            using (var sha256 = SHA256.Create())
            {
                var hash = sha256.ComputeHash(attachment.SecureContent.GetClearValue());
                checksumSha256 = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }

            // Creazione dei metadati
            var objectMetadata = new ObjectMetadata
            {
                completeFileName = fileNameToInsert,
                checksumSha256 = checksumSha256,
                contextCode = $"OneArch-{Guid.NewGuid()}",
                encryptionMode = "default",
                timeToLiveMode = "default",
                accessList = new List<AccessList>
                {
                    new AccessList
                    {
                         tenantId = null,
                         applicationId =_clientId,
                         accessType = "owner"
                    }
                }
            };

            var customMetadata = new List<CustomMetadata>
            {
                new CustomMetadata { metaKey = "RCD_IDPratica", metaValue = requestId.ToString(), dataType = "string" },
                new CustomMetadata { metaKey = "Server_AppName", metaValue = "OneArchitecture", dataType = "string" },
                new CustomMetadata { metaKey = "Client_AppName", metaValue = _appName ?? _clientId, dataType = "string" }
            };

            var fileData = attachment.SecureContent.GetClearValue();
            var fileSize = attachment.Size;

            if (fileSize <= MaxPartSize)
            {
                // File piccolo: invio diretto come in Test2
                var storageRequest = new StorageObjectRequest
                {
                    file = new SecureBinary { SecureData = fileData },
                    objectMetadata = objectMetadata,
                    customMetadata = customMetadata
                };
                storageRequest.objectMetadata.totalParts = 1;
                storageRequest.objectMetadata.partNumber = 1;

                return SendPostStorageObject(storageRequest);
            }
            else
            {
                // File grande: suddivisione in parti
                var parts = SplitFileInMemory(fileData, fileSize);
                objectMetadata.totalParts = parts.Count;
                StorageObjectResponse storageResponse = null;

                for (int i = 0; i < parts.Count; i++)
                {
                    var part = parts[i];
                    var storageRequest = new StorageObjectRequest
                    {
                        file = new SecureBinary { SecureData = part.Data },
                        objectMetadata = new ObjectMetadata
                        {
                            totalParts = objectMetadata.totalParts,
                            partNumber = part.PartNumber,
                            completeFileName = objectMetadata.completeFileName,
                            checksumSha256 = objectMetadata.checksumSha256,
                            encryptionMode = objectMetadata.encryptionMode,
                            contextCode = objectMetadata.contextCode,
                            timeToLiveMode = objectMetadata.timeToLiveMode,
                            accessList = objectMetadata.accessList
                        },
                        customMetadata = i == parts.Count - 1 ? customMetadata : null
                    };

                    const int maxRetries = 3;
                    int attempt = 0;
                    bool success = false;

                    while (attempt < maxRetries && !success)
                    {
                        try
                        {
                            storageResponse = SendPostStorageObject(storageRequest);
                            success = true;
                        }
                        catch (HttpRequestException ex)
                        {
                            attempt++;
                            if (ex.Message.Contains("400") || attempt >= maxRetries)
                                throw new HttpRequestException($"Failed to upload part {part.PartNumber} after {maxRetries} attempts: {ex.Message}", ex);
                            Task.Delay(1000).Wait();
                        }
                    }
                }

                return storageResponse;
            }
        }
        /// <summary>
        /// Metodo per scaricare un file dal servizio di Shared Object Storage.
        /// </summary>
        /// <param name="objectId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public byte[] GetStorageObjectAsync(string objectId)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + _token);
                httpClient.DefaultRequestHeaders.Add("X-Project", _tenantName);

                // Primo download per capire quante parti ci sono
                string firstUrl = _baseUrlApi + "/" + objectId + "/1";

                var firstResponse = httpClient.GetAsync(firstUrl).Result;

                if (!firstResponse.IsSuccessStatusCode)
                    throw new Exception($"Errore: {firstResponse.StatusCode}, msg: {firstResponse.Content.ReadAsStringAsync().Result}");

                // Leggo X-TotalParts dall’header
                IEnumerable<string> totalPartsHeader;
                int totalParts = 1; // default = una sola parte
                if (firstResponse.Headers.TryGetValues("X-TotalParts", out totalPartsHeader))
                {
                    int.TryParse(totalPartsHeader.FirstOrDefault(), out totalParts);
                }

                // Se c’è solo una parte, restituisco subito il binario
                if (totalParts == 1)
                {
                    return firstResponse.Content.ReadAsByteArrayAsync().Result;

                }

                // Altrimenti ricompongo tutte le parti
                using (var outputStream = new MemoryStream())
                {
                    for (int part = 1; part <= totalParts; part++)
                    {
                        string url = _baseUrlApi + "/" + objectId + "/" + part;

                        var response = httpClient.GetAsync(url).Result;

                        if (!response.IsSuccessStatusCode)
                            throw new Exception($"Errore nel chunk {part}: {response.StatusCode}");

                        byte[] chunkData = response.Content.ReadAsByteArrayAsync().Result;
                        outputStream.Write(chunkData, 0, chunkData.Length);
                    }

                    return outputStream.ToArray();

                }
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Invia una richiesta POST al servizio Shared Object Storage.
        /// </summary>
        private StorageObjectResponse SendPostStorageObject(StorageObjectRequest request)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var httpRequest = new HttpRequestMessage(HttpMethod.Post, _baseUrlApi);
                    httpRequest.Headers.Add("X-Project", _tenantName);
                    httpRequest.Headers.Add("Authorization", "Bearer " + _token);

                    var content = new MultipartFormDataContent();
                    content.Add(new ByteArrayContent(request.file.GetClearValue()), "file", request.objectMetadata.completeFileName);
                    content.Add(new StringContent(JsonConvert.SerializeObject(request.objectMetadata, new JsonSerializerSettings
                    {
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    }), Encoding.UTF8, "application/json"), "objectMetadata");

                    if (request.customMetadata != null && request.customMetadata.Any())
                    {
                        content.Add(new StringContent(JsonConvert.SerializeObject(request.customMetadata, new JsonSerializerSettings
                        {
                            ContractResolver = new CamelCasePropertyNamesContractResolver()
                        }), Encoding.UTF8, "application/json"), "customMetadata");
                    }

                    httpRequest.Content = content;

                    var response = client.SendAsync(httpRequest).Result;
                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = response.Content.ReadAsStringAsync().Result;
                        Console.WriteLine($"Errore API: {errorContent}"); // Logga il contenuto dell'errore
                        throw new HttpRequestException($"Request failed with status {response.StatusCode}: {errorContent}");
                    }

                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<StorageObjectResponse>(responseContent, new JsonSerializerSettings
                    {
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    });
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Errore nella richiesta HTTP: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errore generico: {ex.Message}");
                throw;
            }
        }
        public bool RequestChangeDataNoAuth_DeleteAttachmentFileInSharedObjectStorage(string idSharedObject)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + _token);
                httpClient.DefaultRequestHeaders.Add("X-Project", _tenantName);

                // Primo download per capire quante parti ci sono
                string deleteUrl = _baseUrlApi + "/" + idSharedObject;

                var deleteResponse = httpClient.DeleteAsync(deleteUrl).Result;

                if (!deleteResponse.IsSuccessStatusCode)
                    throw new Exception($"Errore: {deleteResponse.StatusCode}, msg: {deleteResponse.Content.ReadAsStringAsync().Result}");

                return deleteResponse.IsSuccessStatusCode;

            }
        }


        /// <summary>
        /// Suddivide un file in memoria in parti conformi alle specifiche dell'API.
        /// </summary>
        private List<FilePart> SplitFileInMemory(byte[] fileData, long fileSize)
        {
            if (fileData == null || fileSize <= 0)
                throw new ArgumentException("File data cannot be null or empty.");

            var parts = new List<FilePart>();
            long optimalPartSize = MinPartSize;
            int totalParts = (int)Math.Ceiling((double)fileSize / MaxPartSize);

            if (fileSize > MaxPartSize)
            {
                optimalPartSize = Math.Max(MinPartSize, (long)Math.Ceiling((double)fileSize / Math.Ceiling((double)fileSize / MinPartSize)));
                if (optimalPartSize > MaxPartSize)
                    throw new ArgumentException($"Part size {optimalPartSize} exceeds max allowed {MaxPartSize}.");
                totalParts = (int)Math.Ceiling((double)fileSize / optimalPartSize);
            }

            for (int i = 0; i < totalParts; i++)
            {
                long offset = i * optimalPartSize;
                long remainingBytes = Math.Min(optimalPartSize, fileSize - offset);
                byte[] partData = new byte[remainingBytes];
                Array.Copy(fileData, offset, partData, 0, remainingBytes);
                parts.Add(new FilePart { Data = partData, PartNumber = i + 1 });
            }

            return parts;
        }

        /// <summary>
        /// Divide un file in chunk da 15 MB e li salva in una cartella di output.
        /// </summary>
        /// <param name="inputFilePath">Percorso del file da dividere.</param>
        /// <param name="outputDirectory">Cartella in cui salvare i chunk.</param>
        private void SplitFile(string inputFilePath, string outputDirectory)
        {
            if (!File.Exists(inputFilePath))
                throw new FileNotFoundException("File non trovato.", inputFilePath);

            if (!Directory.Exists(outputDirectory))
                Directory.CreateDirectory(outputDirectory);

            byte[] buffer = new byte[ChunkSize];
            int index = 0;

            using (FileStream fs = new FileStream(inputFilePath, FileMode.Open, FileAccess.Read))
            {
                int bytesRead;
                while ((bytesRead = fs.Read(buffer, 0, ChunkSize)) > 0)
                {
                    string chunkFileName = Path.Combine(outputDirectory,
                        $"{Path.GetFileNameWithoutExtension(inputFilePath)}_part{index}{Path.GetExtension(inputFilePath)}");

                    using (FileStream chunkStream = new FileStream(chunkFileName, FileMode.Create, FileAccess.Write))
                    {
                        chunkStream.Write(buffer, 0, bytesRead);
                    }

                    index++;
                }
            }
        }

        #endregion

    }
}
