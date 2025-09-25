using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace konzol2mertmiertne
{
    public class ServerConnection
    {
        HttpClient client = new HttpClient();
        string baseUrl = "";
        public List<Subject> subjects = new List<Subject>();
        public ServerConnection(string url)
        {
            //http://
            if (!url.StartsWith("http://")) throw new Exception("Hibás URL, http://-vel kell kezdődnie!");
            baseUrl = url;
        }
    


        public async Task<List<Subject>> GetSubjects()
        {
            List<Subject> result = new List<Subject>();
            //const request = new XMLHttpRequest();
            //request.open("GET", "/subjects");
            string url = baseUrl + "/getsubjects";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                result = JsonSerializer.Deserialize<List<Subject>>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);    
            }
            
            return result;
        }

        public async Task<List<User>> GetUsers()
        {
            List<User> users = new List<User>();
            string url = baseUrl + "/getusers";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                users = JsonSerializer.Deserialize<List<User>>(await response.Content.ReadAsStringAsync());
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return users;
        }

        public async Task<Message> PostUser(string username, string password)
        {
            Message message = new Message();
            string url = baseUrl + "/user";
            try
            {
                var jsonData = new
                {
                    username = username,
                    password = password
                };
                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }

        public async Task<Message> PostSubject(string name)
        {
            Message message = new Message();
            string url = baseUrl + "/subject";
            try
            {
                var jsonData = new
                {
                    name = name
                };

                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage respone = await client.PostAsync(url, content);
                respone.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await respone.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }

        public async Task<Message> deleteSubject(int id)
        {
            Message message = new Message();
            string url = baseUrl + "/subject/" + id;
            try
            {
                HttpResponseMessage response = await client.DeleteAsync(url);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return message;
        }
    }
}