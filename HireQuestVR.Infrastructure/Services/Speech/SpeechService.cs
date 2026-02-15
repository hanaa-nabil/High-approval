using HireQuestVR.Application.DTOs.Speech;
using HireQuestVR.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Polly;
using Polly.Retry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HireQuestVR.Infrastructure.Services.Speech
{
    public class SpeechService : ISpeechService
    {

        private readonly HttpClient _httpClient;
        private readonly AsyncRetryPolicy<HttpResponseMessage> _retryPolicy;
        private const string BaseUrl = "https://ahmedwalid10-stt-tts-apis.hf.space";

        public SpeechService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(BaseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(60); 

            _retryPolicy = Policy
                .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (outcome, timespan, retryCount, context) =>
                    {
                        Console.WriteLine($"Retry {retryCount} after {timespan.TotalSeconds}s due to: {outcome.Result.StatusCode}");
                    }
                );
        }

        public List<VoiceInfo> GetAvailableVoices()
        {
            return new List<VoiceInfo>
            {
                 new VoiceInfo
                 {
                    Id = "orion", 
                    Name = "Young Man",
                    Description = "Energetic and youthful male voice"
                 },
                 new VoiceInfo
                 {
                   Id = "saturn",  
                   Name = "Old Man",
                   Description = "Mature male voice with experience and wisdom"
                 },
                 new VoiceInfo
                 {
                   Id = "thalia", 
                   Name = "Young Woman",
                   Description = "Professional and friendly female voice"
                 }
            };
        }

        public async Task<byte[]> ConvertTextToSpeechAsync(string text, string voiceId)
        {
            try
            {
                var request = new
                {
                    text = text,
                    voice_id = voiceId
                };

                var jsonContent = JsonSerializer.Serialize(request);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _retryPolicy.ExecuteAsync(async () =>
                {
                    return await _httpClient.PostAsync("/tts", content);
                });

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"API returned {response.StatusCode}: {errorContent}");
                }

                // The API returns raw binary audio data directly
                var audioBytes = await response.Content.ReadAsByteArrayAsync();

                return audioBytes;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error converting text to speech: {ex.Message}", ex);
            }
        }

        public async Task<string> ConvertSpeechToTextAsync(IFormFile audioFile)
        {
            try
            {
                using var formData = new MultipartFormDataContent();
                using var fileStream = audioFile.OpenReadStream();
                using var streamContent = new StreamContent(fileStream);

                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(audioFile.ContentType);
                formData.Add(streamContent, "audio", audioFile.FileName);

                var response = await _retryPolicy.ExecuteAsync(async () =>
                {
                    return await _httpClient.PostAsync("/stt", formData);
                });

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"API returned {response.StatusCode}: {errorContent}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(responseContent);
                var transcribedText = jsonDoc.RootElement.GetProperty("text").GetString();

                return transcribedText;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error converting speech to text: {ex.Message}", ex);
            }
        }
    }
}

