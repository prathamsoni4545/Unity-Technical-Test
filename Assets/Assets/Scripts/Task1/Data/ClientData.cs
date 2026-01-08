using System;

namespace TechnicalTest.Task1.Data
{
    [Serializable]
    public class ClientData
    {
        public int id;
        public bool isManager;   // ✅ MUST match API
        public string label;
        public int points;
        public string name;
        public string email;
        public string phone;
        public string address;
    }

    [Serializable]
    public class ClientResponse
    {
        public ClientData[] clients;
    }
}
