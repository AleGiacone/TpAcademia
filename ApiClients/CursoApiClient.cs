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
    public class CursoApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;


        public CursoApiClient()
        {
            _httpClient = new HttpClient();
            _baseUrl = "https://localhost:7093/api";
        }

        public async Task<List<CursoDTO>> GetAllCursosASync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/curso");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<CursoDTO>>(json);
                }

                throw new Exception($"Error: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cursos: {ex.Message}");
            }
        }

        public async Task<CursoDTO> CreateCursoAsync(CursoDTO curso)
        {
            try
            {
                var json = JsonSerializer.Serialize(curso);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/curso", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<CursoDTO>(responseJson);
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error: {response.StatusCode} - {errorContent}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear curso: {ex.Message}");
            }
        }
        public async Task<CursoDTO> GetCursoAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/curso/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<CursoDTO>(json);
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                throw new Exception($"Error: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener curso: {ex.Message}");
            }
        }


        public async Task<bool> DeleteCursoAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/curso/{id}");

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
                throw new Exception($"Error al eliminar curso: {ex.Message}");
            }
        }
        
        public async Task<CursoDTO> UpdateCursoAsync(int id, CursoDTO curso)
        {
            try
            {



                var json = JsonSerializer.Serialize(curso);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                Debug.WriteLine($"Actualizando curso ID: {id}");
                Debug.WriteLine($"URL: {_baseUrl}/curso/{id}");
                Debug.WriteLine($"JSON: {json}");

                var response = await _httpClient.PutAsync($"{_baseUrl}/curso/{id}", content);

                Debug.WriteLine($"error content: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<CursoDTO>(responseJson);
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("curso no encontrado");
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error: {response.StatusCode} - {errorContent}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar curso: {ex.Message}");
            }
        }


        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}






