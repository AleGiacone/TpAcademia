using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using DTOs;
using System.Diagnostics;

namespace ApiClients
{
    public class UsuarioApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

  
        public UsuarioApiClient()
        {
            _httpClient = new HttpClient();
            _baseUrl = "https://localhost:7093/api";
        }

        public async Task<List<UsuarioDTO>> GetAllUsuariosAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/usuario");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<UsuarioDTO>>(json);
                }

                throw new Exception($"Error: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuarios: {ex.Message}");
            }
        }

        public async Task<UsuarioDTO> CreateUsuarioAsync(UsuarioDTO usuario)
        {
            try
            {
                var json = JsonSerializer.Serialize(usuario); 
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/usuario", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<UsuarioDTO>(responseJson);
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error: {response.StatusCode} - {errorContent}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear usuario: {ex.Message}");
            }
        }
        public async Task<UsuarioDTO> GetUsuarioAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/usuario/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<UsuarioDTO>(json);
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null; 
                }

                throw new Exception($"Error: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuario: {ex.Message}");
            }
        }


        public async Task<bool> DeleteUsuarioAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/usuario/{id}");

                if (response.IsSuccessStatusCode)
                {
                    return true; 
                }
                
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return false; 
                }

                throw new Exception($"Error: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar usuario: {ex.Message}");
            }
        }
        public async Task<UsuarioDTO> UpdateUsuarioAsync(int id, UsuarioDTO usuario)
        {
            try
            {
                       


                var json = JsonSerializer.Serialize(usuario);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                Debug.WriteLine($"Actualizando usuario ID: {id}");
                Debug.WriteLine($"URL: {_baseUrl}/usuario/{id}");
                Debug.WriteLine($"JSON: {json}");

                var response = await _httpClient.PutAsync($"{_baseUrl}/usuario/{id}", content);

                Debug.WriteLine($"error content: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<UsuarioDTO>(responseJson);
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("Usuario no encontrado");
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error: {response.StatusCode} - {errorContent}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar usuario: {ex.Message}");
            }
        }


        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}

    




