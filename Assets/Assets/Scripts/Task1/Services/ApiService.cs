using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TechnicalTest.Task1.Data;

namespace TechnicalTest.Task1.Services
{
    public class ApiService : IApiService
    {
        private const string API_URL =
            "https://qa.sunbasedata.com/sunbase/portal/api/assignment.jsp?cmd=client_data";

        private readonly MonoBehaviour _coroutineRunner;

        public ApiService(MonoBehaviour coroutineRunner)
        {
            _coroutineRunner = coroutineRunner;
        }

        public void FetchClients(Action<List<ClientData>> onSuccess, Action<string> onError)
        {
            _coroutineRunner.StartCoroutine(FetchClientsCoroutine(onSuccess, onError));
        }

        private IEnumerator FetchClientsCoroutine(
            Action<List<ClientData>> onSuccess,
            Action<string> onError)
        {
            Debug.Log("[ApiService] Starting API request...");

            using (UnityWebRequest request = UnityWebRequest.Get(API_URL))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        string jsonResponse = request.downloadHandler.text;
                        Debug.Log($"[ApiService] Raw JSON received: {jsonResponse}");

                        // ✅ API already returns { "clients": [...] }
                        ClientResponse response =
                            JsonUtility.FromJson<ClientResponse>(jsonResponse);

                        if (response != null && response.clients != null)
                        {
                            Debug.Log($"[ApiService] Successfully parsed {response.clients.Length} clients");
                            onSuccess?.Invoke(new List<ClientData>(response.clients));
                        }
                        else
                        {
                            onError?.Invoke("Parsed response is null");
                        }
                    }
                    catch (Exception e)
                    {
                        onError?.Invoke($"Parse error: {e.Message}");
                    }
                }
                else
                {
                    onError?.Invoke($"Request failed: {request.error}");
                }
            }
        }
    }
}
