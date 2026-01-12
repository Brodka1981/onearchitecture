using Aruba.Business.ReadModel;
using Aruba.Interfaces.Connectivity.Helpers;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aruba.Interfaces.Connectivity.RadiusLog
{
    public class ApiClient
    {
        private static readonly string LogApiUrl = ConfigurationManager.AppSettings["Fiber.Provisioning.RadiusLog.ApiUrl"];

        // UsernamePrefix is used to avoid conflicts between DEV, TEST and PROD environments since they use the same RadiusLog instance
        private static readonly string UsernamePrefix = (ConfigurationManager.AppSettings["Fiber.Provisioning.RadiusLog.UsernamePrefix"] ?? string.Empty).Trim();

        private static readonly string RadiusLogServiceUsername = ConfigurationManager.AppSettings["Fiber.Provisioning.RadiusLog.ServiceUsername"];
        private static readonly string RadiusLogServicePassword = ConfigurationManager.AppSettings["Fiber.Provisioning.RadiusLog.ServicePassword"];

        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        public ApiResult<bool?> CheckServiceStatus(string userName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, LogApiUrl);

            string provisioningCode = UsernamePrefix + userName;
            string serializedBody = $@"
    {{
        ""query"": {{
            ""bool"": {{
                ""filter"": [
                    {{
                        ""match_phrase"": {{
                            ""Acct-Status-Type"": ""START""
                        }}
                    }},
                    {{
                        ""match_phrase"": {{
                            ""Calling-Station-Id"": ""{provisioningCode}""
                        }}
                    }}
                ]
            }}
        }},
        ""size"": 1,
        ""_source"": ""false"",
        ""docvalue_fields"": [
            {{
                ""field"": ""@timestamp"",
                ""format"": ""date_time""
            }}
        ]
    }}";
            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            ApiResult<bool?> result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusLogRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    string responseContent;
                    try
                    {
                        responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    }
                    catch
                    {
                        responseContent = string.Empty;
                    }

                    bool? verificationResult = null;
                    if (isOperationSuccess && !string.IsNullOrWhiteSpace(responseContent))
                    {
                        try
                        {
                            IDictionary<string, JToken> content = JObject.Parse(responseContent);
                            if (content.ContainsKey("hits"))
                            {
                                IDictionary<string, JToken> hitsNode = JObject.Parse(content["hits"].ToString());
                                if (hitsNode.ContainsKey("total"))
                                {
                                    IDictionary<string, JToken> totalNode = JObject.Parse(hitsNode["total"].ToString());

                                    verificationResult = (totalNode.ContainsKey("value") ? (int)totalNode["value"] : 0) > 0;
                                }
                            }
                        }
                        catch
                        {
                            verificationResult = false;
                        }
                    }

                    result = new ApiResult<bool?>
                    {
                        IsSuccess = isOperationSuccess,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = requestContentPayload,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, responseContent),
                        ResponseContent = responseContent,
                        ResultData = verificationResult,
                    };
                }
            }

            return result;
        }

        public ApiResult<FiberServiceRadiusStatusResult> GetServiceStatuses(string userName)
        {
            var endDateUtc = DateTime.UtcNow;
            var startDateUtc = endDateUtc.AddDays(-7);

            string provisioningCode = UsernamePrefix + userName;
            string serializedBody = $@"
    {{
        ""version"": true,
        ""size"": 50,
        ""sort"": [
            {{
                ""@timestamp"": {{
                    ""order"": ""desc"",
                    ""unmapped_type"": ""boolean""
                }}
    }}
        ],
        ""stored_fields"": [
            ""Acct-Authentic""
        ],
        ""script_fields"": {{}},
        ""docvalue_fields"": [
            {{
                ""field"": ""@timestamp"",
                ""format"": ""date_time""
            }}
        ],
        ""_source"": {{
            ""excludes"": [""host"",""log"",""tags"",""agent"",""ecs"",""input""]
        }},
        ""query"": {{
            ""bool"": {{
                ""must"": [],
                ""filter"": [
                    {{
                        ""match_all"": {{}}
                    }},
                    {{
                        ""match_phrase"": {{
                            ""Calling-Station-Id"": ""{provisioningCode}""
                        }}
                    }},
                    {{
                        ""range"": {{
                            ""@timestamp"": {{
                                ""gte"": ""{startDateUtc.ToString("o")}"",
                                ""lte"": ""{endDateUtc.ToString("o")}"",
                                ""format"": ""strict_date_optional_time""
                            }}
                        }}
                    }}
                ],
                ""should"": [],
                ""must_not"": [
                    {{
                        ""match_phrase"": {{
                            ""Acct-Status-Type"": ""interim-update""
                        }}
                    }}
                ]
            }}
        }}
    }}";

            return GetServiceStatusLogs(serializedBody);
        }

        public ApiResult<FiberServiceRadiusStatusResult> GetLastStatusUpdate(string userName)
        {
            string provisioningCode = UsernamePrefix + userName;
            string serializedBody = $@"
    {{
        ""version"": true,
        ""size"": 1,
        ""sort"": [
            {{
                ""@timestamp"": {{
                    ""order"": ""desc"",
                    ""unmapped_type"": ""boolean""
                }}
    }}
        ],
        ""stored_fields"": [
            ""Acct-Authentic""
        ],
        ""script_fields"": {{}},
        ""docvalue_fields"": [
            {{
                ""field"": ""@timestamp"",
                ""format"": ""date_time""
            }}
        ],
        ""_source"": {{
            ""excludes"": [""host"",""log"",""tags"",""agent"",""ecs"",""input""]
        }},
        ""query"": {{
            ""bool"": {{
                ""must"":  [
                    {{
                        ""match_phrase"": {{
                            ""Acct-Status-Type"": ""interim-update""
                        }}
                    }}
                ],
                ""filter"": [
                    {{
                        ""match_all"": {{}}
                    }},
                    {{
                        ""match_phrase"": {{
                            ""Calling-Station-Id"": ""{provisioningCode}""
                        }}
                    }}
                ],
                ""should"": [],
                ""must_not"":[]
            }}
        }}
    }}";

            return GetServiceStatusLogs(serializedBody);
        }

        private ApiResult<FiberServiceRadiusStatusResult> GetServiceStatusLogs(string serializedBody)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, LogApiUrl);

            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            ApiResult<FiberServiceRadiusStatusResult> result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusLogRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    string responseContent;
                    try
                    {
                        responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    }
                    catch
                    {
                        responseContent = string.Empty;
                    }

                    var radiusStatuses = new FiberServiceRadiusStatusResult();

                    if (isOperationSuccess && !string.IsNullOrWhiteSpace(responseContent))
                    {
                        radiusStatuses.RadiusStatuses = new List<FiberServiceRadiusStatus>();

                        try
                        {
                            IDictionary<string, JToken> content = JObject.Parse(responseContent);
                            if (content.ContainsKey("hits"))
                            {
                                IDictionary<string, JToken> rootHitsNode = JObject.Parse(content["hits"].ToString());
                                if ((rootHitsNode.ContainsKey("hits")))
                                {
                                    JArray hitsNodes = JArray.Parse(rootHitsNode["hits"].ToString());
                                    foreach (IDictionary<string, JToken> hitsNode in hitsNodes)
                                    {
                                        if (hitsNode.ContainsKey("_source"))
                                        {
                                            IDictionary<string, JToken> sourceNode = JObject.Parse(hitsNode["_source"].ToString());

                                            radiusStatuses.RadiusStatuses.Add(new FiberServiceRadiusStatus
                                            {
                                                AcctOutputOctets = sourceNode.ContainsKey("Acct-Output-Octets") ? sourceNode["Acct-Output-Octets"].ToString() : null,
                                                AcctStatusType = sourceNode.ContainsKey("Acct-Status-Type") ? sourceNode["Acct-Status-Type"].ToString() : null,
                                                CheckDateUtc = sourceNode.ContainsKey("@timestamp") ? (DateTime?)sourceNode["@timestamp"] : null,
                                                DiscCauseExt = sourceNode.ContainsKey("Cisco-AvPair_disc-cause-ext") ? sourceNode["Cisco-AvPair_disc-cause-ext"].ToString() : null,
                                                DisconnectCause = sourceNode.ContainsKey("Cisco-AvPair_disconnect-cause") ? sourceNode["Cisco-AvPair_disconnect-cause"].ToString() : null,
                                                FramedIpAddress = sourceNode.ContainsKey("Framed-IP-Address") ? sourceNode["Framed-IP-Address"].ToString() : null
                                            });
                                        }
                                    }
                                }
                            }
                        }
                        catch
                        {
                            radiusStatuses.RadiusStatuses = null;
                        }
                    }

                    result = new ApiResult<FiberServiceRadiusStatusResult>
                    {
                        IsSuccess = isOperationSuccess,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = requestContentPayload,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, responseContent),
                        ResponseContent = responseContent,
                        ResultData = radiusStatuses
                    };
                }
            }

            return result;
        }

        private HttpResponseMessage SendRadiusLogRequest(HttpRequestMessage request)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }

            HttpResponseMessage response;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrWhiteSpace(RadiusLogServiceUsername) && !string.IsNullOrWhiteSpace(RadiusLogServicePassword))
                {
                    byte[] byteArray = Encoding.ASCII.GetBytes($"{RadiusLogServiceUsername}:{RadiusLogServicePassword}");
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                }

                try
                {
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_RADIUSLOGREQUESTFAILURE.AddPar(request.Method), ex);
                }
            }

            return response;
        }

        public ApiResult<FiberServiceRadiusEventsResult> GetRadiusEvents(string callingStationId, string cvlan, string svlan, string macAddress, string userPort, List<string> nasIdentifiers, DateTime? startDateUtc, DateTime? endDateUtc, int from, int size)
        {
            string serializedBody = $@"
            {{
                ""version"": true,
                ""from"": ""{from * size}"",
                ""size"": ""{size}"",
                ""sort"": [
                    {{
                        ""@timestamp"": {{
                            ""order"": ""desc"",
                            ""unmapped_type"": ""boolean""
                        }}
            }}
                ],
            ""aggs"": {{
                ""2"": {{
                            ""date_histogram"": {{
                                ""field"": ""@timestamp"",
                    ""calendar_interval"": ""1m"",
                    ""time_zone"": ""Europe/Rome"",
                    ""min_doc_count"": 1
                            }}
                        }}
             }},
                ""stored_fields"": [
                    ""*""
                ],
                ""script_fields"": {{}},
                ""docvalue_fields"": [
                    {{
                        ""field"": ""@timestamp"",
                        ""format"": ""date_time""
                    }}
                ],
                ""_source"": {{
                    ""excludes"": []
                }},
                ""query"": {{
                    ""bool"": {{
                        ""must"": [],
                        ""filter"": [
                            {{
                                ""match_all"": {{}}
                            }}";

            if (!string.IsNullOrEmpty(callingStationId))
            {
                serializedBody += $@",
                {{
                    ""match_phrase"": {{
                    ""Calling-Station-Id"": ""{callingStationId}""
                     }}
                }}
                ";
            }

            if (!string.IsNullOrEmpty(cvlan))
            {
                serializedBody += $@",
                {{
                    ""match_phrase"": {{
                    ""User-Cvid"": ""{cvlan}""
                     }}
                }}
                ";
            }

            if (!string.IsNullOrEmpty(svlan))
            {
                serializedBody += $@",
                {{
                    ""match_phrase"": {{
                    ""User-Svid"": ""{svlan}""
                     }}
                }}
                ";
            }

            if (!string.IsNullOrEmpty(macAddress))
            {
                serializedBody += $@",
                {{
                    ""match_phrase"": {{
                    ""Cisco-AvPair_client-mac-address"": ""{macAddress}""
                     }}
                }}
                ";
            }

            if (!string.IsNullOrEmpty(userPort))
            {
                serializedBody += $@",
                {{
                    ""match_phrase"": {{
                    ""User-Port.keyword"": ""{userPort}""
                     }}
                }}
                ";
            }

            if (nasIdentifiers != null && nasIdentifiers.Any(id => !string.IsNullOrWhiteSpace(id)))
            {
                serializedBody += $@",
                {{
                    ""bool"": {{
                        ""should"": [";

                for (var i = 0; i < nasIdentifiers.Count; ++i)
                {
                    string nasIdentifier = nasIdentifiers[i];
                    if (string.IsNullOrWhiteSpace(nasIdentifier)) continue;

                    if (i > 0)
                    {
                        serializedBody += ",";
                    }

                    serializedBody += $@"
                    {{
                        ""match_phrase"": {{
                            ""NAS-Identifier.keyword"": ""{nasIdentifier}""
                        }}
                    }}";
                }

                serializedBody += $@"
                        ]
                    }}
                }}
                ";
            }

            if (startDateUtc.HasValue && endDateUtc.HasValue)
            {
                serializedBody += $@",
                {{
                    ""range"": {{
                    ""@timestamp"": {{
                        ""gte"": ""{startDateUtc.Value.ToString("o")}"",
                        ""lte"": ""{endDateUtc.Value.ToString("o")}"",
                        ""format"": ""strict_date_optional_time""
                    }}
                    }}
                }}
                ";
            }
            else if (startDateUtc.HasValue && !endDateUtc.HasValue)
            {
                serializedBody += $@",
                {{
                    ""range"": {{
                    ""@timestamp"": {{
                        ""gte"": ""{startDateUtc.Value.ToString("o")}"",
                        ""format"": ""strict_date_optional_time""
                    }}
                    }}
                }}
                ";
            }
            else if (!startDateUtc.HasValue && endDateUtc.HasValue)
            {
                serializedBody += $@",
                {{
                    ""range"": {{
                    ""@timestamp"": {{
                        ""lte"": ""{endDateUtc.Value.ToString("o")}"",
                        ""format"": ""strict_date_optional_time""
                    }}
                    }}
                }}
                ";
            }

            serializedBody += $@" ],
                        ""should"": [],
                        ""must_not"": []
                    }}
                }},
              ""highlight"": {{
                ""pre_tags"": [
                  ""@kibana-highlighted-field@""
                ],
                ""post_tags"": [
                  ""@/kibana-highlighted-field@""
                ],
                ""fields"": {{
                            ""*"": {{ }}
                        }},
                ""fragment_size"": 2147483647
              }}
            }}";

            return GetRadiusEventsResponse(serializedBody);
        }

        private ApiResult<FiberServiceRadiusEventsResult> GetRadiusEventsResponse(string serializedBody)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, LogApiUrl);

            request.Content = new StringContent(serializedBody, Encoding.UTF8, "application/json");

            string requestContentPayload = payloadSerializer.SerializeContent(request.Content);

            ApiResult<FiberServiceRadiusEventsResult> result;
            using (request)
            {
                HttpResponseMessage response = SendRadiusLogRequest(request);
                using (response)
                {
                    bool isOperationSuccess = response.IsSuccessStatusCode;

                    string responseContent;
                    try
                    {
                        responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    }
                    catch
                    {
                        responseContent = string.Empty;
                    }

                    var radiusChecks = new FiberServiceRadiusEventsResult();

                    if (isOperationSuccess && !string.IsNullOrWhiteSpace(responseContent))
                    {
                        radiusChecks.Events = new List<FiberServiceRadiusEvent>();
                        try
                        {
                            IDictionary<string, JToken> content = JObject.Parse(responseContent);
                            if (content.ContainsKey("hits"))
                            {
                                IDictionary<string, JToken> rootHitsNode = JObject.Parse(content["hits"].ToString());
                                if ((rootHitsNode.ContainsKey("hits")))
                                {
                                    JArray hitsNodes = JArray.Parse(rootHitsNode["hits"].ToString());
                                    foreach (IDictionary<string, JToken> hitsNode in hitsNodes)
                                    {
                                        if (hitsNode.ContainsKey("_source"))
                                        {
                                            IDictionary<string, JToken> sourceNode = JObject.Parse(hitsNode["_source"].ToString());

                                            radiusChecks.Events.Add(new FiberServiceRadiusEvent
                                            {
                                                Timestamp = (DateTime)sourceNode["@timestamp"],
                                                AcctStatusType = sourceNode.ContainsKey("Acct-Status-Type") ? sourceNode["Acct-Status-Type"].ToString() : null,
                                                AcctOutputOctets = sourceNode.ContainsKey("Acct-Output-Octets") ? sourceNode["Acct-Output-Octets"].ToString() : null,
                                                CallingStationId = sourceNode.ContainsKey("Calling-Station-Id") ? sourceNode["Calling-Station-Id"].ToString() : null,
                                                CiscoAvPairClientMacAddress = sourceNode.ContainsKey("Cisco-AvPair_client-mac-address") ? sourceNode["Cisco-AvPair_client-mac-address"].ToString() : null,
                                                UserCvid = sourceNode.ContainsKey("User-Cvid") ? sourceNode["User-Cvid"].ToString() : null,
                                                UserSvid = sourceNode.ContainsKey("User-Svid") ? sourceNode["User-Svid"].ToString() : null,
                                                FramedIPAddress = sourceNode.ContainsKey("Framed-IP-Address") ? sourceNode["Framed-IP-Address"].ToString() : null,
                                                DiscCauseExt = sourceNode.ContainsKey("Cisco-AvPair_disc-cause-ext") ? sourceNode["Cisco-AvPair_disc-cause-ext"].ToString() : null,
                                                DisconnectCause = sourceNode.ContainsKey("Cisco-AvPair_disconnect-cause") ? sourceNode["Cisco-AvPair_disconnect-cause"].ToString() : null,
                                                NasIdentifier = sourceNode.ContainsKey("NAS-Identifier") ? sourceNode["NAS-Identifier"].ToString() : null,
                                                UserPort = sourceNode.ContainsKey("User-Port") ? sourceNode["User-Port"].ToString() : null
                                            });
                                        }
                                    }
                                }

                                radiusChecks.TotalRecords = int.Parse(rootHitsNode["total"]["value"].ToString());
                            }
                        }
                        catch
                        {
                            radiusChecks.Events = null;
                        }
                    }
                    else if (!isOperationSuccess && !string.IsNullOrWhiteSpace(responseContent))
                    {
                        IDictionary<string, JToken> content = JObject.Parse(responseContent);
                        if (content.ContainsKey("error"))
                        {
                            IDictionary<string, JToken> errorKey = JObject.Parse(content["error"].ToString());
                            if (errorKey.ContainsKey("caused_by"))
                            {
                                IDictionary<string, JToken> causedByKey = JObject.Parse(errorKey["caused_by"].ToString());
                                var reason = causedByKey["reason"].ToString();
                                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEMONITORING_ELASTICSEARCHERROR.AddPar(reason));
                            }
                        }
                    }

                    result = new ApiResult<FiberServiceRadiusEventsResult>
                    {
                        IsSuccess = isOperationSuccess,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request, requestContentPayload),
                        RequestContent = requestContentPayload,
                        ResponsePayload = payloadSerializer.SerializeResponse(response, responseContent),
                        ResponseContent = responseContent,
                        ResultData = radiusChecks
                    };
                }
            }

            return result;
        }
    }
}