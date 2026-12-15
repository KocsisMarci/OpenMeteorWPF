using OpenMeteorWPF.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace OpenMeteorWPF.Services
{
    public class HetnaposService
    {
        public static HttpClient client = new HttpClient();
        public static async Task<Hetnapos> GetHetNapos(String url)
        {

            try
            {
                Hetnapos data = await client.GetFromJsonAsync<Hetnapos>(url);
                return data;
            }UI


            catch (OperationCanceledException ex)
            {
                return null;
            }
        }
    }
}
