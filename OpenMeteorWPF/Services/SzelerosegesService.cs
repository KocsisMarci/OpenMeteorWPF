using OpenMeteorWPF.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace OpenMeteorWPF.Services
{
    public class SzelerosegesService
    {

        public static HttpClient client = new HttpClient();

        public static async Task<Szeleroseges> GetSzeleroseges(String Url) {
            try {
                Szeleroseges data = await client.GetFromJsonAsync<Szeleroseges>(Url);
                return data;
            }


            catch (OperationCanceledException ex) {
                return null;
            }
        }
    }
}
