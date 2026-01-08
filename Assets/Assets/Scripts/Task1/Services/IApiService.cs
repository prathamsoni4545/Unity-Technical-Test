using System;
using System.Collections.Generic;
using TechnicalTest.Task1.Data;

namespace TechnicalTest.Task1.Services
{
    public interface IApiService
    {
        void FetchClients(Action<List<ClientData>> onSuccess, Action<string> onError);
    }
}